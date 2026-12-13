using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Energy;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Start of Hardmode. Your first energy weapon: steady straight bolts, low heat. Its
    // signature, STEADY LINE: its heat never changes from shot to shot, and a Discharge fired
    // while holding it lasts a third longer.
    public class LaserRifle : EnergyWeapon
    {
        public override float HeatPerShot => 3.3f;

        public override float DischargeLengthMult => EnergySignatureRules.LaserRifleRayLength;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<LaserLance>();

        public override void SetDefaults() =>
            SetEnergyDefaults(43, 10, ItemRarityID.LightRed, shootSpeed: 13f);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaMythril", 8)
                .AddIngredient<EnergyCrystal>(10)
                .AddIngredient(ItemID.SoulofLight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
