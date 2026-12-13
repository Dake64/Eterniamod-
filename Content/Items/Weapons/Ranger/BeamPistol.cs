using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Energy;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Start of Hardmode. A heavy, piercing beam pistol. Its signature, SPEARHEAD: every foe a
    // bolt pierces feeds the heat a point and stores the bolt's damage -- a crowd charges the
    // Discharge.
    public class BeamPistol : EnergyWeapon
    {
        public override float HeatPerShot => 4f;

        protected override int SignatureFor(Player player, float heatPercent) => EnergySignatureRules.Spearhead;

        protected override int Pierce => 2;
        protected override float ProjScale => 1.2f;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<BeamSpearhead>();

        public override void SetDefaults() =>
            SetEnergyDefaults(52, 12, ItemRarityID.LightRed, shootSpeed: 15f);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaMythril", 10)
                .AddIngredient<PlasmaCore>(4)
                .AddIngredient(ItemID.SoulofLight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
