using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Pre-hardmode: the first piece of the WELL family (the Infinity Mage pass, 2026-09-23), the
    // Mage's mirror of the Bulwark Charm. It works before any subclass exists -- +10 mana and a
    // twentieth off every spell's cost is plain Mage power -- and once you are an Infinity Mage
    // it keeps the well from settling: 15% slower.
    //
    //   Starwell Charm ─┬─ Siphon Ring ────┐
    //                   └─ Overload Core ──┴─ Infinity Loop ─┐
    //   Eternal Grimoire ─────────────────────────────────────┴─ Boundless Covenant
    public class StarwellCharm : MageAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/StarwellCharm";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Green, 60);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.statManaMax2 += 10;
            player.manaCost -= 0.05f;

            player.GetModPlayer<InfinityMagePlayer>().AccOverflowDecayMult *= 0.85f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            WellFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.ManaCrystal, 1)
                .AddIngredient(ItemID.FallenStar, 10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
