using Terraria.ID;

namespace Eternia.Content.Items.Taming
{
    // The Griffin's: a seared fish rolled in pixie dust, with a soul of the sky.
    public class GriffinDelicacy : MythicDelicacy
    {
        protected override int Rarity => ItemRarityID.LightRed;
        protected override int SellSilver => 10;

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.CookedFish)
                .AddIngredient(ItemID.PixieDust, 6)
                .AddIngredient(ItemID.SoulofFlight, 2)
                .AddTile(TileID.CookingPots)
                .Register();
        }
    }
}
