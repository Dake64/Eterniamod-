using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Fire, start tier. Craftable. CINDERS: an ember that sheds burning cinders as it flies, each
    // a fifth of the hit (it was a round dot like every staff's until 2026-10-01).
    public class EmberSpark : ElementalStaff
    {
        public override int Element => 0;

        public override int Signature => ElementalSignature.Cinders;

        // Awakened (the Elementalist's infusion): three embers a cast.
        public override int AwakenedShots => ElementalSignature.AwakenedEmberShots;

        public override void SetDefaults()
        {
            SetElementalDefaults(12, 24, 6, ItemRarityID.White);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 40;
            Item.height = 40;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Torch, 15)
                .AddIngredient(ItemID.Wood, 10)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
