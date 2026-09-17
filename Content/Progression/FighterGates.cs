using System;
using Microsoft.Xna.Framework;

namespace Eternia.Content.Progression
{
    // THE GATES: what the Peleador's Combo buys. Owner, 2026-09-16: spending the chain on one
    // blow was a wash -- the chain IS the Peleador's damage, so a finisher that empties it
    // takes as much as it gives. His idea: "que dependa de cuanto combo gastes te den
    // beneficios momentaneos... algo tipo Rock Lee", each gate with a name of its own, and the
    // ladder growing at Plantera and the Moon Lord. And on 2026-09-17, the shape of it: "cuando
    // llegaras a tope de tu combo lo sacrifiques no importa cuanto sea y te de un buffo,
    // entonces cuando sea la segunda vez el primer buffo se te conserva y se te agrega otro".
    //
    // At MAX Combo -- whatever the cap is -- the skill key SACRIFICES the whole chain to OPEN A
    // GATE: a state whose power grows with everything sacrificed into it, in which every punch
    // rebuilds the chain faster. Reach max again, sacrifice again, and the NEXT gate opens on
    // top of the first, which stays: the gates open one after another, like Rock Lee's. The
    // Gancho (FighterRemateProjectile) is thrown with every sacrifice as the opening blow. How
    // far the world has turned decides how many gates exist; at the last one a sacrifice
    // stokes it instead (timer reset, more power).
    //
    //   1  Gate of Breath   1st sacrifice  the state itself; every punch builds +1 Combo more
    //   2  Gate of Pulse    2nd            a hit taken no longer breaks the chain
    //   3  Gate of Blood    3rd            punches heal 3% of their damage
    //   4  Gate of Bone     4th            DEEPENED (Plantera): 15% damage reduction, no knockback
    //   5  Gate of Dusk     5th            PERFECTED (Moon Lord): the gates close with a Gancho of
    //                                      their own at the nearest foe, worth the chain rebuilt
    //
    // Every gate carries the effects of the gates below it. The tree extends the gates through
    // FighterSkillPlayer.AccGateDurationMult / AccGatePowerMult (Titanfist, Open Stance, Inner
    // Gate).
    public static class FighterGates
    {
        public const int Count = 5;

        public static readonly string[] Names =
        {
            "",
            "Gate of Breath",
            "Gate of Pulse",
            "Gate of Blood",
            "Gate of Bone",
            "Gate of Dusk"
        };

        // Beyond this the Combo sacrificed stops adding power: two full base chains (20 + 20)
        // reach it, and a third sacrifice adds its gate, its time and nothing more.
        public const int SpentCap = 40;

        // Length set by ONE sacrifice: 3 s, plus a tenth of a second per Combo (5 s at 20, 6 s
        // at 30, 7 s at 40). The next sacrifice resets the timer to its own length, never
        // shorter than what was left.
        public const int BaseDurationTicks = 180;
        public const int DurationPerCombo = 6;

        // Power per Combo spent while the gate is open.
        public const float DamagePerCombo = 0.015f;
        public const float AttackSpeedPerCombo = 0.01f;
        public const float MoveSpeedPerCombo = 0.01f;

        // The named effects.
        public const int BreathExtraCombo = 1;
        public const float BloodLifesteal = 0.03f;
        public const float BoneDamageReduction = 0.15f;

        // The highest gate the world allows: three at the Awakening, the fourth at Plantera,
        // the fifth at the Moon Lord.
        public static int HighestFor(int tier)
        {
            if (tier >= MechanicTier.Perfected)
            {
                return 5;
            }

            if (tier >= MechanicTier.Deepened)
            {
                return 4;
            }

            return 3;
        }

        public static int DurationTicks(int spent, float durationMult)
        {
            int capped = Math.Min(spent, SpentCap);

            return (int)((BaseDurationTicks + DurationPerCombo * capped) * durationMult);
        }

        public static string NameOf(int gate)
        {
            return gate >= 1 && gate <= Count ? Names[gate] : string.Empty;
        }

        // The gate's colour: the aura, the count, the tag. Breath to Dusk: orange, ember,
        // crimson, bone, gold.
        public static Color ColorOf(int gate)
        {
            return gate switch
            {
                1 => new Color(255, 160, 60),
                2 => new Color(255, 110, 50),
                3 => new Color(225, 45, 70),
                4 => new Color(240, 230, 200),
                5 => new Color(255, 215, 80),
                _ => Color.White,
            };
        }

        // What a gate adds, for the guides and the Awakening's lessons.
        public static string EffectOf(int gate)
        {
            return gate switch
            {
                1 => "every punch builds +1 Combo more",
                2 => "a hit taken no longer breaks the chain",
                3 => "punches heal 3% of their damage",
                4 => "15% damage reduction and no knockback",
                5 => "it closes with a Gancho of its own at the nearest foe",
                _ => string.Empty,
            };
        }
    }
}
