using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // The Warrior's line, 3 of 3: after Golem. All the Buckle gave, and the fifth blow in a row on one foe lands twice, the
    // second at 35%. Any subclass can wear it (ClassLines, D-095).
    public class GiantfallGorget : WarriorAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/GiantfallGorget";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Yellow, 460);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Melee) += 0.10f;
            player.GetCritChance(DamageClass.Melee) += 6f;
            player.statDefense += 6;
            player.GetModPlayer<ClassLinePlayer>().Blade = 3;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            ClassLines.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<HeadsmansBuckle>(1)
                .AddIngredient(ItemID.BeetleHusk, 6)
                .AddIngredient<NullsteelBar>(8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
