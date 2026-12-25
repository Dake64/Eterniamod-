using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Earth tier. Obtention: Granite biome enemies (see ElementalDropsGlobalNPC) -- not
    // craftable. ORBIT: stones that circle you, grind and guard, until you throw them (Mage.GraniteRock), the
    // Earth burst on every blow.
    public class GraniteCore : ElementalStaff
    {
        public override int Element => 3;

        // Awakened (the Elementalist's infusion): greater stones, through five foes when thrown.
        public override int Signature => ElementalSignature.Boulder;

        // THE STONES (D-077, 2026-12-24): each cast calls a stone out of the ground to circle you, five at most;
        // they grind what comes near and break in the way of a small shot. The right button throws them
        // all; with five about you, a cast throws the oldest (Mage.GraniteRock). Shares of the hit.
        public const int MostRocks = 5;
        public const float Orbit = 58f;
        public const float GrindShare = 0.3f;
        public const int GrindEvery = 40;
        public const float ThrowShare = 1f;
        public const float ThrowSpeed = 15f;
        public const int ThrowGap = 4;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
        }

        // The stones about a player that are not on their way.
        public static int RocksOf(Player player)
        {
            int type = ModContent.ProjectileType<GraniteRock>(), count = 0;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];
                count += p.active && p.owner == player.whoAmI && p.type == type && p.ai[1] == 0f ? 1 : 0;
            }

            return count;
        }

        // (a frame for each stone gone from its head)
        public override int HeldFrame(Player player) => System.Math.Min(MostRocks, RocksOf(player));

        public override bool AltFunctionUse(Player player) => RocksOf(player) > 0;

        protected override bool Gesture(in StaffCast cast)
        {
            int circling = RocksOf(cast.Player);

            if (!cast.Right && circling < MostRocks)
            {
                cast.Send<GraniteRock>(cast.Player.Bottom, Vector2.Zero);
                return true;
            }

            // all of them, one after another; or the first that came
            for (int i = 0, thrown = 0; i < Main.maxProjectiles && thrown < (cast.Right ? MostRocks : 1); i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == cast.Player.whoAmI && p.ai[1] == 0f && p.ModProjectile is GraniteRock rock)
                {
                    rock.Throw(1 + ThrowGap * thrown++);
                }
            }

            // (the cast that throws one calls another)
            if (!cast.Right)
            {
                cast.Send<GraniteRock>(cast.Player.Bottom, Vector2.Zero);
            }

            return true;
        }

        public override void SetDefaults()
        {
            SetElementalDefaults(26, 30, 8, ItemRarityID.Orange, 11f);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 52;
            Item.height = 52;
        }

        // No recipe: dropped by Granite Elementals / Granite Golems.
    }
}
