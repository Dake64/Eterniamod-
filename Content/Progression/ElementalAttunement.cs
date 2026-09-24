using Microsoft.Xna.Framework;

namespace Eternia.Content.Progression
{
    // THE ATTUNEMENT: what the Elementalist's casting buys -- "five elements answer, only one at a
    // time" (the Awakening's line). The single source of the numbers; ElementalistPlayer runs
    // them, ElementalAttunementUI reads them.
    //
    // THE ACTIVE ELEMENT reshapes EVERY magic weapon, vanilla or the mod's: Fire hits harder and
    // burns, Ice freezes the air around its targets (a real slow, and a freeze with Absolute
    // Zero), Lightning arcs to the next foe, Wind is cheaper, faster and pierces, Earth armours
    // you and bursts rock around each hit. The mode key cycles it (short rest; none after the Moon
    // Lord). Until 2026-09-24 Ice's slow and freeze and Lightning's "electrify" were PLAYER
    // debuffs put on NPCs -- which have no such thing, so they did nothing at all.
    //
    // THE CHARGE: every spell that costs mana fills it -- any magic weapon -- by rhythm and by
    // weight (it used to fill only from the mod's own elemental bolts, so a vanilla staff never
    // reached an Ultimate). Full, the SKILL KEY unleashes the active element's ULTIMATE: real
    // damage to everything around you, grown by that element's MASTERY (a level per fifty casts
    // in it, up to ten) and by the tier, plus the element's own effect:
    //   INFERNO (Fire)       Hellfire on everything it burns.
    //   BLIZZARD (Ice)       Frostbite, and every lesser foe frozen solid.
    //   THUNDERSTORM (Light) the five nearest foes struck at 160%: the single-target one.
    //   CYCLONE (Wind)       lesser foes blasted away and confused; you run faster for a while.
    //   EARTHQUAKE (Earth)   120%, and armour shattered (Ichor).
    // It was on a key of its own (Z) and did little: a burn, a Frostburn and a nudge, a THUNDER
    // STORM that only put "electrified" on NPCs (nothing), and a fixed 120.
    //
    // THE BRANCH masters the Ultimate: each element's mastery node sharpens that element's
    // Ultimate, Primordial Tide charges it faster, and the keystone CATACLYSM unleashes all five
    // at once, each at its own mastery and 40% of its weight.
    //   AWAKENED  (Wall)      the Ultimate as above.
    //   DEEPENED  (Plantera)  half again the damage over a wider ring.
    //   PERFECTED (Moon Lord) double the damage over a far wider ring.
    public static class ElementalAttunement
    {
        public const int Fire = 0;
        public const int Ice = 1;
        public const int Lightning = 2;
        public const int Wind = 3;
        public const int Earth = 4;

        public static readonly string[] Names = { "Fire", "Ice", "Lightning", "Wind", "Earth" };

        public static readonly string[] UltimateNames = { "INFERNO", "BLIZZARD", "THUNDERSTORM", "CYCLONE", "EARTHQUAKE" };

        // --- The charge -------------------------------------------------------------------
        public const float ChargeMax = 100f;

        // A cast: two, plus a tenth per point of mana it cost -- 3 for a 10-mana bolt, 4 for a
        // 20-mana tome, 6 for a 40-mana staff. Casting without pause, about ten seconds of a
        // cheap staff fills it, a little more of a heavy one.
        public const float ChargeBase = 2f;
        public const float ChargePerMana = 0.1f;

        // --- Mastery: an element's level, from the casts made in it ------------------------
        public const int CastsPerLevel = 50;
        public const int MaxLevel = 10;

        // --- The Ultimate -----------------------------------------------------------------
        public const int UltimateBaseDamage = 200;
        public const float UltimatePerLevel = 0.10f;   // +10% per mastery level past the first
        public const float UltimateRadius = 320f;      // twenty tiles
        public const int UltimateRest = 120;           // the key rests two seconds after one

        public const int InfernoBurnTicks = 600;       // Hellfire
        public const int BlizzardFrostbiteTicks = 480;
        public const int BlizzardFreezeTicks = 120;    // lesser foes only
        public const int BlizzardChillTicks = 300;     // what bosses get instead
        public const int ThunderTargets = 5;
        public const float ThunderMult = 1.6f;
        public const float CycloneMult = 0.8f;
        public const int CycloneConfuseTicks = 240;
        public const float CycloneKnockback = 14f;
        public const int CycloneHasteTicks = 300;
        public const float QuakeMult = 1.2f;
        public const int QuakeIchorTicks = 600;

        // --- The branch (2026-09-24): each element's mastery masters its Ultimate too ----------
        // The branch never touched the Ultimate before: its summit was a generated path node and
        // a keystone of +25% magic damage for +25% mana cost.
        public const float PyromancerInfernoMult = 1.3f;  // Pyromancer: the Inferno hits 30% harder
        public const int AbsoluteZeroHoldMult = 2;         // Absolute Zero: the Blizzard holds twice as long
        public const int TempestExtraTargets = 3;          // Tempest: the Thunderstorm strikes 3 more foes
        public const float TempestWindsReach = 1.25f;      // Tempest Winds: the Cyclone reaches 25% further
        public const float TectonicQuakeMult = 1.3f;       // Tectonic: the Earthquake hits 30% harder
        public const float PrimordialTideCharge = 0.25f;   // Primordial Tide: every cast charges 25% more
        public const float CataclysmShare = 0.4f;          // CATACLYSM: all five at once, each at 40%

        // --- The element on every hit -------------------------------------------------------
        public const int ChillTicks = 120;
        public const float ChillSlow = 0.40f;          // lesser foes move 40% less (bosses 15%)
        public const float DeepChillSlow = 0.55f;      // Deep Freeze (bosses 20%)
        public const float BossChillSlow = 0.15f;
        public const float BossDeepChillSlow = 0.20f;
        public const int FreezeTicks = 45;             // Absolute Zero's freeze, lesser foes only
        public const float ArcFraction = 1f / 3f;      // Lightning's arc for any caster
        public const float AffinityArcFraction = 0.5f; // the promoted Elementalist's arcs

        public static Color ColorOf(int element)
        {
            return element switch
            {
                Fire => new Color(255, 110, 50),
                Ice => new Color(120, 220, 255),
                Lightning => new Color(255, 230, 90),
                Wind => new Color(150, 240, 170),
                Earth => new Color(210, 160, 100),
                _ => Color.White,
            };
        }

        public static int LevelOf(int casts)
        {
            return System.Math.Min(MaxLevel, casts / CastsPerLevel + 1);
        }

        public static float ChargeForCast(int mana)
        {
            return ChargeBase + ChargePerMana * System.Math.Max(0, mana);
        }

        public static float DamageMult(int tier)
        {
            return tier >= MechanicTier.Perfected ? 2f : tier >= MechanicTier.Deepened ? 1.5f : 1f;
        }

        public static float RadiusMult(int tier)
        {
            return tier >= MechanicTier.Perfected ? 1.6f : tier >= MechanicTier.Deepened ? 1.3f : 1f;
        }

        // The Ultimate's damage at this mastery level and tier, before the element's own share
        // and the equipment.
        public static int UltimateDamage(int level, int tier)
        {
            float mastery = 1f + UltimatePerLevel * (System.Math.Clamp(level, 1, MaxLevel) - 1);

            return (int)(UltimateBaseDamage * mastery * DamageMult(tier));
        }
    }
}
