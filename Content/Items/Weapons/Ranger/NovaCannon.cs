using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger;
using Eternia.Content.Projectiles.Ranger.Energy;
using Eternia.Content.Projectiles.Ranger.EnergyMoves;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-Plantera. A plasma cannon whose blast strikes everything near the hit. Its signature,
    // NOVA: the blast strikes the target too, for a third.
    public class NovaCannon : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(19f, 31f);

        public override Vector2 HeldMuzzle => new Vector2(68f, 21f);

        public override float HeldRecoil => 0.3f;

        public override float HeldKickback => 7.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 5.3f;

        protected override int SignatureFor(Player player, float heatPercent) => EnergySignatureRules.Nova;

        protected override float ProjScale => 1.5f;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<NovaCore>();

        // THE SMALL SUN (D-077): the right button throws it; it burns, it grows, and one of the cannon's own shots sets it off.
        public const int SunShots = 2;
        public const int SunTicks = 300;
        public const float SunSpeed = 13f;
        public const int BurnEvery = 30;
        public const float BurnShare = 0.3f;
        public const float LeastShare = 1.4f;
        public const float MostShare = 5.2f;
        public const float LeastReach = 90f;
        public const float MostReach = 190f;

        private static Projectile Sun(Player player) => StaffSpell.Find<SmallSun>(player);

        protected override bool SecondUse(Player player) => Sun(player) == null;

        protected override float SecondUsePace => SunShots;

        public override int SecondShots => SunShots;

        // Its frames are its sun (D-078): none, small, half grown, ready.
        public override int HeldFrame(Player player) => Sun(player) is Projectile sun ? System.Math.Min(3, 1 + (SunTicks - sun.timeLeft) * 3 / SunTicks) : 0;

        protected override bool Gesture(in StaffCast cast, int type)
        {
            if (cast.Right)
            {
                // (its blast is a share of the cannon's blow, not of the burn's: SmallSun divides it back)
                cast.Cast<SmallSun>(cast.Head(40f), cast.Aim * SunSpeed, BurnShare);
            }

            return cast.Right;
        }

        public override void SetDefaults()
        {
            SetEnergyDefaults(81, 16, ItemRarityID.Yellow, shootSpeed: 13f, knockBack: 4f);
            Item.width = 74;
            Item.height = 42;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<UnstablePlasmaCannon>(1)
                .AddIngredient(ItemID.SuperStarCannon, 1)
                .AddIngredient(ItemID.SpectreBar, 8)
                .AddIngredient<PlasmaCore>(8)
                .AddIngredient<AncientBattery>(6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
