using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Crafted from the five Hardmode elemental staves. Fires your element (Element = -1), or each of
    // the four in turn for anyone else: a glyph of the element, its alchemical sign. FOURFOLD: every
    // fourth cast looses all four elements at once, each at 40% of the hit. It was the Grimoire of
    // the FIVE Elements, FIVEFOLD, until the Elementalist kept one of four (2026-10-01); the class
    // keeps its name, so saves keep the book.
    public class GrimoireOfFiveElements : ElementalStaff
    {
        public override int Element => -1;

        public override int Signature => ElementalSignature.Fourfold;

        protected override bool HeldAsStaff => false; // a tome, held as drawn (D-060)

        public override void SetDefaults()
        {
            SetElementalDefaults(95, 22, 14, ItemRarityID.Cyan);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 34;
            Item.height = 36;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<PhoenixStaff>(1)
                .AddIngredient<GlacialScepter>(1)
                .AddIngredient<StormOrb>(1)
                .AddIngredient<HurricaneStaff>(1)
                .AddIngredient<SeismicScepter>(1)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
