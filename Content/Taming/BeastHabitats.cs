using System.Collections.Generic;

using Microsoft.Xna.Framework;

namespace Eternia.Content.Taming
{
    // The home of every tameable creature (D-103). The places are the game's own: vanilla's creatures as its Bestiary files
    // them (BestiaryDatabaseNPCsPopulator, 1.4.4.9: a Pigron only in ice caves the Corruption, the Crimson or the Hallow has
    // reached), the mod's as their SpawnChance says. The words are in en-US.hjson, BeastGuide.Habitat.<Id>.
    public static class BeastHabitats
    {
        private static readonly Color Night = new Color(92, 92, 168);

        private static readonly Dictionary<string, BeastHabitat> homes = new Dictionary<string, BeastHabitat>
        {
            ["Slime"] = new BeastHabitat(0, false),
            ["DemonEye"] = new BeastHabitat(0, true, Night),
            ["CaveBat"] = new BeastHabitat(31, true),
            ["WallCreeper"] = new BeastHabitat(17, false),
            ["AntlionCharger"] = new BeastHabitat(39, false),
            ["Vulture"] = new BeastHabitat(9, true),
            ["SnowFlinx"] = new BeastHabitat(3, false),
            ["IceBat"] = new BeastHabitat(3, true),
            ["Hornet"] = new BeastHabitat(12, true),
            ["JungleBat"] = new BeastHabitat(8, true),
            ["Shark"] = new BeastHabitat(10, true),
            ["Crab"] = new BeastHabitat(10, false),
            ["EaterOfSouls"] = new BeastHabitat(5, true),
            ["Crimera"] = new BeastHabitat(6, true),
            ["Hellbat"] = new BeastHabitat(2, true),
            ["Unicorn"] = new BeastHabitat(7, false),
            ["Pigron"] = new BeastHabitat(33, true),
            ["Basilisk"] = new BeastHabitat(39, false),
            ["Griffin"] = new BeastHabitat(32, true),
            ["Manticore"] = new BeastHabitat(9, false, new Color(255, 214, 180)),
            ["Phoenix"] = new BeastHabitat(2, true),
            ["Hydra"] = new BeastHabitat(12, false),
            ["StarDragon"] = new BeastHabitat(32, true, new Color(96, 104, 190))
        };

        public static BeastHabitat Of(TameSpecies species) =>
            homes.TryGetValue(species.Id, out BeastHabitat home) ? home : new BeastHabitat(0, false);
    }
}
