using Terraria.ID;

namespace Eternia.Content.Items.Taming
{
    // The Phoenix's: fireblossom seeds baked on hellstone, with a soul of fright.
    public class PhoenixDelicacy : MythicDelicacy
    {
        protected override int Rarity => ItemRarityID.Pink;
        protected override int SellSilver => 20;

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Fireblossom, 3)
                .AddIngredient(ItemID.HellstoneBar, 2)
                .AddIngredient(ItemID.SoulofFright)
                .AddTile(TileID.CookingPots)
                .Register();
        }
    }
}
