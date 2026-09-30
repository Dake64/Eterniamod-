using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Hardmode: the other half of the curse family, the reckless pact -- the Talisman fused to a
    // Philosopher's Stone. Since 2026-09-30 a curse accessory is Corruption and a curse, nothing
    // else: the Talisman's (25, a tenth of your speed) and the heart's own -- 35 more Corruption
    // (60 in all), paid with 30 of your maximum life. (It was 15 worn Corruption, +8% magic damage
    // and a Cursed Energy a second, and the Burst a quarter harder with 20 more energy back.)
    public class BlightedHeart : MageAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/BlightedHeart";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Yellow, 320);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var cursed = player.GetModPlayer<CursedMagePlayer>();

            // The Talisman's share
            cursed.BaseCorruption += 25;
            cursed.CurseSpeed += 0.10f;

            // The Heart's own
            cursed.BaseCorruption += 35;
            cursed.CurseLife += 30;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            HexFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<CursedTalisman>(1)
                .AddIngredient(ItemID.PhilosophersStone, 1)
                .AddIngredient(ItemID.SoulofFright, 12)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
