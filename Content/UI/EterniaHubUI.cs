using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI;

namespace Eternia.Content.UI
{
    // One door into everything. The mod had grown four separate panels behind four separate
    // keys (Soul, Stats, Passives, Codex), which meant remembering four bindings and closing
    // one to open another.
    //
    // This is the strip of tabs that turns them into pages of a single book. It is deliberately
    // a LAYER OVER the existing panels rather than a rewrite of them: each panel keeps its own
    // drawing, scrolling and click handling untouched, so consolidating the navigation cannot
    // break the contents. The old per-panel keys still work as direct shortcuts.
    public class EterniaHubUI : ModSystem
    {
        // Which page the hub key reopens. Remembering it means the key behaves like "resume
        // what I was doing" instead of always dumping you on the same page.
        private static EterniaUI.MajorPanel lastPage = EterniaUI.MajorPanel.Stats;

        public static bool IsOpen => EterniaUI.AnyMajorPanelOpen();

        public static void Toggle()
        {
            if (IsOpen)
            {
                EterniaUI.CloseAllMajorPanels();
                return;
            }

            Open(lastPage);
        }

        public static void Open(EterniaUI.MajorPanel page)
        {
            // The Stable is only a page for a Summoner or a player who keeps creatures.
            if (page == EterniaUI.MajorPanel.Stable && !StableUI.Available(Main.LocalPlayer))
            {
                page = EterniaUI.MajorPanel.Stats;
            }

            lastPage = page;

            // Every panel owns its own opening: the Soul page has to push a UIState or it
            // renders empty, and the tree has to recentre or you reopen it staring at blank
            // canvas. The hub only decides WHICH page, never how one is opened.
            switch (page)
            {
                case EterniaUI.MajorPanel.Soul:
                    SoulUISystem.OpenSoulPanel();
                    break;
                case EterniaUI.MajorPanel.Stats:
                    StatsUI.OpenPanel();
                    break;
                case EterniaUI.MajorPanel.Passive:
                    PassiveUI.OpenPanel();
                    break;
                case EterniaUI.MajorPanel.Bosses:
                    BossLogUI.OpenPanel();
                    break;
                case EterniaUI.MajorPanel.Stable:
                    StableUI.OpenPanel();
                    break;
            }
        }

        // Anchored to THE page (EterniaUI.HubPageWidth x HubPageHeight, the size every page
        // shares), so the strip does not jump as you change tabs -- a navigation bar that moves
        // is worse than no navigation bar. Since 2026-12-20 the tabs sit ON the frame (no gap),
        // like the tabs of a book; the open one stands taller (OpenLift).
        public const int OpenLift = 6;

        public static Rectangle TabStrip()
        {
            Rectangle page =
                EterniaUI.GetCenteredPanel(EterniaUI.HubPageWidth, EterniaUI.HubPageHeight, 32);

            int width =
                System.Math.Min(700, page.Width - 80);

            const int height = 30;

            return new Rectangle(
                page.X + (page.Width - width) / 2,
                System.Math.Max(4 + OpenLift, page.Y - height),
                width,
                height);
        }

        public override void UpdateUI(GameTime gameTime)
        {
            if (EterniaKeybinds.ToggleEterniaMenu != null &&
                EterniaKeybinds.ToggleEterniaMenu.JustPressed)
            {
                Toggle();
            }

            // The menu and the full-screen map never share the screen. A player who keeps the
            // menu on M (the default until 2026-09-19; vanilla's full map) opens both with one
            // press, and the map draws its own cursor UNDER our panel: the menu wins, the map
            // closes -- every frame the menu is open, whichever of the two the game handled
            // first. Open the map after closing the menu, as with the inventory.
            if (IsOpen && Main.mapFullscreen)
            {
                Main.mapFullscreen = false;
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
                        "Eternia: Hub Tabs",
                        Draw,
                        InterfaceScaleType.UI));
            }
        }

        private bool Draw()
        {
            // The Beastkeeper's guide is a book they lend you, not a page of the menu: no tabs over it.
            if (!IsOpen || BeastGuideUI.Visible || !EterniaUI.ShouldDrawPlayerUI(Main.LocalPlayer))
            {
                return true;
            }

            SpriteBatch spriteBatch = Main.spriteBatch;

            Rectangle bar = TabStrip();
            Point mouse = new Point(Main.mouseX, Main.mouseY);

            // The strip is NAVIGATION, so it wears the mod's colour rather than the page's. It
            // is the one element present on every page, which makes it the thing that says
            // "this is Eternia" -- if it changed hue per tab it would be the least consistent
            // part of the most consistent surface.
            // The STABLE (D-053, step 2) is a fifth tab for a Summoner or anyone who keeps creatures.
            bool stable = StableUI.Available(Main.LocalPlayer);

            // A badge on a tab counts the points waiting on that page, so they are seen from
            // whichever page is open (owner, 2026-12-20: the unspent points were small grey text).
            int statPoints = Main.LocalPlayer.GetModPlayer<Players.EterniaStatsPlayer>().StatPoints;
            int passivePoints = Main.LocalPlayer.GetModPlayer<Players.EterniaLevelPlayer>().passivePoints;

            (EterniaUI.MajorPanel page, string label, bool open, EterniaIcons.Icon icon, int badge)[] tabs =
            {
                (EterniaUI.MajorPanel.Soul, "SOUL", SoulUISystem.Visible, EterniaIcons.Icon.Soul, 0),
                (EterniaUI.MajorPanel.Stats, "STATS", StatsUI.Visible, EterniaIcons.Icon.Stats, statPoints),
                (EterniaUI.MajorPanel.Passive, "PASSIVES", PassiveUI.Visible, EterniaIcons.Icon.Passives, passivePoints),
                (EterniaUI.MajorPanel.Bosses, "CODEX", BossLogUI.Visible, EterniaIcons.Icon.Codex, 0),
                (EterniaUI.MajorPanel.Stable, "STABLE", StableUI.Visible, EterniaIcons.Icon.Stable, 0)
            };

            int tabCount = stable ? tabs.Length : tabs.Length - 1;

            const int gap = 6;
            int tabW = (bar.Width - gap * (tabCount - 1)) / tabCount;


            for (int i = 0; i < tabCount; i++)
            {
                bool active = tabs[i].open;

                // The open tab stands taller; all of them rest on the frame's top edge.
                var rect = new Rectangle(
                    bar.X + i * (tabW + gap),
                    active ? bar.Y - OpenLift : bar.Y,
                    tabW,
                    active ? bar.Height + OpenLift : bar.Height);

                bool hover = rect.Contains(mouse);

                // A night-stone plate; the open page's is lit in the brand and rimmed in gold
                // (the reliquary chrome, 2026-12-12), with the page's icon (2026-12-20).
                EterniaUI.DrawTab(spriteBatch, rect, tabs[i].label, EterniaUI.Brand, active, hover, tabs[i].icon, tabs[i].badge);

                if (hover)
                {
                    Main.LocalPlayer.mouseInterface = true;

                    if (Main.mouseLeft && Main.mouseLeftRelease)
                    {
                        Main.mouseLeftRelease = false;
                        Open(tabs[i].page);
                    }
                }
            }

            return true;
        }
    }
}
