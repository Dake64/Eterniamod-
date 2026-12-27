using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // The Ranger's line, 2 of 3: early Hardmode. All the Satchel gave, and 1% more damage for every 5 tiles between you and what
    // you hit, up to 12%. Any subclass can wear it (ClassLines, D-095).
    public class LongshotMonocle : RangerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/LongshotMonocle";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Pink, 240);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Ranged) += 0.08f;
            player.GetCritChance(DamageClass.Ranged) += 4f;
            player.GetModPlayer<ClassLinePlayer>().Arrow = 2;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            ClassLines.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<FletchersSatchel>(1)
                .AddIngredient(ItemID.RangerEmblem, 1)
                .AddIngredient(ItemID.Lens, 4)
                .AddIngredient(ItemID.SoulofLight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
