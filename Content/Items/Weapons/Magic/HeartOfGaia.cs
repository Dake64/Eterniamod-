using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Magic
{
    // The Elemental Mage's ultimate weapon (post Moon Lord). Craftable, from the Grimoire of the
    // Five Elements. Fires the active element (Element = -1), or each of the five in turn for
    // anyone else. WORLDHEART: both lines it comes from -- ATTUNED like the Cataclysm Staff (every
    // bolt carries its element's hardmode signature: flame bursts, freezes, ricochets, squalls,
    // aftershocks) and FIVEFOLD like the Grimoire, its five bolts each with their own signature.
    public class HeartOfGaia : ElementalStaff
    {
        public override int Element => -1;

        public override bool Attuned => true;
        public override bool Fivefold => true;

        public override string SignatureName => "Worldheart";
        public override string SignatureText =>
            $"attuned, and every fifth cast looses all five elements at {(int)(ElementalSignature.FivefoldShare * 100)}%, each with its own signature";

        public override void SetDefaults() =>
            SetElementalDefaults(131, 18, 16, ItemRarityID.Purple);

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
