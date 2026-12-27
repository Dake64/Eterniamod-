using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.Guns;
using Eternia.Content.Projectiles.Ranger.LabMoves;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // The first gun of the lab: three coils round a barrel, and nothing to spare. 0.86x the Minishark (LabDps).
    //
    // THE COIN (D-077, 2026-12-24): the right button flips a coin up to where you look (LabMoves.FlippedCoin). Shoot it: the
    // slug it swallows leaves it as a rail, to the nearest foe, and up to three coins hand it on to each other.
    public class CoilPistol : PrototypeGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/LabGuns.js.
        public override Vector2 HeldGrip => new Vector2(13f, 23f);

        public override Vector2 HeldMuzzle => new Vector2(54f, 15f);

        public override float HeldRecoil => 0.2f;

        public override float HeldKickback => 3.0f;

        // Its own round (D-065).
        public override int Round => ModContent.ProjectileType<CoilSlug>();

        public const int Coins = 3;
        public const float FlipPace = 0.6f;
        public const float FlipHigh = 160f;
        public const float HopReach = 460f;
        public const float RailReach = 560f;
        public const float FirstShare = 2f;
        public const float MoreShare = 1.5f;

        // What the rail of the nth coin strikes for.
        public static float RailShare(int coins) => FirstShare + MoreShare * (Math.Min(coins, Coins) - 1);

        protected override bool SecondUse(Player player) => StaffSpell.Count<FlippedCoin>(player) < Coins;

        protected override float SecondUsePace => FlipPace;

        // Its frames are its coils (D-078): one more awake for every coin in the air.
        public override int HeldFrame(Player player) => Math.Min(3, StaffSpell.Count<FlippedCoin>(player));

        protected override bool Gesture(in StaffCast cast, int type)
        {
            if (!cast.Right)
            {
                return false;
            }

            // up until it hangs where the cursor is
            Vector2 from = cast.Player.MountedCenter + new Vector2(6f * cast.Player.direction, -8f), to = cast.Cursor(FlipHigh * 1.5f);
            float high = MathHelper.Clamp(from.Y - to.Y, 52f, FlipHigh);
            float up = (float)Math.Sqrt(2f * FlippedCoin.Gravity * high);
            cast.Cast<FlippedCoin>(from, new Vector2(MathHelper.Clamp((to.X - from.X) * FlippedCoin.Gravity / up, -7f, 7f), -up));
            return true;
        }

        public override void SetDefaults()
        {
            SetGunDefaults(20, 18, ItemRarityID.Blue, shootSpeed: 10f, knockBack: 2f);
            Item.width = 54;
            Item.height = 34;
            Item.value = Item.sellPrice(silver: 30);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.FlintlockPistol, 1)
                .AddIngredient<EnergeticFragment>(8)
                .AddIngredient<DamagedCircuit>(5)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
