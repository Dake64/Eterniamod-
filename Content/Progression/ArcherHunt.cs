using Microsoft.Xna.Framework;

namespace Eternia.Content.Progression
{
    // THE HUNT: the Archer's numbers, in one place. ArcherPlayer runs them, ArcherGlobalProjectile
    // shapes the arrows by them, ArcherFocusUI shows them.
    //
    // 2026-10-02 (the Archer pass; the owner: "me gusta la idea de marca de presa y ojo de halcón",
    // then "Las dos en la Q"). The Archer had no skill: its PERFECT SHOT went off by itself on the
    // first arrow at a full bar, and the bar filled only while you held your fire. Now the CLASS
    // SKILL runs the hunt:
    //   * THE PREY. The skill key MARKS the foe nearest your cursor. Your arrows hit it harder, and
    //     every arrow that strikes it fills your CONCENTRATION -- you charge by hunting, not only by
    //     waiting. When the prey falls, the mark JUMPS to the nearest foe.
    //   * THE HAWK'S EYE. At a full bar the skill key opens it: for five seconds (six after
    //     Plantera, seven after the Moon Lord) EVERY arrow you loose is a PERFECT SHOT -- harder, a
    //     sure crit more often, through armour -- and it bends toward your prey. The bar is spent,
    //     and the key rests a while after it closes.
    // Patience still fills the bar: hold your fire and it charges, faster standing still -- unless
    // a foe breathes down your neck. A blow rattles it.
    public static class ArcherHunt
    {
        // --- CONCENTRATION ------------------------------------------------------------------
        public const float MaxFocus = 100f;
        public const int PatienceDelay = 18;         // ticks after a shot before patience fills it...
        public const float StillRegen = 0.9f;        // ...this much a tick standing still
        public const float MovingRegen = 0.35f;      // ...this much on the move
        public const float BlockRange = 190f;        // a foe this close stops the patience (not the hunt)
        public const float HurtLoss = 30f;           // a blow rattles it
        public const float LearningShotCost = 10f;   // a base Ranger, learning it, spends it shot by shot

        // The bar's own bonus to every bow shot: 31-60 +5%, 61-100 +10% damage and arrow speed, and
        // +5% crit from 61.
        public const float MidBar = 31f;
        public const float HighBar = 61f;
        public const float MidBonus = 0.05f;
        public const float HighBonus = 0.10f;
        public const float HighCrit = 5f;

        // --- THE PREY -------------------------------------------------------------------------
        public const float MarkPickRadius = 320f;    // the foe nearest your cursor, within 20 tiles of it...
        public const float MarkRange = 1120f;        // ...and within 70 tiles of you
        public const int MarkRest = 30;              // marking again waits half a second
        public const float PreyBonus = 0.10f;        // your arrows hit the prey 10% harder...
        public const float PreyFocus = 5f;           // ...and every one that strikes it fills 5 Concentration
        public const float JumpRange = 480f;         // the prey falls: the mark jumps 30 tiles at most

        // --- THE HAWK'S EYE -------------------------------------------------------------------
        public const int EyeTicks = 300;             // five seconds (the tiers add one, then two)
        public const int EyeRest = 600;              // the key rests ten seconds after it closes
        public const int MinEyeRest = 60;            // ...and never under one, whatever the gear takes off
        public const float EyeSeekRange = 640f;      // its arrows bend toward the prey within 40 tiles...
        public const float EyeSeekTurn = 0.10f;      // ...this much a tick

        // --- THE PERFECT SHOT (every arrow inside the Hawk's Eye) -----------------------------
        // The balance pass (2026-10-02, tools\sim_archer_hunt.ps1): with every arrow of the eye a
        // Perfect Shot, the gear, the tree and the tiers stacked on one multiplier, and late in the
        // game the hunt gave +146% at the Moon Lord fight and +170% after it -- twice the Cursed
        // Burst's and the Elementalist's infusion's. Storm of Arrows 55% -> 45%, the crit 25 -> 20,
        // Sky Sovereign 15% -> 10%, Unblinking's rest 7 s -> 8 s, Flurry out of the eye (after it),
        // the Sunhawk 1.5 s / 20% -> 1 s / 15%, the Celestial Horizon's rain every eighth.
        public const float PerfectDamage = 1.35f;
        public const float StormPerfectDamage = 1.45f;   // Storm of Arrows
        public const float PerfectCrit = 20f;
        public const int PerfectArmorPen = 15;
        public const int TrueFlightArmorPen = 30;        // True Flight
        public const int PiercingShotPierce = 3;         // Piercing Shot
        public const float PerfectVelocity = 1.4f;
        public const float PerfectScale = 1.2f;

        // LEGENDARY (the keystone): every eighth Perfect Shot.
        public const int LegendaryEvery = 8;
        public const float LegendaryDamage = 1.80f;
        public const float LegendaryCrit = 50f;
        public const int LegendaryArmorPen = 40;
        public const float LegendaryVelocity = 1.5f;
        public const float LegendaryScale = 1.4f;

        // --- THE SNIPER: distance --------------------------------------------------------------
        // 10 tiles away no bonus; 50 or more, +40% (Marksman: half again).
        public const float DistanceStart = 10f;
        public const float DistanceFull = 50f;
        public const float DistanceBonus = 0.40f;
        public const float MarksmanDistance = 1.5f;

        // --- THE BOW BRANCH: what each node adds to the hunt (PassiveRegistry's cards) ----------
        public const float BowPrecisionVelocity = 1.10f;   // Bow Precision: arrows fly 10% faster
        public const float EagleEyeRegen = 1.5f;           // Eagle Eye: patience half again as fast
        public const float HunterInstinctFocus = 22f;      // Hunter Instinct: a foe felled fills 22
        public const float VolleyBonus = 0.25f;            // Volley: +25% to a foe at full health
        public const float HuntersMarkPreyBonus = 0.10f;   // Hunter's Mark: the prey's share 20%, not 10%
        public const float TrackerPreyFocus = 8f;          // Tracker: 8 a strike on the prey, not 5
        public const float SteadyHandsLoss = 0.5f;         // Steady Hands: a blow rattles half as much
        public const float KeenTalonsTurn = 2f;            // Keen Talons: the eye's arrows bend twice as hard...
        public const float KeenTalonsSeekRange = 800f;     // ...from 50 tiles, not 40
        public const int LongWatchTicks = 60;              // Long Watch: the Hawk's Eye a second longer
        public const float PursuitJumpRange = 720f;        // Tireless Pursuit: the mark jumps 45 tiles, not 30...
        public const float PursuitFocus = 15f;             // ...and fills 15 as it jumps
        public const int ExposedPreyArmorPen = 15;         // Exposed Prey: your arrows ignore 15 of its defense
        public const float FullDrawMult = 2f;              // Full Draw: the bar's own bonus doubled
        public const float FlurrySpeed = 1.15f;            // Flurry: after the eye closes, bows shoot 15% faster until the key is ready
        public const int UnblinkingRest = 480;             // Unblinking: the key rests 8 s after the eye, not 10
        public const float SkySovereignPerfect = 0.10f;    // Sky Sovereign: another +10% on every Perfect Shot

        // LEGEND OF THE HUNT (the keystone): every eighth Perfect Shot is Legendary (above), and a
        // prey felled inside the Hawk's Eye keeps it open a second longer -- three at most an eye.
        public const int LegendFallTicks = 60;
        public const int LegendMaxTicks = 180;

        public static readonly Color HuntColor = new Color(255, 200, 90);
        public static readonly Color EyeColor = new Color(255, 150, 60);

        // The Hawk's Eye's length: five seconds, and the tiers' and the gear's on top.
        public static int EyeTicksFor(int bonusTicks)
        {
            return EyeTicks + System.Math.Max(0, bonusTicks);
        }

        // The distance bonus at this many tiles.
        public static float DistanceBonusAt(float tiles, bool marksman)
        {
            float t = MathHelper.Clamp((tiles - DistanceStart) / (DistanceFull - DistanceStart), 0f, 1f);
            return t * DistanceBonus * (marksman ? MarksmanDistance : 1f);
        }
    }
}
