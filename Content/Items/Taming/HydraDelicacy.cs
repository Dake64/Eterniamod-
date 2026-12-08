using Terraria.ID;

namespace Eternia.Content.Items.Taming
{
    // The Hydra's: two seared fish wrapped in jungle spores and chlorophyte.
    public class HydraDelicacy : MythicDelicacy
    {
        protected override int Rarity => ItemRarityID.Lime;
        protected override int SellSilver => 30;

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.CookedFish, 2)
                .AddIngredient(ItemID.ChlorophyteBar, 2)
                .AddIngredient(ItemID.JungleSpores, 5)
                .AddTile(TileID.CookingPots)
                .Register();
        }
    }
}
