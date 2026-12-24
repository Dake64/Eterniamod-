using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Content;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.UI
{
    // THE BOSS CODEX (the page redrawn 2026-12-23, D-074). On the left the road of every boss, from
    // the King Slime to the one that has not risen (BossRoad); on the right the one you chose: itself
    // in its own land (BossScene), how it is called and what it opens (BossGuide), your record, what
    // it leaves in this world (BossLoot) and what it is at each rarity.
    //
    // It was a list of plates to scroll and filter, with the map icon of the boss on its card. What
    // a player opens it for -- "which is next, how do I call it, what is it worth" -- was not there.
    public class BossLogUI : ModSystem
    {
        public static bool Visible;

        // The Codex's frame wears the mod's violet like every other panel. Its own gold was
        // decorative, and it made the Codex look like a different program. What stays gold --
        // and every other rarity hue -- is the per-boss gem, because that colour is INFORMATION:
        // it is the highest rarity you have beaten. Chrome unifies; meaning does not.
        private static readonly Color Accent = EterniaUI.Brand;

        private static int selectedEntry = -1;
        private static float chosenAt;

        private static BossRoad.Stone[] stones = new BossRoad.Stone[0];

        // The lower half of a boss's card: its drops, or what it is at each rarity.
        private enum DetailTab { Drops, Rarities }

        private static DetailTab detailTab = DetailTab.Drops;

        // What the selected boss leaves, read again when the selection or the world changes.
        private static string cachedLootKey = "";
        private static BossLoot cachedLoot = new BossLoot();
        private static int scrollRow;

        // The rarity table for the selected boss, computed from the live game (difficulty and
        // world progression) and cached until the selection or the world's state changes.
        private static int cachedRarityEntry = -2;
        private static string cachedRarityKey = "";
        private static List<Globals.EterniaGlobalNPC.RarityStatRow> cachedRarityRows = new List<Globals.EterniaGlobalNPC.RarityStatRow>();

        private static Asset<Texture2D> soulIcon;

        private static Texture2D SoulIcon =>
            (soulIcon ??= ModContent.Request<Texture2D>(
                "ETERNIA/Content/Items/Souls/EmptySoul",
                AssetRequestMode.ImmediateLoad)).Value;

        public override void Unload()
        {
            soulIcon = null;
            BossScene.Forget();
        }

        // Another world, another next boss.
        public override void OnWorldUnload()
        {
            selectedEntry = -1;
        }

        // Each panel owns how it opens; the hub tab only decides WHICH one.
        internal static void OpenPanel()
        {
            Visible = true;

            EterniaUI.CloseMajorPanelsExcept(
                EterniaUI.MajorPanel.Bosses);
        }

        public override void UpdateUI(GameTime gameTime)
        {
            if (!Visible)
            {
                return;
            }

            // The wheel turns the drops, the one thing here that can be longer than its place --
            // and not the hotbar behind the page.
            if (GetPanelRect().Contains(Main.MouseScreen.ToPoint()))
            {
                PlayerInput.LockVanillaMouseScroll("ETERNIA/Codex");

                scrollRow -= System.Math.Sign(PlayerInput.ScrollWheelDeltaForUI);
            }
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(l => l.Name.Equals("Vanilla: Mouse Text"));

            if (index != -1)
            {
                layers.Insert(
                    index,
                    new LegacyGameInterfaceLayer(
                        "Eternia: Boss Codex",
                        () => EterniaUI.GuardedDraw("Boss Codex", () =>
                        {
                            if (Visible)
                            {
                                Draw(Main.spriteBatch);
                            }

                            return true;
                        }),
                        InterfaceScaleType.UI));
            }
        }

        private static Rectangle GetPanelRect()
        {
            return EterniaUI.GetCenteredPanel(EterniaUI.HubPageWidth, EterniaUI.HubPageHeight, 32);
        }

        // ==============================================================================
        // THE PAGE
        // ==============================================================================

        private static void Draw(SpriteBatch spriteBatch)
        {
            Rectangle panel = GetPanelRect();
            Point mouse = Main.MouseScreen.ToPoint();

            if (panel.Contains(mouse))
            {
                Main.LocalPlayer.mouseInterface = true;
            }

            // The reliquary frame every hub page wears (D-062): stone, gold trim, the soul crest.
            EterniaUI.DrawPanel(spriteBatch, panel, Accent);

            BossLogPlayer log = Main.LocalPlayer.GetModPlayer<BossLogPlayer>();
            int fallen = LevelCaps.DefeatedMask();
            int next = BossGuide.NextEntry(fallen, WorldGen.crimson);

            // It opens on the boss you would look for: the next one.
            if (selectedEntry < 0 || selectedEntry >= BossCodex.Entries.Length)
            {
                Select(next >= 0 ? next : BossCodex.Entries.Length - 1);
            }

            // The page's title (D-072).
            EterniaUI.DrawPageTitle(
                spriteBatch,
                panel,
                EterniaIcons.Icon.Codex,
                "Boss Codex",
                "Each boss raises your level cap the first time it falls in your world.",
                Accent);

            Rectangle content = new Rectangle(panel.X + 18, panel.Y + 68, panel.Width - 36, panel.Height - 68 - 18);
            int leftWidth = System.Math.Clamp((int)(content.Width * 0.377f), 240, 348);

            Rectangle left = new Rectangle(content.X, content.Y, leftWidth, content.Height);
            Rectangle card = new Rectangle(left.Right + 20, content.Y, content.Right - left.Right - 20, content.Height);

            DrawJourney(spriteBatch, left, log, fallen, next, mouse);
            DrawDetail(spriteBatch, card, log, fallen, next, mouse);

            if (EterniaUI.DrawCloseButton(spriteBatch, panel, Accent))
            {
                Visible = false;
            }

            EterniaUI.DrawQueuedTooltip(spriteBatch);
        }

        private static void Select(int entry)
        {
            selectedEntry = entry;
            chosenAt = Main.GlobalTimeWrappedHourly;
            scrollRow = 0;
        }

        // --- The left half: how far you have got --------------------------------------------

        private static void DrawJourney(SpriteBatch spriteBatch, Rectangle left, BossLogPlayer log, int fallen, int next, Point mouse)
        {
            ReadStones(log, next, out int before, out int beforeAll, out int after, out int afterAll);
            int total = beforeAll + afterAll;
            int beaten = before + after;

            EterniaUI.DrawProgressBar(
                spriteBatch, new Rectangle(left.X, left.Y, left.Width, 18),
                total <= 0 ? 0f : beaten / (float)total,
                Accent,
                $"{beaten} / {total} bosses defeated");

            // The key fact of the page: the cap, and who raises it next. It takes you to them.
            string cap = $"Level cap {LevelCaps.Current()}";
            string hint = next < 0
                ? "every boss has fallen"
                : $"{BossRoad.ShortName(BossCodex.Entries[next])} +{BossGuide.CapStep(next)}  >";

            if (EterniaUI.DrawGoldButton(
                    spriteBatch,
                    new Rectangle(left.X, left.Y + 24, left.Width, 32),
                    EterniaIcons.Icon.Lock,
                    cap,
                    EterniaUI.FitText(hint, left.Width - 160, 0.6f)) &&
                next >= 0)
            {
                Pick(next);
            }

            Rectangle road = new Rectangle(left.X + 2, left.Y + 66, left.Width - 4, left.Height - 68);
            Rectangle frame = road;
            frame.Inflate(2, 2);
            EterniaUI.DrawBorder(spriteBatch, frame, EterniaUI.GoldDark, 2);

            BossRoad.Place(road);
            int hovered = BossRoad.Under(mouse);

            BossRoad.Draw(
                spriteBatch, road, stones, hovered,
                $"PRE-HARDMODE  {before} / {beforeAll}",
                $"HARDMODE  {after} / {afterAll}",
                Main.GlobalTimeWrappedHourly);

            if (hovered >= 0)
            {
                if (!BossRoad.NamesFit)
                {
                    EterniaUI.QueueTooltip(
                        BossRoad.ShortName(BossCodex.Entries[hovered]),
                        new[] { StatusOf(hovered, log, fallen, next) },
                        stones[hovered].Color);
                }

                if (Main.mouseLeft && Main.mouseLeftRelease)
                {
                    Main.mouseLeftRelease = false;
                    Pick(hovered);
                }
            }
        }

        private static void Pick(int entry)
        {
            if (entry != selectedEntry)
            {
                SoundEngine.PlaySound(SoundID.MenuTick);
                Select(entry);
            }
        }

        // What the road shows of each boss, and how many are beaten on each side of the Wall.
        private static void ReadStones(BossLogPlayer log, int next, out int before, out int beforeAll, out int after, out int afterAll)
        {
            BossCodexEntry[] entries = BossCodex.Entries;
            before = beforeAll = after = afterAll = 0;

            if (stones.Length != entries.Length)
            {
                stones = new BossRoad.Stone[entries.Length];
            }

            for (int i = 0; i < entries.Length; i++)
            {
                BossLogPlayer.BossRecord record = default;
                bool beaten = !entries[i].IsMystery && log.TryGet(entries[i].Id, out record);

                stones[i].Beaten = beaten;
                stones[i].Next = i == next;
                stones[i].Chosen = i == selectedEntry;
                stones[i].Head = HeadTexture(entries[i]) ?? SoulIcon;
                stones[i].Color =
                    beaten ? RarityColor(record.HighestRarity) :
                    i == next ? EterniaUI.Gold :
                    entries[i].Hardmode ? BossRoad.Hardmode : BossRoad.PreHardmode;

                // The one that has not risen is no boss yet, and the Eater and the Brain are one: the
                // second of the two counts only if you beat it and not the first.
                int twin = BossGuide.TwinOf(i);
                bool second = twin >= 0 && twin < i;

                if (second && beaten && !stones[twin].Beaten)
                {
                    before++;
                }

                if (entries[i].IsMystery || second)
                {
                    continue;
                }

                if (entries[i].Hardmode)
                {
                    afterAll++;
                    after += beaten ? 1 : 0;
                }
                else
                {
                    beforeAll++;
                    before += beaten ? 1 : 0;
                }
            }
        }

        private static string StatusOf(int index, BossLogPlayer log, int fallen, int next)
        {
            BossCodexEntry entry = BossCodex.Entries[index];

            if (entry.IsMystery)
            {
                return "Not yet risen";
            }

            if (log.TryGet(entry.Id, out BossLogPlayer.BossRecord record))
            {
                // The level of your first win, when the Codex kept it (since 2026-10-06: the level
                // caps are tuned from it).
                return record.FirstKillLevel > 0
                    ? $"DEFEATED  -  first at Lv.{record.FirstKillLevel}"
                    : "DEFEATED";
            }

            int twin = BossGuide.TwinOf(index);

            return
                twin >= 0 && log.TryGet(BossCodex.Entries[twin].Id, out _) ? $"Counts as one with the {BossRoad.ShortName(BossCodex.Entries[twin])}" :
                BossGuide.RaisedHere(index, fallen) && BossGuide.LivesHere(index, WorldGen.crimson) ? "Fallen in this world, not in your record" :
                index == next ? "Not defeated  -  your next boss" :
                "Not defeated";
        }

        // --- The right half: the boss you chose ---------------------------------------------

        private static void DrawDetail(SpriteBatch spriteBatch, Rectangle card, BossLogPlayer log, int fallen, int next, Point mouse)
        {
            BossCodexEntry entry = BossCodex.Entries[selectedEntry];

            BossLogPlayer.BossRecord record = default;
            bool defeated = !entry.IsMystery && log.TryGet(entry.Id, out record);
            Color accent = stones[selectedEntry].Color;

            bool roomy = card.Height >= 480;
            int sceneHeight = roomy ? 196 : System.Math.Max(122, card.Height * 33 / 100);
            int tileHeight = roomy ? 50 : 40;

            Rectangle scene = new Rectangle(card.X + 2, card.Y + 2, card.Width - 4, sceneHeight - 4);
            float time = Main.GlobalTimeWrappedHourly;
            float arrival = MathHelper.Clamp((time - chosenAt) * 3.5f, 0f, 1f);

            // The hour the clock wraps to zero must not hide it.
            BossScene.Draw(spriteBatch, scene, entry, defeated, time < chosenAt ? 1f : arrival, time);
            DrawIntroduction(spriteBatch, scene, entry, StatusOf(selectedEntry, log, fallen, next), defeated, accent, roomy);

            int y = card.Y + sceneHeight + (roomy ? 8 : 6);
            DrawRecord(spriteBatch, new Rectangle(card.X, y, card.Width, tileHeight), entry, record, defeated, fallen);

            y += tileHeight + (roomy ? 10 : 6);
            DrawDetailTabs(spriteBatch, new Rectangle(card.X, y, card.Width, 26), accent, mouse);

            y += 32;
            Rectangle rest = new Rectangle(card.X, y, card.Width, card.Bottom - y);

            if (detailTab == DetailTab.Rarities)
            {
                DrawRarityTable(spriteBatch, rest, entry, defeated ? record.HighestRarity : (byte)0, defeated);
            }
            else
            {
                DrawDrops(spriteBatch, rest, entry, mouse);
            }
        }

        // Over the scene, on its dark side: who it is, how you stand with it, how to call it and
        // what its fall opens.
        private static void DrawIntroduction(
            SpriteBatch spriteBatch, Rectangle scene, BossCodexEntry entry, string status, bool defeated, Color accent, bool roomy)
        {
            int x = scene.X + 14;
            int width = scene.Width * 48 / 100;
            int y = scene.Y + (roomy ? 10 : 5);

            if (roomy)
            {
                string road =
                    entry.IsMystery ? "THE END OF THE ROAD" :
                    (entry.Hardmode ? "HARDMODE" : "PRE-HARDMODE") +
                    (BossGuide.OnMainRoad(selectedEntry) ? "  -  MAIN ROAD" : "  -  OPTIONAL");

                EterniaUI.DrawTrimmedText(
                    spriteBatch, road, new Vector2(x, y), width,
                    entry.Hardmode ? BossRoad.Hardmode : BossRoad.PreHardmode, 0.54f);
                y += 14;
            }

            EterniaUI.DrawTrimmedText(
                spriteBatch, BossRoad.ShortName(entry), new Vector2(x, y), width, Color.White, roomy ? 1.14f : 0.94f);
            y += roomy ? 31 : 24;

            EterniaUI.DrawTrimmedText(
                spriteBatch, status, new Vector2(x, y), width,
                defeated ? accent : new Color(196, 186, 220), 0.6f);
            y += roomy ? 24 : 19;

            // The call: the item in a slot, its name, when and where.
            BossGuide.Call call = BossGuide.CallOf(entry);
            Rectangle slot = new Rectangle(x, y, 38, 38);
            EterniaUI.FillChamfered(spriteBatch, slot, EterniaUI.PanelOutline, 3);
            EterniaUI.FillChamfered(
                spriteBatch, new Rectangle(slot.X + 2, slot.Y + 2, slot.Width - 4, slot.Height - 4), EterniaUI.PanelSurfaceAlt, 2);
            EterniaUI.DrawChamferedBorder(spriteBatch, slot, EterniaUI.Gold * 0.85f, 3, 2);

            if (call.Item > 0)
            {
                DrawItemIcon(spriteBatch, call.Item, new Rectangle(slot.X + 4, slot.Y + 4, slot.Width - 8, slot.Height - 8));
            }
            else
            {
                EterniaIcons.DrawCentered(spriteBatch, IconOfCall(entry), slot.Center.ToVector2());
            }

            int textX = slot.Right + 10;
            int textWidth = x + width - textX;

            EterniaUI.DrawTrimmedText(
                spriteBatch, call.Title ?? Lang.GetItemNameValue(call.Item), new Vector2(textX, y - 2), textWidth, EterniaUI.GoldLight, 0.68f);
            EterniaUI.DrawWrappedText(
                spriteBatch, call.How, new Rectangle(textX, y + 17, textWidth, scene.Bottom - y - 17), new Color(214, 206, 232), 0.56f, 15);

            string opens = BossGuide.OpensOf(entry);

            if (roomy && opens != null)
            {
                EterniaUI.DrawTrimmedText(
                    spriteBatch, opens, new Vector2(x, scene.Bottom - 22), scene.Width - 28, EterniaUI.Gold, 0.6f);
            }
        }

        private static EterniaIcons.Icon IconOfCall(BossCodexEntry entry) => entry.Id switch
        {
            NPCID.Plantera => EterniaIcons.Icon.Plantera,
            NPCID.SkeletronHead => EterniaIcons.Icon.Bone,
            NPCID.CultistBoss => EterniaIcons.Icon.Rune,
            _ => EterniaIcons.Icon.Lock
        };

        // Four plates: your record with it, and what it is worth.
        private static void DrawRecord(
            SpriteBatch spriteBatch, Rectangle row, BossCodexEntry entry, BossLogPlayer.BossRecord record, bool defeated, int fallen)
        {
            const int Gap = 8;
            int width = (row.Width - Gap * 3) / 4;
            int step = BossGuide.CapStep(selectedEntry);
            bool raised = BossGuide.RaisedHere(selectedEntry, fallen);

            DrawStatTile(spriteBatch, new Rectangle(row.X, row.Y, width, row.Height), EterniaIcons.Icon.Bone,
                "KILLS", defeated ? record.Kills.ToString() : "0", defeated ? Color.White : EterniaUI.MutedText);

            DrawStatTile(spriteBatch, new Rectangle(row.X + width + Gap, row.Y, width, row.Height), EterniaIcons.Icon.Hourglass,
                "BEST TIME",
                defeated && record.BestKillTicks > 0 ? FormatTime(record.BestKillTicks) : "--",
                defeated ? Color.White : EterniaUI.MutedText);

            DrawStatTile(spriteBatch, new Rectangle(row.X + (width + Gap) * 2, row.Y, width, row.Height), EterniaIcons.Icon.Star,
                "TOP RARITY",
                defeated ? RarityName(record.HighestRarity) : "--",
                defeated ? RarityColor(record.HighestRarity) : EterniaUI.MutedText);

            DrawStatTile(spriteBatch, new Rectangle(row.X + (width + Gap) * 3, row.Y, row.Width - (width + Gap) * 3, row.Height), EterniaIcons.Icon.Lock,
                raised ? "CAP RAISED" : "LEVEL CAP",
                entry.IsMystery ? "??" : $"+{step}",
                entry.IsMystery ? EterniaUI.MutedText : EterniaUI.GoldLight);
        }

        // A tile with its icon at the left, its name and its number, on the shared inset plate.
        private static void DrawStatTile(SpriteBatch spriteBatch, Rectangle rect, EterniaIcons.Icon icon, string label, string value, Color valueColor)
        {
            EterniaUI.DrawInsetPlate(spriteBatch, rect, Accent, EterniaUI.PanelSurfaceAlt * 0.85f, false);
            EterniaIcons.Draw(spriteBatch, icon, new Vector2(rect.X + 8, rect.Y + (rect.Height - EterniaIcons.Cell) / 2), 1, 0.9f);

            int x = rect.X + 38;
            int half = rect.Height / 2;
            EterniaUI.DrawTrimmedText(spriteBatch, label, new Vector2(x, rect.Y + half - 16), rect.Right - x - 4, EterniaUI.MutedText, 0.5f);
            EterniaUI.DrawTrimmedText(spriteBatch, value, new Vector2(x, rect.Y + half - 2), rect.Right - x - 4, valueColor, 0.76f);
        }

        // The two tabs of the card's lower half. A click swaps them; the choice sticks across
        // bosses, so a player reading rarities reads them for every boss they select.
        private static void DrawDetailTabs(SpriteBatch spriteBatch, Rectangle bar, Color accent, Point mouse)
        {
            (DetailTab tab, string label)[] tabs =
            {
                (DetailTab.Drops, "DROPS"),
                (DetailTab.Rarities, "BY RARITY")
            };

            const int TabWidth = 126;

            for (int i = 0; i < tabs.Length; i++)
            {
                Rectangle rect = new Rectangle(bar.X + i * (TabWidth + 6), bar.Y, TabWidth, bar.Height);
                bool active = detailTab == tabs[i].tab;
                bool hover = rect.Contains(mouse);

                // The same stone plates as the hub's tabs.
                EterniaIcons.Icon icon = tabs[i].tab == DetailTab.Drops ? EterniaIcons.Icon.Bag : EterniaIcons.Icon.Star;
                EterniaUI.DrawTab(spriteBatch, rect, tabs[i].label, Accent, active, hover, icon, 0);

                if (hover && Main.mouseLeft && Main.mouseLeftRelease)
                {
                    Main.mouseLeftRelease = false;
                    detailTab = tabs[i].tab;
                }
            }

            int rule = bar.X + tabs.Length * (TabWidth + 6) + 4;
            EterniaUI.DrawDivider(spriteBatch, rule, bar.Y + bar.Height / 2, bar.Right - rule, accent);
        }

        // --- What it leaves -----------------------------------------------------------------

        private const int SlotSize = 48;
        private const int SlotGap = 8;
        private const int SlotRow = SlotSize + 18;
        private const int HeadRow = 18;

        // The loose spoils, then what the treasure bag holds, by whole rows; the wheel turns them.
        private static void DrawDrops(SpriteBatch spriteBatch, Rectangle pane, BossCodexEntry entry, Point mouse)
        {
            EnsureLoot(entry);

            if (cachedLoot.Count == 0)
            {
                EterniaUI.DrawWrappedText(spriteBatch, entry.Drops, pane, EterniaUI.MutedText, 0.62f, 22);
                return;
            }

            int columns = System.Math.Max(1, (pane.Width - 10 + SlotGap) / (SlotSize + SlotGap));
            int direct = RowsOf(cachedLoot.Direct.Count, columns);
            int total = direct + RowsOf(cachedLoot.InBag.Count, columns);

            // The last turn of the wheel is the one that leaves the end of the list in sight.
            int last = total;

            for (int room = pane.Height; last > 0; last--)
            {
                room -= HeightOfRow(last - 1, direct);

                if (room < 0)
                {
                    break;
                }
            }

            scrollRow = System.Math.Clamp(scrollRow, 0, last);

            int y = pane.Y;
            int row = scrollRow;

            for (; row < total && y + HeightOfRow(row, direct) <= pane.Bottom; row++)
            {
                bool bag = row >= direct;
                int inside = bag ? row - direct : row;

                if (inside == 0)
                {
                    EterniaUI.DrawTrimmedText(
                        spriteBatch,
                        bag ? "INSIDE THE TREASURE BAG" : "ON THE GROUND",
                        new Vector2(pane.X, y),
                        pane.Width - 14,
                        bag ? EterniaUI.Gold : EterniaUI.MutedText,
                        0.52f);
                    y += HeadRow;
                }

                List<BossLoot.Drop> drops = bag ? cachedLoot.InBag : cachedLoot.Direct;

                for (int c = 0; c < columns && inside * columns + c < drops.Count; c++)
                {
                    DrawDropSlot(
                        spriteBatch,
                        drops[inside * columns + c],
                        new Rectangle(pane.X + c * (SlotSize + SlotGap), y, SlotSize, SlotSize),
                        mouse);
                }

                y += SlotRow;
            }

            if (last > 0)
            {
                Rectangle track = new Rectangle(pane.Right - 6, pane.Y, 4, pane.Height);
                int thumb = System.Math.Max(24, track.Height * (row - scrollRow) / total);

                spriteBatch.Draw(TextureAssets.MagicPixel.Value, track, EterniaUI.PanelOutline);
                spriteBatch.Draw(
                    TextureAssets.MagicPixel.Value,
                    new Rectangle(track.X, track.Y + (track.Height - thumb) * scrollRow / last, track.Width, thumb),
                    EterniaUI.Gold);
            }
        }

        private static int RowsOf(int count, int columns) => (count + columns - 1) / columns;

        // The first row of each part carries its heading.
        private static int HeightOfRow(int row, int direct) => SlotRow + (row == 0 || row == direct ? HeadRow : 0);

        private static void EnsureLoot(BossCodexEntry entry)
        {
            string key = $"{selectedEntry}|{Main.GameMode}|{WorldGen.crimson}";

            if (cachedLootKey != key)
            {
                cachedLootKey = key;
                cachedLoot = BossLoot.Of(entry);
            }
        }

        private static void DrawDropSlot(SpriteBatch spriteBatch, BossLoot.Drop drop, Rectangle slotRect, Point mouse)
        {
            DropRateInfo info = drop.Info;
            bool hover = slotRect.Contains(mouse);
            Color rateColor = RateColor(info.dropRate);

            // Eternia's own loot is rimmed in its violet; the rest in the colour of its rate.
            Color rim = drop.IsEternia ? Accent : rateColor;

            // A slot cut into the page (2026-12-20): cut corners, darker inside.
            EterniaUI.FillChamfered(spriteBatch, slotRect, EterniaUI.PanelOutline, 3);
            EterniaUI.FillChamfered(
                spriteBatch,
                new Rectangle(slotRect.X + 1, slotRect.Y + 1, slotRect.Width - 2, slotRect.Height - 2),
                drop.IsEternia ? Color.Lerp(EterniaUI.PanelSurfaceAlt, Accent, 0.16f) : EterniaUI.PanelSurfaceAlt * (hover ? 1f : 0.8f),
                2);
            EterniaUI.DrawChamferedBorder(
                spriteBatch, slotRect, hover ? rim : rim * (drop.IsEternia ? 0.9f : 0.5f), 3, hover || drop.IsEternia ? 2 : 1);

            DrawItemIcon(spriteBatch, info.itemId,
                new Rectangle(slotRect.X + 7, slotRect.Y + 7, slotRect.Width - 14, slotRect.Height - 14));

            // How many, in the corner, when it falls in a stack.
            if (info.stackMax > 1)
            {
                string quantity = info.stackMax == info.stackMin ? info.stackMax.ToString() : $"{info.stackMin}-{info.stackMax}";
                EterniaUI.DrawText(spriteBatch, quantity, new Vector2(slotRect.X + 4, slotRect.Bottom - 16), Color.White, 0.5f);
            }

            string rate = RateText(info.dropRate);
            EterniaUI.DrawCenteredText(
                spriteBatch, rate,
                new Rectangle(slotRect.X - 4, slotRect.Bottom + 1, slotRect.Width + 8, 16),
                rateColor, 0.56f);

            if (hover)
            {
                List<string> lines = new List<string> { $"Drop rate: {rate}" };

                if (info.stackMax > 1)
                {
                    lines.Add($"Quantity: {info.stackMin}-{info.stackMax}");
                }

                if (drop.Conditions != null)
                {
                    lines.Add(drop.Conditions);
                }

                if (drop.IsEternia)
                {
                    lines.Add("An item of Eternia");
                }

                EterniaUI.QueueTooltip(Lang.GetItemNameValue(info.itemId), lines, rim);
            }
        }

        private static void DrawItemIcon(SpriteBatch spriteBatch, int itemId, Rectangle box)
        {
            Main.instance.LoadItem(itemId);

            Texture2D tex = TextureAssets.Item[itemId].Value;

            Rectangle frame =
                Main.itemAnimations[itemId] != null
                    ? Main.itemAnimations[itemId].GetFrame(tex)
                    : tex.Bounds;

            float scale = System.Math.Min(box.Width / (float)frame.Width, box.Height / (float)frame.Height);

            if (scale > 1f)
            {
                scale = 1f;
            }

            spriteBatch.Draw(
                tex, box.Center.ToVector2(), frame, Color.White, 0f,
                new Vector2(frame.Width / 2f, frame.Height / 2f), scale, SpriteEffects.None, 0f);
        }

        private static string RateText(float rate)
        {
            if (rate >= 0.999f)
            {
                return "100%";
            }

            if (rate >= 0.1f)
            {
                return $"{rate * 100f:0}%";
            }

            if (rate <= 0f)
            {
                return "--";
            }

            return $"1/{(int)System.Math.Round(1f / rate)}";
        }

        private static Color RateColor(float rate)
        {
            return
                rate >= 0.999f ? new Color(120, 220, 140) :
                rate >= 0.34f ? Color.White :
                rate >= 0.1f ? new Color(150, 200, 255) :
                Color.Gold;
        }

        // --- What it is at each rarity ------------------------------------------------------

        // One row per rarity, Common to Nightmare, with the odds of that roll, the level band, and
        // the life, defense and damage it spawns with -- the same numbers EterniaGlobalNPC applies
        // when the boss appears, under this world's difficulty and progression (so the table grows
        // with the world). The rarities you have already beaten wear a gem, the ones above your
        // best are the ones still waiting.
        private static void DrawRarityTable(SpriteBatch spriteBatch, Rectangle pane, BossCodexEntry entry, byte highest, bool defeated)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;

            if (entry.IsMystery)
            {
                EterniaUI.DrawWrappedText(
                    spriteBatch, "Its rarities are unknown until it rises.", pane, EterniaUI.MutedText, 0.62f, 22);
                return;
            }

            EnsureRarityRows(entry);

            if (cachedRarityRows.Count == 0)
            {
                EterniaUI.DrawWrappedText(
                    spriteBatch, "No rarity data for this boss.", pane, EterniaUI.MutedText, 0.62f, 22);
                return;
            }

            // Columns, left to right: rarity, odds, level, life, defense, damage, and TIME -- the
            // seconds the weapon in your hand would take to kill it (the balance lens: owner,
            // 2026-09-18, "solo necesito verificar bien el balanceado del escudero").
            int[] cols = { 104, 48, 58, 0, 56, 60, 62 };
            cols[3] = System.Math.Max(64, pane.Width - (cols[0] + cols[1] + cols[2] + cols[4] + cols[5] + cols[6]));
            string[] heads = { "RARITY", "ODDS", "LEVEL", "LIFE", "DEF", "DMG", "TIME" };

            Item held = Main.LocalPlayer.HeldItem;
            bool canEstimate = held != null && !held.IsAir && held.damage > 0;

            // The rows take what the page leaves them, and the notes go under them when they fit.
            const int HeadHeight = 16;
            const int NotesHeight = 32;
            int count = cachedRarityRows.Count;
            int rowHeight = System.Math.Clamp((pane.Height - HeadHeight - NotesHeight) / count, 18, 27);
            bool notes = pane.Height >= HeadHeight + rowHeight * count + NotesHeight;

            int cx = pane.X;

            for (int c = 0; c < cols.Length; c++)
            {
                EterniaUI.DrawCenteredText(spriteBatch, heads[c], new Rectangle(cx, pane.Y, cols[c], 14), EterniaUI.MutedText, 0.5f);
                cx += cols[c];
            }

            for (int i = 0; i < count; i++)
            {
                var row = cachedRarityRows[i];
                byte rarityIndex = (byte)row.Rarity;
                Color color = RarityColor(rarityIndex);
                bool beaten = defeated && rarityIndex <= highest;

                Rectangle rect = new Rectangle(pane.X, pane.Y + HeadHeight + i * rowHeight, pane.Width, rowHeight - 2);

                spriteBatch.Draw(pixel, rect, (i % 2 == 0 ? EterniaUI.PanelSurfaceAlt : EterniaUI.PanelSurface) * 0.8f);
                spriteBatch.Draw(pixel, new Rectangle(rect.X, rect.Y, 3, rect.Height), color * (beaten ? 1f : 0.55f));

                // The rarity, in its colour; a gem before it once you have beaten it.
                PassiveTreeArt.DrawGem(
                    spriteBatch, new Point(rect.X + 14, rect.Center.Y), beaten ? color : Color.Lerp(EterniaUI.PanelOutline, color, 0.3f), rect);
                EterniaUI.DrawText(
                    spriteBatch, RarityName(rarityIndex), new Vector2(rect.X + 24, rect.Center.Y - 7), beaten ? color : color * 0.75f, 0.58f);

                cx = pane.X + cols[0];

                string[] cells =
                {
                    row.Odds >= 0.1f ? $"{row.Odds * 100f:0}%" : $"{row.Odds * 100f:0.#}%",
                    Range(row.LevelMin, row.LevelMax),
                    Range(row.LifeMin, row.LifeMax),
                    Range(row.DefenseMin, row.DefenseMax),
                    Range(row.DamageMin, row.DamageMax),
                    canEstimate
                        ? TimeToKill(Main.LocalPlayer, held, (row.LifeMin + row.LifeMax) / 2, (row.DefenseMin + row.DefenseMax) / 2)
                        : "--"
                };

                for (int c = 1; c < cols.Length; c++)
                {
                    EterniaUI.DrawCenteredText(spriteBatch, cells[c - 1], new Rectangle(cx, rect.Center.Y - 7, cols[c], 16),
                        beaten ? Color.White : EterniaUI.MutedText * 1.1f, 0.56f);
                    cx += cols[c];
                }
            }

            if (!notes)
            {
                return;
            }

            // Where the numbers come from, so the table never reads as arbitrary.
            string difficulty = Main.masterMode ? "Master" : Main.expertMode ? "Expert" : "Normal";
            string progression =
                NPC.downedMoonlord ? "levels at full strength" :
                Main.hardMode ? "hardmode levels (x0.6)" : "pre-hardmode levels (x0.2)";

            int noteY = pane.Y + HeadHeight + count * rowHeight + 2;

            EterniaUI.DrawTrimmedText(
                spriteBatch, $"{difficulty} - {progression} - stats as the boss spawns",
                new Vector2(pane.X, noteY), pane.Width, EterniaUI.MutedText, 0.5f);

            EterniaUI.DrawTrimmedText(
                spriteBatch,
                canEstimate
                    ? $"TIME: to kill it with {held.Name} (an estimate: every hit lands, nothing else hits it)"
                    : "TIME: hold a weapon to see how long it would take to kill",
                new Vector2(pane.X, noteY + 14), pane.Width, EterniaUI.MutedText, 0.5f);
        }

        private static string Range(int min, int max) => min == max ? min.ToString() : $"{min}-{max}";

        // THE BALANCE LENS: how long the weapon in your hand would take to kill this boss at this
        // rarity, from what the game itself uses -- the weapon's damage as the tooltip shows it,
        // the boss's defense taken off every hit (half of it, as NPCs take it), the weapon's real
        // pace (a shield's pulses, a swing's animation at your attack speed) and your crit. An
        // estimate that assumes every hit lands and nothing else is hitting; it is for comparing
        // a weapon against a rarity, not a promise.
        private static string TimeToKill(Player player, Item held, int life, int defense)
        {
            float dps = EstimateDps(player, held, defense);

            if (dps <= 0f || life <= 0)
            {
                return "--";
            }

            float seconds = life / dps;

            if (seconds >= 3600f)
            {
                return ">1 h";
            }

            if (seconds >= 60f)
            {
                return $"{(int)(seconds / 60f)}:{(int)(seconds % 60f):00}";
            }

            return $"{seconds:0} s";
        }

        public static float EstimateDps(Player player, Item held, int defense)
        {
            if (held == null || held.IsAir || held.damage <= 0)
            {
                return 0f;
            }

            int damage = player.GetWeaponDamage(held);
            float perHit = System.Math.Max(1f, damage - defense * 0.5f);

            if (held.ModItem is Items.IShieldWeapon shield)
            {
                // The aura: a pulse every interval, at the Guardian's pace.
                var guardian = player.GetModPlayer<GuardianPlayer>();
                int interval = System.Math.Max(6, (int)(shield.AuraPulseInterval * guardian.AuraPulseMultiplier()));

                return perHit * (60f / interval);
            }

            float animation = System.Math.Max(1f, held.useAnimation / System.Math.Max(0.1f, player.GetTotalAttackSpeed(held.DamageType)));
            float crit = MathHelper.Clamp(player.GetWeaponCrit(held) / 100f, 0f, 1f);

            return perHit * (60f / animation) * (1f + crit);
        }

        private static void EnsureRarityRows(BossCodexEntry entry)
        {
            string key = $"{Main.GameMode}|{Main.hardMode}|{NPC.downedMoonlord}";

            if (cachedRarityEntry == entry.Id && cachedRarityKey == key)
            {
                return;
            }

            cachedRarityEntry = entry.Id;
            cachedRarityKey = key;
            cachedRarityRows = Globals.EterniaGlobalNPC.RarityStatsFor(entry.Id);
        }

        // --- Shared bits --------------------------------------------------------------------

        // The face it has on the map. The two whose fight begins without one lend it from the part
        // that has it: the Moon Lord's head, the Golem's.
        private static Texture2D HeadTexture(BossCodexEntry entry)
        {
            int id = entry.Id switch
            {
                NPCID.MoonLordCore => NPCID.MoonLordHead,
                NPCID.Golem => NPCID.GolemHead,
                _ => entry.Id
            };

            if (entry.IsMystery || id >= NPCID.Sets.BossHeadTextures.Length)
            {
                return null;
            }

            int slot = NPCID.Sets.BossHeadTextures[id];

            if (slot < 0 || slot >= TextureAssets.NpcHeadBoss.Length)
            {
                return null;
            }

            Asset<Texture2D> asset = TextureAssets.NpcHeadBoss[slot];

            return asset != null && asset.IsLoaded ? asset.Value : null;
        }

        private static string FormatTime(int ticks)
        {
            int totalSeconds = ticks / 60;
            return $"{totalSeconds / 60}:{totalSeconds % 60:00}";
        }

        // Mirrors EterniaGlobalNPC.EnemyRarity ordering (0..7).
        private static string RarityName(byte rarity)
        {
            return rarity switch
            {
                1 => "Uncommon",
                2 => "Rare",
                3 => "Super Rare",
                4 => "Legendary",
                5 => "Mythic",
                6 => "Ancient",
                7 => "Nightmare",
                _ => "Common"
            };
        }

        private static Color RarityColor(byte rarity)
        {
            return rarity switch
            {
                1 => Color.LightBlue,
                2 => Color.LightGreen,
                3 => Color.Gold,
                4 => Color.OrangeRed,
                5 => new Color(200, 70, 255),
                6 => new Color(60, 230, 210),
                7 => new Color(210, 24, 44),
                _ => Color.LightGray
            };
        }
    }
}
