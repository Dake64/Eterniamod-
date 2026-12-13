using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Energy;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-mechs. A hard-hitting photon gun. Its signature, PHOTON PUSH: its knockback grows
    // with the heat, to twice as hard at full.
    public class PhotonBlaster : EnergyWeapon
    {
        public override float HeatPerShot => 3.7f;

        protected override void ModifyBolt(Projectile bolt, float heatPercent) =>
            bolt.knockBack = EnergySignatureRules.GrowWithHeat(bolt.knockBack, heatPercent);

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<PhotonFlare>();

        public override void SetDefaults() =>
            SetEnergyDefaults(54, 11, ItemRarityID.Lime, shootSpeed: 15f, knockBack: 4f);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.ChlorophyteBar, 14)
                .AddIngredient<PlasmaCore>(10)
                .AddIngredient<AncientBattery>(5)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
