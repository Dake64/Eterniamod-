using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Items.Accessories;

namespace Eternia.Content.Items
{
    // The Combo accessories are ONE family with two combined tiers, the Fighter's mirror of the
    // Crimson Trail family (2026-09-13):
    //
    //   Brawler's Wraps ─┬─ Chain Breaker ────┐
    //                    └─ Endless Rhythm ───┴─ Unbroken Wraps ─┐
    //   Eternal Bulwark ─────────────────────────────────────────┴─ Iron Covenant
    //
    // A combined piece gives what its parts gave, in ONE slot, and refuses to be equipped next
    // to anything it absorbs, in both directions -- a part worn beside its whole would count
    // its cap and window twice. See CrimsonTrailFamily for the reasoning.
    public static class ComboFamily
    {
        public static bool CanEquipTogether(Item equipped, Item incoming) =>
            !Absorbs(equipped.type, incoming.type) && !Absorbs(incoming.type, equipped.type);

        // Does the whole contain the part?
        private static bool Absorbs(int whole, int part)
        {
            if (whole == ModContent.ItemType<UnbrokenWraps>())
            {
                return part == ModContent.ItemType<BrawlersWraps>()
                    || part == ModContent.ItemType<ChainBreaker>()
                    || part == ModContent.ItemType<EndlessRhythm>();
            }

            if (whole == ModContent.ItemType<IronCovenant>())
            {
                return part == ModContent.ItemType<BrawlersWraps>()
                    || part == ModContent.ItemType<ChainBreaker>()
                    || part == ModContent.ItemType<EndlessRhythm>()
                    || part == ModContent.ItemType<UnbrokenWraps>()
                    || part == ModContent.ItemType<EternalBulwark>()
                    // All three covenants contain the Bulwark: one finger, not two.
                    || part == ModContent.ItemType<SanguineCovenant>()
                    || part == ModContent.ItemType<AdamantCovenant>();
            }

            return false;
        }
    }
}
