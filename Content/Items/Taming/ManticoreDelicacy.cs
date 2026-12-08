using Terraria.ID;

namespace Eternia.Content.Items.Taming
{
    // The Manticore's: a seared fish with antlion mandibles and a soul of might.
    public class ManticoreDelicacy : MythicDelicacy
    {
        protected override int Rarity => ItemRarityID.Pink;
        protected override int SellSilver => 20;

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.CookedFish)
                .AddIngredient(ItemID.AntlionMandible, 4)
                .AddIngredient(ItemID.SoulofMight)
                .AddTile(TileID.CookingPots)
                .Register();
        }
    }
}
