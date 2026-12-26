using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // Evil-biome whip. Makes tagged foes bleed out.
    // 
    // BITES GOING, TEARS COMING BACK (D-077, 2026-12-25; the twin snakes): BiteShare of the lash as it hooks them, and
    // TearShare as it is pulled out of each of the first MostBitten it bit (WhipMoves.FangTear).
    public class BloodfangWhip : SummonerWhip
    {
        public const float BiteShare = 0.75f;
        public const float TearShare = 0.5f;
        public const int MostBitten = 4;

        protected override int WhipProjectile =>
            ModContent.ProjectileType<BloodfangWhipProjectile>();

        public override void SetDefaults()
        {
            SetWhipDefaults(25, 25, ItemRarityID.LightRed);
            Item.width = 52;
            Item.height = 52;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<LeatherLash>(1)
                .AddRecipeGroup("EterniaEvilBar", 8)
                .AddRecipeGroup("EterniaEvilScale", 6)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
