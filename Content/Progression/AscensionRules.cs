using System;

namespace Eternia.Content.Progression
{
    // THE ASCENSION: the Advanced Summoner's rules and numbers, in one place and with no Terraria in
    // them (tests/AscensionRulesSmokeTest.ps1 compiles this file alone and runs it).
    // AdvancedSummonerPlayer runs the bar and the key; AscensionEcho is the echo and the last burst;
    // AscensionGlobalProjectile makes the summons glow and grow; AdvancedSummonerUI reads it all.
    //
    // 2026-12-06 (D-052; the owner, three rounds of /grill-me, "si a todo" each time): the Advanced
    // Summoner is THE SUMMONER IMPROVED -- "que en su arbol te de mas slots de invocacion, y que su
    // habilidad tenga que ver con que mejore sus invocaciones". It works with EVERY summon, vanilla's
    // too; its six fused staves are its own arsenal.
    //   * COMMAND fills while your summons are hitting -- in about ten seconds with every slot full,
    //     slower with fewer (in proportion), twice as fast on the foe you marked; it drains slowly
    //     once they stop;
    //   * the CLASS SKILL is the ASCENSION: for six seconds your summons grow and glow, hit 20%
    //     harder, and every hit throws an ECHO -- a third of it -- at the nearest other foe (at the
    //     same one when it stands alone);
    //   * then the key rests ten seconds and the bar does not fill.
    // It deepens with MechanicTier: the Ascension (I); from Plantera it lasts seven seconds and the
    // echo leaps to two foes (II); from the Moon Lord eight, and as it ends every summon bursts upon
    // the nearest foe (III). It replaced the Overclock (a window of +2 slots and whip speed) and the
    // LEGION bonus (damage for a full roster, which the extra slots already pay). docs/advanced-summoner-ascension.md.
    //
    // STEP 6 (2026-12-06, tools/sim_advanced_ascension.ps1): with the gear and the nodes the bar
    // filled in one or two seconds and the Ascension was up 41-60% of every fight from the start of
    // Hardmode, while its +20% -- added to every other summon bonus -- thinned to +17% after the Moon
    // Lord. Played well on a marked boss it gave +24/+56/+61/+56/+59% from the Wall to after the Moon
    // Lord; the siblings give about +15/+25/+40/+60/+100%. Now the bar takes 20 s of a full army (10
    // on the marked foe), the Ascension MULTIPLIES summon damage (x1.2, x1.3 from the Moon Lord), the
    // echo is 20% of the hit (40% from the Moon Lord) and the key rests 15/12/10 s by tier:
    // +17/+44/+52/+51/+98%.
    public static class AscensionRules
    {
        // MechanicTier's steps, mirrored (this file cannot read the world; the test pins them).
        public const int TierOne = 1;     // the Awakening (the Wall of Flesh)
        public const int TierTwo = 2;     // Plantera
        public const int TierThree = 3;   // the Moon Lord

        // --- THE ARMY ----------------------------------------------------------------------------
        public const int PromotionSlots = 1;       // the subclass's own extra slot (it was +2)

        // --- COMMAND -----------------------------------------------------------------------------
        public const float MaxCommand = 100f;
        public const float FullArmySeconds = 20f;  // a full army, fighting, fills it in this long (10 before step 6)
        public const int FightingTicks = 60;       // a summon hit within this long = "fighting"
        public const float MarkedMult = 2f;        // ...on the foe you marked, twice as fast
        public const int CalmDelayTicks = 180;     // three seconds without a hit...
        public const float CalmDrainPerTick = MaxCommand / (60f * 20f); // ...then it empties in 20 s

        // --- THE ASCENSION -----------------------------------------------------------------------
        public const int AscensionTicks = 360;           // 6 s (I)
        public const int DeepenedAscensionTicks = 420;   // 7 s (II, Plantera)
        public const int PerfectedAscensionTicks = 480;  // 8 s (III, the Moon Lord)
        public const float DamageBonus = 0.20f;          // the summons hit 20% harder (x1.2, multiplied)
        public const float PerfectedDamageBonus = 0.30f; // ...30% from the Moon Lord (III)
        public const float EchoShare = 0.20f;            // an echo carries 20% of the hit (30% before step 6)
        public const float PerfectedEchoShare = 0.40f;   // ...40% from the Moon Lord (III)
        public const int EchoReach = 400;                // it leaps to a foe within 25 tiles
        public const int EchoCooldownTicks = 10;         // one echo per summon every 10 ticks, at most
        public const float NovaShare = 1f;               // the last burst: a full hit of that summon
        public const int NovaReach = 640;                // at a foe within 40 tiles
        public const int MaxNovas = 12;                  // at most this many bursts
        public const float GrownScale = 1.25f;           // the mod's own summons grow this much
        public const int RestTicks = 900;                // then the key rests 15 s (I; 10 s before step 6)
        public const int DeepenedRestTicks = 720;        // 12 s from Plantera (II)
        public const int PerfectedRestTicks = 600;       // 10 s from the Moon Lord (III)

        // --- THE FUSION BRANCH (step 2): the numbers its cards quote ---------------------------------
        // Each node gives any Summoner a plain bonus (EterniaStatsPlayer) and the Advanced Summoner
        // one turn of the bar or the Ascension (AdvancedSummonerPlayer.ApplyBranch reads them by name).
        public const float RallyingCryRate = 1.15f;            // 1  Command fills 15% faster
        public const float HeraldsMarkMult = 2.5f;             // 2  the marked foe x2.5, not x2
        public const int BranchSlot = 1;                       // 3, 8, 13, 18: +1 slot each
        public const float JudgmentBonus = 0.10f;              // 4  the marked foe takes 10% more in the Ascension
        public const int BrightHaloTicks = 60;                 // 5  the Ascension lasts 1 s longer
        public const float DeepEchoExtra = 0.10f;              // 6  an echo carries 10% more of the hit
        public const int FarEchoReach = 640;                   // 7  an echo leaps 40 tiles, not 25
        public const int ShortVigilCutTicks = 180;             // 9  the key rests 3 s less
        public const float ExaltationExtra = 0.10f;            // 10 the Ascension's summons hit 10% harder still
        public const int FadingGloryTicks = 180;               // 11 3 s after the Ascension...
        public const float FadingGloryBonus = 0.10f;           //    ...still +10%
        public const int EndlessChorusCooldownTicks = 5;       // 17 a summon echoes twice as often
        public const float FirstLightShare = 0.5f;             // 19 the Last Light before the Moon Lord, at half

        // KEYSTONE - ETERNAL HOST: every foe the summons kill in the Ascension prolongs it half a
        // second, three seconds more at most; when it ends Command is left at a quarter.
        public const int EternalHostKillTicks = 30;
        public const int EternalHostMaxTicks = 180;
        public const float EternalHostCommand = 25f;

        // THE ACCESSORIES (step 4): the Warlord's Banner (and the Covenant of the Host that carries it)
        // cuts the key's rest by two seconds; the rest never drops under three (RestFor).
        public const int BannerRestCutTicks = 120;
        public const int MinRestTicks = 180;

        // How much a tick of fighting fills: a full army (every slot filled) fills the bar in
        // FullArmySeconds; a half-filled one in twice that; the marked foe doubles it; gear and
        // nodes multiply it. Nothing fills while the army is not fighting.
        public static float FillPerTick(float slotsUsed, float maxSlots, bool fighting, bool marked, float rateMult) =>
            FillPerTick(slotsUsed, maxSlots, fighting, marked, rateMult, MarkedMult);

        // ...with the marked foe's own multiplier (Herald's Mark x2.5; the Herald set raises it).
        public static float FillPerTick(float slotsUsed, float maxSlots, bool fighting, bool marked, float rateMult, float markedMult)
        {
            if (!fighting || slotsUsed <= 0f)
            {
                return 0f;
            }

            float army = maxSlots <= 0f ? 1f : Math.Clamp(slotsUsed / maxSlots, 0f, 1f);
            float perTick = MaxCommand / (60f * FullArmySeconds) * army * Math.Max(0f, rateMult);

            return marked ? perTick * Math.Max(1f, markedMult) : perTick;
        }

        public static bool Ready(float command) => command >= MaxCommand;

        public static int DurationFor(int tier) =>
            tier >= TierThree ? PerfectedAscensionTicks : tier >= TierTwo ? DeepenedAscensionTicks : AscensionTicks;

        // How many foes an echo leaps to: one, two from Plantera (Choir of Echoes: one more).
        public static int EchoTargetsFor(int tier) => tier >= TierTwo ? 2 : 1;

        public static int EchoTargetsFor(int tier, bool choir) => EchoTargetsFor(tier) + (choir ? 1 : 0);

        // The most foes an echo can ever leap to (the search keeps this many).
        public const int MaxEchoTargets = 3;

        // The echoes a hit throws when it finds `others` foes near the one it struck: one per foe
        // found, up to the tier's count, and one at the struck foe itself when it stands alone -- so a
        // lone boss takes one echo a hit at every tier, and a crowd takes more.
        public static int EchoesFor(int tier, int others) => EchoesFor(tier, others, false);

        public static int EchoesFor(int tier, int others, bool choir) =>
            others <= 0 ? 1 : Math.Min(others, Math.Min(MaxEchoTargets, EchoTargetsFor(tier, choir)));

        // The echo's share of the hit: 20%, 40% from the Moon Lord.
        public static float EchoShareFor(int tier) => tier >= TierThree ? PerfectedEchoShare : EchoShare;

        public static int EchoDamage(int sourceDamage, int tier, float extraShare) =>
            Math.Max(1, (int)Math.Round(sourceDamage * (EchoShareFor(tier) + extraShare)));

        // Deep Echo's 10% more (the gear adds on top, EchoDamage's extraShare).
        public static float EchoBaseExtra(bool deepEcho) => deepEcho ? DeepEchoExtra : 0f;

        public static int EchoReachFor(bool farEcho) => farEcho ? FarEchoReach : EchoReach;

        public static int EchoCooldownFor(bool endlessChorus) => endlessChorus ? EndlessChorusCooldownTicks : EchoCooldownTicks;

        // How much harder the Ascension's summons hit -- a MULTIPLIER on summon damage (it was added
        // to the other bonuses, and thinned as they grew): 20%, 30% from the Moon Lord, Exaltation 10%
        // more (the Covenant of the Host adds its own on top, AdvancedSummonerPlayer).
        public static float AscensionBonusFor(int tier, bool exaltation) =>
            (tier >= TierThree ? PerfectedDamageBonus : DamageBonus) + (exaltation ? ExaltationExtra : 0f);

        // The key's rest after the Ascension: 15 s, 12 from Plantera, 10 from the Moon Lord; Short
        // Vigil 3 s less, the gear's cut on top; never under 3 s.
        public static int RestFor(int tier, bool shortVigil) =>
            (tier >= TierThree ? PerfectedRestTicks : tier >= TierTwo ? DeepenedRestTicks : RestTicks)
            - (shortVigil ? ShortVigilCutTicks : 0);

        public static int RestFor(int tier, bool shortVigil, int cutTicks) =>
            Math.Max(MinRestTicks, RestFor(tier, shortVigil) - Math.Max(0, cutTicks));

        // From the Moon Lord, as the Ascension ends every summon bursts upon the nearest foe (First
        // Light: at every tier, at half strength before the Moon Lord).
        public static bool NovaAtEnd(int tier) => tier >= TierThree;

        public static bool NovaAtEnd(int tier, bool firstLight) => firstLight || NovaAtEnd(tier);

        public static float NovaShareFor(int tier, bool firstLight) =>
            NovaAtEnd(tier) ? NovaShare : firstLight ? NovaShare * FirstLightShare : 0f;

        public static int NovaDamage(int summonDamage) => NovaDamage(summonDamage, NovaShare);

        public static int NovaDamage(int summonDamage, float share) => Math.Max(1, (int)Math.Round(summonDamage * share));

        // ETERNAL HOST: what a kill adds to the Ascension, given what the kills already added.
        public static int HostExtension(int alreadyAdded) =>
            Math.Max(0, Math.Min(EternalHostKillTicks, EternalHostMaxTicks - alreadyAdded));
    }
}
