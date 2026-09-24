using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Pre-hardmode: the first piece of the CURSE family (the Cursed Mage pass, 2026-09-24), the
    // Mage's mirror of the Starwell Charm. It works before any subclass exists -- a Cursed Energy
    // more a second, for any Mage -- and once you are a Cursed Mage it
    // carries 15 worn Corruption, so you start every fight already tainted. (It was only the
    // worn Corruption until 2026-09-24: before the promotion, when Corruption does not exist yet,
    // it did nothing at all.)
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

            cursed.AccEnergyRegen += 1;
            cursed.BaseCorruption += 15;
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
