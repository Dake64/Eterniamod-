using Microsoft.Xna.Framework;

namespace Eternia.Content.Progression
{
    // THE CORRUPTION: what the Cursed Mage's casting buys, and what it costs -- "your power and
    // your poison are the same thing" (the Awakening's line). The single source of the numbers;
    // CursedMagePlayer runs them, CursedCorruptionUI reads them.
    //
    // CURSED ENERGY is the ammunition (CursedMagePlayer): the Mage's mana, turned by Dark Ritual.
    // Curse weapons spend it, and the promoted Cursed Mage regenerates it by the Corruption it
    // carries -- none at zero.
    //
    // CORRUPTION (0-200, the promoted Cursed Mage only) is the pressure, and since 2026-09-30 it
    // comes from what you WEAR alone. The owner: "las armas consumiran energia maldita y los
    // accesorios te daran corrupcion, solo que aparte de corrupcion te daran efectos negativos" --
    // weapons only spend Energy; every curse accessory is Corruption and a curse, nothing else.
    // Until then every dark spell built TEMPORARY Corruption (a point a second bled off) over a
    // worn floor capped at half the scale, and the Burst cleared only what was cast. Now:
    //   * WORN -- the curse accessories and the sets, up to the whole scale: a heavy outfit sits
    //     over the Collapse line, and that is the risk you chose.
    //   * SPENT -- what the last Burst detonated. It regrows: the Corruption climbs back to what
    //     you wear in RegrowSeconds (faster with Hexbinder, Hex Weaver and Lingering Hex).
    //   Every point is magic damage, cast speed and energy regen; every point costs defense,
    //   maximum life and damage taken.
    //
    // THE COLLAPSE: past 175 (190 with Malediction) the curse drains your life, twenty-four a
    // second, through any defense and with no mercy frames. It was a Player.Hurt every half
    // second until 2026-09-24: twelve damage that defense cut to one, and a hurt that hands out
    // the invincibility frames of a real hit -- held at the top, the Collapse made the Cursed Mage
    // nearly untouchable instead of killing it. An outfit over the line drains you until you
    // detonate, and again when the Corruption climbs back over it.
    //
    // CURSED BURST (the skill key, from 25 Corruption): the Corruption detonates around you --
    // damage by the points spent, a ring as wide as the load, Shadowflame on everything it
    // touches -- ALL of it is spent (it regrows), energy comes back and the key rests. It is the
    // valve: how you come down from the Collapse line. It had no rest at all until 2026-09-24.
    //   AWAKENED  (Wall)      the key rests ten seconds.
    //   DEEPENED  (Plantera)  half again the blast over a wider ring; it rests seven.
    //   PERFECTED (Moon Lord) double the blast over a far wider ring; it rests five.
    public static class CursedCorruption
    {
        public const int Max = 200;

        // The middle of the scale: where the load starts to show on the body, and Black
        // Sacrament's line. (It was also the cap on what you wear, GearCap, until 2026-09-30.)
        public const int Halfway = 100;

        // After a Burst the Corruption climbs back to what you wear in this many seconds.
        public const float RegrowSeconds = 10f;

        // The Curse branch's hold on the climb back: a quarter and a half faster.
        public const float HexWeaverRegrow = 0.25f;
        public const float LingeringHexRegrow = 0.50f;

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
            string text = "Cursed Burst: from 25 Corruption, detonate all you carry -- damage by the points spent, Shadowflame, energy back; it climbs back to what you wear";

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
