using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Magic
{
    // The Elemental Mage's ultimate weapon (post Moon Lord). Craftable, from the Grimoire of the
    // Four Elements. Fires your element (Element = -1), or each of the four in turn for anyone
    // else: a seed of the world, in the element's colours. WORLDHEART: both lines it comes from --
    // ATTUNED like the Cataclysm Staff (every bolt carries its element's hardmode signature: flame
    // bursts, freezes, squalls, aftershocks) and FOURFOLD like the Grimoire, its four bolts each
    // with their own signature. 156 damage since 2026-10-01 (131 before): the Lunar Flare's
    // damage per second with the fourfold cast, above the Cataclysm Staff it comes after.
    public class HeartOfGaia : ElementalStaff
    {
        public override int Element => -1;

        public override int Signature => ElementalSignature.Worldheart;

        public override void SetDefaults()
        {
            SetElementalDefaults(156, 18, 16, ItemRarityID.Purple);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 60;
            Item.height = 60;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<GrimoireOfFiveElements>(1)
                .AddIngredient(ItemID.LunarBar, 15)
                .AddIngredient(ItemID.FragmentNebula, 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
