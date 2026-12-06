using System;

namespace Eternia.Content.Progression
{
    // THE ENERGY ARSENAL'S SIGNATURES (D-051, Energy Gunner step 5, 2026-12-05;
    // docs/energy-gunner-discharge.md, section 7). The 21 energy weapons fired the same few bolts,
    // told apart only by their numbers. Each one has a signature now, and each sits between 0.85x
    // and 1x the vanilla gun of its stage on ONE foe -- what the signature adds on one foe counts
    // (EnergyDpsSourceSmokeTest), what it adds on the others is what a group is worth. The heat's
    // payoff is the Discharge, on top.
    //
    // A bolt carries its signature in ai[1] and the heat it was fired at, in percent, in ai[2]
    // (vanilla syncs ai[], so every client and the server read the same bolt). No Terraria types
    // here: EnergySignatureRulesSmokeTest compiles this file alone.
    //
    //   Energy Sidearm      the promotion weapon: a real energy gun -- no ammo, little heat, and it
    //                       pings when the Discharge is ready
    //   Laser Rifle         steady line: its heat never changes; its Discharge lasts a third longer
    //   Pulse SMG           cold burst: after a second of fire, every shot heats half
    //   Plasma Carbine      hot rounds: fired at 40%+, they set foes on fire 2 s
    //   Beam Pistol         spearhead: every foe it pierces feeds the heat a point (and its damage)
    //   Railgun Mk II       dead weight: it runs hot; fired at 60%+, double knockback and pierce
    //   Plasma Shotgun      point-blank: within six tiles the pellets burst on the target too (+25%)
    //   Tesla Cannon        extra arc: fired at 70%+, it leaps to one more foe
    //   Ion Rifle           ion charge: every hit, +3% from your energy bolts (five at most, 4 s)
    //   Photon Blaster      photon push: its knockback grows with the heat
    //   Hyper Beam          held beam: its Discharge follows the cursor before the Moon Lord
    //   Pulse Accelerator   it accelerates: +2% fire rate a shot in a row, +20% at most; the
    //                       Discharge sets it back to 0
    //   Quantum Rifle       quantum leap: one shot in five fires twice
    //   Arc Cannon          electrified: its arcs take 8 defense off a foe for 4 s
    //   Fusion Rifle        runs hot: it heats 30% more, but past the red line it hits 25% harder
    //   Neutron Launcher    gravity: its orb pulls the foes near it a little
    //   Nova Cannon         nova: its blast strikes the target too, for a third
    //   Celestial Beam      starfall: every eighth shot calls a star down on the target
    //   Antimatter Cannon   annihilation: its blast grows with the heat
    //   Eternia Reactor     twin reactor: its Discharge fires two rays
    //   Singularity Rifle   singularity: every fifth shot opens a well that pulls for a second
    //   Stellar Railgun     stellar trail: every hit strikes again, for half
    public static class EnergySignatureRules
    {
        // ai[1] of an energy bolt: the signature it carries (0, none, is most shots).
        public const int None = 0;
        public const int HotRound = 1;        // Plasma Carbine, fired at 40%+
        public const int Spearhead = 2;       // Beam Pistol
        public const int PointBlank = 3;      // Plasma Shotgun
        public const int IonCharge = 4;       // Ion Rifle
        public const int Electrify = 5;       // Arc Cannon
        public const int Gravity = 6;         // Neutron Launcher
        public const int Nova = 7;            // Nova Cannon
        public const int StarCaller = 8;      // Celestial Beam, every eighth shot
        public const int Star = 9;            // ...the star it calls down
        public const int Annihilation = 10;   // Antimatter Cannon
        public const int WellOpener = 11;     // Singularity Rifle, every fifth shot
        public const int StellarTrail = 12;   // Stellar Railgun

        // --- The numbers --------------------------------------------------------------------------
        public const float LaserRifleRayLength = 4f / 3f;   // its Discharge lasts a third longer

        public const int PulseColdAfterTicks = 60;          // after a second of fire...
        public const float PulseColdHeat = 0.5f;            // ...every shot heats half
        public const int StreakGapTicks = 15;               // a pause longer than this breaks a streak

        public const float HotRoundFrom = 40f;              // Plasma Carbine: hot rounds from 40%
        public const int HotRoundBurnTicks = 120;           // ...that burn 2 s

        public const float SpearheadHeat = 1f;              // Beam Pistol: a point of heat a foe pierced

        public const float RailgunHeavyFrom = 60f;          // Railgun Mk II: from 60%...
        public const int RailgunHeavyMult = 2;              // ...double knockback and pierce

        public const float PointBlankRange = 96f;           // Plasma Shotgun: within six tiles...
        public const float PointBlankMult = 1.25f;          // ...+25% on the target

        public const float TeslaExtraArcFrom = 70f;         // Tesla Cannon: from 70%...
        public const int TeslaJumps = 2;                    // ...its two leaps...
        public const int TeslaHotJumps = 3;                 // ...become three

        public const float IonPerStack = 0.03f;             // Ion Rifle: +3% a charge...
        public const int IonMaxStacks = 5;                  // ...five at most...
        public const int IonTicks = 240;                    // ...for 4 s after the last hit

        public const int AccelMaxShots = 10;                // Pulse Accelerator: ten shots in a row...
        public const float AccelPerShot = 0.02f;            // ...+2% fire rate each

        public const int QuantumEvery = 5;                  // Quantum Rifle: one shot in five fires twice

        public const int ElectrifyDefense = 8;              // Arc Cannon: 8 defense off...
        public const int ElectrifyTicks = 240;              // ...for 4 s

        public const float FusionHeat = 1.3f;               // Fusion Rifle: heats 30% more...
        public const float FusionRedLineDamage = 0.25f;     // ...and past the red line hits 25% harder

        public const float GravityRange = 160f;             // Neutron Launcher: ten tiles round its orb...
        public const int GravityPulseTicks = 20;            // ...a tug every third of a second

        public const float NovaTargetShare = 1f / 3f;       // Nova Cannon: the blast strikes the target for a third

        public const int StarEvery = 8;                     // Celestial Beam: every eighth shot...
        public const float StarDamage = 2f;                 // ...a star twice the shot
        public const float StarHeight = 560f;               // ...that falls from 35 tiles up

        public const float AnnihilationGrowth = 1f;         // Antimatter Cannon: the blast +100% at full heat

        public const int ReactorRays = 2;                   // Eternia Reactor Cannon: two rays...
        public const float ReactorRayShare = 0.5f;          // ...each half the Discharge (step 6: 0.6 ran
                                                            // +140% on a boss, the others +77-104%)...
        public const float ReactorRaySpread = 0.07f;        // ...fanned four degrees each way

        public const int WellEvery = 5;                     // Singularity Rifle: every fifth shot...
        public const int WellTicks = 60;                    // ...a well for a second...
        public const float WellRange = 200f;                // ...that pulls foes within twelve tiles...
        public const int WellPulseTicks = 15;               // ...a tug every quarter second...
        public const float WellShare = 0.10f;               // ...for a tenth of the shot

        public const float StellarTrailShare = 0.5f;        // Stellar Railgun: every hit again, for half

        public const float PullKnockback = 5f;              // a tug is a strike with knockback toward the centre (bosses stay put)

        // --- The rules ----------------------------------------------------------------------------

        // The Pulse SMG's cold burst.
        public static float PulseHeat(float heat, int firingTicks) =>
            firingTicks >= PulseColdAfterTicks ? heat * PulseColdHeat : heat;

        // The Pulse Accelerator's fire rate, a shot in a row at a time.
        public static float AccelBonus(int streakShots) =>
            Math.Clamp(streakShots, 0, AccelMaxShots) * AccelPerShot;

        // What the Ion Rifle's charges add to your energy bolts.
        public static float IonMult(int stacks) =>
            1f + Math.Clamp(stacks, 0, IonMaxStacks) * IonPerStack;

        // The Tesla Cannon's leaps.
        public static int TeslaJumpsAt(float heatPercent) =>
            heatPercent >= TeslaExtraArcFrom ? TeslaHotJumps : TeslaJumps;

        // The Photon Blaster's push and the Antimatter Cannon's blast grow with the heat: +100% at full.
        public static float GrowWithHeat(float value, float heatPercent) =>
            value * (1f + Math.Clamp(heatPercent, 0f, 100f) / 100f * AnnihilationGrowth);

        // Every Nth shot (the Quantum Rifle's twin, the Celestial Beam's star, the Singularity's well).
        public static bool EveryNth(int shot, int n) => n > 0 && shot > 0 && shot % n == 0;
    }
}
