using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger;
using Eternia.Content.Projectiles.Ranger.Energy;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-mechs. A five-bolt plasma blast; each pellet detonates on impact. Its signature,
    // POINT-BLANK: within six tiles the pellets burst on the target too, +25%.
    public class PlasmaShotgun : EnergyWeapon
    {
        public override float HeatPerShot => 8.7f;

        protected override int SignatureFor(Player player, float heatPercent) => EnergySignatureRules.PointBlank;

        protected override int ShotCount => 5;
        protected override float SpreadDegrees => 14f;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<PlasmaPellet>();

        public override void SetDefaults() =>
            SetEnergyDefaults(21, 26, ItemRarityID.LightPurple, shootSpeed: 12f, knockBack: 4f);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaAdamantite", 12)
                .AddIngredient<PlasmaCore>(8)
                .AddIngredient(ItemID.SoulofMight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
