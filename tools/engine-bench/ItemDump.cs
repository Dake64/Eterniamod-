// What every item of the mod IS, as the running game tells it (tools/engine-bench.ps1 -Dump <file.json>): its name, numbers,
// tooltip, set bonus, recipes and who drops it. The guides are made from this (tools/gen_guides.js), so that none of them can
// say a number or a recipe the game does not have. Runs in the bench, never compiled into Eternia.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Eternia.Bench
{
    public static class ItemDump
    {
        private static string Q(string s)
        {
            var b = new StringBuilder("\"");

            foreach (char c in s ?? "")
            {
                b.Append(c == '"' || c == '\\' ? "\\" + c : c < ' ' ? " " : c.ToString());
            }

            return b.Append('"').ToString();
        }

        private static string Arr(IEnumerable<string> of) => "[" + string.Join(",", of) + "]";

        // a constant or a property the class keeps to itself
        private static string Own(object of, params string[] names)
        {
            foreach (string name in names)
            {
                for (Type t = of.GetType(); t != null; t = t.BaseType)
                {
                    PropertyInfo p = t.GetProperty(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);

                    if (p != null && p.PropertyType == typeof(string) && p.GetValue(of) is string s)
                    {
                        return s;
                    }
                }
            }

            return "";
        }

        private static string Key(int type) => ItemLoader.GetItem(type)?.Name ?? ItemID.Search.GetName(type);

        private static List<string> Words(Item item, Player player)
        {
            var lines = new List<TooltipLine>();

            for (int i = 0; i < item.ToolTip.Lines; i++)
            {
                lines.Add(new TooltipLine(item.ModItem.Mod, "Tooltip" + i, item.ToolTip.GetLine(i)));
            }

            try
            {
                item.ModItem.ModifyTooltips(lines);
            }
            catch (Exception e)
            {
                lines.Add(new TooltipLine(item.ModItem.Mod, "Failed", "!! " + e.GetType().Name + ": " + e.Message));
            }

            return lines.Where(l => l.Visible).Select(l => l.Text).ToList();
        }

        // Every weapon of Terraria itself, as this version has it (tools/engine-bench.ps1 -Vanilla <file.json>): its numbers, what it
        // is made of, who drops it (and how often) and who sells it. For choosing what a recipe may ask for, and for balance.
        public static void WriteVanilla(string file)
        {
            var drops = new Dictionary<int, List<string>>();

            for (int npc = NPCID.NegativeIDCount + 1; npc < NPCID.Count; npc++)
            {
                var rates = new List<DropRateInfo>();

                foreach (IItemDropRule rule in Main.ItemDropsDB.GetRulesForNPCID(npc, false))
                {
                    rule.ReportDroprates(rates, new DropRateInfoChainFeed(1f));
                }

                foreach (DropRateInfo r in rates)
                {
                    if (!drops.TryGetValue(r.itemId, out List<string> list))
                    {
                        drops[r.itemId] = list = new List<string>();
                    }

                    list.Add(Q(NPCID.Search.GetName(npc) + " " + (r.dropRate * 100f).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)));
                }
            }

            var shops = new Dictionary<int, List<string>>();

            foreach (AbstractNPCShop shop in NPCShopDatabase.AllShops)
            {
                foreach (AbstractNPCShop.Entry e in shop.ActiveEntries)
                {
                    if (!shops.TryGetValue(e.Item.type, out List<string> list))
                    {
                        shops[e.Item.type] = list = new List<string>();
                    }

                    list.Add(Q(NPCID.Search.GetName(shop.NpcType) + " " + (e.Item.shopCustomPrice ?? e.Item.value) + " " + string.Join("+", e.Conditions.Select(c => c.Description.Value))));
                }
            }

            var recipes = new Dictionary<int, string>();

            for (int i = 0; i < Recipe.numRecipes; i++)
            {
                Recipe r = Main.recipe[i];

                if (r.createItem.ModItem == null && !r.Disabled)
                {
                    recipes.TryAdd(r.createItem.type, string.Join(", ", r.requiredItem.Select(n => n.stack + " " + Key(n.type))) + " @ " + string.Join("/", r.requiredTile.Where(t => t >= 0).Select(t => TileID.Search.GetName(t))));
                }
            }

            var items = new List<string>();

            for (int type = 1; type < ItemID.Count; type++)
            {
                Item item = ContentSamples.ItemsByType[type];
                bool wings = item.wingSlot > 0;

                if (ItemID.Sets.Deprecated[type] || !wings && !item.accessory && (item.damage <= 0 || item.ammo > 0 || item.useStyle <= 0))
                {
                    continue;
                }

                string fly = "";

                if (wings)
                {
                    Terraria.DataStructures.WingStats w = ArmorIDs.Wing.Sets.Stats[item.wingSlot];
                    fly = $",\"wings\":[{w.FlyTime},{w.AccRunSpeedOverride.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)},{w.AccRunAccelerationMult.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)},{(w.HasDownHoverStats ? 1 : 0)}]";
                }

                items.Add($"{{\"key\":{Q(ItemID.Search.GetName(type))},\"name\":{Q(Lang.GetItemNameValue(type))},\"class\":{Q(item.DamageType?.GetType().Name)},\"damage\":{item.damage},\"use\":{item.useTime}," +
                    $"\"anim\":{item.useAnimation},\"rare\":{item.rare},\"value\":{item.value},\"accessory\":{(item.accessory ? "true" : "false")}{fly},\"made\":{Q(recipes.GetValueOrDefault(type))}," +
                    $"\"drops\":{Arr(drops.GetValueOrDefault(type) ?? new List<string>())},\"sold\":{Arr(shops.GetValueOrDefault(type) ?? new List<string>())}}}");
            }

            File.WriteAllText(file, "[\n" + string.Join(",\n", items) + "\n]\n", new UTF8Encoding(false));
        }

        public static void Write(string file, Player player)
        {
            // who drops what (every NPC of the game; a boss's bag says the same again)
            var drops = new Dictionary<int, List<string>>();

            for (int npc = NPCID.NegativeIDCount + 1; npc < NPCLoader.NPCCount; npc++)
            {
                var rates = new List<DropRateInfo>();

                foreach (IItemDropRule rule in Main.ItemDropsDB.GetRulesForNPCID(npc, false))
                {
                    rule.ReportDroprates(rates, new DropRateInfoChainFeed(1f));
                }

                foreach (DropRateInfo r in rates)
                {
                    if (ItemLoader.GetItem(r.itemId) == null)
                    {
                        continue;
                    }

                    if (!drops.TryGetValue(r.itemId, out List<string> list))
                    {
                        drops[r.itemId] = list = new List<string>();
                    }

                    bool boss = npc >= 0 && ContentSamples.NpcsByNetId.TryGetValue(npc, out NPC sample) && sample.boss;
                    list.Add($"{{\"npc\":{Q(npc < NPCID.Count ? NPCID.Search.GetName(npc) : NPCLoader.GetNPC(npc)?.Name)},\"name\":{Q(Lang.GetNPCNameValue(npc))},\"boss\":{(boss ? "true" : "false")},\"rate\":{r.dropRate.ToString("0.#####", System.Globalization.CultureInfo.InvariantCulture)},\"min\":{r.stackMin},\"max\":{r.stackMax}}}");
                }
            }

            var recipes = new Dictionary<int, List<string>>();

            for (int i = 0; i < Recipe.numRecipes; i++)
            {
                Recipe r = Main.recipe[i];

                if (r.createItem.ModItem == null || r.Disabled)
                {
                    continue;
                }

                var parts = new List<string>();

                foreach (Item need in r.requiredItem)
                {
                    int group = r.acceptedGroups.FirstOrDefault(g => RecipeGroup.recipeGroups[g].ContainsItem(need.type) && RecipeGroup.recipeGroups[g].IconicItemId == need.type, -1);
                    string key = group < 0 ? "" : string.Join("/", RecipeGroup.recipeGroups[group].ValidItems.Select(Key));
                    parts.Add($"{{\"key\":{Q(Key(need.type))},\"name\":{Q(Lang.GetItemNameValue(need.type))},\"any\":{Q(key)},\"n\":{need.stack}}}");
                }

                if (!recipes.TryGetValue(r.createItem.type, out List<string> list))
                {
                    recipes[r.createItem.type] = list = new List<string>();
                }

                list.Add($"{{\"n\":{r.createItem.stack},\"needs\":{Arr(parts)},\"at\":{Arr(r.requiredTile.Where(t => t >= 0).Select(t => Q(TileID.Search.GetName(t))))}}}");
            }

            // the whole set worn, for its bonus: every head with the body and the legs it says are its own
            var heads = new List<ModItem>();
            var bodies = new List<ModItem>();
            var legs = new List<ModItem>();
            var all = new List<ModItem>();

            for (int type = ItemID.Count; type < ItemLoader.ItemCount; type++)
            {
                ModItem m = ItemLoader.GetItem(type);

                if (m == null || m.Mod.Name != "ETERNIA")
                {
                    continue;
                }

                all.Add(m);

                if (m.Item.headSlot >= 0) heads.Add(m);
                if (m.Item.bodySlot >= 0) bodies.Add(m);
                if (m.Item.legSlot >= 0) legs.Add(m);
            }

            var sets = new List<string>();

            foreach (ModItem h in heads)
            {
                foreach (ModItem b in bodies)
                {
                    foreach (ModItem l in legs)
                    {
                        if (h.GetType().Namespace != b.GetType().Namespace || !h.IsArmorSet(h.Item, b.Item, l.Item))
                        {
                            continue;
                        }

                        player.setBonus = "";

                        try
                        {
                            h.UpdateArmorSet(player);
                        }
                        catch (Exception e)
                        {
                            player.setBonus = "!! " + e.Message;
                        }

                        sets.Add($"{{\"head\":{Q(h.Name)},\"body\":{Q(b.Name)},\"legs\":{Q(l.Name)},\"bonus\":{Q(player.setBonus)}}}");
                    }
                }
            }

            var items = new List<string>();

            foreach (ModItem m in all)
            {
                var item = new Item(m.Type);
                string bases = "";

                for (Type t = m.GetType().BaseType; t != null && t != typeof(ModItem); t = t.BaseType)
                {
                    bases += (bases == "" ? "" : " ") + t.Name;
                }

                items.Add($"{{\"key\":{Q(m.Name)},\"name\":{Q(Lang.GetItemNameValue(m.Type))},\"ns\":{Q(m.GetType().Namespace)},\"bases\":{Q(bases)}," +
                    $"\"texture\":{Q(m.Texture)},\"frames\":{(Main.itemAnimations[m.Type] is Terraria.DataStructures.DrawAnimation a ? a.FrameCount : 1)}," +
                    $"\"subclass\":{Q(Own(item.ModItem, "RequiredSubclass", "Subclass"))},\"class\":{Q(item.DamageType?.GetType().Name)}," +
                    $"\"damage\":{item.damage},\"crit\":{item.crit},\"use\":{item.useTime},\"mana\":{item.mana},\"defense\":{item.defense},\"rare\":{item.rare}," +
                    $"\"accessory\":{(item.accessory ? "true" : "false")},\"slot\":{Q(item.headSlot >= 0 ? "head" : item.bodySlot >= 0 ? "body" : item.legSlot >= 0 ? "legs" : "")}," +
                    $"\"words\":{Arr(Words(item, player).Select(Q))},\"recipes\":{Arr(recipes.GetValueOrDefault(m.Type) ?? new List<string>())},\"drops\":{Arr(drops.GetValueOrDefault(m.Type) ?? new List<string>())}}}");
            }

            File.WriteAllText(file, "{\"items\":[\n" + string.Join(",\n", items) + "\n],\"sets\":[\n" + string.Join(",\n", sets) + "\n]}\n", new UTF8Encoding(false));
        }
    }
}
