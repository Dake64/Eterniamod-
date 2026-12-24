using Microsoft.Xna.Framework;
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
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(11f, 19f);

        public override Vector2 HeldMuzzle => new Vector2(48f, 13f);

        public override float HeldRecoil => 0.25f;

        public override float HeldKickback => 4.0f;

        public override float HeatPerShot => 3.7f;

        protected override void ModifyBolt(Projectile bolt, float heatPercent) =>
            bolt.knockBack = EnergySignatureRules.GrowWithHeat(bolt.knockBack, heatPercent);

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<PhotonFlare>();

        public override void SetDefaults()
        {
            SetEnergyDefaults(54, 11, ItemRarityID.Lime, shootSpeed: 15f, knockBack: 4f);
            Item.width = 48;
            Item.height = 30;
        }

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
