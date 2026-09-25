using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Fire, Underworld tier. Craftable from Hellstone. The strongest fire staff before the
    // Elemental Sage Scepter. HELLFIRE: its fire is Hellfire (it said "Hellforged" and burnt like
    // the Ember Spark).
    public class MagmaTome : ElementalStaff
    {
        public override int Element => 0;

        public override int Signature => ElementalSignature.Hellfire;

        public override void SetDefaults() =>
            SetElementalDefaults(39, 28, 9, ItemRarityID.Orange);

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
