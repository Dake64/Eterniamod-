namespace Eternia.Content.Progression
{
    // THE LEVEL CAPS -- the rules alone, with no Terraria types, so the test
    // (tests/LevelCapsSourceSmokeTest.ps1) compiles and runs them as they are. LevelCaps reads
    // the world's flags and asks here.
    //
    // 2026-10-06. goober in #suggestions: "It would be cool if there were level caps for
    // different progression stages or for killing bosses for the first time." The owner chose
    // "Planearlo, sin ajustes" (fixed caps, no config option), then "haz lo mas recomendado",
    // and then the shape of it: "quiero que cada vez que mates a un boss de la lista o sea solo
    // el primero del mundo te quite tu level cap ... pero quiero que sea balanceado".
    //
    // So every boss of THE LIST -- the Boss Codex's, in its order -- raises the cap the first time
    // it falls in the world, each by its own step. A new world starts at 10, and the steps add up
    // to exactly MaxLevel once every boss on the list has fallen. Balanced how:
    //
    //   * The main road keeps the stage bands: the Eye, the Eater or the Brain and Skeletron make
    //     20 before the Wall -- the Awakening's level -- and with the Wall, the three mechanical
    //     bosses, Plantera, Golem and the Cultist, 65 before the Moon Lord.
    //   * The optional bosses add a bonus (+2 before the Wall, +3 or +4 after it): fighting them
    //     is worth it, skipping them costs a little, never a stage.
    //   * Small steps early, where a level is cheap (level 12 is 17 000 EXP, level 60 a million):
    //     +10 for the first boss would let a grinder reach the Awakening after King Slime.
    //
    //   King Slime +2 | the Eye of Cthulhu +3 | the Eater or the Brain +3 | the Queen Bee +2 |
    //   Skeletron +4 | Deerclops +2 | Prototype-01 +2            -> 20 on the road, 28 with all
    //   the Wall of Flesh +10 | the Queen Slime +3 | Prototype-02 +3 | the Twins, the Destroyer,
    //   Skeletron Prime +5 each | Plantera +10 | Golem +5 | Duke Fishron +4 | the Empress +4 |
    //   the Lunatic Cultist +5                                   -> 65 on the road, 87 with all
    //   the Moon Lord +13                                        -> 78 on the road, 100 with all
    //
    // Why caps at all: EXP is the foes' life (EterniaGlobalNPC.OnKill), so Expert and Master Mode
    // -- and farming -- carried a soul far past its stage, and with it the stat and passive points
    // every balance pass assumes. With the caps every boss is fought inside a known band.
    public static class LevelCapRules
    {
        public const int StartCap = 10;

        public const int MaxLevel = 100;

        // THE AWAKENING waits for this level as well as the Wall (SubclassPlayer). It is the main
        // road's cap before the Wall, and its 19 passive points are exactly the eight hand-written
        // nodes at the head of every branch (1 1 2 2 3 3 3 4): a path truly chosen. Until
        // 2026-10-06 any affinity at all promoted you the moment the world turned -- a new
        // character joining a hardmode world was promoted by its first point.
        public const int PromotionLevel = 20;

        // EXP past the cap is KEPT, never lost (EterniaLevelPlayer); this only stops an int from
        // wrapping after an endless grind.
        public const int MaxStoredExp = 1_000_000_000;

        public readonly struct Boss
        {
            public readonly string Name;
            public readonly string ShortName;
            public readonly int Step;
            public readonly bool MainRoad;

            public Boss(string name, string shortName, int step, bool mainRoad)
            {
                Name = name;
                ShortName = shortName;
                Step = step;
                MainRoad = mainRoad;
            }
        }

        // THE LIST, in the Boss Codex's order (bit i of a defeated mask = Bosses[i]; LevelCaps
        // builds the mask from the world's flags in this same order).
        public static readonly Boss[] Bosses =
        {
            new Boss("King Slime", "King Slime", 2, false),
            new Boss("the Eye of Cthulhu", "Eye of Cthulhu", 3, true),
            new Boss("the Eater of Worlds or the Brain of Cthulhu", "Eater/Brain", 3, true),
            new Boss("the Queen Bee", "Queen Bee", 2, false),
            new Boss("Skeletron", "Skeletron", 4, true),
            new Boss("Deerclops", "Deerclops", 2, false),
            new Boss("Prototype-01", "Prototype-01", 2, false),
            new Boss("the Wall of Flesh", "Wall of Flesh", 10, true),
            new Boss("the Queen Slime", "Queen Slime", 3, false),
            new Boss("Prototype-02", "Prototype-02", 3, false),
            new Boss("the Twins", "the Twins", 5, true),
            new Boss("the Destroyer", "the Destroyer", 5, true),
            new Boss("Skeletron Prime", "Skeletron Prime", 5, true),
            new Boss("Plantera", "Plantera", 10, true),
            new Boss("Golem", "Golem", 5, true),
            new Boss("Duke Fishron", "Duke Fishron", 4, false),
            new Boss("the Empress of Light", "the Empress", 4, false),
            new Boss("the Lunatic Cultist", "the Cultist", 5, true),
            new Boss("the Moon Lord", "Moon Lord", 13, true),
        };

        // The cap for the bosses a world has beaten: the start plus the step of each.
        public static int For(int defeatedMask)
        {
            int cap = StartCap;

            for (int i = 0; i < Bosses.Length; i++)
            {
                if ((defeatedMask >> i & 1) != 0)
                {
                    cap += Bosses[i].Step;
                }
            }

            return System.Math.Min(cap, MaxLevel);
        }

        // The first boss of the list the world has not beaten -- the full name for the Eternal,
        // the short one for the EXP bar -- or "" once every one has fallen. In the Codex's order,
        // so it is the earliest (and usually the easiest) way up.
        public static string NextBreaker(int defeatedMask, bool shortName = false)
        {
            for (int i = 0; i < Bosses.Length; i++)
            {
                if ((defeatedMask >> i & 1) == 0)
                {
                    return shortName ? Bosses[i].ShortName : Bosses[i].Name;
                }
            }

            return "";
        }
    }
}
