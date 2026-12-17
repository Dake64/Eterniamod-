using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior;

namespace Eternia.Content.Globals
{
    public class EterniaGlobalItem : GlobalItem
    {
        public override bool InstancePerEntity => true;

        // Curated list of vanilla swords that can inflict Bleed, each with its own
        // base chance (percent). Chosen for theme -- bloody, serrated, reaping or
        // cleanly-slicing blades -- so bleed feels earned, not universal. Signature
        // mod swords (IBleedWeapon) set their own chance instead of living here.
        private static readonly Dictionary<int, int> VanillaBleedSwords = new()
        {
            // Early game -- basic steel draws a little blood.
            { ItemID.IronBroadsword, 4 },
            { ItemID.LeadBroadsword, 4 },
            { ItemID.BladeofGrass, 8 },
            { ItemID.FalconBlade, 8 },
            { ItemID.Katana, 10 },
            { ItemID.Muramasa, 11 },
            { ItemID.Cutlass, 11 },

            // Corruption / Crimson -- built to wound.
            { ItemID.LightsBane, 11 },
            { ItemID.BloodButcherer, 16 },
            { ItemID.Bladetongue, 16 },
            { ItemID.NightsEdge, 12 },

            // Hardmode -- reaping and thorned blades.
            { ItemID.TrueNightsEdge, 16 },
            { ItemID.Seedler, 13 },
            { ItemID.DeathSickle, 18 },
        };

        // A sword can inflict bleed if it is a signature mod sword or one of the
        // curated vanilla swords above. Every other weapon (including uncurated
        // swords) cannot.
        public static bool CanInflictBleed(Item item)
        {
            if (item == null || item.IsAir)
            {
                return false;
            }

            if (item.ModItem is IBleedWeapon)
            {
                return true;
            }

            return VanillaBleedSwords.ContainsKey(item.type);
        }

        // The bleed sword's base chance: a signature IBleedWeapon override, else the
        // curated vanilla value.
        public static int GetBaseBleedChance(Item item)
        {
            if (item.ModItem is IBleedWeapon bleedWeapon)
            {
                return bleedWeapon.BleedChance;
            }

            if (VanillaBleedSwords.TryGetValue(item.type, out int chance))
            {
                return chance;
            }

            return 0;
        }

        public override void ModifyTooltips(
            Item item,
            List<TooltipLine> tooltips)
        {
            if (!CanInflictBleed(item))
            {
                return;
            }

            Player player = Main.LocalPlayer;

            if (player == null || !player.active)
            {
                return;
            }

            var warriorBleed =
                player.GetModPlayer<WarriorBleedPlayer>();

            // Bleed only works for an active Warrior, so only surface it then.
            if (!warriorBleed.IsActiveWarrior())
            {
                return;
            }

            int chance =
                warriorBleed.GetEffectiveBleedChance(
                    GetBaseBleedChance(item));

            tooltips.Add(
                new TooltipLine(
                    Mod,
                    "EterniaBleedChance",
                    $"{chance}% chance to inflict Bleed")
                {
                    OverrideColor = new Color(205, 60, 70)
                });
        }

        // Every mod bleed sword throws a bleeding slash so the Swordsman can hit from
        // range like most melee weapons do. Its bleed + Crimson Trail are applied on the
        // beam's hit by WarriorBleedPlayer / SwordsmanPlayer (OnHitNPCWithProj).
        //
        // The beam hits for the sword's FULL damage once you are a Swordsman (hardmode). It used
        // to be 45% everywhere, but in play that made the ranged option worthless the moment a
        // target had real defense (Terraria subtracts defense/2 from EVERY hit, so a halved
        // beam gets floored to 1).
        //
        // Before the Wall it is a lesser echo, 70%: the owner's 2026-09-12 playtest -- level 6,
        // Serrated Iron Blade, Soulstone -- put a common King Slime down in ~11 s, because
        // blade + full beam doubles a sword's DPS against anything both can reach. A base
        // Warrior has no Crimson Trail to feed, so the beam does not need to carry him yet.
        private const float BeamDamageFactor = 1f;
        private const float PreHardmodeBeamDamageFactor = 0.7f;

        public override void SetDefaults(Item item)
        {
            if (item.ModItem is IBleedWeapon bleed)
            {
                item.shoot = ModContent.ProjectileType<CrimsonSlash>();

                // Playtest against the Twins: at 11 the slash was too slow to lead a boss that
                // circles at range, so the Swordsman's only ranged option kept missing exactly
                // when it was the only thing that could reach. That 15 is the interface default;
                // a sword can declare its own (the starter blades are much slower).
                item.shootSpeed = bleed.SlashSpeed;
            }
        }

        // The slash flies at most once every half second (SlashCadencePlayer): the blade still
        // swings at its own speed, only the thrown slash waits.
        public override bool CanShoot(Item item, Player player)
        {
            if (item.ModItem is not IBleedWeapon)
            {
                return true;
            }

            // A sword swung by hand (IHeldSwing, D-069) is swung by its shot, so every use shoots;
            // its slash asks the cadence in Shoot instead.
            if (item.ModItem is IHeldSwing)
            {
                return true;
            }

            return player.GetModPlayer<SlashCadencePlayer>().TryFire();
        }

        private static float BeamFactor => Main.hardMode ? BeamDamageFactor : PreHardmodeBeamDamageFactor;

        // Half of CrimsonSlash's 30x30 hitbox, so the spawn point centres the slash on the
        // player instead of hanging it down-right of the intended origin.
        private static readonly Vector2 SlashHalfSize = new Vector2(15f, 15f);

        public override void ModifyShootStats(
            Item item,
            Player player,
            ref Vector2 position,
            ref Vector2 velocity,
            ref int type,
            ref int damage,
            ref float knockback)
        {
            if (item.ModItem is not IBleedWeapon)
            {
                return;
            }

            // A sword swung by hand keeps the blade's full damage for its swing; Shoot gives its
            // slash the beam's share.
            if (item.ModItem is not IHeldSwing)
            {
                damage = (int)(damage * BeamFactor);
            }

            // The slash used to spawn from Terraria's default melee position, which sits low on
            // the body -- it read as coming out near the feet. Launch it from the player's
            // CENTRE, nudged toward the aim so it emerges from the blade. The aim DIRECTION is
            // kept from the velocity Terraria already computed, so mouse, gamepad and auto-aim
            // all still point true; only the origin moves.
            Vector2 origin =
                player.RotatedRelativePoint(player.MountedCenter);

            Vector2 dir =
                velocity.SafeNormalize(new Vector2(player.direction, 0f));

            velocity = dir * item.shootSpeed;
            position = origin + dir * 24f - SlashHalfSize;
        }

        // How strongly a blade is LIT while held. Plain steel deliberately stays dark: the
        // Training Blade and the iron ones are just metal, and if everything glows the glow stops
        // meaning anything. From the mineral tiers up the blade is channelling something -- blood,
        // void, chlorophyte, hellfire -- so it reads as charged even at rest.
        private static float GlowFor(Item item)
        {
            switch (item.rare)
            {
                case ItemRarityID.White:
                case ItemRarityID.Blue:
                    return 0f;
                case ItemRarityID.Green:
                case ItemRarityID.Orange:
                case ItemRarityID.LightRed:
                    return 0.35f;
                case ItemRarityID.Pink:
                case ItemRarityID.LightPurple:
                case ItemRarityID.Lime:
                    return 0.55f;
                default:
                    return 0.75f;
            }
        }

        // Holding a bleed katana lights the player in the blade's own colour, and swinging one
        // sheds a little of whatever it is made of. Kept deliberately sparse -- one mote every few
        // frames, only while the swing is actually running -- so it reads as an aura rather than
        // clutter, and costs nothing when the weapon is sheathed.
        public override void HoldItem(Item item, Player player)
        {
            if (item.ModItem is not IBleedWeapon bleed)
            {
                return;
            }

            float glow = GlowFor(item);

            if (glow <= 0f)
            {
                return;
            }

            Lighting.AddLight(player.Center, bleed.SlashColor.ToVector3() * glow);

            if (player.itemAnimation <= 0 || !Main.rand.NextBool(4))
            {
                return;
            }

            Vector2 at = player.MountedCenter + new Vector2(
                player.direction * Main.rand.NextFloat(12f, 34f),
                Main.rand.NextFloat(-24f, 6f));

            Dust mote = Dust.NewDustPerfect(
                at, DustID.Blood, Vector2.Zero, 140, bleed.SlashColor, 0.9f);

            mote.noGravity = true;
            mote.velocity *= 0.15f;
        }

        // Three blades attack as a PATTERN rather than a single slash, so the shape of the attack
        // itself differs, not just how one projectile flies. Handled centrally here instead of
        // giving three weapons their own Shoot override, which would be the same code three times.
        //
        // Shoot only runs on the client actually swinging, and NewProjectile syncs, so no
        // Main.myPlayer guard is needed (nor does the default spawn use one).
        public override bool Shoot(
            Item item,
            Player player,
            EntitySource_ItemUse_WithAmmo source,
            Vector2 position,
            Vector2 velocity,
            int type,
            int damage,
            float knockback)
        {
            if (item.ModItem is not IBleedWeapon bleed)
            {
                return true;
            }

            // A sword swung by hand (IHeldSwing, D-069): every use swings it at the blade's full
            // damage (HeldSwing); its slash still waits for the cadence and carries the beam's share.
            if (item.ModItem is IHeldSwing held)
            {
                HeldSwing.Spawn(player, source, item, held, velocity, damage, knockback);

                if (player.GetModPlayer<SlashCadencePlayer>().TryFire())
                {
                    int beam = Math.Max(1, (int)(damage * BeamFactor));

                    if (!ThrowPattern(bleed, player, source, position, velocity, beam, knockback))
                    {
                        Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<CrimsonSlash>(), beam, knockback, player.whoAmI);
                    }
                }

                return false;
            }

            return !ThrowPattern(bleed, player, source, position, velocity, damage, knockback);
        }

        // Throws a sword's slash PATTERN and says so; false for a sword whose slash is one plain one.
        private static bool ThrowPattern(IBleedWeapon bleed, Player player, IEntitySource source, Vector2 position, Vector2 velocity, int damage, float knockback)
        {
            int slash = ModContent.ProjectileType<CrimsonSlash>();

            switch (bleed.Style)
            {
                // Serrated Iron Blade: a saw does not cut once. Three short slashes strung out
                // along the line, each slower than the last, so they read as a ragged burst.
                // Only the first bites for real; the two behind it are the saw's follow-through
                // at 35%. All three at full damage meant a target big enough to catch the whole
                // burst (any boss) ate 300% of a beam per swing -- the King Slime in ~11 s.
                case SlashStyle.Ripping:
                    for (int i = 0; i < 3; i++)
                    {
                        int shardDamage = i == 0 ? damage : Math.Max(1, (int)(damage * 0.35f));

                        Projectile.NewProjectile(
                            source, position, velocity * (1f - i * 0.24f),
                            slash, shardDamage, knockback, player.whoAmI);
                    }

                    return true;

                // Quicksilver Fang: two fangs crossing in an X, 60% each -- two full slashes a
                // swing made its reach alone worth two swords (2026-09-24 balance pass).
                case SlashStyle.Cross:
                    for (int sgn = -1; sgn <= 1; sgn += 2)
                    {
                        Projectile.NewProjectile(
                            source, position,
                            velocity.RotatedBy(MathHelper.ToRadians(14 * sgn)),
                            slash, Math.Max(1, (int)(damage * 0.6f)), knockback, player.whoAmI);
                    }

                    return true;

                // Bloodletter Blade: the real cut, and a ghost of it following behind. ai1 = 2
                // marks the echo so it draws translucent and never echoes again.
                case SlashStyle.Echo:
                    Projectile.NewProjectile(
                        source, position, velocity,
                        slash, damage, knockback, player.whoAmI);

                    Projectile.NewProjectile(
                        source, position, velocity * 0.55f,
                        slash, Math.Max(1, damage / 2), knockback * 0.5f, player.whoAmI,
                        ai1: 2f);

                    return true;
            }

            return false;
        }
    }
}
