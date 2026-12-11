using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Bosses.Loot
{
    // A Prototype's TROPHY (2026-12-11, D-059): 1 in 10 from the boss in every mode, hung as its
    // style of the shared trophy tile (Tiles/Furniture/PrototypeTrophy; ExampleMod's
    // MinionBossTrophy).
    public abstract class PrototypeTrophyItem : ModItem
    {
        protected abstract int Style { get; }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.Furniture.PrototypeTrophy>(), Style);
            Item.width = 34;
            Item.height = 32;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.buyPrice(gold: 1);
        }
    }
}
