using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Crafted from the five Hardmode elemental staves. Fires the active element (Element = -1), or
    // each of the five in turn for anyone else. FIVEFOLD: every fifth cast looses all five at
    // once, each at 40% of the hit.
    public class GrimoireOfFiveElements : ElementalStaff
    {
        public override int Element => -1;

        public override bool Fivefold => true;

        public override string SignatureName => "Fivefold";
        public override string SignatureText =>
            $"every fifth cast looses all five elements at once, at {(int)(ElementalSignature.FivefoldShare * 100)}% each";

        public override void SetDefaults() =>
            SetElementalDefaults(118, 22, 14, ItemRarityID.Cyan);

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
