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

        public override void SetDefaults() =>
            SetWhipDefaults(66, 24, ItemRarityID.Lime, knockBack: 3.5f);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.ChlorophyteBar, 14)
                .AddIngredient(ItemID.LifeFruit, 2)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
