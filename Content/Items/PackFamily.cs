using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Items.Accessories;

namespace Eternia.Content.Items
{
    // The Beast Tamer's accessories are ONE family with two combined tiers (step 7 of D-053,
    // 2026-12-08), the mirror of the Host:
    //
    //   Alpha's Fang ─┬─ Beastlord's Collar ──┐
    //                 └─ Primal Totem ────────┴─ Wildheart Mantle ─┐
    //   Eternal Crown ─────────────────────────────────────────────┴─ Covenant of the Wild
    //
    // The Fang is the BLOOD (Ferocity fills faster), the Collar the BOND (your creatures' life), the
    // Totem the FORM (it hits harder). A combined piece gives what its parts gave, in ONE slot, and
    // refuses to be equipped next to anything it absorbs, in both directions -- a part worn beside its
    // whole would count its share twice. See CrimsonTrailFamily for the reasoning. The Covenant of the
    // Wild and the Covenant of the Host both carry the Eternal Crown, so they refuse each other too
    // (the Host's pieces and the Crown ask this family as well as their own).
    public static class PackFamily
    {
        public static bool CanEquipTogether(Item equipped, Item incoming) =>
            !Absorbs(equipped.type, incoming.type) && !Absorbs(incoming.type, equipped.type);

        // Does the whole contain the part?
        private static bool Absorbs(int whole, int part)
        {
            if (whole == ModContent.ItemType<BeastlordsCollar>() || whole == ModContent.ItemType<PrimalTotem>())
            {
                return part == ModContent.ItemType<AlphasFang>();
            }

            if (whole == ModContent.ItemType<WildheartMantle>())
            {
                return part == ModContent.ItemType<AlphasFang>()
                    || part == ModContent.ItemType<BeastlordsCollar>()
                    || part == ModContent.ItemType<PrimalTotem>();
            }

            if (whole == ModContent.ItemType<WildCovenant>())
            {
                return part == ModContent.ItemType<AlphasFang>()
                    || part == ModContent.ItemType<BeastlordsCollar>()
                    || part == ModContent.ItemType<PrimalTotem>()
                    || part == ModContent.ItemType<WildheartMantle>()
                    || part == ModContent.ItemType<EternalCrown>()
                    || part == ModContent.ItemType<HostCovenant>();
            }

            return false;
        }
    }
}
