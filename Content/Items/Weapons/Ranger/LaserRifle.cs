using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Energy;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Start of Hardmode. Your first energy weapon: steady straight bolts, low heat. Its
    // signature, STEADY LINE: its heat never changes from shot to shot, and a Discharge fired
    // while holding it lasts a third longer.
    public class LaserRifle : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(21f, 17f);

        public override Vector2 HeldMuzzle => new Vector2(68f, 9f);

        public override float HeldRecoil => 0.15f;

        public override float HeldKickback => 4.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 3.3f;

        public override float DischargeLengthMult => EnergySignatureRules.LaserRifleRayLength;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<LaserLance>();

        public override void SetDefaults()
        {
            SetEnergyDefaults(43, 10, ItemRarityID.LightRed, shootSpeed: 13f);
            Item.width = 68;
            Item.height = 26;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaMythril", 8)
                .AddIngredient<EnergyCrystal>(10)
                .AddIngredient(ItemID.SoulofLight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
