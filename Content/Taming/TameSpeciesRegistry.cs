using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria.ID;

namespace Eternia.Content.Taming
{
    // Every creature that can be tamed (D-053, docs/beast-tamer-taming.md section 3). Before the
    // Wall: fifteen animals and enemies, one or two per biome, that any Summoner can tame. The
    // hardmode mythic creatures (Beast Tamer only) are step 5.
    //
    // The animation rows were read off the vanilla 1.4.4.9 sheets (decoded with tools/xnbdump):
    // bats flap on frames 0-3 (frame 4 is the hanging one), the Vulture flies on 1-5 (0 is
    // perched), the Wall Creeper walks on 0-4. Damage is per creature before quality and level;
    // per slot it sits near the vanilla summon of its stage (the balance step fixes it, D-053 s8).
    // The INDEX of a species travels in a minion's ai[0]: only ever append, never reorder.
    public static class TameSpeciesRegistry
    {
        public static readonly TameSpecies[] All =
        {
            // --- The surface ---
            new TameSpecies
            {
                Id = "Slime", DisplayName = "Slime", AuraColor = new Color(120, 200, 255),
                SourceNPCs = new int[] { NPCID.BlueSlime },
                Family = TameFamily.Walker, Diet = TameDiet.Plants, Slots = 0.5f,
                BaseDamage = 5, Knockback = 3f, FoodNeeded = 2, Speed = 4.5f, Hops = true,
                AnimStart = 0, AnimFrames = 2, AnimTicks = 10, IdleFrame = 0, AirFrame = 1,
                Translucent = true
            },
            new TameSpecies
            {
                Id = "DemonEye", DisplayName = "Demon Eye", AuraColor = new Color(230, 60, 60),
                SourceNPCs = new int[]
                {
                    NPCID.DemonEye, NPCID.CataractEye, NPCID.SleepyEye, NPCID.DialatedEye,
                    NPCID.GreenEye, NPCID.PurpleEye, NPCID.DemonEyeOwl, NPCID.DemonEyeSpaceship
                },
                Family = TameFamily.Flyer, Diet = TameDiet.Meat, Slots = 0.5f,
                BaseDamage = 6, FoodNeeded = 2, Speed = 8f, Inertia = 16f,
                AnimStart = 0, AnimFrames = 2, AnimTicks = 8, Rotation = TameRotation.Velocity
            },

            // --- The caves ---
            new TameSpecies
            {
                Id = "CaveBat", DisplayName = "Cave Bat", AuraColor = new Color(190, 150, 255),
                SourceNPCs = new int[] { NPCID.CaveBat },
                Family = TameFamily.Flyer, Diet = TameDiet.Insects, Slots = 0.5f,
                BaseDamage = 5, Knockback = 1f, FoodNeeded = 2, Speed = 11f, Inertia = 10f,
                AnimStart = 0, AnimFrames = 4, AnimTicks = 4, Rotation = TameRotation.Tilt
            },
            new TameSpecies
            {
                Id = "WallCreeper", DisplayName = "Wall Creeper", AuraColor = new Color(150, 220, 80),
                SourceNPCs = new int[] { NPCID.WallCreeper, NPCID.WallCreeperWall },
                LookOverride = NPCID.WallCreeper,
                Family = TameFamily.Walker, Diet = TameDiet.Insects, Slots = 1f,
                BaseDamage = 10, FoodNeeded = 3, Speed = 6f,
                AnimStart = 0, AnimFrames = 5, AnimTicks = 5, IdleFrame = 0,
                HitBuff = BuffID.Poisoned, HitBuffTicks = 180
            },

            // --- The desert ---
            new TameSpecies
            {
                Id = "AntlionCharger", DisplayName = "Antlion Charger", AuraColor = new Color(240, 200, 90),
                SourceNPCs = new int[] { NPCID.WalkingAntlion },
                Family = TameFamily.Walker, Diet = TameDiet.Insects, Slots = 1f,
                BaseDamage = 11, Knockback = 4f, FoodNeeded = 3, Speed = 7f,
                AnimStart = 0, AnimFrames = 6, AnimTicks = 4, IdleFrame = 0
            },
            new TameSpecies
            {
                Id = "Vulture", DisplayName = "Vulture", AuraColor = new Color(235, 170, 90),
                SourceNPCs = new int[] { NPCID.Vulture },
                Family = TameFamily.Flyer, Diet = TameDiet.Meat, Slots = 1f,
                BaseDamage = 10, FoodNeeded = 3, Speed = 9f, Inertia = 14f,
                AnimStart = 1, AnimFrames = 5, AnimTicks = 6, Rotation = TameRotation.Tilt
            },

            // --- The snow ---
            new TameSpecies
            {
                Id = "SnowFlinx", DisplayName = "Snow Flinx", AuraColor = new Color(210, 240, 255),
                SourceNPCs = new int[] { NPCID.SnowFlinx },
                Family = TameFamily.Walker, Diet = TameDiet.Plants, Slots = 0.5f,
                BaseDamage = 5, Knockback = 3f, FoodNeeded = 2, Speed = 5f,
                AnimStart = 0, AnimFrames = 12, AnimTicks = 3, IdleFrame = 0
            },
            new TameSpecies
            {
                Id = "IceBat", DisplayName = "Ice Bat", AuraColor = new Color(120, 210, 255),
                SourceNPCs = new int[] { NPCID.IceBat },
                Family = TameFamily.Flyer, Diet = TameDiet.Insects, Slots = 0.5f,
                BaseDamage = 6, Knockback = 1f, FoodNeeded = 2, Speed = 10f, Inertia = 10f,
                AnimStart = 0, AnimFrames = 4, AnimTicks = 4, Rotation = TameRotation.Tilt,
                Chills = true
            },

            // --- The jungle ---
            new TameSpecies
            {
                Id = "Hornet", DisplayName = "Hornet", AuraColor = new Color(255, 215, 60),
                SourceNPCs = new int[]
                {
                    NPCID.Hornet, NPCID.HornetFatty, NPCID.HornetHoney, NPCID.HornetLeafy,
                    NPCID.HornetSpikey, NPCID.HornetStingy
                },
                Family = TameFamily.Shooter, Diet = TameDiet.Plants, Slots = 1f,
                BaseDamage = 9, FoodNeeded = 3, Speed = 8f, Inertia = 14f,
                AnimStart = 0, AnimFrames = 3, AnimTicks = 4, Rotation = TameRotation.Tilt,
                HitBuff = BuffID.Poisoned, HitBuffTicks = 240
            },
            new TameSpecies
            {
                Id = "JungleBat", DisplayName = "Jungle Bat", AuraColor = new Color(120, 230, 120),
                SourceNPCs = new int[] { NPCID.JungleBat },
                Family = TameFamily.Flyer, Diet = TameDiet.Insects, Slots = 0.5f,
                BaseDamage = 7, Knockback = 1f, FoodNeeded = 2, Speed = 11f, Inertia = 10f,
                AnimStart = 0, AnimFrames = 4, AnimTicks = 4, Rotation = TameRotation.Tilt
            },

            // --- The ocean ---
            new TameSpecies
            {
                Id = "Shark", DisplayName = "Shark", AuraColor = new Color(90, 160, 255),
                SourceNPCs = new int[] { NPCID.Shark },
                Family = TameFamily.Swimmer, Diet = TameDiet.Fish, Slots = 2f,
                BaseDamage = 22, Knockback = 5f, FoodNeeded = 4, Speed = 11f, Inertia = 16f,
                AnimStart = 0, AnimFrames = 4, AnimTicks = 8, Rotation = TameRotation.Tilt
            },
            new TameSpecies
            {
                Id = "Crab", DisplayName = "Crab", AuraColor = new Color(255, 120, 85),
                SourceNPCs = new int[] { NPCID.Crab },
                Family = TameFamily.Walker, Diet = TameDiet.Fish, Slots = 1f,
                BaseDamage = 9, Knockback = 4f, FoodNeeded = 3, Speed = 5f,
                AnimStart = 0, AnimFrames = 8, AnimTicks = 4, IdleFrame = 0
            },

            // --- The evil biomes ---
            new TameSpecies
            {
                Id = "EaterOfSouls", DisplayName = "Eater of Souls", AuraColor = new Color(175, 115, 255),
                SourceNPCs = new int[] { NPCID.EaterofSouls },
                Family = TameFamily.Flyer, Diet = TameDiet.Meat, Slots = 1f,
                BaseDamage = 12, FoodNeeded = 3, Speed = 8f, Inertia = 15f,
                AnimStart = 0, AnimFrames = 2, AnimTicks = 8, Rotation = TameRotation.VelocityDown
            },
            new TameSpecies
            {
                Id = "Crimera", DisplayName = "Crimera", AuraColor = new Color(255, 70, 85),
                SourceNPCs = new int[] { NPCID.Crimera },
                Family = TameFamily.Flyer, Diet = TameDiet.Meat, Slots = 1f,
                BaseDamage = 12, FoodNeeded = 3, Speed = 8f, Inertia = 15f,
                AnimStart = 0, AnimFrames = 2, AnimTicks = 8, Rotation = TameRotation.VelocityDown
            },

            // --- The Underworld ---
            new TameSpecies
            {
                Id = "Hellbat", DisplayName = "Hellbat", AuraColor = new Color(255, 125, 30),
                SourceNPCs = new int[] { NPCID.Hellbat },
                Family = TameFamily.Flyer, Diet = TameDiet.Insects, Slots = 0.5f,
                BaseDamage = 9, Knockback = 1f, FoodNeeded = 2, Speed = 11f, Inertia = 10f,
                AnimStart = 0, AnimFrames = 4, AnimTicks = 4, Rotation = TameRotation.Tilt,
                HitBuff = BuffID.OnFire, HitBuffTicks = 180
            }
        };

        private static Dictionary<int, int> byType;

        // The species a wild NPC type can be tamed as, or null.
        public static TameSpecies ByType(int npcType)
        {
            int index = IndexOfType(npcType);

            return index < 0 ? null : All[index];
        }

        public static int IndexOfType(int npcType)
        {
            if (byType == null)
            {
                var map = new Dictionary<int, int>();

                for (int i = 0; i < All.Length; i++)
                {
                    foreach (int source in All[i].SourceNPCs)
                    {
                        map[source] = i;
                    }
                }

                byType = map;
            }

            return byType.TryGetValue(npcType, out int found) ? found : -1;
        }

        public static int IndexOf(string id)
        {
            for (int i = 0; i < All.Length; i++)
            {
                if (All[i].Id == id)
                {
                    return i;
                }
            }

            return -1;
        }

        public static TameSpecies Get(int index) =>
            index >= 0 && index < All.Length ? All[index] : null;
    }
}
