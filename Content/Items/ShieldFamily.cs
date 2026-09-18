using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Items.Accessories;

namespace Eternia.Content.Items
{
    // The shield accessories are ONE family with two combined tiers, the Escudero's mirror of
    // the Crimson Trail and Combo families (the Guardian pass, 2026-09-18):
    //
    //   Bulwark Charm ─┬─ Aegis Core ───────┐
    //                  └─ Resonating Ward ──┴─ Wardstone ─┐
    //   Eternal Bulwark ─────────────────────────────────┴─ Adamant Covenant
    //
    // A combined piece gives what its parts gave, in ONE slot, and refuses to be equipped next
    // to anything it absorbs, in both directions -- a part worn beside its whole would count
    // its aura twice. See CrimsonTrailFamily for the reasoning. The three covenants each hold
    // the Bulwark, so each refuses the other two.
    public static class ShieldFamily
    {
        public static bool CanEquipTogether(Item equipped, Item incoming) =>
            !Absorbs(equipped.type, incoming.type) && !Absorbs(incoming.type, equipped.type);

        // Does the whole contain the part?
        private static bool Absorbs(int whole, int part)
        {
            if (whole == ModContent.ItemType<AegisCore>() || whole == ModContent.ItemType<ResonatingWard>())
            {
                return part == ModContent.ItemType<BulwarkCharm>();
            }

            if (whole == ModContent.ItemType<Wardstone>())
            {
                return part == ModContent.ItemType<BulwarkCharm>()
                    || part == ModContent.ItemType<AegisCore>()
                    || part == ModContent.ItemType<ResonatingWard>();
            }

            if (whole == ModContent.ItemType<AdamantCovenant>())
            {
                return part == ModContent.ItemType<BulwarkCharm>()
                    || part == ModContent.ItemType<AegisCore>()
                    || part == ModContent.ItemType<ResonatingWard>()
                    || part == ModContent.ItemType<Wardstone>()
                    || part == ModContent.ItemType<EternalBulwark>()
                    // All three covenants contain the Bulwark: one finger, not two.
                    || part == ModContent.ItemType<IronCovenant>()
                    || part == ModContent.ItemType<SanguineCovenant>();
            }

            return false;
        }
    }
}
