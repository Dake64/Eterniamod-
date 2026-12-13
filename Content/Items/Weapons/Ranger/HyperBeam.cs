using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Projectiles.Ranger.Energy;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-mechs. A fast beam that pierces six. Its signature, HELD BEAM: a Discharge fired while
    // holding it follows the cursor already, before the Moon Lord teaches every ray to.
    public class HyperBeam : EnergyWeapon
    {
        public override float HeatPerShot => 2.3f;

        public override bool DischargeSweeps => true;

        protected override int Pierce => 6;
        protected override float ProjScale => 1.3f;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<HyperRay>();

        public override void SetDefaults() =>
            SetEnergyDefaults(34, 7, ItemRarityID.Yellow, shootSpeed: 20f, knockBack: 1.5f);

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
