using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // The Ranger's line, 3 of 3: after Golem. All the Monocle gave, and a shot that kills leaps on to the nearest foe within 20
    // tiles with three quarters of its damage. Any subclass can wear it (ClassLines, D-095).
    public class RicochetCompass : RangerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/RicochetCompass";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Yellow, 460);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Ranged) += 0.10f;
            player.GetCritChance(DamageClass.Ranged) += 8f;
            player.GetModPlayer<ClassLinePlayer>().Arrow = 3;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            ClassLines.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<LongshotMonocle>(1)
                .AddIngredient(ItemID.BeetleHusk, 6)
                .AddIngredient(ItemID.ShroomiteBar, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
