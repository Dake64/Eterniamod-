using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Items.Accessories;

namespace Eternia.Content.Items
{
    // The Crimson Trail accessories are ONE family with two combined tiers (owner, 2026-09-13:
    // "que tal si todos los accesorios los juntamos en uno"):
    //
    //   Bloodletter Band ─┬─ Hemophage Sigil ─┐
    //                     └─ Crimson Chalice ─┴─ Crimson Reliquary ─┐
    //   Eternal Bulwark ────────────────────────────────────────────┴─ Sanguine Covenant
    //
    // A combined piece gives what its parts gave, in ONE slot: the freed slots are the reward,
    // the way the Ankh Shield and the Celestial Shell work. What it must never do is STACK with
    // the parts it was forged from -- every Trail multiplier in the mod multiplies, so a Sigil
    // worn next to the Reliquary that already contains a Sigil would count it twice. The family
    // therefore refuses to be equipped next to anything it absorbs, in both directions
    // (CanAccessoryBeEquippedWith is asked of the equipped item and of the incoming one).
    public static class CrimsonTrailFamily
    {
        public static bool CanEquipTogether(Item equipped, Item incoming) =>
            !Absorbs(equipped.type, incoming.type) && !Absorbs(incoming.type, equipped.type);

        // Does the whole contain the part?
        private static bool Absorbs(int whole, int part)
        {
            if (whole == ModContent.ItemType<CrimsonReliquary>())
            {
                return part == ModContent.ItemType<BloodletterBand>()
                    || part == ModContent.ItemType<HemophageSigil>()
                    || part == ModContent.ItemType<CrimsonChalice>();
            }

            if (whole == ModContent.ItemType<SanguineCovenant>())
            {
                return part == ModContent.ItemType<BloodletterBand>()
                    || part == ModContent.ItemType<HemophageSigil>()
                    || part == ModContent.ItemType<CrimsonChalice>()
                    || part == ModContent.ItemType<CrimsonReliquary>()
                    || part == ModContent.ItemType<EternalBulwark>()
                    // All three covenants contain the Bulwark: one finger, not two.
                    || part == ModContent.ItemType<IronCovenant>()
                    || part == ModContent.ItemType<AdamantCovenant>();
            }

            return false;
        }
    }
}
