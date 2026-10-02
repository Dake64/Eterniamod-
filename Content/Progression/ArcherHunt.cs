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
        public const float EyeSeekRange = 640f;      // its arrows bend toward the prey within 40 tiles...
        public const float EyeSeekTurn = 0.10f;      // ...this much a tick

        // --- THE PERFECT SHOT (every arrow inside the Hawk's Eye) -----------------------------
        public const float PerfectDamage = 1.35f;
        public const float StormPerfectDamage = 1.55f;   // Storm of Arrows
        public const float PerfectCrit = 25f;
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
