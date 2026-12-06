using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Items.Accessories;

namespace Eternia.Content.Items
{
    // The Advanced Summoner's accessories are ONE family with two combined tiers (step 4 of D-052,
    // 2026-12-06), the mirror of the Reactor:
    //
    //   Commander's Sigil ─┬─ Legion Standard ──┐
    //                      └─ Herald's Horn ────┴─ Warlord's Banner ─┐
    //   Eternal Crown ───────────────────────────────────────────────┴─ Covenant of the Host
    //
    // (The Herald's Horn is the OverclockGovernor class: it kept its name so saves keep it.)
    // A combined piece gives what its parts gave, in ONE slot, and refuses to be equipped next to
    // anything it absorbs, in both directions -- a part worn beside its whole would count its share
    // twice. See CrimsonTrailFamily for the reasoning. The Covenant carries the Eternal Crown, the
    // Summoner's capstone, so the Crown refuses it too.
    public static class HostFamily
    {
        public static bool CanEquipTogether(Item equipped, Item incoming) =>
            !Absorbs(equipped.type, incoming.type) && !Absorbs(incoming.type, equipped.type);

        // Does the whole contain the part?
        private static bool Absorbs(int whole, int part)
        {
            if (whole == ModContent.ItemType<LegionStandard>() || whole == ModContent.ItemType<OverclockGovernor>())
            {
                return part == ModContent.ItemType<CommandersSigil>();
            }

            if (whole == ModContent.ItemType<WarlordsBanner>())
            {
                return part == ModContent.ItemType<CommandersSigil>()
                    || part == ModContent.ItemType<LegionStandard>()
                    || part == ModContent.ItemType<OverclockGovernor>();
            }

            if (whole == ModContent.ItemType<HostCovenant>())
            {
                return part == ModContent.ItemType<CommandersSigil>()
                    || part == ModContent.ItemType<LegionStandard>()
                    || part == ModContent.ItemType<OverclockGovernor>()
                    || part == ModContent.ItemType<WarlordsBanner>()
                    || part == ModContent.ItemType<EternalCrown>();
            }

            return false;
        }
    }
}
