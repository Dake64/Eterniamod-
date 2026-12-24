using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // Post-mechs Beast Tamer whip. Heavier tag, longer reach, and it leaves foes bleeding.
    public class FeralLash : SummonerWhip
    {
        protected override int WhipProjectile =>
            ModContent.ProjectileType<FeralWhipProjectile>();

        public override void SetDefaults()
        {
            // Step 8 (tests/BeastDpsSourceSmokeTest.ps1): a combat whip hits at 0.85x-1x the vanilla
            // whip of its stage -- here Durendal (55 every 28 ticks), the Hallowed Bar's. It was 68,
            // 1.44x Durendal.
            SetWhipDefaults(45, 24, ItemRarityID.Pink, knockBack: 4f);
            Item.width = 40;
            Item.height = 40;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HallowedBar, 12)
                .AddIngredient(ItemID.SoulofMight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
