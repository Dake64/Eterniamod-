using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-Golem. A near-continuous beam: very fast, deeply piercing bolts that read as a
    // sustained ray. Great sweeping damage.
    //
    // 70 -> 60 (2026-12-05): its recipe is CHLOROPHYTE, so it is held before Plantera, beside the
    // Megashark -- and at 70 it fired 1.89x the Megashark's damage per second (D-025 caps a weapon
    // at 1.7x; tests/EnergyDpsSourceSmokeTest.ps1). At 60 it is 1.62x. The "Post-Golem" above and
    // in the tooltip is what it was meant to be; the Energy Gunner's pass decides recipe or text.
    public class HyperBeam : EnergyWeapon
    {
        public override float HeatPerShot => 11f;

        protected override int Pierce => 6;
        protected override float ProjScale => 1.3f;

        public override void SetDefaults() =>
            SetEnergyDefaults(60, 7, ItemRarityID.Yellow, shootSpeed: 20f, knockBack: 1.5f);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.ChlorophyteBar, 16)
                .AddIngredient<PlasmaCore>(14)
                .AddIngredient<AncientBattery>(6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
