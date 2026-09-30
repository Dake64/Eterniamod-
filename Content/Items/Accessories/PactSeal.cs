using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Hardmode: one half of the curse family -- the Talisman sealed to a Sorcerer Emblem. Since
    // 2026-09-30 a curse accessory is Corruption and a curse, nothing else: the Talisman's (25,
    // a tenth of your speed) and the pact's own -- 35 more Corruption (60 in all), and healing
    // potions heal a quarter less, the pact refusing your body's mending. (It was 40 worn
    // Corruption, a tenth more per cast, +6% magic damage and a Cursed Energy a second.)
    public class PactSeal : MageAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/PactSeal";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Pink, 220);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var cursed = player.GetModPlayer<CursedMagePlayer>();

            // The Talisman's share
            cursed.BaseCorruption += 25;
            cursed.CurseSpeed += 0.10f;

            // The Seal's own
            cursed.BaseCorruption += 35;
            cursed.CurseHealing += 0.25f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            HexFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<CursedTalisman>(1)
                .AddIngredient(ItemID.SorcererEmblem, 1)
                .AddIngredient(ItemID.SoulofNight, 12)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
