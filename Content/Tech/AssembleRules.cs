using System;

using Microsoft.Xna.Framework;

using Eternia.Content.Progression;

namespace Eternia.Content.Tech
{
    // The Tech Summoner's numbers (D-054, docs/tech-summoner-assemble.md): SCRAP and ASSEMBLE, in one
    // place (D-040). Weighed against the other two Summoners in tools\sim_tech_assemble.ps1 (step 9).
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

        // A drone knocks PiecesPerDroneSecond pieces off what it hits for every second of its fire and every slot it takes, so
        // a slow, heavy drone (the Rail, the Missile) scavenges as much as a quick one: each shot's
        // chance is that share of the seconds it stands for. (Until step 9 it was 30% a shot, so the
        // quick drones filled the bar three times faster, and a fleet filled it in two to five
        // seconds: the scrap never mattered.) PieceChance is a suit's shot's (the Repeater's bullets,
        // ENDLESS ASSEMBLY), and PiecesOnKill fall when the foe dies to your fleet.
        public const float PiecesPerDroneSecond = 0.14f;

        public static float DronePieceChance(int shotCooldown, float slots) => PiecesPerDroneSecond * slots * shotCooldown / 60f;

        public const float PieceChance = 0.30f;
        public const int PiecesOnKill = 3;

        // A piece lies on the ground this long, blinking at the end, then it is gone.
        public const int PieceLifeTicks = 8 * 60;

        // Within this distance a piece flies to you (as items do); touching you, it is picked up.
        public const float MagnetRange = 120f;

        // At most this many pieces lie around at once (the oldest goes first).
        public const int MaxPieces = 60;

        // --- The suit ------------------------------------------------------------------------------

        // How long the suit holds and how long the key rests after it, at every tier: what grows is
        // the suit's power and its turrets. (Step 9: they were 10/12/14 s and 15/12/10 s, and with the
        // gear's seconds the suit was on 70-88% of a fight from Plantera.)
        public const int SuitTicks = 10 * 60;
        public const int RestTicks = 15 * 60;

        // --- The tiers (step 4) --------------------------------------------------------------------
        //
        // From Plantera the SECOND kind of drone you have most of rides the suit as a TURRET that fires
        // on its own at the nearest foe; from the Moon Lord EVERY kind you have out does, and each brings
        // its armour's gift as well. A turret fires its kind's weapon from its own drone on your body,
        // with TurretShare of the damage a second of that kind's docked drones -- on top of the suit's
        // weapon, which already carries the whole fleet. TurretCadence is its ticks between shots.
        // (TurretShare was half until step 9.)
        public static int TurretKinds(int tier) =>
            tier >= MechanicTier.Perfected ? 7 :
            tier >= MechanicTier.Deepened ? 1 :
            0;

        public static bool TurretGifts(int tier) => tier >= MechanicTier.Perfected;

        public const float TurretShare = 0.4f;
        public const float TurretRange = 640f;

        public static int TurretCadence(SuitKind kind) => kind switch
        {
            SuitKind.Repeater => 8,
            SuitKind.Tesla => 30,
            SuitKind.Plasma => 40,
            SuitKind.Rail => 60,
            SuitKind.Missile => 30,
            SuitKind.Omega => 15,
            _ => 20,
        };

        // However much the gear and the tree cut it, the key rests at least this long.
        public const int MinRestTicks = 5 * 60;

        // The plates: a share of your max life for every minion slot of drones stuck to you (for every drone until D-091,
        // when they all took one).
        public const float PlatePerSlot = 0.10f;

        public static int Plates(float slots, int lifeMax, float plateMult) =>
            Math.Max(1, (int)Math.Round(lifeMax * PlatePerSlot * slots * plateMult));

        // Plates broken: the drones fall, sparking, and reboot this long before they fight again.
        public const int RebootTicks = 5 * 60;

        // How fast a drone flies home to its place on your body (pixels a tick) and how close counts
        // as "stuck".
        public const float DockSpeed = 22f;
        public const float DockSnap = 18f;

        // The arm: where the first drone of the suit's kind sits (facing right; mirrored when you
        // turn), aiming at the cursor, and where the suit's weapon fires from.
        public static readonly Vector2 ArmOffset = new Vector2(13f, -4f);

        // The shoulder: the drone in body slot 2 sits here, and the Missile suit's salvo leaves from it.
        public static readonly Vector2 ShoulderOffset = new Vector2(9f, -14f);

        // --- The suit's weapon (step 2) ----------------------------------------------------------
        //
        // The weapon is the suit's, but its power is the whole fleet's: the damage a second the docked
        // drones would deal on their own, times SuitPower, poured into the weapon you aim. So every
        // drone stuck to you counts, whatever its kind. A shot carries the share of that second it
        // stands for: ShotSeconds is the seconds of fleet fire in one shot, and the cadence (ticks
        // between shots) keeps the sum honest -- a Scout bolt every 12 ticks carries 12/60.
        // x1.1 the fleet before Plantera, x1.3 from it (step 9; it was x1.5 at every tier). The gear,
        // the tree and the world's tier add their "the suit's weapon hits X% harder" on top.
        public static float SuitPower(int tier) => tier >= MechanicTier.Deepened ? 1.3f : 1.1f;

        public static int Cadence(SuitKind kind) => kind switch
        {
            SuitKind.Repeater => RepeaterSlowTicks,
            SuitKind.Tesla => 24,
            SuitKind.Plasma => 36,
            SuitKind.Rail => RailChargeTicks,
            SuitKind.Missile => MissileCadence,
            SuitKind.Omega => 30,
            _ => 12,
        };

        public static float ShotSeconds(SuitKind kind) => kind switch
        {
            // Spun up it fires every RepeaterFastTicks; its bullets are paid as if every 5.
            SuitKind.Repeater => 5f / 60f,
            // The charge is a risk (you stand and wait): the beam pays 15% more, and pierces all.
            SuitKind.Rail => RailChargeTicks / 60f * 1.15f,
            // A burst of OmegaBurst shots shares the cadence.
            SuitKind.Omega => 30f / 60f / OmegaBurst,
            // A salvo of MissileSalvo missiles shares the cadence.
            SuitKind.Missile => MissileCadence / 60f / MissileSalvo,
            _ => Cadence(kind) / 60f,
        };

        // The Repeater spins up while you hold the click: from one bullet every 12 ticks to one every
        // 4, over a second and a half; let go and it spins down.
        public const int RepeaterSlowTicks = 12;
        public const int RepeaterFastTicks = 4;
        public const int RepeaterSpinUpTicks = 90;

        // The Rail charges while you hold the click and fires itself when full.
        public const int RailChargeTicks = 50;

        // The Omega fires bursts of three, four ticks apart.
        public const int OmegaBurst = 3;
        public const int OmegaBurstGap = 4;

        // The Tesla's arc leaps from foe to foe, up to this many, within this reach of the last.
        public const int TeslaArcHits = 4;
        public const float TeslaArcReach = 320f;

        // The Plasma's ball bursts this wide (pixels across) and sets what it catches ablaze.
        public const int PlasmaBlast = 120;

        // The Missile (step 3): the suit's shoulder fires a fan of MissileSalvo missiles every
        // MissileCadence ticks. A missile seeks the nearest foe within MissileSeekRange, turning
        // MissileTurn of the way a tick and speeding up to MissileTopSpeed, and bursts this wide
        // (pixels across): a drone's small, the suit's bigger. Every blast throws what it catches
        // away from its heart.
        public const int MissileCadence = 45;
        public const int MissileSalvo = 3;
        public const float MissileFan = 0.35f;
        public const float MissileSeekRange = 480f;
        public const float MissileTurn = 0.12f;
        public const float MissileTopSpeed = 15f;
        public const int DroneMissileBlast = 64;
        public const int MissileBlast = 96;

        // --- The suit's armour (step 2) -------------------------------------------------------------

        // Each kind's plates: a share thicker (or thinner) than the base.
        public static float PlateBonus(SuitKind kind) => kind switch
        {
            SuitKind.Scout => -0.20f,
            SuitKind.Rail => 0.50f,
            SuitKind.Omega => 0.30f,
            _ => 0f,
        };

        // Each kind's legs: move speed (and the Scout's jump).
        public static float MoveBonus(SuitKind kind) => kind switch
        {
            SuitKind.Scout => 0.25f,
            SuitKind.Rail => -0.15f,
            SuitKind.Omega => 0.15f,
            _ => 0f,
        };

        public const float ScoutJumpBoost = 1.5f;

        // The Repeater reloads on the move: in its suit the scrap still falls, and each piece fills
        // half again as much.
        public const float RepeaterScrapMult = 1.5f;

        // The Tesla shocks what strikes you, the Plasma burns it: a hit that share of a weapon shot,
        // at most once every RetortTicks.
        public const float RetortShare = 0.75f;
        public const int RetortTicks = 30;

        // The Missile's plates burst when struck: a blast this wide around you that throws everything
        // in it away, hard.
        public const int MissileRetortBlast = 220;
        public const float MissileRetortKnockback = 11f;

        // The Assembly Core (the tech family's combined tier, step 7): after the suit the key rests 2 s
        // less (never under MinRestTicks).
        public const int CoreRestCutTicks = 2 * 60;

        // --- The Tech branch (step 5) -------------------------------------------------------------
        //
        // What each node gives the Tech Summoner (TechSummonerPlayer.ApplyBranch reads them by name; the
        // cards in PassiveRegistry quote these numbers, and TechBranchSourceSmokeTest holds them to it).
        public const float SalvageScrapBonus = 0.25f;      // Salvage Protocol: each piece fills 25% more
        public const float UplinkRangeMult = 1.4f;         // Targeting Uplink: drones see 40% farther
        public const float UplinkMagnetMult = 2f;          //   ... and scrap flies from twice as far
        public const int BranchSlot = 1;                   // Spare Chassis, Hangar Bay, Assembly Line, Grand Hangar
        public const float ReinforcedPlates = 0.15f;       // Reinforced Plating: plates 15% thicker
        public const float CalibratedDamage = 0.10f;       // Calibrated Arms: the weapon 10% harder
        public const int ExtendedFrameTicks = 2 * 60;      // Extended Frame: the suit holds 2 s longer
        public const int FieldRepairRebootTicks = 3 * 60;  // Field Repairs: reboot in 3 s, not 5
        public const int QuickReleaseTicks = 3 * 60;       // Quick Release: the key rests 3 s less
        public const float TurretServosCadence = 0.8f;     // Turret Servos: turrets fire 25% faster
        public const float RapidCyclingCadence = 0.87f;    // Rapid Cycling: drones fire 15% faster
        public const float ReactiveRetortMult = 1.5f;      // Reactive Armor: the plates' answer 50% harder
        public const float SelfRepairPerSecond = 0.01f;    // Self-Repair: plates mend 1% a second
        public const float FullLoadScrap = 0.2f;           // Full Load: a fifth of the bar stays
        public const float SteadyArmsDamage = 0.15f;       // Steady Arms: 15% harder over half plates
        public const int FurnaceTicks = 60;                // Scrap Furnace: a kill holds the suit 1 s more
        public const int FurnaceMaxTicks = 6 * 60;         //   ... 6 s more at most
        public const int EndlessAssemblyChains = 1;        // ENDLESS ASSEMBLY: the suit goes on once

        // The glow a docked drone wears, and its suit's colour.
        public static Color SuitColor(SuitKind kind) => kind switch
        {
            SuitKind.Scout => new Color(190, 230, 255),
            SuitKind.Repeater => new Color(255, 170, 70),
            SuitKind.Tesla => new Color(110, 220, 255),
            SuitKind.Plasma => new Color(255, 110, 200),
            SuitKind.Rail => new Color(150, 180, 255),
            SuitKind.Missile => new Color(255, 120, 80),
            SuitKind.Omega => new Color(200, 140, 255),
            _ => Color.White,
        };
    }
}
