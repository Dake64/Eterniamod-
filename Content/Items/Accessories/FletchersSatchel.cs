using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // The Ranger's line, 1 of 3: before the Wall of Flesh. 15% of the ammunition kept, and every eighth shot deals 40% more.
    // Any subclass can wear it (ClassLines, D-095).
    public class FletchersSatchel : RangerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/FletchersSatchel";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Orange, 60);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetCritChance(DamageClass.Ranged) += 4f;
            player.GetModPlayer<ClassLinePlayer>().Arrow = 1;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            ClassLines.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Leather, 8)
                .AddIngredient(ItemID.Feather, 6)
                .AddIngredient<ReveniteBar>(6)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
