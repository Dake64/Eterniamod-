using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Summoner;
using Eternia.Content.Taming;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // The third TAMER whip (D-053 step 3), after Plantera, when two creatures take the PRIMAL FORM
    // at once: the lash heals every creature of yours it passes over (TamingRules.WildmendHeal) and
    // hits foes softer than the Savage Lash of the same stage. Made from living chlorophyte and
    // two Life Fruit.
    public class WildmendLash : SummonerWhip
    {
        protected override int WhipProjectile =>
            ModContent.ProjectileType<WildmendWhipProjectile>();

        // "{0}%" in the tooltip is the heal, read from TamingRules (D-040: one place for a number).
        public override LocalizedText Tooltip =>
            base.Tooltip.WithFormatArgs(TamingRules.WhipHealPercent(Type));

        public override void SetDefaults()
        {
            // Step 8 (tests/BeastDpsSourceSmokeTest.ps1): a tamer whip hits at 0.70x-0.85x the vanilla
            // whip of its stage -- here the Dark Harvest. The Ectoplasm (2026-12-08) makes it the
            // post-Plantera whip it always said it was: chlorophyte and Life Fruit come after the
            // mechanical bosses, where 66 ran 1.40x Durendal.
            SetWhipDefaults(66, 24, ItemRarityID.Lime, knockBack: 3.5f);
            Item.width = 40;
            Item.height = 40;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.ChlorophyteBar, 14)
                .AddIngredient(ItemID.LifeFruit, 2)
                .AddIngredient(ItemID.Ectoplasm, 4)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
