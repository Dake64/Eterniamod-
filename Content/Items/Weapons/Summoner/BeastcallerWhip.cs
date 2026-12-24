using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Summoner;
using Eternia.Content.Taming;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // The Beast Tamer's first Hardmode whip and its second TAMER whip (D-053 step 3): it tags foes
    // for the pack, points your creatures at the target and heals the ones it passes over
    // (TamingRules.BeastcallerHeal).
    public class BeastcallerWhip : SummonerWhip
    {
        protected override int WhipProjectile =>
            ModContent.ProjectileType<BeastcallerWhipProjectile>();

        // "{0}%" in the tooltip is the heal, read from TamingRules (D-040: one place for a number).
        public override LocalizedText Tooltip =>
            base.Tooltip.WithFormatArgs(TamingRules.WhipHealPercent(Type));

        public override void SetDefaults()
        {
            // Step 8 (tests/BeastDpsSourceSmokeTest.ps1): a tamer whip hits at 0.70x-0.85x the vanilla
            // whip of its stage -- here the Cool Whip (45 every 30 ticks), Mythril's rung. It was 52,
            // 1.33x the Cool Whip and past the Durendal of the next stage, for a whip that heals.
            SetWhipDefaults(32, 26, ItemRarityID.LightPurple);
            Item.width = 40;
            Item.height = 40;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaMythril", 8)
                .AddIngredient(ItemID.Leather, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
