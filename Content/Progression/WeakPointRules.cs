namespace Eternia.Content.Progression
{
    // THE WEAK POINTS: the Gunslinger's rules and numbers, in one place and with no Terraria in them
    // (tests/WeakPointRulesSmokeTest.ps1 compiles this file alone and runs it). WeakPointProfiles
    // says WHO has points and where; WeakPointGlobalNPC holds what a point did to a foe;
    // WeakPointGlobalProjectile decides when a bullet crossed one; GunslingerPlayer runs the key.
    //
    // 2026-10-07 (the Gunslinger pass; the owner's design, "Mecánica principal: Weak Points", then
    // "bueno hazlo"): the Gunner ran on MOMENTUM -- +4 a bullet that landed, DEAD EYE by itself at
    // 100 -- and with a fast gun it spent ~70% of a fight in Dead Eye without deciding anything.
    // The Gunslinger does not hit harder; it hits WHERE IT MATTERS:
    //   * some foes carry WEAK POINTS that only a Gunslinger sees: a zone and a VERB, always in the
    //     same colour and shape -- Shatter, Interrupt, Cripple, Disarm, Expose, Rupture;
    //   * a bullet whose LINE crosses a point does the verb (and is a crit), and the point SCARS:
    //     it closes for a while on that foe, so fire rate never multiplies a verb;
    //   * the CLASS SKILL is DEAD EYE: the next shot is a CALLED SHOT that flies to the point
    //     nearest your cursor and does its verb in full, whatever the gun.
    // It deepens with MechanicTier: one fixed point (I), several points, layers and Expose from
    // Plantera (II), and from the Moon Lord the attack points become WINDOWS that open when the foe
    // shoots -- hit one as its ring closes for a COUNTERSHOT (III). docs/gunslinger-weak-points.md.
    public enum WeakVerb : byte
    {
        Shatter,    // the hits of everyone ignore part of its defense
        Interrupt,  // it freezes and its projectiles are cut; a boss loses its volley
        Cripple,    // it slows; a flier sinks
        Disarm,     // its projectiles are cut for a while
        Expose,     // it takes more damage from everyone (from Plantera)
        Rupture     // it bursts on its neighbours, and its poison with it
    }

    // How a gun reads the points. Vanilla guns are classified by Classify; the Gunslinger's own
    // guns say theirs.
    public enum GunFamily : byte
    {
        Pistol,       // the duel: full verbs, and a calm shot sees a bigger point
        Rifle,        // the hunt: verbs last longer, and the bullet aligns two points
        Shotgun,      // the breach: few pellets do half, three of one blast are POINT BLANK
        Suppression   // the hose: half the verb; the called shot gives it in full
    }

    public static class WeakPointRules
    {
        // MechanicTier's steps, mirrored (this file cannot read the world; the test pins them).
        public const int TierOne = 1;     // the Awakening (the Wall of Flesh)
        public const int TierTwo = 2;     // Plantera
        public const int TierThree = 3;   // the Moon Lord

        // --- THE POINT ------------------------------------------------------------------------
        public const float MinRadius = 16f;     // two tiles across at least
        public const int ScarTicks = 360;       // a point that acted closes six seconds on that foe
        public const int MinScarTicks = 120;    // ...and never under two, whatever the gear takes off
        public const int MaxSpots = 3;

        // --- THE VERBS, on a common foe ---------------------------------------------------------
        public const float ShatterShare = 0.50f;   // hits ignore half its defense...
        public const int ShatterTicks = 360;       // ...for six seconds
        public const int InterruptFreeze = 45;     // it freezes three quarters of a second...
        public const int InterruptCut = 60;        // ...and what it shoots is cut a second
        public const float CrippleSlow = 0.40f;    // 40% slower...
        public const int CrippleTicks = 240;       // ...for four seconds
        public const float CrippleSink = 0.12f;    // a crippled flier sinks this much a tick
        public const int DisarmTicks = 240;        // what it shoots is cut four seconds
        public const float ExposeBonus = 0.15f;    // +15% from everyone...
        public const int ExposeTicks = 240;        // ...for four seconds, never stacked
        public const float RuptureShare = 2f;      // the burst: twice the bullet...
        public const float RuptureRadius = 96f;    // ...six tiles around...
        public const int RuptureDebuffTicks = 300; // ...and its poison five seconds

        // --- THE VERBS, on a boss (the caps) -----------------------------------------------------
        // A boss never freezes, and it is never disarmed or ruptured: only the verbs below, at most.
        public const float BossShatterShare = 0.25f;
        public const int BossShatterTicks = 300;
        public const int BossInterruptCut = 45;     // its volley is cut three quarters of a second...
        public const int BossInterruptRest = 1200;  // ...once every twenty seconds a part, for everyone
        public const float BossCrippleSlow = 0.10f;
        public const int BossCrippleTicks = 180;
        public const float BossExposeBonus = 0.08f;

        // --- WEAK POINT III: THE WINDOWS --------------------------------------------------------
        public const int WindowTicks = 50;          // an attack point opens this long when the foe shoots
        public const int ContraTicks = 12;          // the ring touches the point: the last twelve
        public const float ContraShare = 3f;        // COUNTERSHOT: three times the bullet, on it and around
        public const float BossContraShare = 5f;    // five on a boss
        public const int BrokenTicks = 120;         // BROKEN: frozen, and no defense at all, two seconds
        public const int BossBrokenTicks = 180;     // a boss: half its defense, three seconds, no freeze
        public const float BossBrokenShare = 0.5f;

        // --- THE PROTOTYPES' CORE VENT (an authored window) --------------------------------------
        public const int VentTelegraph = 24;       // the vent gains this much warning, for every class
        public const float VentAdapt = 0.25f;      // every vent you cut, the next window is a quarter shorter...
        public const float VentMinWindow = 0.40f;  // ...down to 40% of it
        public const int VentStall = 60;           // a cut vent leaves the machine still a second

        // --- DEAD EYE: THE CALLED SHOT (the class skill) -----------------------------------------
        public const float CalledPickRadius = 160f;  // the point nearest your cursor, within 10 tiles of it...
        public const float CalledRange = 960f;       // ...on a foe within 60 tiles of you
        public const int CalledArmTicks = 120;       // the next shot within two seconds is called
        public const float CalledTurn = 0.35f;       // how hard the called bullet bends to its point
        public const int DeadEyeRest = 600;          // the key rests ten seconds...
        public const int DeepenedRest = 480;         // ...eight after Plantera...
        public const int PerfectedRest = 360;        // ...six after the Moon Lord...
        public const int MinRest = 240;              // ...and never under four, whatever the gear cuts

        // THE DEAD EYE SHOT (the balance pass, 2026-10-07, tools\sim_gunslinger_weakpoints.ps1): the
        // called bullet hits five times as hard (six after the Moon Lord). The weak points alone gave
        // +4% to +18% against a boss -- their verbs are control, not damage, and the owner's design
        // forbids "Weak Point = +50% damage" -- while the siblings' mechanics give +16% to +114%. The
        // class's payoff is the ONE bullet it aims with its key: the decisive shot, every few seconds.
        public const float CalledShotDamage = 5f;
        public const float PerfectedCalledShotDamage = 6f;

        // --- THE FAMILIES ----------------------------------------------------------------------
        public const int CalmTicks = 30;              // a pistol shot after half a second of silence...
        public const float CalmRadius = 1.5f;         // ...sees the point half again as big
        public const float RifleMult = 1.5f;          // a rifle's verbs last half again as long
        public const float FewPelletsMult = 0.5f;     // one or two pellets of a blast do half
        public const int PointBlankPellets = 3;       // three of one blast on one point...
        public const float PointBlankMult = 1.5f;     // ...are POINT BLANK
        public const int PelletGather = 3;            // the ticks a blast's pellets have to land together
        public const float SuppressionMult = 0.5f;    // a hose does half

        // --- THE GUN BRANCH: what each node adds to the weak points (PassiveRegistry's cards) ---
        public const int QuickTriggerRestCut = 60;         // Quick Trigger: Dead Eye rests a second less
        public const int RapidCalmTicks = 20;              // Rapid Chamber: a third of a second of silence is calm
        public const float DeadshotPickRadius = 240f;      // Deadshot: Dead Eye picks from 15 tiles of the cursor...
        public const int DeadshotArmTicks = 180;           // ...and waits three seconds for the shot
        public const float HairTriggerRadius = 0.15f;      // Hair Trigger: the points look 15% bigger
        public const int BulletStormPellets = 2;           // Bullet Storm: two pellets of a blast are POINT BLANK
        public const float FullAutoMult = 0.75f;           // Full Auto: a hose does three quarters of a verb
        public const float ArmorPiercingShatter = 0.15f;   // Armor Piercing: Shatter ignores 65%, not 50%
        public const float ExecutionerFreeze = 1.5f;       // Executioner: Interrupt freezes half again as long
        public const float HamstringSlow = 0.15f;          // Hamstring: Cripple 55%, not 40%
        public const float SteadyAimEffect = 0.15f;        // Steady Aim: every verb 15% longer
        public const float SecondWoundScar = 0.75f;        // Second Wound: points scar a quarter shorter
        public const float PowderKegMult = 1.5f;           // Powder Keg: Rupture reaches and hits half again as far and hard
        public const float MarkedExpose = 0.10f;           // Marked for Death: Expose +25%, not +15%
        public const float JammedMult = 1.5f;              // Jammed: Disarm lasts half again as long
        public const float DeadMansHandMult = 2f;          // Dead Man's Hand: the called shot's verb lasts twice as long
        public const float RicochetRange = 320f;           // Ricochet: to an open point on another foe within 20 tiles...
        public const int RicochetRest = 60;                // ...once a second
        public const int HammerBackContraTicks = 20;       // Hammer Back: the last 20 ticks of a window are the COUNTERSHOT
        public const float HighNoonShare = 1.5f;           // High Noon: the COUNTERSHOT hits half again as hard...
        public const int HighNoonBrokenTicks = 60;         // ...and BROKEN holds a second longer
        // NO BLIND SPOT (the keystone): every Interrupt and COUNTERSHOT you land readies Dead Eye.

        // The called shot's damage multiplier at this tier.
        public static float CalledShotFor(int tier)
        {
            return tier >= TierThree ? PerfectedCalledShotDamage : CalledShotDamage;
        }

        // How long the key rests after a called shot, at this tier, with the gear's cut.
        public static int RestFor(int tier, int cut)
        {
            int rest = tier >= TierThree ? PerfectedRest
                : tier >= TierTwo ? DeepenedRest
                : DeadEyeRest;

            return System.Math.Max(MinRest, rest - System.Math.Max(0, cut));
        }

        // What a hit's family makes of a verb's length. A called shot is never under full.
        public static float FamilyMult(GunFamily family, int pellets, bool called)
        {
            float mult = family switch
            {
                GunFamily.Rifle => RifleMult,
                GunFamily.Shotgun => pellets >= PointBlankPellets ? PointBlankMult : FewPelletsMult,
                GunFamily.Suppression => SuppressionMult,
                _ => 1f
            };

            return called ? System.Math.Max(1f, mult) : mult;
        }

        // A verb's ticks: its base, the hit's multiplier and the gear's flat ticks.
        public static int Scale(int baseTicks, float mult, int bonusTicks)
        {
            return System.Math.Max(1, (int)(baseTicks * mult) + bonusTicks);
        }

        // A scar's ticks with the gear's multiplier.
        public static int ScarFor(float mult)
        {
            return System.Math.Max(MinScarTicks, (int)(ScarTicks * mult));
        }

        // The share of the vent's window left after this many cuts in the fight.
        public static float VentWindowShare(int cuts)
        {
            return System.Math.Max(VentMinWindow, 1f - VentAdapt * System.Math.Max(0, cuts));
        }

        // The ring touches the point: the last ContraTicks of an open window.
        public static bool IsCountershot(int windowTicksLeft)
        {
            return IsCountershot(windowTicksLeft, ContraTicks);
        }

        // ...or the last `contraTicks` of it (Hammer Back widens it).
        public static bool IsCountershot(int windowTicksLeft, int contraTicks)
        {
            return windowTicksLeft > 0 && windowTicksLeft <= contraTicks;
        }

        // A vanilla gun's family from what the item says: the shotguns by name (they spread their
        // pellets in their own code), the hoses by speed, the rifles by weight.
        public static GunFamily Classify(int useTime, bool shotgun)
        {
            if (shotgun)
            {
                return GunFamily.Shotgun;
            }

            if (useTime <= 9)
            {
                return GunFamily.Suppression;
            }

            return useTime >= 30 ? GunFamily.Rifle : GunFamily.Pistol;
        }

        // Expose belongs to Weak Point II: a profile can never show it earlier.
        public static int MinTierFor(WeakVerb verb, int minTier)
        {
            return verb == WeakVerb.Expose ? System.Math.Max(TierTwo, minTier) : System.Math.Max(TierOne, minTier);
        }

        // THE LINE DECIDES (rule 5): a bullet collides on the edge of a foe nearest the shooter, so a
        // point in the middle would never be touched. The bullet's course is carried on through the
        // foe -- the segment a -> b -- and the point counts if the segment passes within r of it.
        // Returns how far along the segment the closest approach is (0..1), or -1 if it misses.
        public static float LineCrosses(float ax, float ay, float bx, float by, float cx, float cy, float r)
        {
            float dx = bx - ax;
            float dy = by - ay;
            float lengthSq = dx * dx + dy * dy;
            float t = lengthSq <= 0.0001f ? 0f : ((cx - ax) * dx + (cy - ay) * dy) / lengthSq;
            t = System.Math.Clamp(t, 0f, 1f);

            float px = ax + dx * t - cx;
            float py = ay + dy * t - cy;

            return px * px + py * py <= r * r ? t : -1f;
        }

        // The word a verb leaves over the foe.
        public static string Word(WeakVerb verb)
        {
            return verb switch
            {
                WeakVerb.Shatter => "SHATTERED",
                WeakVerb.Interrupt => "INTERRUPTED",
                WeakVerb.Cripple => "CRIPPLED",
                WeakVerb.Disarm => "DISARMED",
                WeakVerb.Expose => "EXPOSED",
                _ => "RUPTURED"
            };
        }

        public static string TierName(int tier)
        {
            return tier >= TierThree ? "WEAK POINT III"
                : tier >= TierTwo ? "WEAK POINT II"
                : "WEAK POINT I";
        }

        // The five-by-five glyph inside a point's rhombus ('#' lit), one shape a verb, so the verb
        // reads without its colour.
        public static string[] Glyph(WeakVerb verb)
        {
            return verb switch
            {
                WeakVerb.Shatter => new[] { "..#..", ".###.", "#####", ".###.", "..#.." },
                WeakVerb.Interrupt => new[] { "#...#", ".#.#.", "..#..", ".#.#.", "#...#" },
                WeakVerb.Cripple => new[] { ".....", "#####", ".###.", "..#..", "....." },
                WeakVerb.Disarm => new[] { ".###.", "#..##", "#.#.#", "##..#", ".###." },
                WeakVerb.Expose => new[] { ".###.", "#####", "#####", "#####", ".###." },
                _ => new[] { "..#..", "#.#.#", ".###.", "#.#.#", "..#.." }
            };
        }
    }
}
