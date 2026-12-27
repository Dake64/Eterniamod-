using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.NPCs.Mythic;
using Eternia.Content.Projectiles.Mythic;

namespace Eternia.Content.Taming
{
    // Every creature that can be tamed (D-053, docs/beast-tamer-taming.md section 3). Before the
    // Wall: fifteen animals and enemies, one or two per biome, that any Summoner can tame. In
    // hardmode (step 5), only the Beast Tamer: three of vanilla's that already look mythic
    // (Unicorn, Pigron, Basilisk) and the mod's five mythic creatures (Content/NPCs/Mythic).
    // Each stage has its ceiling (MaxLevel): 10 before the Wall, 15 early hardmode, 20 after the
    // mechanical bosses, 25 after Plantera, 30 after the Moon Lord.
    //
    // The animation rows were read off the vanilla 1.4.4.9 sheets (decoded with tools/xnbdump):
    // bats flap on frames 0-3 (frame 4 is the hanging one), the Vulture flies on 1-5 (0 is
    // perched), the Wall Creeper walks on 0-4. Damage is per creature before quality and level;
    // per slot it sits at 0.85x-1x the vanilla summon of its stage, the Advanced Summoner's peers
    // (step 8, tests/BeastDpsSourceSmokeTest.ps1): the surface the Finch Staff, the caverns and the
    // biomes the Flinx Staff, the Underworld the Vampire Frog Staff, early hardmode the Spider
    // Staff, the mechanical bosses the Pirate Staff, Plantera the Raven Staff, the Moon Lord 1.2x
    // the Raven. Quality and level add up to +15% each on top.
    // The INDEX of a species travels in a minion's ai[0]: only ever append, never reorder.
    // The list is built on first use, once the game knows the mod's own NPC and shot types.
    public static class TameSpeciesRegistry
    {
        private static TameSpecies[] all;

        public static TameSpecies[] All => all ??= Build();

        private static TameSpecies[] Build() => new[]
        {
            // --- The surface ---
            new TameSpecies
            {
                Id = "Slime", DisplayName = "Slime", AuraColor = new Color(120, 200, 255),
                SourceNPCs = new int[] { NPCID.BlueSlime },
                Family = TameFamily.Walker, Diet = TameDiet.Plants, Slots = 0.5f,
                BaseDamage = 4, Knockback = 3f, FoodNeeded = 2, Speed = 4.5f, Hops = true,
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
                BaseDamage = 4, FoodNeeded = 2, Speed = 8f, Inertia = 16f,
                AnimStart = 0, AnimFrames = 2, AnimTicks = 8, Rotation = TameRotation.Velocity
            },

            // --- The caves ---
            new TameSpecies
            {
                Id = "CaveBat", DisplayName = "Cave Bat", AuraColor = new Color(190, 150, 255),
                SourceNPCs = new int[] { NPCID.CaveBat },
                Family = TameFamily.Flyer, Diet = TameDiet.Insects, Slots = 0.5f,
                BaseDamage = 4, Knockback = 1f, FoodNeeded = 2, Speed = 11f, Inertia = 10f,
                AnimStart = 0, AnimFrames = 4, AnimTicks = 4, Rotation = TameRotation.Tilt
            },
            new TameSpecies
            {
                Id = "WallCreeper", DisplayName = "Wall Creeper", AuraColor = new Color(150, 220, 80),
                SourceNPCs = new int[] { NPCID.WallCreeper, NPCID.WallCreeperWall },
                LookOverride = NPCID.WallCreeper,
                Family = TameFamily.Walker, Diet = TameDiet.Insects, Slots = 1f,
                BaseDamage = 15, FoodNeeded = 3, Speed = 6f,
                AnimStart = 0, AnimFrames = 5, AnimTicks = 5, IdleFrame = 0,
                HitBuff = BuffID.Poisoned, HitBuffTicks = 180
            },

            // --- The desert ---
            new TameSpecies
            {
                Id = "AntlionCharger", DisplayName = "Antlion Charger", AuraColor = new Color(240, 200, 90),
                SourceNPCs = new int[] { NPCID.WalkingAntlion },
                Family = TameFamily.Walker, Diet = TameDiet.Insects, Slots = 1f,
                BaseDamage = 15, Knockback = 4f, FoodNeeded = 3, Speed = 7f,
                AnimStart = 0, AnimFrames = 6, AnimTicks = 4, IdleFrame = 0
            },
            new TameSpecies
            {
                Id = "Vulture", DisplayName = "Vulture", AuraColor = new Color(235, 170, 90),
                SourceNPCs = new int[] { NPCID.Vulture },
                Family = TameFamily.Flyer, Diet = TameDiet.Meat, Slots = 1f,
                BaseDamage = 9, FoodNeeded = 3, Speed = 9f, Inertia = 14f,
                AnimStart = 1, AnimFrames = 5, AnimTicks = 6, Rotation = TameRotation.Tilt
            },

            // --- The snow ---
            new TameSpecies
            {
                Id = "SnowFlinx", DisplayName = "Snow Flinx", AuraColor = new Color(210, 240, 255),
                SourceNPCs = new int[] { NPCID.SnowFlinx },
                Family = TameFamily.Walker, Diet = TameDiet.Plants, Slots = 0.5f,
                BaseDamage = 7, Knockback = 3f, FoodNeeded = 2, Speed = 5f,
                AnimStart = 0, AnimFrames = 12, AnimTicks = 3, IdleFrame = 0
            },
            new TameSpecies
            {
                Id = "IceBat", DisplayName = "Ice Bat", AuraColor = new Color(120, 210, 255),
                SourceNPCs = new int[] { NPCID.IceBat },
                Family = TameFamily.Flyer, Diet = TameDiet.Insects, Slots = 0.5f,
                BaseDamage = 7, Knockback = 1f, FoodNeeded = 2, Speed = 10f, Inertia = 10f,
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
                BaseDamage = 21, FoodNeeded = 3, Speed = 8f, Inertia = 14f,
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
                BaseDamage = 30, Knockback = 5f, FoodNeeded = 4, Speed = 11f, Inertia = 16f,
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
                BaseDamage = 15, FoodNeeded = 3, Speed = 8f, Inertia = 15f,
                AnimStart = 0, AnimFrames = 2, AnimTicks = 8, Rotation = TameRotation.VelocityDown
            },
            new TameSpecies
            {
                Id = "Crimera", DisplayName = "Crimera", AuraColor = new Color(255, 70, 85),
                SourceNPCs = new int[] { NPCID.Crimera },
                Family = TameFamily.Flyer, Diet = TameDiet.Meat, Slots = 1f,
                BaseDamage = 15, FoodNeeded = 3, Speed = 8f, Inertia = 15f,
                AnimStart = 0, AnimFrames = 2, AnimTicks = 8, Rotation = TameRotation.VelocityDown
            },

            // --- The Underworld ---
            new TameSpecies
            {
                Id = "Hellbat", DisplayName = "Hellbat", AuraColor = new Color(255, 125, 30),
                SourceNPCs = new int[] { NPCID.Hellbat },
                Family = TameFamily.Flyer, Diet = TameDiet.Insects, Slots = 0.5f,
                BaseDamage = 10, Knockback = 1f, FoodNeeded = 2, Speed = 11f, Inertia = 10f,
                AnimStart = 0, AnimFrames = 4, AnimTicks = 4, Rotation = TameRotation.Tilt,
                HitBuff = BuffID.OnFire, HitBuffTicks = 180
            },

            // ================= HARDMODE: the Beast Tamer's alone (step 5) =================
            // Vanilla's sheets, read off 1.4.4.9: the Unicorn stands on frame 0, trots on 1-8 and
            // gallops on 9-15; the Pigron flaps and snaps on 0-13; the Basilisk walks on 0-7.

            // --- Early hardmode ---
            new TameSpecies
            {
                Id = "Unicorn", DisplayName = "Unicorn", AuraColor = new Color(255, 140, 220),
                SourceNPCs = new int[] { NPCID.Unicorn }, TamerOnly = true, MaxLevel = 15,
                Family = TameFamily.Walker, Diet = TameDiet.Plants, Slots = 1f,
                BaseDamage = 32, Knockback = 6f, FoodNeeded = 4, Speed = 9f,
                AnimStart = 9, AnimFrames = 7, AnimTicks = 4, IdleFrame = 0, AirFrame = 10
            },
            new TameSpecies
            {
                Id = "Pigron", DisplayName = "Pigron", AuraColor = new Color(200, 120, 255),
                SourceNPCs = new int[] { NPCID.PigronCorruption, NPCID.PigronCrimson, NPCID.PigronHallow },
                TamerOnly = true, MaxLevel = 15,
                Family = TameFamily.Flyer, Diet = TameDiet.Meat, Slots = 1f,
                BaseDamage = 31, Knockback = 3f, FoodNeeded = 4, Speed = 10f, Inertia = 14f,
                AnimStart = 0, AnimFrames = 14, AnimTicks = 4, Rotation = TameRotation.Tilt
            },
            new TameSpecies
            {
                Id = "Basilisk", DisplayName = "Basilisk", AuraColor = new Color(235, 195, 100),
                SourceNPCs = new int[] { NPCID.DesertBeast }, TamerOnly = true, MaxLevel = 15,
                Family = TameFamily.Walker, Diet = TameDiet.Meat, Slots = 1f,
                BaseDamage = 33, Knockback = 5f, FoodNeeded = 4, Speed = 7f,
                AnimStart = 0, AnimFrames = 8, AnimTicks = 4, IdleFrame = 0
            },

            // The mod's mythic creatures: four frames to move, four more for the PRIMAL look.
            new TameSpecies
            {
                Id = "Griffin", DisplayName = "Griffin", AuraColor = new Color(255, 210, 90),
                SourceNPCs = new int[] { ModContent.NPCType<Griffin>() }, TamerOnly = true, MaxLevel = 15,
                Family = TameFamily.Flyer, Diet = TameDiet.GriffinDelicacy, Slots = 2f,
                BaseDamage = 63, Knockback = 4f, FoodNeeded = 4, Speed = 12f, Inertia = 12f,
                AnimStart = 0, AnimFrames = BeastSheet.MoveFrames, AnimTicks = 5, Rotation = TameRotation.Tilt,
                Skyfall = true, Small = BeastSheets.GriffinTamed, Wild = BeastSheets.Griffin
            },

            // --- After the mechanical bosses ---
            new TameSpecies
            {
                Id = "Manticore", DisplayName = "Manticore", AuraColor = new Color(255, 110, 60),
                SourceNPCs = new int[] { ModContent.NPCType<Manticore>() }, TamerOnly = true, MaxLevel = 20,
                Family = TameFamily.Walker, Diet = TameDiet.ManticoreDelicacy, Slots = 2f,
                BaseDamage = 68, Knockback = 5f, FoodNeeded = 5, Speed = 8f,
                AnimStart = 0, AnimFrames = BeastSheet.MoveFrames, AnimTicks = 6, IdleFrame = 0,
                HitBuff = BuffID.Poisoned, HitBuffTicks = 300,
                Shot = ModContent.ProjectileType<ManticoreSpike>(), ShotTicks = 70, ShotSpeed = 13f,
                PrimalShots = 5, PrimalSpread = 0.6f, PrimalShotTicks = 40, Small = BeastSheets.ManticoreTamed, Wild = BeastSheets.Manticore
            },
            new TameSpecies
            {
                Id = "Phoenix", DisplayName = "Phoenix", AuraColor = new Color(255, 140, 40),
                SourceNPCs = new int[] { ModContent.NPCType<Phoenix>() }, TamerOnly = true, MaxLevel = 20,
                Family = TameFamily.Flyer, Diet = TameDiet.PhoenixDelicacy, Slots = 2f,
                BaseDamage = 77, Knockback = 3f, FoodNeeded = 5, Speed = 11f, Inertia = 13f,
                AnimStart = 0, AnimFrames = BeastSheet.MoveFrames, AnimTicks = 5, Rotation = TameRotation.Tilt,
                HitBuff = BuffID.OnFire3, HitBuffTicks = 240, Reborn = true,
                Shot = ModContent.ProjectileType<PhoenixFlame>(), ShotTicks = 0, ShotSpeed = 9f,
                PrimalShots = 8, PrimalSpread = MathHelper.TwoPi, PrimalShotTicks = 60, Small = BeastSheets.PhoenixTamed, Wild = BeastSheets.Phoenix
            },

            // --- After Plantera ---
            new TameSpecies
            {
                Id = "Hydra", DisplayName = "Hydra", AuraColor = new Color(110, 235, 120),
                SourceNPCs = new int[] { ModContent.NPCType<Hydra>() }, TamerOnly = true, MaxLevel = 25,
                Family = TameFamily.Walker, Diet = TameDiet.HydraDelicacy, Slots = 3f,
                BaseDamage = 245, Knockback = 6f, FoodNeeded = 6, Speed = 6f,
                AnimStart = 0, AnimFrames = BeastSheet.MoveFrames, AnimTicks = 8, IdleFrame = 0,
                HitBuff = BuffID.Venom, HitBuffTicks = 240,
                Shot = ModContent.ProjectileType<HydraVenom>(), ShotTicks = 50, ShotSpeed = 11f, ShotLift = 2.5f,
                PrimalShots = 3, PrimalSpread = 0.35f, PrimalShotTicks = 30, Small = BeastSheets.HydraTamed, Wild = BeastSheets.Hydra
            },

            // --- After the Moon Lord ---
            new TameSpecies
            {
                Id = "StarDragon", DisplayName = "Star Dragon", AuraColor = new Color(140, 200, 255),
                SourceNPCs = new int[] { ModContent.NPCType<StarDragon>() }, TamerOnly = true, MaxLevel = 30,
                Family = TameFamily.Flyer, Diet = TameDiet.StarDragonDelicacy, Slots = 3f,
                BaseDamage = 300, Knockback = 4f, FoodNeeded = 6, Speed = 13f, Inertia = 14f,
                AnimStart = 0, AnimFrames = BeastSheet.MoveFrames, AnimTicks = 6, Rotation = TameRotation.Tilt,
                Shot = ModContent.ProjectileType<StarBreath>(), ShotTicks = 60, ShotSpeed = 14f,
                PrimalShots = 7, PrimalSpread = 0.5f, PrimalShotTicks = 45, Small = BeastSheets.StarDragonTamed, Wild = BeastSheets.StarDragon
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
