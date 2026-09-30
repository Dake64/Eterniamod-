using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Post-Plantera: the Pact Seal and the Blighted Heart set into ONE stone -- the whole curse
    // family on a single slot. Since 2026-09-30 a curse accessory is Corruption and a curse,
    // nothing else, so the stone carries both halves' (the Talisman counted once): 95 worn
    // Corruption, a tenth of your speed, a quarter of your potions' healing and 30 of your life.
    // Two slots become one; that is the reward. (It also moved the Collapse line 10 higher, and
    // carried the old bonuses: +14% magic damage, a Cursed Energy a second, the Burst's.)
    // Refuses every piece it absorbs (HexFamily).
    public class Ruinstone : MageAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/Ruinstone";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Lime, 420);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var cursed = player.GetModPlayer<CursedMagePlayer>();

            // The Talisman's share, once
            cursed.BaseCorruption += 25;
            cursed.CurseSpeed += 0.10f;

            // The Seal's share
            cursed.BaseCorruption += 35;
            cursed.CurseHealing += 0.25f;

            // The Heart's share
            cursed.BaseCorruption += 35;
            cursed.CurseLife += 30;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            HexFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<PactSeal>(1)
                .AddIngredient<BlightedHeart>(1)
                .AddIngredient(ItemID.Ectoplasm, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
