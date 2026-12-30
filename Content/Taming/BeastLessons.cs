using System;
using System.Collections.Generic;

using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Taming;

namespace Eternia.Content.Taming
{
    // THE LESSONS (D-104, 2026-12-30). The owner: "me gustaria que tengas q matar a los animales y llevarle al npc cierto material
    // para que te lo desbloquie para tamear". Before you can tame a creature you hunt a few of its kind and take what they drop to
    // the Beastkeeper, who teaches you: once for each kind, kept with your character (BeastTamingPlayer.Knows).
    //
    // Little is asked, because there are twenty-three: from one hunt (the Hydra, the Star Dragon) to six. The Slime asks nothing,
    // or a new Summoner could tame nothing before building the Beastkeeper a house. Fifteen already dropped something of their
    // own (read off the game's drop table, 1.4.4.9); the other eight have a part made for this (BeastPart), which falls only
    // for a Summoner who still has that lesson to learn, so that nobody else's bag fills with bat wings.
    public static class BeastLessons
    {
        private static Dictionary<string, BeastLesson> lessons;

        private static Dictionary<string, BeastLesson> All => lessons ??= Build();

        // Built on first use, once the game knows the mod's own items.
        private static Dictionary<string, BeastLesson> Build() => new Dictionary<string, BeastLesson>
        {
            ["Slime"] = default,
            ["DemonEye"] = new BeastLesson(ItemID.Lens, 2),
            ["CaveBat"] = new BeastLesson(ModContent.ItemType<CaveBatWing>(), 3, 2),
            ["WallCreeper"] = new BeastLesson(ModContent.ItemType<WallCreeperLeg>(), 2, 2),
            ["AntlionCharger"] = new BeastLesson(ItemID.AntlionMandible, 2),
            ["Vulture"] = new BeastLesson(ModContent.ItemType<VultureFeather>(), 2, 2),
            ["SnowFlinx"] = new BeastLesson(ItemID.FlinxFur, 4),
            ["IceBat"] = new BeastLesson(ModContent.ItemType<IceBatFang>(), 3, 2),
            ["Hornet"] = new BeastLesson(ItemID.Stinger, 3),
            ["JungleBat"] = new BeastLesson(ModContent.ItemType<JungleBatEar>(), 3, 2),
            ["Shark"] = new BeastLesson(ItemID.SharkFin, 3),
            ["Crab"] = new BeastLesson(ModContent.ItemType<CrabClaw>(), 2, 2),
            ["EaterOfSouls"] = new BeastLesson(ItemID.RottenChunk, 2),
            ["Crimera"] = new BeastLesson(ItemID.Vertebrae, 2),
            ["Hellbat"] = new BeastLesson(ModContent.ItemType<HellbatClaw>(), 3, 2),
            ["Unicorn"] = new BeastLesson(ItemID.UnicornHorn, 3),
            ["Pigron"] = new BeastLesson(ModContent.ItemType<PigronSnout>(), 2, 1),
            ["Basilisk"] = new BeastLesson(ItemID.FossilOre, 5),
            ["Griffin"] = new BeastLesson(ModContent.ItemType<GriffinFeather>(), 3),
            ["Manticore"] = new BeastLesson(ModContent.ItemType<ManticoreSpine>(), 3),
            ["Phoenix"] = new BeastLesson(ModContent.ItemType<PhoenixEmber>(), 3),
            ["Hydra"] = new BeastLesson(ModContent.ItemType<HydraScale>(), 3),
            ["StarDragon"] = new BeastLesson(ModContent.ItemType<StarDragonScale>(), 3)
        };

        // A species with no line here would need no teaching.
        public static BeastLesson Of(TameSpecies species) =>
            All.TryGetValue(species.Id, out BeastLesson lesson) ? lesson : default;

        // Its place in what a player knows (BeastTamingPlayer): the registry is only ever appended to.
        public static long Bit(TameSpecies species) => 1L << Array.IndexOf(TameSpeciesRegistry.All, species);

        // The creature this thing pays for, or null.
        public static TameSpecies PaidWith(int itemType)
        {
            foreach (TameSpecies species in TameSpeciesRegistry.All)
            {
                BeastLesson lesson = Of(species);

                if (!lesson.Free && lesson.Item == itemType)
                {
                    return species;
                }
            }

            return null;
        }
    }
}
