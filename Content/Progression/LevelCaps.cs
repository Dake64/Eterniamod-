using Terraria;

using Eternia.Content.Systems;

namespace Eternia.Content.Progression
{
    // The level cap of THIS world (LevelCapRules holds the rules and THE LIST): read from the
    // world's downed flags -- vanilla's and the Prototypes' (EterniaDownedBosses) -- which every
    // client receives with the world data, like MechanicTier and the monsters' level floor
    // (EterniaGlobalNPC.WorldLevelOffset). Per world, not per character: in multiplayer the whole
    // party grows with the world it has cleared, and only a boss's FIRST fall in the world counts.
    public static class LevelCaps
    {
        public static int Current()
        {
            return LevelCapRules.For(DefeatedMask());
        }

        // The next boss of the list that raises the cap ("" once every one has fallen).
        public static string NextBreaker(bool shortName = false)
        {
            return LevelCapRules.NextBreaker(DefeatedMask(), shortName);
        }

        // Bit i = LevelCapRules.Bosses[i] has fallen in this world. THE SAME ORDER as the list
        // (the test checks it name by name). Read every frame by the HUD, so no allocation.
        private static readonly System.Func<bool>[] Downed =
        {
            () => NPC.downedSlimeKing,                     // King Slime
            () => NPC.downedBoss1,                         // the Eye of Cthulhu
            () => NPC.downedBoss2,                         // the Eater of Worlds or the Brain of Cthulhu
            () => NPC.downedQueenBee,                      // the Queen Bee
            () => NPC.downedBoss3,                         // Skeletron
            () => NPC.downedDeerclops,                     // Deerclops
            () => EterniaDownedBosses.DownedPrototype01,   // Prototype-01
            () => Main.hardMode,                           // the Wall of Flesh
            () => NPC.downedQueenSlime,                    // the Queen Slime
            () => EterniaDownedBosses.DownedPrototype02,   // Prototype-02
            () => NPC.downedMechBoss2,                     // the Twins
            () => NPC.downedMechBoss1,                     // the Destroyer
            () => NPC.downedMechBoss3,                     // Skeletron Prime
            () => NPC.downedPlantBoss,                     // Plantera
            () => NPC.downedGolemBoss,                     // Golem
            () => NPC.downedFishron,                       // Duke Fishron
            () => NPC.downedEmpressOfLight,                // the Empress of Light
            () => NPC.downedAncientCultist,                // the Lunatic Cultist
            () => NPC.downedMoonlord,                      // the Moon Lord
        };

        public static int DefeatedMask()
        {
            int mask = 0;

            for (int i = 0; i < Downed.Length; i++)
            {
                if (Downed[i]())
                {
                    mask |= 1 << i;
                }
            }

            return mask;
        }
    }
}
