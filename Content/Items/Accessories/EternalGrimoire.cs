using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Accessories
{
    // Post-Moon Lord. The Mage's capstone -- it serves every Mage mechanic at once (elemental
    // attunement, Corruption, the undead's toll, and since 2026-09-23 the Infinity Mage's well:
    // the well weighs a twentieth more on every spell). With the Infinity Loop it forges the
    // Boundless Covenant (WellFamily), with the Ruinstone the Covenant of Ruin (HexFamily), with
    // the Elemental Nexus the Primordial Covenant (ElementFamily); each refuses it, and the three
    // covenants refuse each other.
    public class EternalGrimoire : MageAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/EternalGrimoire";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Red, 600);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            // Elementalist
            var elem = player.GetModPlayer<Players.ElementalistPlayer>();
            elem.AccSwitchCooldownCut += 15;
            elem.AccSurgeBonusTicks += 120;

            // Cursed Mage
            player.GetModPlayer<Players.CursedMagePlayer>().BaseCorruption += 35;

            // Necromancer
            var necro = player.GetModPlayer<Players.NecromancerPlayer>();
            necro.AccReserveMult *= 0.80f;
            necro.AccManaDrainMult *= 0.70f;

            // Infinity Mage
            player.GetModPlayer<Players.InfinityMagePlayer>().AccBrimDamage += 0.05f;

            player.GetDamage(DamageClass.Magic) += 0.14f;
            player.statManaMax2 += 60;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            WellFamily.CanEquipTogether(equippedItem, incomingItem) && HexFamily.CanEquipTogether(equippedItem, incomingItem)
            && ElementFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<SoulOfEmber>(1)
                .AddIngredient(ItemID.AvengerEmblem, 1)
                .AddIngredient(ItemID.LunarBar, 12)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
