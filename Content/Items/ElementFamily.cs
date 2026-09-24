using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Items.Accessories;

namespace Eternia.Content.Items
{
    // The element accessories are ONE family with two combined tiers, the Elementalist's mirror of
    // the Well and the Hex (the Elementalist pass, 2026-09-24):
    //
    //   Attunement Charm ─┬─ Elemental Prism ──────┐
    //                     └─ Primal Convergence ───┴─ Elemental Nexus ─┐
    //   Eternal Grimoire ──────────────────────────────────────────────┴─ Primordial Covenant
    //
    // A combined piece gives what its parts gave, in ONE slot, and refuses to be equipped next
    // to anything it absorbs, in both directions -- a part worn beside its whole would count its
    // share twice. See CrimsonTrailFamily for the reasoning. The Primordial Covenant carries the
    // Eternal Grimoire, like the Boundless Covenant and the Covenant of Ruin, so the three
    // covenants refuse each other (tModLoader asks BOTH accessories, so listing the other two
    // here is enough).
    public static class ElementFamily
    {
        public static bool CanEquipTogether(Item equipped, Item incoming) =>
            !Absorbs(equipped.type, incoming.type) && !Absorbs(incoming.type, equipped.type);

        // Does the whole contain the part?
        private static bool Absorbs(int whole, int part)
        {
            if (whole == ModContent.ItemType<ElementalPrism>() || whole == ModContent.ItemType<PrimalConvergence>())
            {
                return part == ModContent.ItemType<AttunementCharm>();
            }

            if (whole == ModContent.ItemType<ElementalNexus>())
            {
                return part == ModContent.ItemType<AttunementCharm>()
                    || part == ModContent.ItemType<ElementalPrism>()
                    || part == ModContent.ItemType<PrimalConvergence>();
            }

            if (whole == ModContent.ItemType<PrimordialCovenant>())
            {
                return part == ModContent.ItemType<AttunementCharm>()
                    || part == ModContent.ItemType<ElementalPrism>()
                    || part == ModContent.ItemType<PrimalConvergence>()
                    || part == ModContent.ItemType<ElementalNexus>()
                    || part == ModContent.ItemType<EternalGrimoire>()
                    || part == ModContent.ItemType<BoundlessCovenant>()
                    || part == ModContent.ItemType<RuinCovenant>();
            }

            return false;
        }
    }
}
