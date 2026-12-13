using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Energy;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Start of Hardmode. The fastest early energy gun. Its signature, COLD BURST: after a second
    // of fire without a pause, every shot heats half -- hold the trigger and it stores a big
    // Discharge before the red.
    public class PulseSMG : EnergyWeapon
    {
        public override float HeatPerShot => 2f;

        public override float HeatThisShot(Player player) =>
            EnergySignatureRules.PulseHeat(HeatPerShot, player.GetModPlayer<EnergyShooterPlayer>().FiringTicks);

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<PulseRing>();

        public override void SetDefaults() =>
            SetEnergyDefaults(26, 6, ItemRarityID.LightRed, shootSpeed: 14f, knockBack: 1.5f);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaMythril", 8)
                .AddIngredient<EnergyCrystal>(14)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
