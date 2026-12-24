using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Fire, start of Hardmode. Craftable. PHOENIX: a firebird that bursts into flame where it
    // lands, a third of the hit to the five foes nearest. (It promised "fiery explosions" and did
    // none.) 75 damage since 2026-10-01: at 61 it was 0.76x the Cursed Flames.
    public class PhoenixStaff : ElementalStaff
    {
        public override int Element => 0;

        public override int Signature => ElementalSignature.Phoenix;

        public override void SetDefaults()
        {
            SetElementalDefaults(75, 22, 10, ItemRarityID.LightRed);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 52;
            Item.height = 52;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaMythril", 12)
                .AddIngredient(ItemID.HellstoneBar, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
