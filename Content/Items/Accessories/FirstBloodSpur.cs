using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // The Warrior's line, 1 of 3: before the Wall of Flesh. The first blow on a foe that is whole deals 40% more.
    // Any subclass can wear it (ClassLines, D-095).
    public class FirstBloodSpur : WarriorAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/FirstBloodSpur";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Orange, 60);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetCritChance(DamageClass.Melee) += 4f;
            player.GetModPlayer<ClassLinePlayer>().Blade = 1;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            ClassLines.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Shackle, 1)
                .AddIngredient<ReveniteBar>(8)
                .AddRecipeGroup("EterniaEvilScale", 6)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
