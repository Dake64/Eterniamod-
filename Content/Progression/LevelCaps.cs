using Terraria;

namespace Eternia.Content.Progression
{
    // The level cap of THIS world (LevelCapRules holds the rules): read from vanilla's downed
    // flags, which every client receives, like MechanicTier and the monsters' level floor
    // (EterniaGlobalNPC.WorldLevelOffset). Per world, not per character: in multiplayer the
    // whole party grows with the world it has cleared.
    public static class LevelCaps
    {
        public static int Current()
        {
            return LevelCapRules.For(
                NPC.downedBoss1,
                NPC.downedBoss2,
                NPC.downedBoss3,
                Main.hardMode,
                MechsDown(),
                NPC.downedPlantBoss,
                NPC.downedGolemBoss,
                NPC.downedAncientCultist,
                NPC.downedMoonlord);
        }

        // The next boss that raises the cap ("" once the Moon Lord has fallen).
        public static string NextBreaker(bool shortName = false)
        {
            return LevelCapRules.NextBreaker(
                NPC.downedBoss1,
                NPC.downedBoss2,
                NPC.downedBoss3,
                Main.hardMode,
                MechsDown(),
                NPC.downedPlantBoss,
                NPC.downedGolemBoss,
                NPC.downedAncientCultist,
                NPC.downedMoonlord,
                shortName);
        }

        private static int MechsDown()
        {
            return (NPC.downedMechBoss1 ? 1 : 0)
                + (NPC.downedMechBoss2 ? 1 : 0)
                + (NPC.downedMechBoss3 ? 1 : 0);
        }
    }
}
