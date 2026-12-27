using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // The Mage's line, 2 of 3: early Hardmode. All the Inkwell gave, and a second without moving finds the ley line: 10% more
    // magic damage and mana that runs back in. Any subclass can wear it (ClassLines, D-095).
    public class LeylineLantern : MageAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/LeylineLantern";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Pink, 240);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Magic) += 0.10f;
            player.GetCritChance(DamageClass.Magic) += 4f;
            player.statManaMax2 += 40;
            player.GetModPlayer<ClassLinePlayer>().Ink = 2;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            ClassLines.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<InkwellOfStars>(1)
                .AddIngredient(ItemID.SorcererEmblem, 1)
                .AddIngredient(ItemID.CrystalShard, 12)
                .AddIngredient(ItemID.SoulofLight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
