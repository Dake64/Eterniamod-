using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.Energy;
using Eternia.Content.Projectiles.Ranger.EnergyMoves;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-mechs. A fast beam that pierces six. Its signature, HELD BEAM: a Discharge fired while
    // holding it follows the cursor already, before the Moon Lord teaches every ray to.
    public class HyperBeam : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(23f, 27f);

        public override Vector2 HeldMuzzle => new Vector2(82f, 17f);

        public override float HeldRecoil => 0.12f;

        public override float HeldKickback => 3.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 2.3f;

        public override bool DischargeSweeps => true;

        protected override int Pierce => 6;
        protected override float ProjScale => 1.3f;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<HyperRay>();

        // GATHERED (D-077): the right button, held. Whole after KiUses of the gun's own uses; then all of it, in one ray.
        public const float KiUses = 12f;
        public const float KiLeast = 2f;
        public const float KiPerUse = 2.3f;
        public const int KiHits = 7;
        public const int WaveTicks = 42;
        public const float WaveReach = 1300f;

        private static bool Busy(Player player) => StaffSpell.Find<KiCharge>(player) != null || StaffSpell.Find<KiWave>(player) != null;

        protected override bool SecondUse(Player player) => !Busy(player);

        public override int SecondShots => 1;

        public override bool Ready(Player player) => StaffSpell.Find<KiWave>(player) == null;

        public override bool HeldQuiet(Player player) => Busy(player) || base.HeldQuiet(player);

        // Its frames are how much is gathered (D-078).
        public override int HeldFrame(Player player) => StaffSpell.Find<KiWave>(player) != null ? 3
            : StaffSpell.Find<KiCharge>(player)?.ModProjectile is KiCharge ki ? (int)(ki.Charge * 2.99f) + 1 : 0;

        protected override bool Gesture(in StaffCast cast, int type)
        {
            if (cast.Right && !Busy(cast.Player))
            {
                cast.Cast<KiCharge>(cast.From, Vector2.Zero);
            }

            return cast.Right;
        }

        public override void SetDefaults()
        {
            SetEnergyDefaults(34, 7, ItemRarityID.Yellow, shootSpeed: 20f, knockBack: 1.5f);
            Item.width = 84;
            Item.height = 36;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<LaserRifle>(1)
                .AddIngredient(ItemID.ChlorophyteBar, 12)
                .AddIngredient<PlasmaCore>(12)
                .AddIngredient<AncientBattery>(6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
