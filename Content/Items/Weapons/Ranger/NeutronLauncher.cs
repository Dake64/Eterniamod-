using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger;
using Eternia.Content.Projectiles.Ranger.Energy;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-Plantera. A heavy seeking orb. Its signature, GRAVITY: as it flies, it pulls the foes
    // within ten tiles of it a little (never a boss).
    public class NeutronLauncher : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(17f, 23f);

        public override Vector2 HeldMuzzle => new Vector2(64f, 17f);

        public override float HeldRecoil => 0.3f;

        public override float HeldKickback => 7.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 6f;

        protected override int SignatureFor(Player player, float heatPercent) => EnergySignatureRules.Gravity;

        protected override float ProjScale => 1.4f;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<NeutronStar>();

        public override void SetDefaults()
        {
            SetEnergyDefaults(121, 18, ItemRarityID.Cyan, shootSpeed: 12f, knockBack: 4f);
            Item.width = 64;
            Item.height = 34;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.SpectreBar, 12)
                .AddIngredient<AncientBattery>(8)
                .AddIngredient<PlasmaCore>(10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
