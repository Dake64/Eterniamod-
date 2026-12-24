using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Fire, Underworld tier. Craftable from Hellstone. The strongest fire staff before the
    // Elemental Sage Scepter. HELLFIRE: a glob of magma whose fire is Hellfire (it said
    // "Hellforged" and burnt like the Ember Spark). 46 damage since 2026-10-01: at 39 it was 0.8x
    // the Demon Scythe.
    public class MagmaTome : ElementalStaff
    {
        public override int Element => 0;

        public override int Signature => ElementalSignature.Hellfire;

        protected override bool HeldAsStaff => false; // a tome, held as drawn (D-060)

        public override void SetDefaults()
        {
            SetElementalDefaults(46, 28, 9, ItemRarityID.Orange);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 32;
            Item.height = 34;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HellstoneBar, 15)
                .AddIngredient(ItemID.Obsidian, 10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
