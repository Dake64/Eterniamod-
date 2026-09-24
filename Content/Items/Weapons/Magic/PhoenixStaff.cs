using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Fire, start of Hardmode. Craftable. PHOENIX: the bolt bursts into flame where it lands, a
    // third of the hit to every foe around it. (It promised "fiery explosions" and did none.)
    public class PhoenixStaff : ElementalStaff
    {
        public override int Element => 0;

        public override int Signature => ElementalSignature.Phoenix;

        public override void SetDefaults() =>
            SetElementalDefaults(72, 22, 10, ItemRarityID.LightRed);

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
