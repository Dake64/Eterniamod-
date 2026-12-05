using System;

namespace Eternia.Content.Progression
{
    // THE DISCHARGE: the Energy Gunner's rules and numbers, in one place and with no Terraria in them
    // (tests/EnergyDischargeRulesSmokeTest.ps1 compiles this file alone and runs it).
    // EnergyShooterPlayer runs the heat and the key; EnergyDischarge is the ray; EnergyHeatUI reads it.
    //
    // 2026-12-05 (D-051; the owner, four rounds of /grill-me: "si a todo" x3, "siii esta bien"): the
    // old Temperature was a thermostat -- +10%/+20% damage at 40-70% and 70-99% heat, so the best play
    // was always to sit at 70-99% and never decide anything. Now the heat is SPENT:
    //   * energy weapons build heat, and every shot STORES its damage in it;
    //   * the CLASS SKILL is the DISCHARGE: all of it leaves as a RAY that pierces in a line for about
    //     a second, paying back a share of what the heat stored. The heat drops to 0;
    //   * it needs at least 30% heat; there is no fixed rest -- the heat is the cost;
    //   * holding heat gives little (fire rate only), and overheating still hurts and locks.
    // It deepens with MechanicTier: the Discharge (I), the RED LINE from Plantera -- a Discharge at
    // 90%+ is an OVERLOAD, x1.5, that leaves its line burning (II) -- and from the Moon Lord an
    // overheat no longer locks and the ray lasts longer and follows the cursor (III).
    // docs/energy-gunner-discharge.md.
    public static class EnergyDischargeRules
    {
        // MechanicTier's steps, mirrored (this file cannot read the world; the test pins them).
        public const int TierOne = 1;     // the Awakening (the Wall of Flesh)
        public const int TierTwo = 2;     // Plantera
        public const int TierThree = 3;   // the Moon Lord

        // --- THE HEAT ---------------------------------------------------------------------------
        public const float BaseMaxHeat = 100f;
        public const float HotPercent = 40f;          // the hot zone starts here...
        public const float CriticalPercent = 70f;     // ...and the critical zone here
        public const float HotFireRate = 0.05f;       // holding heat gives LITTLE: fire rate only,
        public const float CriticalFireRate = 0.10f;  // the damage is in the Discharge (D-018)
        public const int VentDelayTicks = 8;          // the heat waits this long after a shot...
        public const float VentPerTick = 0.55f;       // ...then falls this much a tick

        // --- THE KEY ----------------------------------------------------------------------------
        public const float ReadyPercent = 30f;        // the Discharge needs this much heat
        public const float Share = 0.30f;             // it pays back this share of what the heat stored
        public const int RayTicks = 60;               // the ray lasts a second...
        public const int PerfectedRayTicks = 90;      // ...a second and a half from the Moon Lord
        public const int HitTicks = 10;               // and strikes each foe every 10 ticks
        public const float RayLength = 800f;          // fifty tiles
        public const float RayWidth = 22f;            // the ray's hitbox, across

        // --- THE RED LINE (from Plantera) -------------------------------------------------------
        public const float RedLinePercent = 90f;
        public const float OverloadMult = 1.5f;
        public const int ScorchTicks = 180;           // the OVERLOAD's line keeps burning three seconds...
        public const int ScorchHitTicks = 30;         // ...striking a foe on it every half second...
        public const float ScorchShare = 0.10f;       // ...for a tenth of one of the ray's strikes

        // --- THE OVERHEAT -----------------------------------------------------------------------
        public const float LockedUntilAwakened = 0.30f;   // locked until it cools to 30%...
        public const float LockedUntilDeepened = 0.60f;   // ...60% from Plantera...
        public const float VentToPerfected = 0.40f;       // ...and from the Moon Lord it never locks: it vents to 40%

        // The fire-rate bonus for holding heat (hot zone from HotPercent, or earlier with a node).
        public static float FireRateBonus(float heatPercent, float hotFrom)
        {
            if (heatPercent >= CriticalPercent)
            {
                return CriticalFireRate;
            }

            return heatPercent >= hotFrom ? HotFireRate : 0f;
        }

        public static bool Ready(float heatPercent, float readyPercent) => heatPercent >= readyPercent;

        // A Discharge at the red line, once Plantera has fallen, is an OVERLOAD.
        public static bool IsOverload(float heatPercent, int tier, float redLine) =>
            tier >= TierTwo && heatPercent >= redLine;

        // What the whole ray pays: the stored damage's share, the gear's bonus, and the Overload.
        public static float Total(float stored, float heatPercent, int tier, float powerBonus, float redLine, float overloadMult)
        {
            if (stored <= 0f)
            {
                return 0f;
            }

            float total = stored * Share * (1f + Math.Max(0f, powerBonus));

            if (IsOverload(heatPercent, tier, redLine))
            {
                total *= overloadMult;
            }

            return total;
        }

        public static int RayTicksFor(int tier, float lengthMult) =>
            (int)Math.Round((tier >= TierThree ? PerfectedRayTicks : RayTicks) * Math.Max(0.1f, lengthMult));

        public static int StrikesIn(int rayTicks) => Math.Max(1, rayTicks / HitTicks);

        // One strike of the ray, so a foe that stays in it the whole time takes the whole total.
        public static int PerStrike(float total, int rayTicks) =>
            Math.Max(1, (int)Math.Round(total / StrikesIn(rayTicks)));

        // From the Moon Lord the ray follows the cursor.
        public static bool Sweeps(int tier) => tier >= TierThree;

        // Whether an overheat locks the weapon at all, and down to what share of the ceiling.
        public static bool Seizes(int tier) => tier < TierThree;

        public static float ReleaseAt(int tier) =>
            tier >= TierThree ? VentToPerfected : tier >= TierTwo ? LockedUntilDeepened : LockedUntilAwakened;

        // The heat cools, and what it stored cools with it, in the same proportion: the Discharge
        // pays for the heat you still HAVE, not for every shot you ever fired.
        public static float StoredAfterCooling(float stored, float heatBefore, float heatAfter)
        {
            if (heatBefore <= 0f || heatAfter <= 0f)
            {
                return 0f;
            }

            return stored * Math.Min(1f, heatAfter / heatBefore);
        }
    }
}
