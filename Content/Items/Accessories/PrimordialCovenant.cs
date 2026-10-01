using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Post-Moon Lord: the Elemental Nexus and the Eternal Grimoire bound into ONE covenant -- the
    // whole element family, and the Mage capstone with it, on a single slot. Everything the Nexus
    // gave (+16% magic damage and 40 mana, the mastery half again as fast, every Surge 4 seconds longer,
    // a tenth more Link per cast, the infusion a fifth longer), everything the Grimoire gives
    // (+14% magic damage, +60 mana, a faster-growing mastery and a longer Surge, and its gifts to the other
    // Mages -- the Cursed Mage's Corruption, the Necromancer's toll, the Infinity Mage's well --
    // so it stays a capstone whichever subclass you took), and the covenant's own: the infused
    // missiles hit a quarter harder. Three slots become one; that is the reward. Refuses every piece it
    // absorbs, and the other two covenants, which carry the Grimoire too (ElementFamily).
    public class PrimordialCovenant : MageAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/PrimordialCovenant";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Purple, 900);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var elem = player.GetModPlayer<ElementalistPlayer>();

            // Elementalist (the Nexus's share and the Grimoire's, together)
            elem.AccMasteryGain += 0.75f;
            elem.AccSurgeBonusTicks += 360;
            elem.AccLinkGain += 0.10f;
            elem.AccInfusionDuration += 0.20f;

            // The Nexus's +16% and 40 mana, and the Grimoire's share for every Mage
            player.GetDamage(DamageClass.Magic) += 0.30f;
            player.statManaMax2 += 100;

            // Cursed Mage (the Grimoire's share)
            player.GetModPlayer<CursedMagePlayer>().BaseCorruption += 35;

            // Necromancer (the Grimoire's share)
            var necro = player.GetModPlayer<NecromancerPlayer>();
            necro.AccReserveMult *= 0.80f;
            necro.AccManaDrainMult *= 0.70f;

            // Infinity Mage (the Grimoire's share)
            player.GetModPlayer<InfinityMagePlayer>().AccBrimDamage += 0.05f;

            // The covenant's own
            elem.AccInfusionPower += 0.25f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            ElementFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<ElementalNexus>(1)
                .AddIngredient<EternalGrimoire>(1)
                .AddIngredient(ItemID.LunarBar, 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
