using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger;
using Eternia.Content.Projectiles.Ranger.Energy;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-mechs. Chain-lightning cannon: each bolt arcs to two nearby foes. Its signature,
    // EXTRA ARC: fired at 70% heat or more, it leaps to one more.
    public class TeslaCannon : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(19f, 21f);

        public override Vector2 HeldMuzzle => new Vector2(64f, 15f);

        public override float HeldRecoil => 0.25f;

        public override float HeldKickback => 6.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 3f;

        protected override int JumpsFor(float heatPercent) => EnergySignatureRules.TeslaJumpsAt(heatPercent);

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<TeslaOrb>();

        public override void SetDefaults()
        {
            SetEnergyDefaults(44, 9, ItemRarityID.LightPurple, shootSpeed: 13f, knockBack: 2f);
            Item.width = 64;
            Item.height = 32;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HallowedBar, 12)
                .AddIngredient<EnergyCrystal>(14)
                .AddIngredient(ItemID.SoulofNight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
