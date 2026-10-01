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
    //   * SPENT -- what the last Burst spent. It regrows: the Corruption climbs back to what
    //     you wear in RegrowSeconds (faster with Hexbinder, Hex Weaver and Lingering Hex).
    //   Every point is magic damage, cast speed and energy regen; every point costs defense,
    //   maximum life and damage taken.
    //
    // THE COLLAPSE: past 175 (190 with Malediction) the curse drains your life, twenty-four a
    // second, through any defense and with no mercy frames. It was a Player.Hurt every half
    // second until 2026-09-24: twelve damage that defense cut to one, and a hurt that hands out
    // the invincibility frames of a real hit -- held at the top, the Collapse made the Cursed Mage
    // nearly untouchable instead of killing it. An outfit over the line drains you until you
    // unleash it -- and only while you could: never while the Burst's power runs (the curse burns
    // through you then, not on you), nor while the key rests after it (2026-10-01: with no valve
    // to open, an outfit over the line was simply drained to death).
    //
    // CURSED BURST (the skill key, from 25 Corruption): the curse UNLEASHED THROUGH YOU
    // (2026-09-30). It was an explosion around you -- damage by the points spent, a ring as wide
    // as the load -- and the owner: "lo del anillo suena como lo del escudero, yo solo quiero que
    // la habilidad cuando se gaste te de mucho daño pero recibas una penalizacion por manejar ese
    // poder". ALL the Corruption you carry is spent (it regrows) for POWER, and he chose the rest:
    //   * THE POWER   -- for eight seconds your magic hits harder by what you spent: +0.5% a point
    //                    (+50% at 100, +100% at 200) -- "daño según lo gastado";
    //   * THE PRICE   -- while it lasts the curse eats a point of life a second for every twenty
    //                    points spent (ten at 200; he chose ten, the balance pass halved it -- see
    //                    below), through any defense, never below one life: "te consume la vida"
    //                    -- more power, more it burns;
    //   * THE TIERS   -- "más poder":
    //       AWAKENED  (Wall)      the power as spent; the key rests ten seconds after it fades.
    //       DEEPENED  (Plantera)  half again the power; it rests seven.
    //       PERFECTED (Moon Lord) double the power; it rests five.
    // Energy still comes back, and it is still the valve down from the Collapse line. The tree and
    // the gear add to the power instead of multiplying each other (the old blast stacked Blight,
    // the Pact and the Necronomicon to twelve times its size).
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

        // --- The Burst: the power and its price -------------------------------------------------
        // BALANCED FOR PLAY (2026-10-01, the owner: "hazlo equilibrado en cuestion jugabilidad y
        // checalo"). A fight simulated tick by tick -- six builds from the Wall to after the Moon
        // Lord, the Burst used every time it was ready, a healing potion a minute -- showed the first
        // numbers broke three ways: a life a second for every TEN points left every build from
        // Plantera on at one life within two minutes; an outfit over the Collapse line was drained
        // to death while the key rested (no valve to open); and the power came with no Energy to
        // spend it (the Corruption is spent, so the Energy stopped), worth +6% at the Wall. Now:
        //   * the price is a life a second for every TWENTY points (ten at 200), and Profane Ward
        //     halves it -- the late node that makes living on the edge possible;
        //   * the Collapse drains only while the key is ready (CursedMagePlayer.Collapsing): the
        //     curse demands release, and it cannot while the key rests;
        //   * while the power runs the Energy comes back as if you still carried what you spent.
        // The simulation then: +18% damage at the Wall (90 worn), +30-40% after Plantera (155-170),
        // the whole endgame build (200, the Pact, the Necronomicon) about double; the life never
        // under a sixth of the bar in two minutes of it. tools/sim_cursed_burst.ps1 is that
        // simulation: run it again whenever these numbers move.
        public const int BurstMin = 25;
        public const float PowerPerPoint = 0.005f;    // +0.5% magic damage a point spent
        public const int PowerTicks = 480;            // eight seconds
        public const int DrainPointsPerLife = 20;     // a life a second for every twenty points spent
        public const int BurstRefund = 40;
        public const int MaledictionRefund = 70;
        public const int Cooldown = 600;              // the rest after the power fades

        // --- The Curse branch's numbers the Burst reads -----------------------------------
        // Bonuses ADD to the power (1 + their sum); none multiplies another.
        public const float BlightPower = 0.25f;       // Blight: the power a quarter stronger
        public const float CataclysmicPower = 0.10f;  // Cataclysmic Pact: a tenth stronger
        public const int WideningDoomTicks = 120;     // Widening Doom: two seconds longer
        public const int ReprieveTicks = 120;         // Dark Reprieve: the key rests two seconds less
        public const int SovereignRefund = 20;        // Sovereign of Ruin: energy on top of the refund
        public const int SovereignInfernoTicks = 180; // Sovereign of Ruin: Cursed Inferno while it runs
        public const int TitheEnergy = 6;             // Grave Tithe: a magic kill's energy

        // PACT OF RUIN (the Curse keystone): over the Collapse line the drain feeds your spells --
        // +30% magic damage while it drains you, and a Burst unleashed from over the line is 15%
        // stronger. The price is the Collapse's own drain.
        public const float PactDamage = 0.30f;
        public const float PactPower = 0.15f;

        public static readonly Color CorruptionColor = new Color(170, 90, 210);
        public static readonly Color BaseColor = new Color(96, 52, 128);
        public static readonly Color CollapseColor = new Color(230, 50, 80);
        public static readonly Color EnergyColor = new Color(205, 140, 255);

        // The Collapse line, with Malediction's headroom and the hook's.
        public static int CollapseLine(bool malediction, int headroom)
        {
            return System.Math.Min(Max, (malediction ? MaledictionCollapseAt : CollapseAt) + headroom);
        }

        // The tier's hold on the power: half again after Plantera, double after the Moon Lord.
        public static float PowerMult(int tier)
        {
            return tier >= MechanicTier.Perfected ? 2f : tier >= MechanicTier.Deepened ? 1.5f : 1f;
        }

        // How long the key rests once the power fades.
        public static int CooldownFor(int tier)
        {
            return tier >= MechanicTier.Perfected ? Cooldown / 2
                : tier >= MechanicTier.Deepened ? Cooldown * 7 / 10
                : Cooldown;
        }

        // The magic damage `points` spent buy at this tier, with the bonuses (summed) on top.
        public static float Power(int points, int tier, float bonus)
        {
            return points * PowerPerPoint * PowerMult(tier) * (1f + bonus);
        }

        // What the curse eats while the power runs: a life a second for every ten points spent.
        public static int DrainPerSecond(int points)
        {
            return points / DrainPointsPerLife;
        }

        // What the Burst does at this tier, for the sheet.
        public static string BurstText(int tier)
        {
            string text = "Cursed Burst: from 25 Corruption, spend all you carry for power -- +0.5% magic damage a point for 8 s, while the curse eats a life a second for every 20 points; energy back, and it climbs back to what you wear";

            if (tier >= MechanicTier.Perfected)
            {
                text += "; double the power, the key rests 5 s";
            }
            else if (tier >= MechanicTier.Deepened)
            {
                text += "; half again the power, the key rests 7 s";
            }
            else
            {
                text += "; the key rests 10 s";
            }

            return text;
        }
    }
}
