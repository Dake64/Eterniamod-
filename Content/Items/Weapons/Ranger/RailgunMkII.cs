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

        public override void SetDefaults() =>
            SetEnergyDefaults(130, 30, ItemRarityID.LightPurple, shootSpeed: 19f, knockBack: 6f);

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
