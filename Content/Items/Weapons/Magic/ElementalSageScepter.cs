using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Items.Weapons.Magic
{
    // The strongest pre-Hardmode magic weapon. Obtention: Skeletron drop -- not
    // craftable. Cycles through the four elements, one per cast (Element = -1;
    // it drew one at random until 2026-09-24), or fires your element once you are a promoted
    // Elementalist. LORE: its orb carries the signature of its element's FIRST staff -- the Ember
    // Spark's cinders, the Boreal Staff's shards, the Gale Scepter's carom, the Granite Core's
    // boulder.
    //
    // HELD BY ITS OWN LOOK (D-069, 2026-12-16): a bone staff crowned with a ring of the four gems;
    // it thrusts as it casts and opens a rune circle at its head in the colour of the spell. RIGHT
    // CLICK, CONVERGENCE: the four elements at once, each from its own point of the circle, crossing
    // where you aim -- each at half a bolt, 2.2 times as slow and three times the mana (0.91x the
    // left click's damage a second, all four landing).
    public class ElementalSageScepter : ElementalStaff, IHeldWeapon
    {
        public override int Element => -1;

        // Awakened (the Elementalist's infusion): two elements a cast, yours and the next.
        public override int Signature => ElementalSignature.Lore;

        public const float ConvergenceShare = 0.5f;
        public const float ConvergenceTime = 2.2f;
        public const float ConvergenceMana = 3f;

        // From the shoulder to the staff's head, where its bolts leave it.
        private const float HeadReach = 44f;

        // the hand on the bone shaft, the spell from the ring's core (texture pixels)
        public Vector2 HeldGrip => new Vector2(9f, 45f);
        public Vector2 HeldMuzzle => new Vector2(40f, 16f);
        public bool HeldDiagonal => true;
        public float HeldKickback => -5f;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
        }

        public override void SetDefaults()
        {
            SetElementalDefaults(38, 24, 10, ItemRarityID.LightRed);
            Item.UseSound = SoundID.Item43 with { PitchVariance = 0.15f };
        }

        // No recipe: dropped by Skeletron.

        public override bool AltFunctionUse(Player player) => true;

        public override float UseSpeedMultiplier(Player player) => player.altFunctionUse == 2 ? 1f / ConvergenceTime : 1f;

        public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
        {
            if (player.altFunctionUse == 2)
            {
                mult *= ConvergenceMana;
            }
        }

        // The spell leaves the staff's head, not the chest (unless the head is in a wall).
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            Vector2 head = velocity.SafeNormalize(Vector2.UnitX) * HeadReach;

            if (Collision.CanHit(position, 0, 0, position + head, 0, 0))
            {
                position += head;
            }
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse != 2)
            {
                return base.Shoot(player, source, position, velocity, type, damage, knockback);
            }

            // CONVERGENCE: one bolt of each element from four points across the circle, all aimed at
            // the same point (its owner's client: Shoot runs only there).
            HeldWeapon.MarkBig(player, Item);

            int bolt = ModContent.ProjectileType<ElementalArsenalBolt>();
            var ele = player.GetModPlayer<ElementalistPlayer>();
            float wake = ele.IsActiveElementalist() && ele.Infused ? 1f : 0f;
            int share = System.Math.Max(1, (int)(damage * ConvergenceShare));

            Vector2 dir = velocity.SafeNormalize(Vector2.UnitX);
            Vector2 side = dir.RotatedBy(MathHelper.PiOver2);
            float reach = System.Math.Max(160f, Vector2.Distance(position, Main.MouseWorld));
            Vector2 target = position + dir * reach;

            for (int e = 0; e < ElementalAttunement.Count; e++)
            {
                Vector2 from = position + side * ((e - 1.5f) * 16f);

                if (!Collision.CanHitLine(position, 1, 1, from, 1, 1))
                {
                    from = position;
                }

                Vector2 v = (target - from).SafeNormalize(dir) * velocity.Length();
                Projectile.NewProjectile(source, from, v, bolt, share, knockback, player.whoAmI, e, Signature, wake);
            }

            return false;
        }

        // The circle takes the colour of the spell just cast: the owner's bolt nearest them (every
        // client sees the same bolts). Before the first, the staff's gold.
        public Color HeldCircle(Player player)
        {
            int type = ModContent.ProjectileType<ElementalArsenalBolt>();
            Color color = new Color(255, 230, 160);
            float best = float.MaxValue;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (!p.active || p.owner != player.whoAmI || p.type != type)
                {
                    continue;
                }

                float d = Vector2.DistanceSquared(p.Center, player.Center);

                if (d < best)
                {
                    best = d;
                    color = ElementalAttunement.ColorOf((int)p.ai[0]);
                }
            }

            return color;
        }

        // Convergence, seen on every client: each element lights its point of the circle, a ring of
        // gold opens and the staff rings low.
        public void HeldBigUse(Player player, Vector2 muzzle, Vector2 aim)
        {
            Vector2 side = aim.RotatedBy(MathHelper.PiOver2);

            for (int e = 0; e < ElementalAttunement.Count; e++)
            {
                Color color = ElementalAttunement.ColorOf(e);
                Vector2 at = muzzle + side * ((e - 1.5f) * 16f);
                ParticleBursts.Flash(at, color, 1, 2, 10);
                ParticleBursts.Sparks(at, color, 3, 2.5f, 16);
            }

            ParticleBursts.Ring(muzzle, new Color(255, 230, 160), 6f, 34f, 18, 2);
            SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.3f, Volume = 0.8f }, muzzle);
        }
    }
}
