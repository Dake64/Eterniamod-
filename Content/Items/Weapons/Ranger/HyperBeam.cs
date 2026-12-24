using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Projectiles.Ranger.Energy;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-mechs. A fast beam that pierces six. Its signature, HELD BEAM: a Discharge fired while
    // holding it follows the cursor already, before the Moon Lord teaches every ray to.
    public class HyperBeam : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(19f, 17f);

        public override Vector2 HeldMuzzle => new Vector2(76f, 11f);

        public override float HeldRecoil => 0.12f;

        public override float HeldKickback => 3.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 2.3f;

        public override bool DischargeSweeps => true;

        protected override int Pierce => 6;
        protected override float ProjScale => 1.3f;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<HyperRay>();

        public override void SetDefaults()
        {
            SetEnergyDefaults(34, 7, ItemRarityID.Yellow, shootSpeed: 20f, knockBack: 1.5f);
            Item.width = 76;
            Item.height = 24;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.ChlorophyteBar, 16)
                .AddIngredient<PlasmaCore>(14)
                .AddIngredient<AncientBattery>(6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
