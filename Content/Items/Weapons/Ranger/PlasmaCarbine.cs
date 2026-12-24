using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Energy;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Start of Hardmode. A light, quick spray. Its signature, HOT ROUNDS: fired at 40% heat or
    // more, its bolts set foes on fire for 2 s.
    public class PlasmaCarbine : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(17f, 17f);

        public override Vector2 HeldMuzzle => new Vector2(58f, 11f);

        public override float HeldRecoil => 0.15f;

        public override float HeldKickback => 4.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 2.3f;

        protected override int SignatureFor(Player player, float heatPercent) =>
            heatPercent >= EnergySignatureRules.HotRoundFrom ? EnergySignatureRules.HotRound : EnergySignatureRules.None;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<PlasmaGlob>();

        public override void SetDefaults()
        {
            SetEnergyDefaults(30, 7, ItemRarityID.LightRed, shootSpeed: 13f, knockBack: 1.5f);
            Item.width = 58;
            Item.height = 26;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaMythril", 8)
                .AddIngredient<EnergyCrystal>(12)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
