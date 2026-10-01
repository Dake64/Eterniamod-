using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Crafted from the five Hardmode elemental staves. Fires your element (Element = -1), or each of
    // the four in turn for anyone else. FOURFOLD: every fourth cast looses all four elements at
    // once, each at 40% of the hit. It was the Grimoire of the FIVE Elements, FIVEFOLD, until the
    // Elementalist kept one of four (2026-10-01); the class keeps its name, so saves keep the book.
    public class GrimoireOfFiveElements : ElementalStaff
    {
        public override int Element => -1;

        public override bool Fourfold => true;

        public override string SignatureName => "Fourfold";
        public override string SignatureText =>
            $"every fourth cast looses all four elements at once, at {(int)(ElementalSignature.FourfoldShare * 100)}% each";

        public override void SetDefaults() =>
            SetElementalDefaults(95, 22, 14, ItemRarityID.Cyan);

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
