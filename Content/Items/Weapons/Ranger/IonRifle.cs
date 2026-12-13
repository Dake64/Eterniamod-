using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger;
using Eternia.Content.Projectiles.Ranger.Energy;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-mechs. Seeking ion bolts. Its signature, ION CHARGE: every hit charges the foe, and
    // your energy bolts strike it 3% harder a charge (five at most, 4 s after the last).
    public class IonRifle : EnergyWeapon
    {
        public override float HeatPerShot => 4f;

        protected override int SignatureFor(Player player, float heatPercent) => EnergySignatureRules.IonCharge;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<IonSeeker>();

        public override void SetDefaults() =>
            SetEnergyDefaults(55, 12, ItemRarityID.LightPurple, shootSpeed: 12f);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HallowedBar, 12)
                .AddIngredient<PlasmaCore>(6)
                .AddIngredient(ItemID.SoulofSight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
