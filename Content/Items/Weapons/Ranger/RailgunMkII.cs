using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Energy;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Start of Hardmode (adamantite). A slow, piercing slug. Its signature, DEAD WEIGHT: it runs
    // hot (13 heat a shot, 30% over the 5-second rule), and fired at 60% heat or more its slug
    // knocks back twice as hard and pierces twice as many.
    public class RailgunMkII : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(19f, 19f);

        public override Vector2 HeldMuzzle => new Vector2(76f, 13f);

        public override float HeldRecoil => 0.3f;

        public override float HeldKickback => 8.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 13f;

        protected override void ModifyBolt(Projectile bolt, float heatPercent)
        {
            if (heatPercent >= EnergySignatureRules.RailgunHeavyFrom)
            {
                bolt.penetrate *= EnergySignatureRules.RailgunHeavyMult;
                bolt.knockBack *= EnergySignatureRules.RailgunHeavyMult;
            }
        }

        protected override int Pierce => 4;
        protected override float ProjScale => 1.4f;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<RailSlug>();

        public override void SetDefaults()
        {
            SetEnergyDefaults(130, 30, ItemRarityID.LightPurple, shootSpeed: 19f, knockBack: 6f);
            Item.width = 76;
            Item.height = 28;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaAdamantite", 14)
                .AddIngredient<PlasmaCore>(8)
                .AddIngredient<AncientBattery>(3)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
