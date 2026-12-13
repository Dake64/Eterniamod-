using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger;
using Eternia.Content.Projectiles.Ranger.Energy;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-Plantera. A plasma cannon whose blast strikes everything near the hit. Its signature,
    // NOVA: the blast strikes the target too, for a third.
    public class NovaCannon : EnergyWeapon
    {
        public override float HeatPerShot => 5.3f;

        protected override int SignatureFor(Player player, float heatPercent) => EnergySignatureRules.Nova;

        protected override float ProjScale => 1.5f;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<NovaCore>();

        public override void SetDefaults() =>
            SetEnergyDefaults(81, 16, ItemRarityID.Yellow, shootSpeed: 13f, knockBack: 4f);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.SpectreBar, 12)
                .AddIngredient<PlasmaCore>(12)
                .AddIngredient<AncientBattery>(6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
