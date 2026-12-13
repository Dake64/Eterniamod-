using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger;
using Eternia.Content.Projectiles.Ranger.Energy;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-mechs. Chain-lightning cannon: each bolt arcs to two nearby foes. Its signature,
    // EXTRA ARC: fired at 70% heat or more, it leaps to one more.
    public class TeslaCannon : EnergyWeapon
    {
        public override float HeatPerShot => 3f;

        protected override int JumpsFor(float heatPercent) => EnergySignatureRules.TeslaJumpsAt(heatPercent);

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<TeslaOrb>();

        public override void SetDefaults() =>
            SetEnergyDefaults(44, 9, ItemRarityID.LightPurple, shootSpeed: 13f, knockBack: 2f);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HallowedBar, 12)
                .AddIngredient<EnergyCrystal>(14)
                .AddIngredient(ItemID.SoulofNight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
