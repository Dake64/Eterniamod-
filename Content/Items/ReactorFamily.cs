using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Items.Accessories;

namespace Eternia.Content.Items
{
    // The Energy Gunner's accessories are ONE family with two combined tiers (D-051, 2026-12-05),
    // the mirror of the Hunt and the Duel:
    //
    //   Coolant Rig ─┬─ Heat Sink Array ─────┐
    //                └─ Refractory Plating ──┴─ Arc Condenser ─┐
    //   Eternal Sight ─────────────────────────────────────────┴─ Covenant of the Reactor
    //
    // A combined piece gives what its parts gave, in ONE slot, and refuses to be equipped next to
    // anything it absorbs, in both directions -- a part worn beside its whole would count its share
    // twice. See CrimsonTrailFamily for the reasoning. The Covenant carries the Eternal Sight, the
    // Ranger's capstone, like the Covenants of the Hunt and the Duel, so the three refuse each other
    // (tModLoader asks BOTH accessories, so listing the other two here covers both directions).
    public static class ReactorFamily
    {
        public static bool CanEquipTogether(Item equipped, Item incoming) =>
            !Absorbs(equipped.type, incoming.type) && !Absorbs(incoming.type, equipped.type);

        // Does the whole contain the part?
        private static bool Absorbs(int whole, int part)
        {
            if (whole == ModContent.ItemType<HeatSinkArray>() || whole == ModContent.ItemType<RefractoryPlating>())
            {
                return part == ModContent.ItemType<CoolantRig>();
            }

            if (whole == ModContent.ItemType<ArcCondenser>())
            {
                return part == ModContent.ItemType<CoolantRig>()
                    || part == ModContent.ItemType<HeatSinkArray>()
                    || part == ModContent.ItemType<RefractoryPlating>();
            }

            if (whole == ModContent.ItemType<ReactorCovenant>())
            {
                return part == ModContent.ItemType<CoolantRig>()
                    || part == ModContent.ItemType<HeatSinkArray>()
                    || part == ModContent.ItemType<RefractoryPlating>()
                    || part == ModContent.ItemType<ArcCondenser>()
                    || part == ModContent.ItemType<EternalSight>()
                    || part == ModContent.ItemType<HuntCovenant>()
                    || part == ModContent.ItemType<DuelCovenant>();
            }

            return false;
        }
    }
}
