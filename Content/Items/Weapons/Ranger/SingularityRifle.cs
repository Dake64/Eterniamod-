using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.Energy;
using Eternia.Content.Projectiles.Ranger.EnergyMoves;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-Moon Lord. A huge piercing bolt. Its signature, SINGULARITY: every fifth shot opens a
    // well where it strikes, that pulls the foes round it for a second and strikes them for a
    // tenth of the shot every quarter second (SingularityWell).
    public class SingularityRifle : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(21f, 33f);

        public override Vector2 HeldMuzzle => new Vector2(84f, 19f);

        public override float HeldRecoil => 0.2f;

        public override float HeldKickback => 5.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 6.7f;

        private int shots;

        protected override int SignatureFor(Player player, float heatPercent) =>
            EnergySignatureRules.EveryNth(++shots, EnergySignatureRules.WellEvery) ? EnergySignatureRules.WellOpener : EnergySignatureRules.None;

        protected override int Pierce => 8;
        protected override float ProjScale => 1.8f;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<SingularityRound>();

        // THE HUNGER (D-077): the right button opens a hole at the cursor that eats the foes' shots, and gives them all back.
        public const int HoleShots = 2;
        public const int HoleTicks = 150;
        public const int HoleMost = 8;
        public const int HoleLeast = 2;
        public const float HoleReach = 230f;
        public const float HoleRange = 620f;
        public const float SpitShare = 0.8f;

        private static Projectile Hole(Player player) => StaffSpell.Find<HungryHole>(player);

        protected override bool SecondUse(Player player) => Hole(player) == null;

        protected override float SecondUsePace => HoleShots;

        public override int SecondShots => HoleShots;

        // Its frames are its hole's belly (D-078): none out, empty, half full, full.
        public override int HeldFrame(Player player) => Hole(player) is Projectile hole ? 1 + System.Math.Min(2, (int)(hole.ai[1] * 2f / HoleMost)) : 0;

        protected override bool Gesture(in StaffCast cast, int type)
        {
            if (cast.Right)
            {
                cast.Cast<HungryHole>(cast.Cursor(HoleRange), Vector2.Zero);
            }

            return cast.Right;
        }

        public override void SetDefaults()
        {
            SetEnergyDefaults(362, 20, ItemRarityID.Red, shootSpeed: 20f, knockBack: 6f);
            Item.width = 84;
            Item.height = 42;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<QuantumRifle>(1)
                .AddIngredient(ItemID.LunarBar, 10)
                .AddIngredient(ItemID.FragmentVortex, 14)
                .AddIngredient<AncientBattery>(10)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
