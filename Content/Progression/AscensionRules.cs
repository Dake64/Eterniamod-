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
        public const float FullArmySeconds = 10f;  // a full army, fighting, fills it in this long
        public const int FightingTicks = 60;       // a summon hit within this long = "fighting"
        public const float MarkedMult = 2f;        // ...on the foe you marked, twice as fast
        public const int CalmDelayTicks = 180;     // three seconds without a hit...
        public const float CalmDrainPerTick = MaxCommand / (60f * 20f); // ...then it empties in 20 s

        // --- THE ASCENSION -----------------------------------------------------------------------
        public const int AscensionTicks = 360;           // 6 s (I)
        public const int DeepenedAscensionTicks = 420;   // 7 s (II, Plantera)
        public const int PerfectedAscensionTicks = 480;  // 8 s (III, the Moon Lord)
        public const float DamageBonus = 0.20f;          // the summons hit 20% harder
        public const float EchoShare = 0.30f;            // an echo carries 30% of the hit
        public const int EchoReach = 400;                // it leaps to a foe within 25 tiles
        public const int EchoCooldownTicks = 10;         // one echo per summon every 10 ticks, at most
        public const float NovaShare = 1f;               // the last burst: a full hit of that summon
        public const int NovaReach = 640;                // at a foe within 40 tiles
        public const int MaxNovas = 12;                  // at most this many bursts
        public const float GrownScale = 1.25f;           // the mod's own summons grow this much
        public const int RestTicks = 600;                // then the key rests 10 s

        // How much a tick of fighting fills: a full army (every slot filled) fills the bar in
        // FullArmySeconds; a half-filled one in twice that; the marked foe doubles it; gear and
        // nodes multiply it. Nothing fills while the army is not fighting.
        public static float FillPerTick(float slotsUsed, float maxSlots, bool fighting, bool marked, float rateMult)
        {
            if (!fighting || slotsUsed <= 0f)
            {
                return 0f;
            }

            float army = maxSlots <= 0f ? 1f : Math.Clamp(slotsUsed / maxSlots, 0f, 1f);
            float perTick = MaxCommand / (60f * FullArmySeconds) * army * Math.Max(0f, rateMult);

            return marked ? perTick * MarkedMult : perTick;
        }

        public static bool Ready(float command) => command >= MaxCommand;

        public static int DurationFor(int tier) =>
            tier >= TierThree ? PerfectedAscensionTicks : tier >= TierTwo ? DeepenedAscensionTicks : AscensionTicks;

        // How many foes an echo leaps to: one, two from Plantera.
        public static int EchoTargetsFor(int tier) => tier >= TierTwo ? 2 : 1;

        // The echoes a hit throws when it finds `others` foes near the one it struck: one per foe
        // found, up to the tier's count, and one at the struck foe itself when it stands alone -- so a
        // lone boss takes one echo a hit at every tier, and a crowd takes more.
        public static int EchoesFor(int tier, int others) => others <= 0 ? 1 : Math.Min(others, EchoTargetsFor(tier));

        public static int EchoDamage(int sourceDamage, float extraShare) =>
            Math.Max(1, (int)Math.Round(sourceDamage * (EchoShare + extraShare)));

        // From the Moon Lord, as the Ascension ends every summon bursts upon the nearest foe.
        public static bool NovaAtEnd(int tier) => tier >= TierThree;

        public static int NovaDamage(int summonDamage) => Math.Max(1, (int)Math.Round(summonDamage * NovaShare));
    }
}
