using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Bosses;
using Eternia.Content.NPCs.Bosses;

namespace Eternia.Content.Progression
{
    // WHAT THE CODEX TELLS YOU ABOUT A BOSS BEFORE YOU FIGHT IT (2026-12-23): how it is called, what
    // its fall opens, and how much it raises the level cap. The Codex had none of the three: it
    // said "each boss raises your level cap" and never by how much, nor how to meet the next one.
    //
    // The calls are the game's own conditions (Player.ItemCheck_CheckCanUse and
    // ItemCheck_UseBossSpawners in the tModLoader.dll of 1.4.4.9), not the wiki's. The steps are
    // LevelCapRules', asked by name, so a number here can never disagree with the cap you get.
    public static class BossGuide
    {
        public readonly struct Call
        {
            public Call(int item, string title, string how)
            {
                Item = item;
                Title = title;
                How = how;
            }

            // The item that summons it, or 0 for the ones that are not summoned with one.
            public int Item { get; }

            // Its name when there is no item to name it.
            public string Title { get; }

            public string How { get; }
        }

        public static Call CallOf(BossCodexEntry entry)
        {
            if (entry.Id == ModContent.NPCType<Prototype01>())
            {
                return new Call(ModContent.ItemType<CorruptedSoulCore>(), null, "Use it anywhere, at any time. It takes the form of your Soul.");
            }

            if (entry.Id == ModContent.NPCType<Prototype02>())
            {
                return new Call(ModContent.ItemType<AwakenedSoulCore>(), null, "Use it in Hardmode, anywhere, at any time. It holds the four Souls at once.");
            }

            switch (entry.Id)
            {
                case NPCID.KingSlime: return new Call(ItemID.SlimeCrown, null, "Use it anywhere, at any time.");
                case NPCID.EyeofCthulhu: return new Call(ItemID.SuspiciousLookingEye, null, "Use it at night.");
                case NPCID.EaterofWorldsHead: return new Call(ItemID.WormFood, null, "Use it in the Corruption, or break three Shadow Orbs.");
                case NPCID.BrainofCthulhu: return new Call(ItemID.BloodySpine, null, "Use it in the Crimson, or break three Crimson Hearts.");
                case NPCID.QueenBee: return new Call(ItemID.Abeemination, null, "Use it in the Jungle, or break the Larva in a Bee Hive.");
                case NPCID.SkeletronHead: return new Call(0, "The Old Man", "Talk to him at the Dungeon's door, at night.");
                case NPCID.Deerclops: return new Call(ItemID.DeerThing, null, "Use it in the Snow, at any time.");
                case NPCID.WallofFlesh: return new Call(ItemID.GuideVoodooDoll, null, "Drop it into the lava of the Underworld.");
                case NPCID.QueenSlimeBoss: return new Call(ItemID.QueenSlimeCrystal, null, "Use it in the Hallow, at any time.");
                case NPCID.Retinazer: return new Call(ItemID.MechanicalEye, null, "Use it at night.");
                case NPCID.TheDestroyer: return new Call(ItemID.MechanicalWorm, null, "Use it at night.");
                case NPCID.SkeletronPrime: return new Call(ItemID.MechanicalSkull, null, "Use it at night.");
                case NPCID.Plantera: return new Call(0, "Plantera's Bulb", "Break one in the Underground Jungle. They grow once the three mechanical bosses fall.");
                case NPCID.Golem: return new Call(ItemID.LihzahrdPowerCell, null, "Use it on the altar of the Jungle Temple.");
                case NPCID.DukeFishron: return new Call(ItemID.TruffleWorm, null, "Fish with it in the Ocean.");
                case NPCID.HallowBoss: return new Call(ItemID.EmpressButterfly, null, "After Plantera, kill one in the Hallow at night.");
                case NPCID.CultistBoss: return new Call(0, "The cultists", "Kill them at the Dungeon's door, once Golem falls.");
                case NPCID.MoonLordCore: return new Call(ItemID.CelestialSigil, null, "Use it, or bring down the four Celestial Pillars.");
                default: return new Call(0, "???", "No one has called it yet.");
            }
        }

        // What changes when it falls, or null: only what the player would plan around.
        public static string OpensOf(BossCodexEntry entry)
        {
            switch (entry.Id)
            {
                case NPCID.SkeletronHead: return "Opens the Dungeon";
                case NPCID.WallofFlesh: return $"Opens Hardmode and awakens your subclass (level {LevelCapRules.PromotionLevel})";
                case NPCID.Plantera: return "Deepens your subclass's mechanic";
                case NPCID.Golem: return "Brings the cultists to the Dungeon";
                case NPCID.CultistBoss: return "Opens the Lunar Events";
                case NPCID.MoonLordCore: return "Perfects your subclass's mechanic";
                default: return null;
            }
        }

        // Which boss of LevelCapRules.Bosses each entry of the Codex is (-1: none, the one that has
        // not risen). The Eater and the Brain share one.
        private static int[] capIndex;

        private static int CapIndexOf(int entryIndex)
        {
            if (capIndex == null)
            {
                BossCodexEntry[] entries = BossCodex.Entries;
                capIndex = new int[entries.Length];

                for (int i = 0; i < entries.Length; i++)
                {
                    capIndex[i] = entries[i].IsMystery ? -1 : FindByName(entries[i].Name);
                }
            }

            return entryIndex >= 0 && entryIndex < capIndex.Length ? capIndex[entryIndex] : -1;
        }

        // By name, whole: "Skeletron" must not find Skeletron Prime, which also comes later.
        private static int FindByName(string name)
        {
            for (int i = 0; i < LevelCapRules.Bosses.Length; i++)
            {
                if (LevelCapRules.Bosses[i].Name.IndexOf(name, System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return i;
                }
            }

            return -1;
        }

        public static int CapStep(int entryIndex)
        {
            int cap = CapIndexOf(entryIndex);
            return cap < 0 ? 0 : LevelCapRules.Bosses[cap].Step;
        }

        public static bool OnMainRoad(int entryIndex)
        {
            int cap = CapIndexOf(entryIndex);
            return cap < 0 || LevelCapRules.Bosses[cap].MainRoad;
        }

        // The other face of the same boss, or -1: a world has the Eater of Worlds or the Brain of
        // Cthulhu, never both, so they raise the cap once and count as ONE boss (the owner,
        // 2026-12-23: "cuentalos como uno").
        public static int TwinOf(int entryIndex)
        {
            int cap = CapIndexOf(entryIndex);

            for (int i = 0; cap >= 0 && i < capIndex.Length; i++)
            {
                if (i != entryIndex && capIndex[i] == cap)
                {
                    return i;
                }
            }

            return -1;
        }

        // Is it one this world has? Every boss is, but for the evil it does not grow.
        public static bool LivesHere(int entryIndex, bool crimson) =>
            BossCodex.Entries[entryIndex].Id != (crimson ? NPCID.EaterofWorldsHead : NPCID.BrainofCthulhu);

        // Has this WORLD's cap already been raised by it? (Your own record is BossLogPlayer's.)
        public static bool RaisedHere(int entryIndex, int defeatedMask)
        {
            int cap = CapIndexOf(entryIndex);
            return cap >= 0 && (defeatedMask >> cap & 1) != 0;
        }

        // The next boss that raises this world's cap, or -1 once every one has fallen. Of the Eater
        // and the Brain, the one this world has.
        public static int NextEntry(int defeatedMask, bool crimson)
        {
            BossCodexEntry[] entries = BossCodex.Entries;

            for (int i = 0; i < entries.Length; i++)
            {
                if (!entries[i].IsMystery && !RaisedHere(i, defeatedMask) && LivesHere(i, crimson))
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
