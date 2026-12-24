using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger;
using Eternia.Content.Projectiles.Ranger.Energy;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-Moon Lord (also a rare Moon Lord drop). Twin plasma bolts. Its signature, TWIN
    // REACTOR: a Discharge fired while holding it fires two rays, fanned either side of the aim,
    // each half the Discharge: on one foe the whole of it, on a crowd twice the ground.
    public class EterniaReactorCannon : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(19f, 25f);

        public override Vector2 HeldMuzzle => new Vector2(74f, 17f);

        public override float HeldRecoil => 0.3f;

        public override float HeldKickback => 8.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 4f;

        public override int DischargeRays => EnergySignatureRules.ReactorRays;

        protected override int ShotCount => 2;
        protected override float SpreadDegrees => 5f;
        protected override float ProjScale => 1.3f;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<ReactorCore>();

        public override void SetDefaults()
        {
            SetEnergyDefaults(117, 12, ItemRarityID.Purple, shootSpeed: 17f, knockBack: 5f);
            Item.width = 74;
            Item.height = 34;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.LunarBar, 18)
                .AddIngredient(ItemID.FragmentStardust, 20)
                .AddIngredient<AncientBattery>(15)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
