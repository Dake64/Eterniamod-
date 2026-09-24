using Microsoft.Xna.Framework;

namespace Eternia.Content.Progression
{
    // THE CORRUPTION: what the Cursed Mage's casting buys, and what it costs -- "your power and
    // your poison are the same thing" (the Awakening's line). The single source of the numbers;
    // CursedMagePlayer runs them, CursedCorruptionUI reads them.
    //
    // CURSED ENERGY is the ammunition (CursedMagePlayer): curse weapons spend it instead of mana,
    // any Mage has it, and the promoted Cursed Mage regenerates it faster the more Corruption it
    // carries.
    //
    // CORRUPTION (0-200, the promoted Cursed Mage only) is the pressure:
    //   * TEMPORARY -- every dark spell adds to it; a point a second bleeds off.
    //   * BASE -- what you WEAR (the curse accessories, the sets) sets a floor that never bleeds
    //     off. It counts up to half the scale: the top half is only ever reached by CASTING, so
    //     no outfit can hold you over the Collapse line where the Burst cannot bring you down (a
    //     full curse outfit added up to 210 of base, and the Burst only ever clears what you cast).
    //   Every point is magic damage, cast speed and energy regen; every point costs defense,
    //   maximum life and damage taken.
    //
    // THE COLLAPSE: past 175 (190 with Malediction) the curse drains your life, twenty-four a
    // second, through any defense and with no mercy frames. It was a Player.Hurt every half
    // second until 2026-09-24: twelve damage that defense cut to one, and a hurt that hands out
    // the invincibility frames of a real hit -- held at the top, the Collapse made the Cursed Mage
    // nearly untouchable instead of killing it.
    //
    // CURSED BURST (the skill key, from 25 Corruption): the Corruption detonates around you --
    // damage by the points spent, a ring as wide as the load, Shadowflame on everything it
    // touches -- the TEMPORARY part resets, energy comes back and the key rests. It is the valve:
    // how you come down from the Collapse line. It had no rest at all until 2026-09-24 and read
    // the base too: in a curse outfit the key was an explosion on every press.
    //   AWAKENED  (Wall)      the key rests ten seconds.
    //   DEEPENED  (Plantera)  half again the blast over a wider ring; it rests seven.
    //   PERFECTED (Moon Lord) double the blast over a far wider ring; it rests five.
    public static class CursedCorruption
    {
        public const int Max = 200;

        // What you wear counts up to here; the rest is cast.
        public const int GearCap = 100;

        // Temporary Corruption bleeds off a point every this many ticks.
        public const int DecayTicks = 60;

        // --- Reward and risk, per point ---------------------------------------------------
        public const float DamagePerPoint = 0.0025f;     // +25% magic damage at 100
        public const float CastSpeedPerPoint = 0.001f;   // +10% cast speed at 100
        public const int PointsPerDefense = 20;          // -5 defense at 100
        public const int PointsPerLife = 5;              // -20 maximum life at 100
        public const float EndurancePerPoint = 0.0015f;  // 15% more damage taken at 100

        // --- The Collapse -------------------------------------------------------------------
        public const int CollapseAt = 175;
        public const int MaledictionCollapseAt = 190;

        // Life regen counts half-points a second: 48 is twenty-four life a second.
        public const int CollapseLifeRegen = 48;

        // --- The Burst ----------------------------------------------------------------------
        public const int BurstMin = 25;
        public const int BurstBaseDamage = 40;
        public const int BurstDamagePerPoint = 4;
        public const float BurstBaseRadius = 220f;
        public const int BurstRefund = 40;
        public const int MaledictionRefund = 70;
        public const int BurstShadowflameTicks = 240;
        public const int Cooldown = 600;

        // --- The Curse branch's numbers the Burst reads -----------------------------------
        public const int ReprieveTicks = 120;     // Dark Reprieve: the key rests two seconds less
        public const int SovereignRefund = 20;    // Sovereign of Ruin: energy on top of the refund
        public const int TitheEnergy = 6;         // Grave Tithe: a magic kill's energy

        // PACT OF RUIN (the Curse keystone): over the Collapse line the drain feeds your spells --
        // +30% magic damage while you stand over it, and a Burst detonated from over it hits
        // twice as hard. The price is the Collapse's own drain.
        public const float PactDamage = 0.30f;
        public const float PactBurstMult = 2f;

        public static readonly Color CorruptionColor = new Color(170, 90, 210);
        public static readonly Color BaseColor = new Color(96, 52, 128);
        public static readonly Color CollapseColor = new Color(230, 50, 80);
        public static readonly Color EnergyColor = new Color(205, 140, 255);

        // The Collapse line, with Malediction's headroom and the hook's.
        public static int CollapseLine(bool malediction, int headroom)
        {
            return System.Math.Min(Max, (malediction ? MaledictionCollapseAt : CollapseAt) + headroom);
        }

        public static float BurstDamageMult(int tier)
        {
            return tier >= MechanicTier.Perfected ? 2f : tier >= MechanicTier.Deepened ? 1.5f : 1f;
        }

        public static float BurstRadiusMult(int tier)
        {
            return tier >= MechanicTier.Perfected ? 1.6f : tier >= MechanicTier.Deepened ? 1.3f : 1f;
        }

        public static int CooldownFor(int tier)
        {
            return tier >= MechanicTier.Perfected ? Cooldown / 2
                : tier >= MechanicTier.Deepened ? Cooldown * 7 / 10
                : Cooldown;
        }

        // The blast of `corruption` points, before the tier's multiplier and the amplifiers.
        public static int BurstDamage(int corruption, float mult)
        {
            return (int)((BurstBaseDamage + corruption * BurstDamagePerPoint) * mult);
        }

        public static float BurstRadius(int corruption, int tier)
        {
            return (BurstBaseRadius + corruption) * BurstRadiusMult(tier);
        }

        // What the Burst does at this tier, for the sheet.
        public static string BurstText(int tier)
        {
            string text = "Cursed Burst: from 25 Corruption, detonate what you cast -- damage by the points spent, Shadowflame, energy back";

            if (tier >= MechanicTier.Perfected)
            {
                text += "; double the blast over a far wider ring, every 5 s";
            }
            else if (tier >= MechanicTier.Deepened)
            {
                text += "; half again the blast over a wider ring, every 7 s";
            }
            else
            {
                text += "; every 10 s";
            }

            return text;
        }
    }
}
