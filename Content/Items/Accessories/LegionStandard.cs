using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Hardmode. It made a FULL roster worth more (the Legion bonus, gone with D-052); now the
    // Ascension's echoes carry 10% more of the hit, and Command fills 40% faster. Pairs with the
    // half-slot legion, which fills the roster fast.
    public class LegionStandard : SummonerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/LegionStandard";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Pink, 220);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var legion = player.GetModPlayer<AdvancedSummonerPlayer>();

            legion.AccCommandRateMult *= 1.40f;
            legion.AccEchoShare += 0.10f;

            player.maxMinions += 1;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<CommandersSigil>(1)
                .AddIngredient(ItemID.SummonerEmblem, 1)
                .AddIngredient(ItemID.NecromanticScroll, 1)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
