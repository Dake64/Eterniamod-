using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Items.Accessories;

namespace Eternia.Content.Items
{
    // The Tech Summoner's accessories are ONE family with two combined tiers (step 7 of D-054,
    // 2026-12-10), the mirror of the Host and the Pack:
    //
    //   Capacitor Bank ─┬─ Fusion Capacitor ──┐
    //                   └─ Reactive Plating ──┴─ Assembly Core ─┐
    //   Eternal Crown ──────────────────────────────────────────┴─ Covenant of the Machine
    //
    // The Bank is the SCRAP (it fills the bar faster), the Capacitor the SUIT (it lasts longer), the
    // Plating the PLATES (they are thicker). A combined piece gives what its parts gave, in ONE slot,
    // and refuses to be equipped next to anything it absorbs, in both directions -- a part worn beside
    // its whole would count its share twice. See CrimsonTrailFamily for the reasoning. The three
    // Summoner covenants all carry the Eternal Crown, so they refuse each other (the Crown and the
    // other two covenants ask this family as well as their own).
    public static class TechFamily
    {
        public static bool CanEquipTogether(Item equipped, Item incoming) =>
            !Absorbs(equipped.type, incoming.type) && !Absorbs(incoming.type, equipped.type);

        // Does the whole contain the part?
        private static bool Absorbs(int whole, int part)
        {
            if (whole == ModContent.ItemType<FusionCapacitor>() || whole == ModContent.ItemType<ReactivePlating>())
            {
                return part == ModContent.ItemType<CapacitorBank>();
            }

            if (whole == ModContent.ItemType<AssemblyCore>())
            {
                return part == ModContent.ItemType<CapacitorBank>()
                    || part == ModContent.ItemType<FusionCapacitor>()
                    || part == ModContent.ItemType<ReactivePlating>();
            }

            if (whole == ModContent.ItemType<MachineCovenant>())
            {
                return part == ModContent.ItemType<CapacitorBank>()
                    || part == ModContent.ItemType<FusionCapacitor>()
                    || part == ModContent.ItemType<ReactivePlating>()
                    || part == ModContent.ItemType<AssemblyCore>()
                    || part == ModContent.ItemType<EternalCrown>()
                    || part == ModContent.ItemType<HostCovenant>()
                    || part == ModContent.ItemType<WildCovenant>();
            }

            return false;
        }
    }
}
