using System.Collections.Generic;

using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Progression
{
    // WHAT A BOSS LEAVES IN THIS WORLD (2026-12-23), read from the game's own drop database, so
    // modded drops are in it too. Until now the Codex listed every rule it found: in Expert it
    // promised the loose spoils of Normal, which never fall there -- they come inside the treasure
    // bag, and it never opened the bag. Now it keeps what this world can drop (the same question
    // the bestiary asks, IItemDropRuleCondition.CanShowItemDropInUI) and looks into the bag.
    public sealed class BossLoot
    {
        public readonly struct Drop
        {
            public Drop(DropRateInfo info)
            {
                Info = info;
                IsEternia = ItemLoader.GetItem(info.itemId)?.Mod.Name == "ETERNIA";
                Conditions = Describe(info.conditions);
            }

            public DropRateInfo Info { get; }

            public bool IsEternia { get; }

            // What it asks for ("Drops in Expert Mode", a form of Prototype-01), or null.
            public string Conditions { get; }

            private static string Describe(List<IItemDropRuleCondition> conditions)
            {
                string all = null;

                if (conditions != null)
                {
                    foreach (IItemDropRuleCondition condition in conditions)
                    {
                        string text = condition.GetConditionDescription();

                        if (!string.IsNullOrEmpty(text) && (all == null || !all.Contains(text)))
                        {
                            all = all == null ? text : all + ". " + text;
                        }
                    }
                }

                return all;
            }
        }

        public readonly List<Drop> Direct = new List<Drop>();

        // What is inside its treasure bag, when this world gives one.
        public readonly List<Drop> InBag = new List<Drop>();

        public int Count => Direct.Count + InBag.Count;

        public static BossLoot Of(BossCodexEntry entry)
        {
            var loot = new BossLoot();

            if (entry.IsMystery || entry.Id < 0)
            {
                return loot;
            }

            Collect(Main.ItemDropsDB.GetRulesForNPCID(entry.Id, false), loot.Direct);

            foreach (Drop drop in loot.Direct)
            {
                if (ItemID.Sets.BossBag[drop.Info.itemId])
                {
                    Collect(Main.ItemDropsDB.GetRulesForItemID(drop.Info.itemId), loot.InBag);
                    break;
                }
            }

            return loot;
        }

        private static void Collect(List<IItemDropRule> rules, List<Drop> into)
        {
            var raw = new List<DropRateInfo>();
            var feed = new DropRateInfoChainFeed(1f);

            foreach (IItemDropRule rule in rules)
            {
                rule.ReportDroprates(raw, feed);
            }

            // The database can list an item several times (one rule per condition): one slot each,
            // at its best rate.
            var best = new Dictionary<int, DropRateInfo>();

            foreach (DropRateInfo info in raw)
            {
                if (CanDropHere(info) &&
                    (!best.TryGetValue(info.itemId, out DropRateInfo known) || info.dropRate > known.dropRate))
                {
                    best[info.itemId] = info;
                }
            }

            foreach (DropRateInfo info in best.Values)
            {
                into.Add(new Drop(info));
            }

            // Likeliest first; between equals, by id, so the slots never trade places.
            into.Sort((a, b) => a.Info.dropRate != b.Info.dropRate
                ? b.Info.dropRate.CompareTo(a.Info.dropRate)
                : a.Info.itemId.CompareTo(b.Info.itemId));
        }

        private static bool CanDropHere(DropRateInfo info)
        {
            if (info.conditions != null)
            {
                foreach (IItemDropRuleCondition condition in info.conditions)
                {
                    if (!condition.CanShowItemDropInUI())
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }
}
