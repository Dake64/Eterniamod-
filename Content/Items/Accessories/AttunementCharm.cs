using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Pre-hardmode: the first piece of the ELEMENT family (the Elementalist pass, 2026-09-24), the
    // Mage's mirror of the Starwell Charm and the Cursed Talisman. It works before any subclass
    // exists -- +5% magic damage is plain Mage power -- and once you are an Elementalist every cast
    // fills the Elemental Link a tenth more. (It was the swap alone, which does not exist before the
    // Wall; the swap itself went on 2026-10-01, when the Elementalist kept one element.)
    //
    //   Attunement Charm ─┬─ Elemental Prism ──────┐
    //                     └─ Primal Convergence ───┴─ Elemental Nexus ─┐
    //   Eternal Grimoire ──────────────────────────────────────────────┴─ Primordial Covenant
    public class AttunementCharm : MageAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/AttunementCharm";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Green, 60);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var elem = player.GetModPlayer<ElementalistPlayer>();

            player.GetDamage(DamageClass.Magic) += 0.05f;
            elem.AccLinkGain += 0.10f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            ElementFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.BandofStarpower, 1)
                .AddIngredient(ItemID.FallenStar, 10)
                .AddTile(TileID.Anvils)
                .Register();

            // Crimson worlds have no Band of Starpower (a Shadow Orb's): the Panic Necklace, the
            // Crimson Heart's, stands in -- until 2026-09-25 a Crimson world could not make the
            // family's first piece at all.
            CreateRecipe()
                .AddIngredient(ItemID.PanicNecklace, 1)
                .AddIngredient(ItemID.FallenStar, 10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
