namespace Eternia.Content.Progression
{
    // THE LEVEL CAPS -- the rules alone, with no Terraria types, so the test
    // (tests/LevelCapsSourceSmokeTest.ps1) compiles and runs them as they are. LevelCaps reads
    // the world's flags and asks here.
    //
    // 2026-10-06. goober in #suggestions: "It would be cool if there were level caps for
    // different progression stages or for killing bosses for the first time." The owner chose
    // "Planearlo, sin ajustes" (fixed caps, no config option), then, on the proposal, "haz lo
    // mas recomendado".
    //
    // A soul grows only as far as its world has gone. The main road's bosses raise the cap the
    // first time they fall in the world, in any order, each by its own step:
    //
    //   start 10, the Eye of Cthulhu +3, the Eater or the Brain +3, Skeletron +4
    //                                                            -> 20 before the Wall
    //   the Wall of Flesh +10, each mechanical boss +5, Plantera +10, Golem +5,
    //   the Lunatic Cultist +5                                   -> 65 before the Moon Lord
    //   the Moon Lord: the last stretch, to MaxLevel
    //
    // The optional bosses (King Slime, the Queen Bee, Deerclops, the Queen Slime, Fishron, the
    // Empress of Light) raise nothing, so nobody has to fight them to grow.
    //
    // Why: EXP is the foes' life (EterniaGlobalNPC.OnKill), so Expert and Master Mode -- and
    // farming -- carried a soul far past its stage, and with it the stat and passive points every
    // balance pass assumes. With the caps every boss is fought inside a known band of levels.
    public static class LevelCapRules
    {
        public const int StartCap = 10;

        public const int EyeStep = 3;
        public const int EvilStep = 3;
        public const int SkeletronStep = 4;
        public const int WallStep = 10;
        public const int MechStep = 5;
        public const int PlanteraStep = 10;
        public const int GolemStep = 5;
        public const int CultistStep = 5;

        public const int MaxLevel = 100;

        // THE AWAKENING waits for this level as well as the Wall (SubclassPlayer). It is the cap
        // before the Wall, and its 19 passive points are exactly the eight hand-written nodes at
        // the head of every branch (1 1 2 2 3 3 3 4): a path truly chosen. Until 2026-10-06 any
        // affinity at all promoted you the moment the world turned -- a new character joining a
        // hardmode world was promoted by its first point.
        public const int PromotionLevel = 20;

        // EXP past the cap is KEPT, never lost (EterniaLevelPlayer); this only stops an int from
        // wrapping after an endless grind.
        public const int MaxStoredExp = 1_000_000_000;

        public static int For(
            bool eye,
            bool evil,
            bool skeletron,
            bool wall,
            int mechs,
            bool plantera,
            bool golem,
            bool cultist,
            bool moonLord)
        {
            if (moonLord)
            {
                return MaxLevel;
            }

            int cap = StartCap;

            if (eye)
            {
                cap += EyeStep;
            }

            if (evil)
            {
                cap += EvilStep;
            }

            if (skeletron)
            {
                cap += SkeletronStep;
            }

            if (wall)
            {
                cap += WallStep;
            }

            cap += MechStep * System.Math.Clamp(mechs, 0, 3);

            if (plantera)
            {
                cap += PlanteraStep;
            }

            if (golem)
            {
                cap += GolemStep;
            }

            if (cultist)
            {
                cap += CultistStep;
            }

            return System.Math.Min(cap, MaxLevel);
        }

        // The next boss down the road that raises the cap -- the full name for the Eternal, the
        // short one for the EXP bar -- or "" once the Moon Lord has fallen.
        public static string NextBreaker(
            bool eye,
            bool evil,
            bool skeletron,
            bool wall,
            int mechs,
            bool plantera,
            bool golem,
            bool cultist,
            bool moonLord,
            bool shortName = false)
        {
            int next = NextStep(eye, evil, skeletron, wall, mechs, plantera, golem, cultist, moonLord);

            return next < 0 ? "" : shortName ? ShortNames[next] : Names[next];
        }

        private static readonly string[] Names =
        {
            "the Eye of Cthulhu",
            "the Eater of Worlds or the Brain of Cthulhu",
            "Skeletron",
            "the Wall of Flesh",
            "a mechanical boss",
            "Plantera",
            "Golem",
            "the Lunatic Cultist",
            "the Moon Lord"
        };

        private static readonly string[] ShortNames =
        {
            "Eye of Cthulhu",
            "Eater/Brain",
            "Skeletron",
            "Wall of Flesh",
            "a mech boss",
            "Plantera",
            "Golem",
            "the Cultist",
            "Moon Lord"
        };

        private static int NextStep(
            bool eye,
            bool evil,
            bool skeletron,
            bool wall,
            int mechs,
            bool plantera,
            bool golem,
            bool cultist,
            bool moonLord)
        {
            if (moonLord)
            {
                return -1;
            }

            if (!eye)
            {
                return 0;
            }

            if (!evil)
            {
                return 1;
            }

            if (!skeletron)
            {
                return 2;
            }

            if (!wall)
            {
                return 3;
            }

            if (mechs < 3)
            {
                return 4;
            }

            if (!plantera)
            {
                return 5;
            }

            if (!golem)
            {
                return 6;
            }

            return !cultist ? 7 : 8;
        }
    }
}
