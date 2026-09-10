using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Placeable;

namespace Eternia.Content.Items.Materials
{
    // Hardmode tier 1 soul-metal bar. Smelted at an Adamantite/Titanium Forge.
    public class WraithiteBar : ModItem
    {
        public override string Texture => "ETERNIA/Content/Items/Materials/WraithiteBar";

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.maxStack = 9999;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(silver: 6);
            Item.material = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<WraithiteOre>(4)
                .AddTile(TileID.AdamantiteForge)
                .Register();
        }
    }
}
