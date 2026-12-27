using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // The Mage's line, 1 of 3: before the Wall of Flesh. A foe your magic kills pays 20 mana back, once a second.
    // Any subclass can wear it (ClassLines, D-095).
    public class InkwellOfStars : MageAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/InkwellOfStars";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Orange, 60);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetCritChance(DamageClass.Magic) += 4f;
            player.statManaMax2 += 20;
            player.GetModPlayer<ClassLinePlayer>().Ink = 1;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            ClassLines.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.BlackInk, 1)
                .AddIngredient(ItemID.FallenStar, 8)
                .AddIngredient<ReveniteBar>(8)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
