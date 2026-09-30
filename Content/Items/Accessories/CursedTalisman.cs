using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // The first piece of the CURSE family (the Cursed Mage pass, 2026-09-24), forged before the
    // Wall from a Shackle. A curse accessory is CORRUPTION AND A CURSE, nothing else (2026-09-30,
    // the owner: "los accesorios te daran corrupcion, solo que aparte de corrupcion te daran
    // efectos negativos"): 25 worn Corruption, and the shackle's weight -- a tenth of your
    // movement speed. Both bind a Cursed Mage alone (CursedMagePlayer.ApplyCurses), so before the
    // promotion it does nothing, good or bad. (It was a Cursed Energy more a second for any Mage
    // and 15 worn Corruption.)
    //
    //   Cursed Talisman ─┬─ Pact Seal ───────┐
    //                    └─ Blighted Heart ──┴─ Ruinstone ─┐
    //   Eternal Grimoire ──────────────────────────────────┴─ Covenant of Ruin
    public class CursedTalisman : MageAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/CursedTalisman";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Green, 70);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var cursed = player.GetModPlayer<CursedMagePlayer>();

            cursed.BaseCorruption += 25;
            cursed.CurseSpeed += 0.10f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            HexFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Shackle, 1)
                .AddRecipeGroup("EterniaEvilBar", 8)
                .AddIngredient(ItemID.RottenChunk, 6)
                .AddTile(TileID.Anvils)
                .Register();

            // Crimson worlds use Vertebrae instead of Rotten Chunks.
            CreateRecipe()
                .AddIngredient(ItemID.Shackle, 1)
                .AddRecipeGroup("EterniaEvilBar", 8)
                .AddIngredient(ItemID.Vertebrae, 6)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
