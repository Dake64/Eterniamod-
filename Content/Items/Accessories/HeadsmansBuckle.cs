using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // The Warrior's line, 2 of 3: early Hardmode. All the Spur gave, and what is nearly dead is finished: 20% more on a
    // foe below a quarter of its life. Any subclass can wear it (ClassLines, D-095).
    public class HeadsmansBuckle : WarriorAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/HeadsmansBuckle";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Pink, 240);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Melee) += 0.10f;
            player.GetCritChance(DamageClass.Melee) += 4f;
            player.GetModPlayer<ClassLinePlayer>().Blade = 2;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            ClassLines.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<FirstBloodSpur>(1)
                .AddIngredient(ItemID.WarriorEmblem, 1)
                .AddIngredient<WraithiteBar>(8)
                .AddIngredient(ItemID.SoulofNight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
