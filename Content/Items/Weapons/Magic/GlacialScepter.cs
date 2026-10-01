using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Water, frozen (Ice's until 2026-10-01), Hardmode ice biome. Craftable. GLACIER: a great crystal, and one hit in five freezes a
    // lesser foe (a boss is chilled deep). (It promised both and fired the Boreal Staff's bolt.)
    public class GlacialScepter : ElementalStaff
    {
        public override int Element => 1;

        public override int Signature => ElementalSignature.Glacier;

        public override void SetDefaults() =>
            SetElementalDefaults(68, 24, 11, ItemRarityID.Lime);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaAdamantite", 12)
                .AddIngredient(ItemID.IceBlock, 25)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
