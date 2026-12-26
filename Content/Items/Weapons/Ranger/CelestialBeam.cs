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
    // Post-Moon Lord. A celestial beam that pierces ten. Its signature, STARFALL: every eighth
    // shot calls a star down on the foe it strikes, twice the shot.
    public class CelestialBeam : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(25f, 31f);

        public override Vector2 HeldMuzzle => new Vector2(80f, 21f);

        public override float HeldRecoil => 0.2f;

        public override float HeldKickback => 5.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 2f;

        private int shots;

        protected override int SignatureFor(Player player, float heatPercent) =>
            EnergySignatureRules.EveryNth(++shots, EnergySignatureRules.StarEvery) ? EnergySignatureRules.StarCaller : EnergySignatureRules.None;

        protected override int Pierce => 10;
        protected override float ProjScale => 1.4f;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<CelestialRay>();

        // THE PRISM (D-077): the right button leaves it at the cursor, and every ray that goes into it comes out in seven.
        public const int PrismTicks = 720;
        public const float PrismRange = 520f;
        public const float PrismPace = 3f;
        public const float ColourShare = 0.2f;
        public const float FanReach = 520f;

        protected override bool SecondUse(Player player) => true;

        protected override float SecondUsePace => PrismPace;

        // Its frames are its lens (D-078): clear; with the prism out, the colours run round it.
        public override int HeldFrame(Player player) => StaffSpell.Find<CelestialPrism>(player) == null ? 0 : 1 + (int)(Main.GameUpdateCount / 7 % 3);

        protected override bool Gesture(in StaffCast cast, int type)
        {
            if (cast.Right)
            {
                StaffSpell.Find<CelestialPrism>(cast.Player)?.Kill();
                cast.Cast<CelestialPrism>(cast.Cursor(PrismRange), Vector2.Zero);
            }

            return cast.Right;
        }

        public override void SetDefaults()
        {
            SetEnergyDefaults(94, 6, ItemRarityID.Red, shootSpeed: 22f, knockBack: 1.5f);
            Item.width = 82;
            Item.height = 42;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<HyperBeam>(1)
                .AddIngredient(ItemID.LunarBar, 10)
                .AddIngredient(ItemID.FragmentNebula, 14)
                .AddIngredient<AncientBattery>(8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
