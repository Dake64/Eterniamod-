using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Items.Accessories;

namespace Eternia.Content.Items
{
    // The Archer's accessories are ONE family with two combined tiers (the Archer pass,
    // 2026-10-02), the mirror of the Well, the Hex and the Element:
    //
    //   Hunter's Lens ─┬─ Falcon Eye ────┐
    //                  └─ Steady Nerve ──┴─ Huntmaster's Scope ─┐
    //   Eternal Sight ──────────────────────────────────────────┴─ Covenant of the Hunt
    //
    // A combined piece gives what its parts gave, in ONE slot, and refuses to be equipped next
    // to anything it absorbs, in both directions -- a part worn beside its whole would count its
    // share twice. See CrimsonTrailFamily for the reasoning. The Covenant carries the Eternal
    // Sight, the Ranger's capstone; the Covenant of the Duel carries it too (2026-10-07), and
    // DuelFamily refuses the pair (tModLoader asks BOTH accessories).
    public static class HuntFamily
    {
        public static bool CanEquipTogether(Item equipped, Item incoming) =>
            !Absorbs(equipped.type, incoming.type) && !Absorbs(incoming.type, equipped.type);

        // Does the whole contain the part?
        private static bool Absorbs(int whole, int part)
        {
            if (whole == ModContent.ItemType<FalconEye>() || whole == ModContent.ItemType<SteadyNerve>())
            {
                return part == ModContent.ItemType<HuntersLens>();
            }

            if (whole == ModContent.ItemType<HuntmastersScope>())
            {
                return part == ModContent.ItemType<HuntersLens>()
                    || part == ModContent.ItemType<FalconEye>()
                    || part == ModContent.ItemType<SteadyNerve>();
            }

            if (whole == ModContent.ItemType<HuntCovenant>())
            {
                return part == ModContent.ItemType<HuntersLens>()
                    || part == ModContent.ItemType<FalconEye>()
                    || part == ModContent.ItemType<SteadyNerve>()
                    || part == ModContent.ItemType<HuntmastersScope>()
                    || part == ModContent.ItemType<EternalSight>();
            }

            return false;
        }
    }
}
