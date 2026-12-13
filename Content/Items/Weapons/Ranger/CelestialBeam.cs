using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Energy;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-Moon Lord. A celestial beam that pierces ten. Its signature, STARFALL: every eighth
    // shot calls a star down on the foe it strikes, twice the shot.
    public class CelestialBeam : EnergyWeapon
    {
        public override float HeatPerShot => 2f;

        private int shots;

        protected override int SignatureFor(Player player, float heatPercent) =>
            EnergySignatureRules.EveryNth(++shots, EnergySignatureRules.StarEvery) ? EnergySignatureRules.StarCaller : EnergySignatureRules.None;

        protected override int Pierce => 10;
        protected override float ProjScale => 1.4f;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<CelestialRay>();

        public override void SetDefaults() =>
            SetEnergyDefaults(94, 6, ItemRarityID.Red, shootSpeed: 22f, knockBack: 1.5f);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.LunarBar, 14)
                .AddIngredient(ItemID.FragmentNebula, 18)
                .AddIngredient<AncientBattery>(8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
