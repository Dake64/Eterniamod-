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
        public const int VentDelayTicks = 30;         // the heat waits half a second after a shot (step 6: 8 let
                                                      // a slow gun cool between its own shots)...
        public const float VentPerTick = 0.55f;       // ...then falls this much a tick

        // Every energy weapon fills its heat from 0 to 100 in this many seconds of fire, before gear
        // and nodes (step 6, tools/sim_energy_discharge.ps1): its heat a shot is its use time over
        // this. The hot-running ones (the Railgun Mk II, the Fusion Rifle) are 30% over it; the
        // Pulse SMG's cold burst halves it after a second (EnergyDpsSourceSmokeTest checks them all).
        public const float FillSeconds = 5f;

        public static float HeatFor(int useTime) => useTime * BaseMaxHeat / (60f * FillSeconds);

        // --- THE KEY ----------------------------------------------------------------------------
        public const float ReadyPercent = 30f;        // the Discharge needs this much heat
        public const float Share = 0.20f;             // it pays back this share of what the heat stored
                                                      // (step 6: 0.30 while the ray also stopped your guns)
        public const int RayTicks = 60;               // the ray lasts a second...
        public const int PerfectedRayTicks = 90;      // ...a second and a half from the Moon Lord (and a
                                                      // longer ray strikes more times: PerStrike)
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
        public const int OverheatBurn = 30;               // what an overheat costs you (true damage), and it sets you on fire

        // --- THE ENERGY BRANCH (step 2 of the design: 19 nodes + MELTDOWN) ------------------------
        // Each node is a plain Ranger bonus (EterniaStatsPlayer) AND one turn of the Discharge for
        // the Energy Gunner (EnergyShooterPlayer.ApplyBranch reads them by name; these are the
        // numbers their cards quote).
        public const int HeatSinkDelayTicks = 60;          // Heat Sink: the heat waits a second more
        public const float CapacitorReadyPercent = 25f;    // Capacitor: ready from 25%
        public const float FocusedLensWidth = 4f / 3f;     // Focused Lens: the ray a third wider
        public const float ThermalFeedbackHeat = 1.15f;    // Thermal Feedback: shots heat 15% more
        public const float OverclockHotPercent = 30f;      // Overclock: the hot zone's fire rate from 30%
        public const float RefractoryLiningBurn = 2f / 3f; // Refractory Lining: an overheat burns a third less
        public const float ExpandedCoreHeat = 20f;         // Expanded Core: +20 max heat
        public const int ScorchBurnTicks = 240;            // Scorch: the Discharge sets foes on fire 4 s
        public const float AfterglowPercent = 15f;         // Afterglow: a Discharge leaves you at 15%
        public const float LongExposureLength = 4f / 3f;   // Long Exposure: the ray lasts a third longer
        public const float ChainReactionHeat = 0.10f;      // Chain Reaction: a Discharge kill gives back 10% heat
        public const float RedZonePercent = 85f;           // Red Zone: the red line from 85%
        public const float EmergencyVentShare = 0.75f;     // Emergency Vent: an overheat frees the weapon 25% sooner
        public const float OverloadCoilMult = 1.75f;       // Overload Coil: the Overload x1.75
        public const int LingeringChargeTicks = 180;       // Lingering Charge: 3 s after the ray...
        public const float LingeringChargeDamage = 0.15f;  // ...energy shots hit 15% harder
        public const float BurningGroundMult = 2f;         // Burning Ground: the burning line lasts and burns twice
        public const float PressureValveShare = 0.10f;     // Pressure Valve: an overheat blasts foes near you for 10% of what the heat holds
        public const float PressureValveRadius = 220f;     // ...within fourteen tiles
        public const float TwinCoilsShare = 0.40f;         // Twin Coils: a second, thin ray at another foe, 40% of a strike
        public const float TwinCoilsMinAngle = 0.17f;      // ...one at least ten degrees off the first ray

        // --- THE ARMOUR (step 3: Coilwright, the Reactor Suit, the Fusion Exo) -------------------
        // The sets ride EnergyShooterPlayer's Acc* hooks; these are the floors no stack of gear and
        // nodes can push past.
        public const float ReadyFloorPercent = 10f;        // the Discharge is never ready below 10% heat
        // (and the red line never drops into the critical zone: its floor is CriticalPercent)

        public static float ReadyFor(float basePercent, float drop) =>
            Math.Max(ReadyFloorPercent, basePercent - Math.Max(0f, drop));

        public static float RedLineFor(float basePercent, float drop) =>
            Math.Max(CriticalPercent, basePercent - Math.Max(0f, drop));

        // An overheat frees the weapon at this share of the ceiling (Emergency Vent: 25% sooner,
        // counted from the top). From the Moon Lord it never locks, so the vent stays at 40%.
        public static float ReleaseFor(int tier, bool emergencyVent)
        {
            if (tier >= TierThree || !emergencyVent)
            {
                return ReleaseAt(tier);
            }

            return 1f - (1f - ReleaseAt(tier)) * EmergencyVentShare;
        }

        public static int BurnFor(bool refractoryLining) => BurnFor(refractoryLining, 1f);

        // burnMult: the gear that softens the overheat (Refractory Plating x0.5, a Coolant Draught
        // x0.5). Clamped to [0, 1]: gear never makes it hurt more, and nothing should reach 0 by
        // design -- a free overheat would make filling to 100% the only play.
        public static int BurnFor(bool refractoryLining, float burnMult) =>
            (int)Math.Round(OverheatBurn * (refractoryLining ? RefractoryLiningBurn : 1f) * Math.Clamp(burnMult, 0f, 1f));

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

        // What the whole ray pays: the stored damage's share, the gear's bonus, and the Overload (at
        // the red line from Plantera -- IsOverload -- or always, when MELTDOWN fires it).
        public static float Total(float stored, float powerBonus, bool overload, float overloadMult)
        {
            if (stored <= 0f)
            {
                return 0f;
            }

            float total = stored * Share * (1f + Math.Max(0f, powerBonus));

            return overload ? total * overloadMult : total;
        }

        public static int RayTicksFor(int tier, float lengthMult) =>
            (int)Math.Round((tier >= TierThree ? PerfectedRayTicks : RayTicks) * Math.Max(0.1f, lengthMult));

        public static int StrikesIn(int rayTicks) => Math.Max(1, rayTicks / HitTicks);

        // One strike of the ray, so a foe that stays in it the whole time takes the whole total.
        public static int PerStrike(float total, int rayTicks) =>
            Math.Max(1, (int)Math.Round(total / StrikesIn(rayTicks)));

        // Step 6 (tools/sim_energy_discharge.ps1): a strike is always cut from the BASE ray, so a
        // longer one -- the Moon Lord's, Long Exposure, the Laser Rifle's -- strikes more times and
        // pays for its length (cut from its own length, the same total over more time was a loss).
        public static int PerStrike(float total) => PerStrike(total, RayTicks);

        // What a ray of this length pays a foe that stays in it (the bar's figure, exact: no crit).
        public static int RayPays(float total, int rayTicks) => PerStrike(total) * StrikesIn(rayTicks);

        // From the Moon Lord the ray follows the cursor.
        public static bool Sweeps(int tier) => tier >= TierThree;

        // Whether an overheat locks the weapon at all, and down to what share of the ceiling.
        public static bool Seizes(int tier) => tier < TierThree;

        public static float ReleaseAt(int tier) =>
            tier >= TierThree ? VentToPerfected : tier >= TierTwo ? LockedUntilDeepened : LockedUntilAwakened;

        // The heat cools, and what it stored cools with it, in the same proportion: the Discharge
        // pays for the heat you still HAVE, not for every shot you ever fired.
        public static float StoredAfterCooling(float stored, float heatBefore, float heatAfter) =>
            StoredAfterCooling(stored, heatBefore, heatAfter, 0f);

        // ...unless the gear holds some of it (Coilwright: keep 0.5, it cools half as fast). Cold,
        // it holds nothing all the same.
        public static float StoredAfterCooling(float stored, float heatBefore, float heatAfter, float keep)
        {
            if (heatBefore <= 0f || heatAfter <= 0f)
            {
                return 0f;
            }

            float ratio = Math.Min(1f, heatAfter / heatBefore);
            float held = Math.Clamp(keep, 0f, 0.9f);

            return stored * (1f - (1f - ratio) * (1f - held));
        }
    }
}
