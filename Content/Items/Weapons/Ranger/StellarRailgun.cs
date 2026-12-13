using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Energy;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-Moon Lord. The slowest, heaviest slug, piercing ten. Its signature, STELLAR TRAIL:
    // every foe it strikes is struck again, for half.
    public class StellarRailgun : EnergyWeapon
    {
        public override float HeatPerShot => 11.3f;

        protected override int SignatureFor(Player player, float heatPercent) => EnergySignatureRules.StellarTrail;

        protected override int Pierce => 10;
        protected override float ProjScale => 2f;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<StellarComet>();

        public override void SetDefaults() =>
            SetEnergyDefaults(443, 34, ItemRarityID.Purple, shootSpeed: 22f, knockBack: 7f);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.LunarBar, 18)
                .AddIngredient(ItemID.FragmentSolar, 20)
                .AddIngredient<AncientBattery>(12)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
