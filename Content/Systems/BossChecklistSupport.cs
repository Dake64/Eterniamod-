using System;
using System.Collections.Generic;

using Terraria.Localization;
using Terraria.ModLoader;

using Eternia.Content.Items.Bosses;
using Eternia.Content.NPCs.Bosses;

namespace Eternia.Content.Systems
{
    // BOSS CHECKLIST, SOFTLY (0.4, item 6 of the owner's list). If Boss Checklist is loaded,
    // both Prototypes go into its log through its Mod.Call: their place in the order, the
    // world's downed flag (EterniaDownedBosses), the summon item and how to use it. There is no
    // reference to the mod -- it is found by name at PostSetupContent, and every argument is a
    // plain type or a delegate -- so Eternia loads and plays exactly the same without it, and a
    // fault on its side is logged and swallowed, never thrown into the load.
    public class BossChecklistSupport : ModSystem
    {
        // Boss Checklist's own progression values (its BossTracker): Deerclops 6, Wall of Flesh
        // 7, Queen Slime 8, The Twins 9. Prototype-01 is fought between Skeletron and the Wall,
        // Prototype-02 after Queen Slime -- the Codex's order.
        public const float Prototype01Progression = 6.5f;
        public const float Prototype02Progression = 8.5f;

        public override void PostSetupContent()
        {
            if (!ModLoader.TryGetMod("BossChecklist", out Mod bossChecklist))
            {
                return;
            }

            try
            {
                Log(
                    bossChecklist,
                    nameof(Prototype01),
                    Prototype01Progression,
                    () => EterniaDownedBosses.DownedPrototype01,
                    ModContent.NPCType<Prototype01>(),
                    ModContent.ItemType<CorruptedSoulCore>(),
                    SpawnInfo(
                        nameof(Prototype01),
                        "Use a [i:ETERNIA/CorruptedSoulCore] Corrupted Soul Core anywhere, day or night (one at a time). Built at an anvil from salvaged tech, or sold by the Eternal once you carry a class Soul. Fought between Skeletron and the Wall of Flesh."));

                Log(
                    bossChecklist,
                    nameof(Prototype02),
                    Prototype02Progression,
                    () => EterniaDownedBosses.DownedPrototype02,
                    ModContent.NPCType<Prototype02>(),
                    ModContent.ItemType<AwakenedSoulCore>(),
                    SpawnInfo(
                        nameof(Prototype02),
                        "Use an [i:ETERNIA/AwakenedSoulCore] Awakened Soul Core in Hardmode (one at a time), crafted at a Mythril or Orichalcum Anvil from Prototype Cores and the mechanical Souls. The second, sturdier vessel."));
            }
            catch (Exception e)
            {
                Mod.Logger.Warn($"Boss Checklist is loaded but the Prototypes could not be logged ({e.Message}); Eternia plays on without it.");
            }
        }

        private void Log(
            Mod bossChecklist,
            string name,
            float progression,
            Func<bool> downed,
            int npcType,
            int spawnItem,
            LocalizedText spawnInfo)
        {
            bossChecklist.Call(
                "LogBoss",
                Mod,
                name,
                progression,
                downed,
                npcType,
                new Dictionary<string, object>
                {
                    ["spawnItems"] = spawnItem,
                    ["spawnInfo"] = spawnInfo,
                });
        }

        // The summon text lives in the localization file (Mods.ETERNIA.BossChecklist.*); the
        // literal is the default should the key be missing.
        private LocalizedText SpawnInfo(string name, string fallback) =>
            Language.GetOrRegister($"Mods.{Mod.Name}.BossChecklist.{name}.SpawnInfo", () => fallback);
    }
}
