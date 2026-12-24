using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Water, frozen (Ice's until 2026-10-01), Hardmode ice biome. Craftable. GLACIER: a great
    // crystal, and one hit in five freezes a lesser foe (a boss is chilled deep). (It promised both
    // and fired the Boreal Staff's bolt.) 82 damage since 2026-10-01: at 68 it was 0.77x the Cursed
    // Flames.
    public class GlacialScepter : ElementalStaff
    {
        public override int Element => 1;

        public override int Signature => ElementalSignature.Glacier;

        public override void SetDefaults()
        {
            SetElementalDefaults(82, 24, 11, ItemRarityID.Lime);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 52;
            Item.height = 52;
        }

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
