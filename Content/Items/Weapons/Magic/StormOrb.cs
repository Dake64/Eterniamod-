using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Wind, early Hardmode (Lightning's until it went, 2026-10-01: a storm is Wind's). Craftable.
    // RICOCHET: a crackling storm orb that leaps to the next foe, twice (it promised to bounce and
    // did not).
    public class StormOrb : ElementalStaff
    {
        public override int Element => 2;

        public override int Signature => ElementalSignature.Ricochet;

        public override void SetDefaults() =>
            SetElementalDefaults(58, 16, 11, ItemRarityID.Lime, 16f);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaAdamantite", 12)
                .AddIngredient(ItemID.SoulofLight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
