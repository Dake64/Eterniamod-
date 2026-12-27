using System;

using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.DamageClasses;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Accessories;
using Eternia.Content.Projectiles.Summoner;
using Eternia.Content.Projectiles.Summoner.WhipMoves;

namespace Eternia.Content.Players
{
    // What the class lines do (D-095, ClassLines). A piece says how far along its line it is (1, 2, 3) and a step does all the
    // earlier ones did. Everything here is decided on the wearer's own client, where its hits are: a remote copy never counts,
    // never strikes. A blow these add is a strike of its own: it comes back to no hook, so nothing here can feed itself.
    public class ClassLinePlayer : ModPlayer
    {
        // THE WARRIOR. The first blow on a foe that is whole, the last quarter of its life, and every fifth blow on one foe.
        public const float FirstBlood = 0.40f;
        public const float HeadsmanBonus = 0.20f;
        public const float HeadsmanBelow = 0.25f;
        public const int GiantEvery = 5;
        public const float GiantShare = 0.35f;

        // THE MAGE. Mana back from a kill, power from standing on a ley line, a star for what was spent.
        public const int InkMana = 20;
        public const int InkRest = 60;
        public const int StillTicks = 60;
        public const float LeyDamage = 0.10f;
        public const int LeyRegen = 25;
        public const int StarMana = 120;
        public const float StarShare = 0.12f;
        public const float StarReach = 60f * 16f;

        // THE RANGER. Ammunition kept, every eighth shot, the distance, and a kill that leaps on.
        public const float AmmoKept = 0.15f;
        public const int ShotEvery = 8;
        public const float ShotBonus = 0.40f;
        public const float LongTiles = 5f;
        public const float LongStep = 0.01f;
        public const float LongMost = 0.12f;
        public const float RicochetShare = 0.75f;
        public const float RicochetReach = 20f * 16f;

        // THE SUMMONER. What the whip points at, a herd of many kinds, and what it sings.
        public const float BellBonus = 0.05f;
        public const int BellTicks = 240;
        public const float KindBonus = 0.02f;
        public const int KindsMost = 4;
        public const int ChoirEvery = 25;
        public const float ChoirShare = 0.06f;
        public const float ChoirReach = 10f * 16f;

        public static readonly Color Ember = new Color(255, 132, 54);
        public static readonly Color Star = new Color(92, 196, 255);
        public static readonly Color Leaf = new Color(134, 240, 92);
        public static readonly Color Song = new Color(244, 116, 232);

        // How far along its line the piece worn is.
        public int Blade, Ink, Arrow, Herd;

        private int foe = -1, blows;                 // the Warrior's: whom, and how many in a row
        private int inkRest, still, spent, lastFoe = -1;
        private float fed;
        private int shots;
        private readonly int[] belled = new int[Main.maxNPCs];
        private readonly int[] kinds = new int[KindsMost];
        private int kindsOut, choir;
        private float sung;

        // Standing on the ley line (read by LeylineLantern's light).
        public bool OnLeyLine => Ink >= 2 && still >= StillTicks;

        public override void ResetEffects() => Blade = Ink = Arrow = Herd = 0;

        public override void PostUpdateEquips()
        {
            if (Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            if (OnLeyLine)
            {
                Player.GetDamage(DamageClass.Magic) += LeyDamage;
                Player.manaRegenBonus += LeyRegen;
            }

            if (Herd >= 2)
            {
                Player.GetDamage(DamageClass.Summon) += KindBonus * kindsOut;
            }
        }

        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            inkRest = Math.Max(0, inkRest - 1);
            still = Ink >= 2 && Player.velocity.LengthSquared() < 0.02f ? still + 1 : 0;

            if (Ink < 3)
            {
                spent = 0;
                fed = 0f;
            }

            if (OnLeyLine)
            {
                if (still == StillTicks)
                {
                    ParticleBursts.Ring(Player.Bottom, Star, 6f, 40f, 22, 2);
                    SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.35f, Pitch = 0.2f }, Player.Center);
                }

                if (still % 9 == 0)
                {
                    ParticleBursts.Motes(Player.Bottom + new Vector2(0f, -4f), Star, 1, 18f, 34);
                }
            }

            if (Herd >= 2 && Main.GameUpdateCount % 10 == 0)
            {
                kindsOut = Kinds();
            }
        }

        // ---- blows --------------------------------------------------------------------------------------------------------

        public override void ModifyHitNPCWithItem(Item item, NPC target, ref NPC.HitModifiers modifiers) =>
            Weigh(item.DamageType, null, target, ref modifiers);

        public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers) =>
            Weigh(proj.DamageType, proj, target, ref modifiers);

        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) =>
            Struck(item.DamageType, null, target, hit, damageDone);

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) =>
            Struck(proj.DamageType, proj, target, hit, damageDone);

        private void Weigh(DamageClass type, Projectile proj, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            if (Blade > 0 && Cuts(type))
            {
                if (target.life >= target.lifeMax)
                {
                    modifiers.SourceDamage *= 1f + FirstBlood;
                }

                if (Blade >= 2 && target.life < target.lifeMax * HeadsmanBelow)
                {
                    modifiers.SourceDamage *= 1f + HeadsmanBonus;
                }
            }

            if (Arrow >= 2 && proj != null && type.CountsAsClass(DamageClass.Ranged))
            {
                float tiles = Vector2.Distance(Player.Center, target.Center) / 16f;
                modifiers.SourceDamage *= 1f + Math.Min(LongMost, (int)(tiles / LongTiles) * LongStep);
            }

            if (Herd > 0 && proj != null && belled[target.whoAmI] > (int)Main.GameUpdateCount && AdvancedSummonerPlayer.IsSummonHit(proj))
            {
                modifiers.SourceDamage *= 1f + BellBonus;
            }
        }

        private void Struck(DamageClass type, Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            if (Blade >= 3 && Cuts(type))
            {
                Giantfall(type, target, damageDone, hit.HitDirection);
            }

            if (Ink > 0 && type.CountsAsClass(DamageClass.Magic))
            {
                lastFoe = target.whoAmI;

                if (target.life <= 0 && inkRest == 0 && target.lifeMax > 5 && !target.SpawnedFromStatue && Player.statMana < Player.statManaMax2)
                {
                    inkRest = InkRest;
                    Player.statMana = Math.Min(Player.statManaMax2, Player.statMana + InkMana);
                    Player.ManaEffect(InkMana);
                    ParticleBursts.Motes(target.Center, Star, 6, 14f, 40);
                }
            }

            if (Arrow >= 3 && target.life <= 0 && proj != null && proj.ModProjectile is not RicochetSpark && type.CountsAsClass(DamageClass.Ranged))
            {
                Ricochet(proj, target);
            }

            if (Herd > 0 && proj != null)
            {
                if (ProjectileID.Sets.IsAWhip[proj.type] || proj.ModProjectile is WhipSpell or HeldWhip)
                {
                    Bell(target);
                }
                else if (Herd >= 3 && AdvancedSummonerPlayer.IsSummonHit(proj))
                {
                    Sing(target, damageDone);
                }
            }
        }

        // A strike of its own, of so much and no more: the foe's defence was already paid by the blow it comes from.
        private void Strike(NPC target, float damage, DamageClass type, int direction)
        {
            if (!target.active || target.life <= 0 || target.dontTakeDamage || target.friendly)
            {
                return;
            }

            NPC.HitInfo blow = new NPC.HitInfo
            {
                Damage = Math.Max(1, (int)damage),
                HitDirection = direction,
                DamageType = type,
                Crit = false,
                Knockback = 0f,
            };

            target.StrikeNPC(blow);
            Player.addDPS(blow.Damage);

            if (Main.netMode != NetmodeID.SinglePlayer)
            {
                NetMessage.SendStrikeNPC(target, blow);
            }
        }

        // ---- the Warrior --------------------------------------------------------------------------------------------------

        // Melee (swords, fists) and the Guardian's shields.
        private static bool Cuts(DamageClass type) =>
            type.CountsAsClass(DamageClass.Melee) || type.CountsAsClass<ShieldDamage>();

        private void Giantfall(DamageClass type, NPC target, int damageDone, int direction)
        {
            blows = foe == target.whoAmI ? blows + 1 : 1;
            foe = target.whoAmI;

            if (blows < GiantEvery)
            {
                return;
            }

            blows = 0;
            Strike(target, damageDone * GiantShare, type, direction);
            ParticleBursts.Sparks(target.Center, Ember, 8, 5f, 18);
            ParticleBursts.Flash(target.Center, Ember, 1, 3, 9);
            SoundEngine.PlaySound(SoundID.Item70 with { Volume = 0.35f, Pitch = -0.2f, MaxInstances = 2 }, target.Center);
        }

        // ---- the Mage -----------------------------------------------------------------------------------------------------

        public override void OnConsumeMana(Item item, int manaConsumed) => Feed(item, manaConsumed);

        // Mana spent -- or Cursed Energy, which is mana by another name (CursedMagePlayer.ConsumeEnergy). The star carries a
        // share of the spells that fed it, so a cheap spell and a dear one are worth the same.
        public void Feed(Item item, int mana)
        {
            if (Ink < 3 || mana <= 0 || Player.whoAmI != Main.myPlayer || item == null || item.damage <= 0)
            {
                return;
            }

            spent += mana;
            fed += Player.GetWeaponDamage(item);

            if (spent < StarMana)
            {
                return;
            }

            NPC target = lastFoe >= 0 ? Main.npc[lastFoe] : null;

            // nobody to fall on: it waits, full
            if (target == null || !target.CanBeChasedBy() || Vector2.DistanceSquared(target.Center, Player.Center) > StarReach * StarReach)
            {
                spent = StarMana;
                return;
            }

            Projectile.NewProjectile(Player.GetSource_ItemUse(item), target.Center + new Vector2(Main.rand.NextFloat(-90f, 90f), -460f), Vector2.UnitY * 14f,
                ModContent.ProjectileType<AstrolabeStar>(), Math.Max(1, (int)(fed * StarShare)), 3f, Player.whoAmI, target.whoAmI);
            spent = 0;
            fed = 0f;
        }

        // ---- the Ranger ---------------------------------------------------------------------------------------------------

        public override bool CanConsumeAmmo(Item weapon, Item ammo) =>
            Arrow <= 0 || !weapon.CountsAsClass(DamageClass.Ranged) || Main.rand.NextFloat() >= AmmoKept;

        public override void ModifyShootStats(Item item, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (Arrow <= 0 || Player.whoAmI != Main.myPlayer || !item.CountsAsClass(DamageClass.Ranged) || ++shots < ShotEvery)
            {
                return;
            }

            shots = 0;
            damage = (int)(damage * (1f + ShotBonus));
            ParticleBursts.Sparks(position + velocity.SafeNormalize(Vector2.UnitX) * 26f, Leaf, 6, 4f, 16);
        }

        private void Ricochet(Projectile proj, NPC from)
        {
            NPC next = null;
            float near = RicochetReach * RicochetReach;

            foreach (NPC npc in Main.ActiveNPCs)
            {
                float far = Vector2.DistanceSquared(npc.Center, from.Center);

                if (npc.whoAmI != from.whoAmI && far < near && npc.CanBeChasedBy())
                {
                    near = far;
                    next = npc;
                }
            }

            if (next == null)
            {
                return;
            }

            Projectile.NewProjectile(proj.GetSource_OnHit(from), from.Center, from.DirectionTo(next.Center) * 16f, ModContent.ProjectileType<RicochetSpark>(),
                Math.Max(1, (int)(proj.damage * RicochetShare)), proj.knockBack, Player.whoAmI, next.whoAmI);
            SoundEngine.PlaySound(SoundID.Item150 with { Volume = 0.5f, Pitch = 0.4f }, from.Center);
        }

        // ---- the Summoner -------------------------------------------------------------------------------------------------

        private void Bell(NPC target)
        {
            int until = (int)Main.GameUpdateCount + BellTicks;

            if (belled[target.whoAmI] < (int)Main.GameUpdateCount)
            {
                ParticleBursts.Ring(target.Center, Song, 8f, 30f, 16, 2);
                SoundEngine.PlaySound(SoundID.Item35 with { Volume = 0.45f, Pitch = 0.1f }, target.Center);
            }

            belled[target.whoAmI] = until;
        }

        // How many different kinds of summon are out, up to the most that count. A tamed creature is its species, not its class.
        private int Kinds()
        {
            int count = 0;

            foreach (Projectile p in Main.ActiveProjectiles)
            {
                if (p.owner != Player.whoAmI || !p.minion || p.minionSlots <= 0f)
                {
                    continue;
                }

                int kind = p.ModProjectile is TamedCreatureMinion beast ? -1 - beast.SpeciesIndex : p.type;

                if (Array.IndexOf(kinds, kind, 0, count) >= 0)
                {
                    continue;
                }

                kinds[count++] = kind;

                if (count == KindsMost)
                {
                    break;
                }
            }

            return count;
        }

        private void Sing(NPC target, int damageDone)
        {
            sung += damageDone;

            if (++choir < ChoirEvery)
            {
                return;
            }

            float share = sung * ChoirShare;
            choir = 0;
            sung = 0f;
            Vector2 at = target.Center;

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (npc.CanBeChasedBy() && Vector2.DistanceSquared(npc.Center, at) < ChoirReach * ChoirReach)
                {
                    Strike(npc, share, DamageClass.Summon, npc.Center.X >= at.X ? 1 : -1);
                }
            }

            ParticleBursts.Ring(at, Song, 14f, ChoirReach, 26, 3);
            ParticleBursts.Ring(at, Color.White, 8f, ChoirReach * 0.6f, 20, 2);
            SoundEngine.PlaySound(SoundID.Item26 with { Volume = 0.6f, Pitch = 0.35f }, at);
        }
    }
}
