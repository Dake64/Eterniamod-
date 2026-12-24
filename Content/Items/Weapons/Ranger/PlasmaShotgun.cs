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
    // Post-mechs. A five-bolt plasma blast; each pellet detonates on impact. Its signature,
    // POINT-BLANK: within six tiles the pellets burst on the target too, +25%.
    public class PlasmaShotgun : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(17f, 19f);

        public override Vector2 HeldMuzzle => new Vector2(62f, 11f);

        public override float HeldRecoil => 0.35f;

        public override float HeldKickback => 7.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 8.7f;

        protected override int SignatureFor(Player player, float heatPercent) => EnergySignatureRules.PointBlank;

        protected override int ShotCount => 5;
        protected override float SpreadDegrees => 14f;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<PlasmaPellet>();

        public override void SetDefaults()
        {
            SetEnergyDefaults(21, 26, ItemRarityID.LightPurple, shootSpeed: 12f, knockBack: 4f);
            Item.width = 62;
            Item.height = 28;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaAdamantite", 12)
                .AddIngredient<PlasmaCore>(8)
                .AddIngredient(ItemID.SoulofMight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
