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
    // Post-Plantera. A plasma cannon whose blast strikes everything near the hit. Its signature,
    // NOVA: the blast strikes the target too, for a third.
    public class NovaCannon : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(17f, 23f);

        public override Vector2 HeldMuzzle => new Vector2(66f, 17f);

        public override float HeldRecoil => 0.3f;

        public override float HeldKickback => 7.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 5.3f;

        protected override int SignatureFor(Player player, float heatPercent) => EnergySignatureRules.Nova;

        protected override float ProjScale => 1.5f;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<NovaCore>();

        public override void SetDefaults()
        {
            SetEnergyDefaults(81, 16, ItemRarityID.Yellow, shootSpeed: 13f, knockBack: 4f);
            Item.width = 66;
            Item.height = 34;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.SpectreBar, 12)
                .AddIngredient<PlasmaCore>(12)
                .AddIngredient<AncientBattery>(6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
