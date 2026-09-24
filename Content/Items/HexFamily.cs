using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Items.Accessories;

namespace Eternia.Content.Items
{
    // The curse accessories are ONE family with two combined tiers, the Cursed Mage's mirror of
    // the Well, Shield, Crimson Trail and Combo families (the Cursed Mage pass, 2026-09-24):
    //
    //   Cursed Talisman ─┬─ Pact Seal ───────┐
    //                    └─ Blighted Heart ──┴─ Ruinstone ─┐
    //   Eternal Grimoire ──────────────────────────────────┴─ Covenant of Ruin
    //
    // A combined piece gives what its parts gave, in ONE slot, and refuses to be equipped next
    // to anything it absorbs, in both directions -- a part worn beside its whole would count its
    // share twice. See CrimsonTrailFamily for the reasoning. The Covenant of Ruin and the Boundless
    // Covenant both carry the Eternal Grimoire, so they refuse each other as well (and the Primordial
    // Covenant, the third, refuses both in ElementFamily).
    public static class HexFamily
    {
        public static bool CanEquipTogether(Item equipped, Item incoming) =>
            !Absorbs(equipped.type, incoming.type) && !Absorbs(incoming.type, equipped.type);

        // Does the whole contain the part?
        private static bool Absorbs(int whole, int part)
        {
            if (whole == ModContent.ItemType<PactSeal>() || whole == ModContent.ItemType<BlightedHeart>())
            {
                return part == ModContent.ItemType<CursedTalisman>();
            }

            if (whole == ModContent.ItemType<Ruinstone>())
            {
                return part == ModContent.ItemType<CursedTalisman>()
                    || part == ModContent.ItemType<PactSeal>()
                    || part == ModContent.ItemType<BlightedHeart>();
            }

            if (whole == ModContent.ItemType<RuinCovenant>())
            {
                return part == ModContent.ItemType<CursedTalisman>()
                    || part == ModContent.ItemType<PactSeal>()
                    || part == ModContent.ItemType<BlightedHeart>()
                    || part == ModContent.ItemType<Ruinstone>()
                    || part == ModContent.ItemType<EternalGrimoire>()
                    || part == ModContent.ItemType<BoundlessCovenant>();
            }

            return false;
        }
    }
}
