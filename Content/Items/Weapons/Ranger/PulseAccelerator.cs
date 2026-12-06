using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-mechs. A pulse gun that ACCELERATES (its signature): +2% fire rate for every shot in
    // a row, +20% at most; a pause or a Discharge sets it back to 0.
    public class PulseAccelerator : EnergyWeapon
    {
        public override float HeatPerShot => 2f;

        public override float UseSpeedMultiplier(Player player) =>
            1f + EnergySignatureRules.AccelBonus(player.GetModPlayer<EnergyShooterPlayer>().StreakShots);

        public override void SetDefaults() =>
            SetEnergyDefaults(25, 6, ItemRarityID.Lime, shootSpeed: 15f, knockBack: 2f);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.ChlorophyteBar, 12)
                .AddIngredient<EnergyCrystal>(16)
                .AddIngredient(ItemID.SoulofFright, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
