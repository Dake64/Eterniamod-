using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Bosses.Loot
{
    // A Prototype's RELIC (2026-12-11, D-059): Master Mode only, the boss cast in gold over a
    // pedestal, placed as its style of the shared relic tile (Tiles/Furniture/PrototypeRelic;
    // ExampleMod's MinionBossRelic).
    public abstract class PrototypeRelicItem : ModItem
    {
        protected abstract int Style { get; }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.Furniture.PrototypeRelic>(), Style);
            Item.width = 32;
            Item.height = 50;
            Item.rare = ItemRarityID.Master;
            Item.master = true;
            Item.value = Item.buyPrice(gold: 5);
        }
    }
}
