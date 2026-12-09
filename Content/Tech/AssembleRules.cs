using System;

using Eternia.Content.Progression;

namespace Eternia.Content.Tech
{
    // The Tech Summoner's numbers (D-054, docs/tech-summoner-assemble.md): SCRAP and ASSEMBLE, in one
    // place (D-040). Provisional: the simulation (step 9) fixes them.
    //
    // Your drones' shots knock SCRAP off what they hit; you pick it up by walking over it, and a full
    // bar lets the Class Skill key ASSEMBLE: the drones fly to you and stick to your body -- a suit
    // with PLATES that take the blows before you and a weapon YOU fire with the mouse. The suit ends
    // when its time runs out, when its plates break (the drones fall and reboot) or on the key again.
    public static class AssembleRules
    {
        // --- Scrap ---------------------------------------------------------------------------------

        public const float MaxScrap = 100f;

        // What one piece puts in the bar: twenty pieces fill it.
        public const float ScrapPerPiece = 5f;

        // The chance that a drone's shot knocks a piece off what it hits, and how many fall when the
        // foe dies to your fleet.
        public const float PieceChance = 0.30f;
        public const int PiecesOnKill = 3;

        // A piece lies on the ground this long, blinking at the end, then it is gone.
        public const int PieceLifeTicks = 8 * 60;

        // Within this distance a piece flies to you (as items do); touching you, it is picked up.
        public const float MagnetRange = 120f;

        // At most this many pieces lie around at once (the oldest goes first).
        public const int MaxPieces = 60;

        // --- The suit ------------------------------------------------------------------------------

        // How long the suit holds and how long the key rests after it, by the world's tier.
        public static int DurationTicks(int tier) =>
            tier >= MechanicTier.Perfected ? 14 * 60 :
            tier >= MechanicTier.Deepened ? 12 * 60 :
            10 * 60;

        public static int RestTicks(int tier) =>
            tier >= MechanicTier.Perfected ? 10 * 60 :
            tier >= MechanicTier.Deepened ? 12 * 60 :
            15 * 60;

        // However much the gear and the tree cut it, the key rests at least this long.
        public const int MinRestTicks = 5 * 60;

        // The plates: a share of your max life for every drone stuck to you.
        public const float PlatePerDrone = 0.10f;

        public static int Plates(int drones, int lifeMax, float plateMult) =>
            Math.Max(1, (int)Math.Round(lifeMax * PlatePerDrone * drones * plateMult));

        // Plates broken: the drones fall, sparking, and reboot this long before they fight again.
        public const int RebootTicks = 5 * 60;

        // How fast a drone flies home to its place on your body (pixels a tick) and how close counts
        // as "stuck" (until then it is still on its way, and does not fire).
        public const float DockSpeed = 22f;
        public const float DockSnap = 18f;

        // A docked drone fires its own shot at the cursor, this much faster than it does alone: the
        // suit's weapon until each drone gets its own (step 2).
        public const float SuitFireRate = 1.5f;
    }
}
