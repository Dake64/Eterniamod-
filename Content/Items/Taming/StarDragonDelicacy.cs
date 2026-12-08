using Terraria.ID;

namespace Eternia.Content.Items.Taming
{
    // The Star Dragon's: fallen stars and luminite around a seared fish.
    public class StarDragonDelicacy : MythicDelicacy
    {
        protected override int Rarity => ItemRarityID.Red;
        protected override int SellSilver => 50;

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.CookedFish)
                .AddIngredient(ItemID.FallenStar, 5)
                .AddIngredient(ItemID.LunarBar, 2)
                .AddTile(TileID.CookingPots)
                .Register();
        }
    }
}
