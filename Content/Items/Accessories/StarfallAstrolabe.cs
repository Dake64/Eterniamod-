using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // The Mage's line, 3 of 3: after Golem. All the Lantern gave, and every 120 mana (or Cursed Energy) spent calls a star down
    // on the last foe you struck, with 12% of the spells that fed it. Any subclass can wear it (ClassLines, D-095).
    public class StarfallAstrolabe : MageAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/StarfallAstrolabe";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Yellow, 460);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Magic) += 0.10f;
            player.GetCritChance(DamageClass.Magic) += 6f;
            player.statManaMax2 += 60;
            player.GetModPlayer<ClassLinePlayer>().Ink = 3;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            ClassLines.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<LeylineLantern>(1)
                .AddIngredient(ItemID.BeetleHusk, 6)
                .AddIngredient(ItemID.Ectoplasm, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
