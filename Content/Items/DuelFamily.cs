using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Items.Accessories;

namespace Eternia.Content.Items
{
    // The Gunslinger's accessories are ONE family with two combined tiers (the Gunslinger pass,
    // 2026-10-07), the mirror of the Hunt, the Well, the Hex and the Element:
    //
    //   Recoil Damper ─┬─ Hot Streak Rig ─────┐
    //                  └─ Dead Eye Regulator ─┴─ Quickdraw Holster ─┐
    //   Eternal Sight ──────────────────────────────────────────────┴─ Covenant of the Duel
    //
    // A combined piece gives what its parts gave, in ONE slot, and refuses to be equipped next to
    // anything it absorbs, in both directions -- a part worn beside its whole would count its share
    // twice. See CrimsonTrailFamily for the reasoning. The Covenant carries the Eternal Sight, the
    // Ranger's capstone, like the Covenant of the Hunt, so the two covenants refuse each other
    // (tModLoader asks BOTH accessories, so listing the Hunt's here covers both directions).
    public static class DuelFamily
    {
        public static bool CanEquipTogether(Item equipped, Item incoming) =>
            !Absorbs(equipped.type, incoming.type) && !Absorbs(incoming.type, equipped.type);

        // Does the whole contain the part?
        private static bool Absorbs(int whole, int part)
        {
            if (whole == ModContent.ItemType<HotStreakRig>() || whole == ModContent.ItemType<DeadEyeRegulator>())
            {
                return part == ModContent.ItemType<RecoilDamper>();
            }

            if (whole == ModContent.ItemType<QuickdrawHolster>())
            {
                return part == ModContent.ItemType<RecoilDamper>()
                    || part == ModContent.ItemType<HotStreakRig>()
                    || part == ModContent.ItemType<DeadEyeRegulator>();
            }

            if (whole == ModContent.ItemType<DuelCovenant>())
            {
                return part == ModContent.ItemType<RecoilDamper>()
                    || part == ModContent.ItemType<HotStreakRig>()
                    || part == ModContent.ItemType<DeadEyeRegulator>()
                    || part == ModContent.ItemType<QuickdrawHolster>()
                    || part == ModContent.ItemType<EternalSight>()
                    || part == ModContent.ItemType<HuntCovenant>();
            }

            return false;
        }
    }
}
