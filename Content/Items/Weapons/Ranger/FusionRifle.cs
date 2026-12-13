using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Energy;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-Plantera. A piercing fusion rifle. Its signature, RUNS HOT: it heats 30% more, but past
    // the red line its shots hit 25% harder.
    public class FusionRifle : EnergyWeapon
    {
        public override float HeatPerShot => 3.7f * EnergySignatureRules.FusionHeat;

        public override void ModifyWeaponDamage(Player player, ref StatModifier damage)
        {
            var energy = player.GetModPlayer<EnergyShooterPlayer>();

            if (energy.IsActiveEnergyGunner() && energy.AtRedLine)
            {
                damage *= 1f + EnergySignatureRules.FusionRedLineDamage;
            }
        }

        protected override int Pierce => 3;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<FusionSlug>();

        public override void SetDefaults() =>
            SetEnergyDefaults(60, 11, ItemRarityID.Yellow, shootSpeed: 16f);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.SpectreBar, 14)
                .AddIngredient<PlasmaCore>(10)
                .AddIngredient<AncientBattery>(5)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
