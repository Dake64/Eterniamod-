using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Items.Accessories;

namespace Eternia.Content.Items
{
    // The well accessories are ONE family with two combined tiers, the Infinity Mage's mirror of
    // the Shield, Crimson Trail and Combo families (the Infinity Mage pass, 2026-09-23):
    //
    //   Starwell Charm ─┬─ Siphon Ring ────┐
    //                   └─ Overload Core ──┴─ Infinity Loop ─┐
    //   Eternal Grimoire ─────────────────────────────────────┴─ Boundless Covenant
    //
    // A combined piece gives what its parts gave, in ONE slot, and refuses to be equipped next
    // to anything it absorbs, in both directions -- a part worn beside its whole would count its
    // share twice. See CrimsonTrailFamily for the reasoning.
    public static class WellFamily
    {
        public static bool CanEquipTogether(Item equipped, Item incoming) =>
            !Absorbs(equipped.type, incoming.type) && !Absorbs(incoming.type, equipped.type);

        // Does the whole contain the part?
        private static bool Absorbs(int whole, int part)
        {
            if (whole == ModContent.ItemType<SiphonRing>() || whole == ModContent.ItemType<OverloadCore>())
            {
                return part == ModContent.ItemType<StarwellCharm>();
            }

            if (whole == ModContent.ItemType<InfinityLoop>())
            {
                return part == ModContent.ItemType<StarwellCharm>()
                    || part == ModContent.ItemType<SiphonRing>()
                    || part == ModContent.ItemType<OverloadCore>();
            }

            if (whole == ModContent.ItemType<BoundlessCovenant>())
            {
                return part == ModContent.ItemType<StarwellCharm>()
                    || part == ModContent.ItemType<SiphonRing>()
                    || part == ModContent.ItemType<OverloadCore>()
                    || part == ModContent.ItemType<InfinityLoop>()
                    || part == ModContent.ItemType<EternalGrimoire>();
            }

            return false;
        }
    }
}
