using System.Collections.Generic;
using System.Linq;
using Eternia.Content.Passives;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Souls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace Eternia.Content.UI
{
    public class PassiveUI : ModSystem
    {
        private const int SidebarPreferredWidth = 238;
        private const int CompactSidebarHeight = 120;
        private const int HeaderHeight = 76;
        private const int PanelInset = 18;

        // A node's name under it, at zoom 1.
        private const float NameScale = 0.62f;
        private const int NameLineHeight = 14;

        public static bool Visible;

        // THE VIEW (D-073). The tree is a canvas the player drags; the view glides to where it is
        // sent (a zoom step, a branch's card) instead of jumping there. panX and panY are how far
        // the core sits from the middle of the canvas.
        private static float panX;
        private static float panY;
        private static float zoom = 1f;
        private static float targetPanX;
        private static float targetPanY;
        private static float targetZoom = 1f;

        // Steps, not a slope: the art's pixels are square at these sizes and blurred between them.
        // The first one shows the whole tree.
        private static readonly float[] ZoomSteps = { 0.5f, 1f, 1.5f, 2f };

        private static readonly char[] ViewSigns = { '-', 'o', '+' };

        // The gesture, so a drag is not mistaken for a click on a node.
        private static bool dragging;
        private static bool dragMoved;
        private static Point dragStart;
        private static Point dragLast;
        private static bool prevLeft;
        private static bool overTree;
        private static int wheelTurn;

        // The tree laid out, and what it was laid out for.
        private static TreeView tree;

        // The node learned last, for its flash.
        private static PassiveLayout learned;
        private static float learnedAt;
        private const float LearnedSeconds = 0.8f;

        // Opening the tree is not just a flag: the view has to be recentred, or you reopen it
        // still panned and zoomed wherever you left off, sometimes looking at empty canvas.
        // The hub tab routes through here so it cannot get that wrong.
        internal static void OpenPanel()
        {
            Visible = true;

            targetPanX = panX = 0f;
            targetPanY = panY = 0f;
            targetZoom = zoom = 1f;
            dragging = false;
            prevLeft = true;
            wheelTurn = 0;
            learned = null;
            tree = null;

            EterniaUI.CloseMajorPanelsExcept(
                EterniaUI.MajorPanel.Passive);
        }

        public override void Unload()
        {
            Visible = false;
            tree = null;
            learned = null;
        }

        // The wheel is the tree's while the mouse is over it, not the hotbar's.
        public override void UpdateUI(GameTime gameTime)
        {
            if (!Visible)
            {
                overTree = false;
                return;
            }

            if (overTree)
            {
                PlayerInput.LockVanillaMouseScroll("ETERNIA/Passives");
                wheelTurn += PlayerInput.ScrollWheelDeltaForUI;
            }
        }

        public override void ModifyInterfaceLayers(
            System.Collections.Generic.List<GameInterfaceLayer> layers)
        {
            int mouseTextIndex =
                layers.FindIndex(
                    layer => layer.Name.Equals("Vanilla: Mouse Text")
                );

            if (mouseTextIndex != -1)
            {
                layers.Insert(
                    mouseTextIndex,
                    new LegacyGameInterfaceLayer(
                        "Eternia: Passive UI",
                        () => EterniaUI.GuardedDraw("Passive UI", DrawUI),
                        InterfaceScaleType.UI
                    )
                );
            }
        }

        private bool DrawUI()
        {
            if (!Visible)
            {
                return true;
            }

            Player player = Main.LocalPlayer;

            if (!EterniaUI.ShouldDrawPlayerUI(player))
            {
                return true;
            }

            var stats =
                player.GetModPlayer<EterniaStatsPlayer>();

            var level =
                player.GetModPlayer<EterniaLevelPlayer>();

            var soulPlayer =
                player.GetModPlayer<EterniaPlayer>();

            SpriteBatch spriteBatch =
                Main.spriteBatch;

            Color accent =
                GetSoulColor(soulPlayer.ActiveSoul);

            Rectangle panel =
                EterniaUI.GetCenteredPanel(EterniaUI.HubPageWidth, EterniaUI.HubPageHeight, 32);

            if (panel.Contains(Main.MouseScreen.ToPoint()))
            {
                Main.LocalPlayer.mouseInterface = true;
            }

            EterniaUI.DrawPanel(spriteBatch, panel, accent);

            // The page's title (D-072).
            EterniaUI.DrawPageTitle(
                spriteBatch,
                panel,
                EterniaIcons.Icon.Passives,
                "Passive Tree",
                level.passivePoints > 0
                    ? (level.passivePoints == 1 ? "1 point to spend: pick a branch and follow it to its subclass." : $"{level.passivePoints} points to spend: pick a branch and follow it to its subclass.")
                    : "Choose one direction per class and commit to its promotion path.",
                accent);

            if (EterniaUI.DrawCloseButton(spriteBatch, panel, accent))
            {
                Visible = false;
                return true;
            }

            GetPassiveAreas(
                panel,
                out Rectangle sidebar,
                out Rectangle treeArea,
                out bool compactLayout);

            if (!soulPlayer.HasClassSoulNow)
            {
                DrawNoClassState(spriteBatch, sidebar, treeArea);
                return true;
            }

            List<PassiveNode> currentTree =
                PassiveRegistry.GetPassivesForSoul(
                    soulPlayer.ActiveSoul);

            PrepareTree(
                currentTree,
                soulPlayer.ActiveSoul,
                treeArea,
                stats,
                level);

            DrawSidebar(
                spriteBatch,
                sidebar,
                soulPlayer.ActiveSoul,
                stats,
                level,
                accent,
                compactLayout);

            if (currentTree == null ||
                currentTree.Count == 0)
            {
                DrawEmptyTree(spriteBatch, treeArea, accent);
                return true;
            }

            DrawTree(
                spriteBatch,
                treeArea,
                soulPlayer.ActiveSoul,
                accent,
                compactLayout);

            EterniaUI.DrawQueuedTooltip(spriteBatch);

            return true;
        }

        private static void DrawNoClassState(
            SpriteBatch spriteBatch,
            Rectangle sidebar,
            Rectangle treeArea)
        {
            EterniaUI.DrawPill(
                spriteBatch,
                new Rectangle(sidebar.X, sidebar.Y, sidebar.Width, 30),
                "No class Soul active",
                Color.Gray,
                0.58f);

            EterniaUI.DrawText(
                spriteBatch,
                "Craft and equip Warrior, Mage, Ranger or Summoner Soul before spending passives.",
                new Vector2(treeArea.X + 18, treeArea.Y + 28),
                EterniaUI.MutedText,
                0.66f);
        }

        private static void DrawEmptyTree(
            SpriteBatch spriteBatch,
            Rectangle treeArea,
            Color accent)
        {
            EterniaUI.DrawPanel(
                spriteBatch,
                new Rectangle(treeArea.X, treeArea.Y, treeArea.Width, 92),
                accent,
                0.66f);

            EterniaUI.DrawText(
                spriteBatch,
                "No passives registered for this Soul.",
                new Vector2(treeArea.X + 18, treeArea.Y + 30),
                EterniaUI.MutedText,
                0.7f);
        }

        private static void GetPassiveAreas(
            Rectangle panel,
            out Rectangle sidebar,
            out Rectangle treeArea,
            out bool compactLayout)
        {
            Rectangle content =
                new Rectangle(
                    panel.X + PanelInset,
                    panel.Y + HeaderHeight,
                    panel.Width - PanelInset * 2,
                    panel.Height - HeaderHeight - PanelInset);

            compactLayout =
                content.Width < 690;

            if (compactLayout)
            {
                int sidebarHeight =
                    System.Math.Min(
                        CompactSidebarHeight,
                        content.Height / 2);

                sidebar =
                    new Rectangle(
                        content.X,
                        content.Y,
                        content.Width,
                        sidebarHeight);

                int remainingTreeHeight =
                    System.Math.Max(
                        0,
                        content.Bottom - sidebar.Bottom - 14);

                treeArea =
                    new Rectangle(
                        content.X,
                        sidebar.Bottom + 14,
                        content.Width,
                        remainingTreeHeight);

                return;
            }

            int sidebarWidth =
                System.Math.Min(
                    SidebarPreferredWidth,
                    System.Math.Max(190, content.Width / 3));

            sidebar =
                new Rectangle(
                    content.X,
                    content.Y,
                    sidebarWidth,
                    content.Height);

            treeArea =
                new Rectangle(
                    sidebar.Right + 22,
                    content.Y,
                    System.Math.Max(180, content.Right - sidebar.Right - 22),
                    content.Height);
        }

        private static void DrawSidebar(
            SpriteBatch spriteBatch,
            Rectangle sidebar,
            SoulId soul,
            EterniaStatsPlayer stats,
            EterniaLevelPlayer level,
            Color accent,
            bool compactLayout)
        {
            // A plate set into the page, like the Soul page's (2026-12-20); it was a flat box.
            EterniaUI.DrawInsetPlate(spriteBatch, sidebar, accent, EterniaUI.PanelSurface * 0.8f, false);

            if (compactLayout)
            {
                DrawCompactSidebar(
                    spriteBatch,
                    sidebar,
                    soul,
                    stats,
                    level);

                return;
            }

            int left = sidebar.X + 10;
            int width = sidebar.Width - 20;

            DrawPointsPlate(spriteBatch, new Rectangle(left, sidebar.Y + 10, width, 40), level.passivePoints);

            DrawSidebarTitle(spriteBatch, left, sidebar.Y + 58, width, "BRANCHES", "click to go there", accent, EterniaUI.MutedText * 0.8f);

            int y = sidebar.Y + 80;

            foreach (AffinityInfo affinity in GetAffinities(soul, stats))
            {
                DrawBranchCard(spriteBatch, new Rectangle(left, y, width, 60), affinity);
                y += 66;
            }

            y = DrawMilestones(spriteBatch, left, y + 4, width, stats, accent);

            DrawLegend(spriteBatch, left, y + 8, width, sidebar.Bottom - 6, accent);
        }

        private static void DrawSidebarTitle(
            SpriteBatch spriteBatch, int x, int y, int width, string title, string note, Color accent, Color noteColor)
        {
            EterniaUI.DrawText(spriteBatch, title, new Vector2(x + 2, y), Color.Lerp(accent, Color.White, 0.35f), 0.62f);

            float noteWidth = FontAssets.MouseText.Value.MeasureString(note).X * 0.54f;
            EterniaUI.DrawText(spriteBatch, note, new Vector2((int)(x + width - 2 - noteWidth), y + 2), noteColor, 0.54f);
        }

        // The page's reason to exist, on gold while there is something to spend.
        private static void DrawPointsPlate(SpriteBatch spriteBatch, Rectangle rect, int points)
        {
            bool any = points > 0;

            EterniaUI.FillChamfered(spriteBatch, rect, EterniaUI.PanelOutline, 3);
            rect.Inflate(-1, -1);
            EterniaUI.FillChamfered(spriteBatch, rect, any ? EterniaUI.GoldLight : EterniaUI.GoldDark, 3);
            rect.Inflate(-2, -2);
            EterniaUI.FillChamfered(spriteBatch, rect, any ? new Color(128, 92, 40) : EterniaUI.PanelSurface, 2);

            EterniaIcons.DrawCentered(spriteBatch, EterniaIcons.Icon.Passives, new Vector2(rect.X + 20, rect.Center.Y));

            EterniaUI.DrawText(
                spriteBatch,
                points == 1 ? "1 point to spend" : any ? $"{points} points to spend" : "No points to spend",
                new Vector2(rect.X + 40, rect.Center.Y - 9),
                any ? EterniaUI.TitleText : EterniaUI.MutedText,
                0.76f);
        }

        // One branch: its icon, the subclass it leads to, its affinity, how much of it is yours.
        // A click takes the view to the first node of it that you do not own.
        private static void DrawBranchCard(SpriteBatch spriteBatch, Rectangle card, AffinityInfo affinity)
        {
            AffinityGroup branch = tree?.Groups.Find(group => group.Name == affinity.Name);
            string subclass = SubclassOf(affinity.Name);
            bool yours = Main.LocalPlayer.GetModPlayer<SubclassPlayer>().CurrentSubclass == subclass;
            bool hover = card.Contains(Main.MouseScreen.ToPoint());

            EterniaUI.FillChamfered(spriteBatch, card, EterniaUI.PanelOutline, 3);
            Rectangle body = card;
            body.Inflate(-1, -1);
            EterniaUI.FillChamfered(
                spriteBatch, body, yours ? EterniaUI.Gold : hover ? Color.Lerp(EterniaUI.Border, Color.White, 0.25f) : EterniaUI.Border * 0.8f, 3);
            body.Inflate(-1, -1);
            EterniaUI.FillChamfered(spriteBatch, body, hover ? EterniaUI.PanelSurfaceAlt : EterniaUI.PanelSurface, 2);

            EterniaIcons.DrawCentered(spriteBatch, EterniaIcons.OfAffinity(affinity.Name), new Vector2(card.X + 22, card.Y + 22));

            string count = branch == null ? "" : $"{branch.Owned}/{branch.Nodes.Count}";
            float countWidth = FontAssets.MouseText.Value.MeasureString(count).X * 0.66f;

            EterniaUI.DrawTrimmedText(
                spriteBatch, subclass, new Vector2(card.X + 42, card.Y + 5), card.Width - 54 - (int)countWidth, EterniaUI.TitleText, 0.7f);
            EterniaUI.DrawText(
                spriteBatch, count, new Vector2((int)(card.Right - 9 - countWidth), card.Y + 6), EterniaUI.GoldLight, 0.66f);
            EterniaUI.DrawTrimmedText(
                spriteBatch, $"{affinity.Name} affinity {affinity.Value}", new Vector2(card.X + 42, card.Y + 23), card.Width - 50, EterniaUI.MutedText, 0.56f);

            if (card.Height >= 58)
            {
                EterniaUI.DrawProgressBar(
                    spriteBatch,
                    new Rectangle(card.X + 9, card.Bottom - 18, card.Width - 18, 11),
                    branch == null ? 0f : branch.Owned / (float)branch.Nodes.Count,
                    affinity.Color,
                    "");
            }

            if (hover)
            {
                Main.LocalPlayer.mouseInterface = true;
            }

            if (branch != null && TryConsumeClick(card))
            {
                SoundEngine.PlaySound(SoundID.MenuTick);
                GlideTo(branch.Name);
            }
        }

        // ---- Milestones: every 5 nodes grants a special class bonus ----
        private static int DrawMilestones(
            SpriteBatch spriteBatch, int x, int y, int width, EterniaStatsPlayer stats, Color accent)
        {
            int milestones = Main.LocalPlayer.GetModPlayer<MilestonePlayer>().Milestones;
            int intoNext = stats.UnlockedPassives.Count % MilestonePlayer.NodesPerMilestone;
            int left = MilestonePlayer.NodesPerMilestone - intoNext;

            DrawSidebarTitle(spriteBatch, x, y, width, "MILESTONES", $"{milestones} reached", accent, EterniaUI.GoldLight);

            int step = width / MilestonePlayer.NodesPerMilestone;
            int pipY = y + 36;

            spriteBatch.Draw(
                TextureAssets.MagicPixel.Value,
                new Rectangle(x + step / 2, pipY - 1, step * (MilestonePlayer.NodesPerMilestone - 1), 2),
                EterniaUI.GoldDark);

            for (int i = 0; i < MilestonePlayer.NodesPerMilestone; i++)
            {
                EterniaUI.DrawSocket(
                    spriteBatch, new Point(x + step / 2 + i * step, pipY), 9, EterniaUI.GoldLight, i < intoNext);
            }

            EterniaUI.DrawTrimmedText(
                spriteBatch,
                left == 1 ? "1 more node: +1x your milestone bonus" : $"{left} more nodes: +1x your milestone bonus",
                new Vector2(x + 2, y + 52),
                width - 4,
                EterniaUI.MutedText,
                0.56f);

            if (milestones <= 0)
            {
                return y + 68;
            }

            string subclassNow = Main.LocalPlayer.GetModPlayer<SubclassPlayer>().CurrentSubclass;

            EterniaUI.DrawTrimmedText(
                spriteBatch,
                $"Now: +{milestones}x {MilestonePlayer.PerkLabel(subclassNow)}",
                new Vector2(x + 2, y + 68),
                width - 4,
                EterniaUI.GoldLight,
                0.56f);

            return y + 84;
        }

        // What the shapes and the paths say. It gives way first when the page is short.
        private static void DrawLegend(
            SpriteBatch spriteBatch, int x, int y, int width, int bottom, Color accent)
        {
            if (y + 78 > bottom)
            {
                return;
            }

            DrawSidebarTitle(spriteBatch, x, y, width, "WHAT THE SHAPES SAY", "", accent, EterniaUI.MutedText);

            float time = Main.GlobalTimeWrappedHourly;
            int step = width / 4;
            Rectangle clip = new Rectangle(x - 4, y, width + 8, bottom - y);

            for (int i = 0; i < 4; i++)
            {
                var shape = (PassiveTreeLayout.Shape)i;
                Point at = new Point(x + step / 2 + i * step, y + 42);

                // The keystone is a boulder beside the others: here it is drawn at half its size.
                PassiveTreeArt.DrawSetting(
                    spriteBatch, shape, at, accent, PassiveTreeArt.NodeState.Locked, false,
                    shape == PassiveTreeLayout.Shape.Keystone ? 0.5f : 1f, time, clip);

                string name = shape switch
                {
                    PassiveTreeLayout.Shape.Small => "small",
                    PassiveTreeLayout.Shape.Strong => "strong",
                    PassiveTreeLayout.Shape.Master => "master",
                    _ => "keystone"
                };

                EterniaUI.DrawCenteredText(
                    spriteBatch, name, new Rectangle(at.X - step / 2 - 4, y + 64, step + 8, 16), EterniaUI.MutedText, 0.54f);
            }

            if (y + 118 > bottom)
            {
                return;
            }

            int third = width / 3;

            for (int i = 0; i < 3; i++)
            {
                int middle = x + third / 2 + i * third;
                PassiveTreeArt.NodeState state = i switch
                {
                    0 => PassiveTreeArt.NodeState.Unlocked,
                    1 => PassiveTreeArt.NodeState.Available,
                    _ => PassiveTreeArt.NodeState.Locked
                };

                PassiveTreeArt.DrawLink(
                    spriteBatch, new Point(middle - 26, y + 94), new Point(middle + 26, y + 94), accent, state, 1f, time, clip);

                EterniaUI.DrawCenteredText(
                    spriteBatch,
                    i == 0 ? "yours" : i == 1 ? "within reach" : "locked",
                    new Rectangle(middle - third / 2 - 2, y + 102, third + 4, 16),
                    EterniaUI.MutedText,
                    0.54f);
            }
        }

        // A short, wide page: the points and the milestones on one line, the branches' cards under
        // them side by side (2026-12-23; it was a tall box, half of it empty, whose "Affinities"
        // lay under its own bars).
        private static void DrawCompactSidebar(
            SpriteBatch spriteBatch,
            Rectangle sidebar,
            SoulId soul,
            EterniaStatsPlayer stats,
            EterniaLevelPlayer level)
        {
            const int Gap = 6;
            int left = sidebar.X + 10;
            int width = sidebar.Width - 20;
            int plateWidth = System.Math.Min(210, width * 3 / 5);

            DrawPointsPlate(spriteBatch, new Rectangle(left, sidebar.Y + 8, plateWidth, 36), level.passivePoints);

            int milestones = Main.LocalPlayer.GetModPlayer<MilestonePlayer>().Milestones;
            int intoNext = stats.UnlockedPassives.Count % MilestonePlayer.NodesPerMilestone;

            EterniaUI.DrawTrimmedText(
                spriteBatch,
                $"Milestones: {milestones} reached ({intoNext}/{MilestonePlayer.NodesPerMilestone})",
                new Vector2(left + plateWidth + 12, sidebar.Y + 18),
                width - plateWidth - 12,
                EterniaUI.GoldLight,
                0.6f);

            AffinityInfo[] affinities =
                GetAffinities(soul, stats).ToArray();

            int columns = System.Math.Clamp(width / 124, 1, System.Math.Max(1, affinities.Length));

            int affinityRows =
                (affinities.Length + columns - 1) / columns;

            int affinityTop = sidebar.Y + 50;

            int cardWidth = (width - Gap * (columns - 1)) / columns;

            int cardHeight = affinityRows == 0
                ? 0
                : System.Math.Min(60, (sidebar.Bottom - 8 - affinityTop - Gap * (affinityRows - 1)) / affinityRows);

            // Room for the icon, the name and the affinity is the least a card can be.
            if (cardHeight < 42)
            {
                return;
            }

            for (int i = 0; i < affinities.Length; i++)
            {
                DrawBranchCard(
                    spriteBatch,
                    new Rectangle(
                        left + i % columns * (cardWidth + Gap),
                        affinityTop + i / columns * (cardHeight + Gap),
                        cardWidth,
                        cardHeight),
                    affinities[i]);
            }
        }

        // =====================================================
        // THE TREE (D-073)
        // =====================================================

        private static void DrawTree(
            SpriteBatch spriteBatch,
            Rectangle treeArea,
            SoulId soul,
            Color accent,
            bool compactLayout)
        {
            if (tree == null || treeArea.Width <= 0 || treeArea.Height <= 0)
            {
                return;
            }

            float time = Main.GlobalTimeWrappedHourly;
            bool clicked = HandleView(treeArea, compactLayout, out bool onCanvas);
            PassiveLayout hovered = onCanvas && !dragMoved ? NodeUnder(treeArea, Main.MouseScreen.ToPoint()) : null;

            if (clicked && hovered != null)
            {
                Learn(hovered);
            }

            PassiveTreeArt.DrawSky(spriteBatch, treeArea, panX, panY, time);

            // Every other node breathes its branch's colour onto the sky: together, a cloud.
            for (int i = 0; i < tree.Layouts.Count; i += 2)
            {
                PassiveLayout layout = tree.Layouts[i];
                PassiveTreeArt.DrawMist(
                    spriteBatch, ToScreen(treeArea, layout.Spot), layout.Color, layout.State == PassiveTreeArt.NodeState.Unlocked, zoom, treeArea);
            }

            Point core = ToScreen(treeArea, 0f, 0f);
            PassiveTreeArt.DrawRings(spriteBatch, core, accent, zoom, time, treeArea);

            foreach (PassiveLayout layout in tree.Layouts)
            {
                DrawPaths(spriteBatch, treeArea, layout, core, time);
            }

            PassiveTreeArt.DrawCore(spriteBatch, core, soul, accent, zoom, time, treeArea);

            // Layer by layer, not node by node: a name is never under its neighbour's setting, and
            // the sheet is not swapped for the font a hundred times a frame.
            foreach (PassiveLayout layout in tree.Layouts)
            {
                DrawPassiveNode(spriteBatch, treeArea, layout, layout == hovered, time);
            }

            foreach (PassiveLayout layout in tree.Layouts)
            {
                PassiveTreeArt.DrawNodeIcon(
                    spriteBatch, PassiveTreeArt.IconOf(layout.Node), layout.Spot.Shape, ToScreen(treeArea, layout.Spot), layout.State, zoom, treeArea);
            }

            // Names and costs belong to the near view; the far one is shapes and light.
            float near = MathHelper.Clamp((zoom - 0.7f) / 0.25f, 0f, 1f);

            if (near > 0f)
            {
                foreach (PassiveLayout layout in tree.Layouts)
                {
                    DrawWords(spriteBatch, treeArea, layout, near);
                }
            }

            DrawBanners(spriteBatch, treeArea, near);
            DrawLearnedFlash(spriteBatch, treeArea, time);

            const string Hint = "Drag to move  -  wheel to zoom";
            int hintWidth = (int)(FontAssets.MouseText.Value.MeasureString(Hint).X * 0.54f);
            PassiveTreeArt.DrawNight(
                spriteBatch, new Rectangle(treeArea.X + 2, treeArea.Bottom - 22, hintWidth + 14, 20), 0.85f, treeArea);
            EterniaUI.DrawText(
                spriteBatch,
                Hint,
                new Vector2(treeArea.X + 9, treeArea.Bottom - 19),
                EterniaUI.MutedText * 0.8f,
                0.54f);

            DrawViewKeys(spriteBatch, treeArea, compactLayout);

            if (hovered != null)
            {
                EterniaUI.QueueTooltip(
                    hovered.Node.Name,
                    GetTooltipLines(hovered.Node, hovered.State),
                    hovered.Color);
            }
        }

        // ---- The view -----------------------------------------------------------------------

        private static Point ToScreen(Rectangle treeArea, PassiveTreeLayout.Spot spot) =>
            ToScreen(treeArea, spot.X, spot.Y);

        private static Point ToScreen(Rectangle treeArea, float x, float y) =>
            new Point(
                treeArea.Center.X + (int)System.Math.Round(panX) + (int)System.Math.Round(x * zoom),
                treeArea.Center.Y + (int)System.Math.Round(panY) + (int)System.Math.Round(y * zoom));

        // The three keys at the canvas's foot, the nearest to the corner last.
        private static Rectangle ViewKey(Rectangle treeArea, int index, bool compactLayout)
        {
            int width = compactLayout ? 24 : 28;
            int height = compactLayout ? 22 : 26;

            return new Rectangle(
                treeArea.Right - 8 - (ViewSigns.Length - index) * (width + 4) + 4,
                treeArea.Bottom - 8 - height,
                width,
                height);
        }

        // Drag, wheel, keys, and the glide toward where the view was sent. True on the frame a
        // click ends (pressed and let go without dragging): with nodes this close together, a node
        // bought on the press would be bought by every drag that starts on one.
        private static bool HandleView(Rectangle treeArea, bool compactLayout, out bool onCanvas)
        {
            Point mouse = Main.MouseScreen.ToPoint();
            bool inArea = treeArea.Contains(mouse);
            int key = -1;

            for (int i = 0; i < ViewSigns.Length; i++)
            {
                if (ViewKey(treeArea, i, compactLayout).Contains(mouse))
                {
                    key = i;
                }
            }

            overTree = inArea;
            onCanvas = inArea && key < 0;

            if (inArea)
            {
                Main.LocalPlayer.mouseInterface = true;
            }

            bool left = Main.mouseLeft;
            bool clicked = false;

            if (left && !prevLeft && inArea)
            {
                if (key >= 0)
                {
                    PressViewKey(ViewSigns[key]);
                }
                else
                {
                    dragging = true;
                    dragMoved = false;
                    dragStart = mouse;
                    dragLast = mouse;
                }
            }
            else if (left && dragging)
            {
                panX += mouse.X - dragLast.X;
                panY += mouse.Y - dragLast.Y;
                targetPanX += mouse.X - dragLast.X;
                targetPanY += mouse.Y - dragLast.Y;

                if (System.Math.Abs(mouse.X - dragStart.X)
                    + System.Math.Abs(mouse.Y - dragStart.Y) > 6)
                {
                    dragMoved = true;
                }

                dragLast = mouse;
            }
            else if (!left)
            {
                clicked = dragging && !dragMoved && onCanvas;
                dragging = false;
                dragMoved = false;
            }

            prevLeft = left;

            if (wheelTurn != 0)
            {
                if (inArea)
                {
                    StepZoom(System.Math.Sign(wheelTurn), mouse.X - treeArea.Center.X, mouse.Y - treeArea.Center.Y);
                }

                wheelTurn = 0;
            }

            Glide();
            return clicked;
        }

        private static void PressViewKey(char sign)
        {
            SoundEngine.PlaySound(SoundID.MenuTick);

            if (sign == 'o')
            {
                targetPanX = 0f;
                targetPanY = 0f;
                targetZoom = 1f;
                return;
            }

            StepZoom(sign == '+' ? 1 : -1, 0f, 0f);
        }

        // One step closer or farther. What lies under (atX, atY), measured from the middle of the
        // canvas, stays under it; the last step out shows the whole tree instead.
        private static void StepZoom(int direction, float atX, float atY)
        {
            int step = System.Math.Clamp(ZoomStep() + direction, 0, ZoomSteps.Length - 1);
            float next = ZoomSteps[step];

            if (next == targetZoom)
            {
                return;
            }

            if (step == 0)
            {
                targetPanX = -(tree.Bounds.Left + tree.Bounds.Right) / 2f * next;
                targetPanY = -(tree.Bounds.Top + tree.Bounds.Bottom) / 2f * next;
            }
            else
            {
                targetPanX = atX - (atX - targetPanX) / targetZoom * next;
                targetPanY = atY - (atY - targetPanY) / targetZoom * next;
            }

            targetZoom = next;
        }

        private static int ZoomStep()
        {
            int step = 0;

            for (int i = 0; i < ZoomSteps.Length; i++)
            {
                if (ZoomSteps[i] <= targetZoom)
                {
                    step = i;
                }
            }

            return step;
        }

        // Sends the view to a branch: the first node of it that is not yours yet.
        private static void GlideTo(string affinity)
        {
            PassiveLayout goal = null;

            foreach (PassiveLayout layout in tree.Layouts)
            {
                if (layout.Node.AffinityType != affinity)
                {
                    continue;
                }

                goal = layout;

                if (layout.State != PassiveTreeArt.NodeState.Unlocked)
                {
                    break;
                }
            }

            if (goal != null)
            {
                targetZoom = 1f;
                targetPanX = -goal.Spot.X;
                targetPanY = -goal.Spot.Y;
            }
        }

        private static void Glide()
        {
            // The middle of the canvas never leaves the tree: there is no empty night to get lost in.
            targetPanX = System.Math.Clamp(targetPanX, -tree.Bounds.Right * targetZoom, -tree.Bounds.Left * targetZoom);
            targetPanY = System.Math.Clamp(targetPanY, -tree.Bounds.Bottom * targetZoom, -tree.Bounds.Top * targetZoom);

            const float Share = 0.24f;
            panX += (targetPanX - panX) * Share;
            panY += (targetPanY - panY) * Share;
            zoom += (targetZoom - zoom) * Share;

            if (System.Math.Abs(targetZoom - zoom) < 0.004f &&
                System.Math.Abs(targetPanX - panX) < 0.6f &&
                System.Math.Abs(targetPanY - panY) < 0.6f)
            {
                panX = targetPanX;
                panY = targetPanY;
                zoom = targetZoom;
            }
        }

        private static void DrawViewKeys(SpriteBatch spriteBatch, Rectangle treeArea, bool compactLayout)
        {
            Point mouse = Main.MouseScreen.ToPoint();
            int step = ZoomStep();

            for (int i = 0; i < ViewSigns.Length; i++)
            {
                Rectangle key = ViewKey(treeArea, i, compactLayout);
                bool enabled = ViewSigns[i] == 'o' || (ViewSigns[i] == '-' ? step > 0 : step < ZoomSteps.Length - 1);
                PassiveTreeArt.DrawViewKey(spriteBatch, key, ViewSigns[i], key.Contains(mouse), enabled);
            }
        }

        // ---- The nodes ----------------------------------------------------------------------

        // The node under the mouse, by its shape: the corners of a diamond's box are sky.
        private static PassiveLayout NodeUnder(Rectangle treeArea, Point mouse)
        {
            foreach (PassiveLayout layout in tree.Layouts)
            {
                Point at = ToScreen(treeArea, layout.Spot);
                int dx = System.Math.Abs(mouse.X - at.X), dy = System.Math.Abs(mouse.Y - at.Y);
                float reach = layout.Spot.Radius * zoom + 4f;

                bool under = layout.Spot.Shape == PassiveTreeLayout.Shape.Keystone
                    ? dx + dy <= reach
                    : dx * dx + dy * dy <= reach * reach;

                if (under)
                {
                    return layout;
                }
            }

            return null;
        }

        private static void Learn(PassiveLayout layout)
        {
            if (layout.State != PassiveTreeArt.NodeState.Available)
            {
                return;
            }

            if (ProgressionService.TryUnlockPassive(Main.LocalPlayer, layout.Node))
            {
                SoundEngine.PlaySound(SoundID.ResearchComplete);
                learned = layout;
                learnedAt = Main.GlobalTimeWrappedHourly;
            }
            else
            {
                SoundEngine.PlaySound(SoundID.MenuClose);
            }

            tree.Known = false;
        }

        // One path per prerequisite, or from the core for a branch's first node.
        private static void DrawPaths(
            SpriteBatch spriteBatch, Rectangle treeArea, PassiveLayout layout, Point core, float time)
        {
            Point to = ToScreen(treeArea, layout.Spot);

            if (layout.Parents.Count == 0)
            {
                PassiveTreeArt.DrawLink(spriteBatch, core, to, layout.Color, layout.State, zoom, time, treeArea);
                return;
            }

            foreach (PassiveLayout parent in layout.Parents)
            {
                // After a fan one owned parent is enough: only the path you came by is lit.
                PassiveTreeArt.NodeState state =
                    parent.State == PassiveTreeArt.NodeState.Unlocked && (layout.Ready || layout.State == PassiveTreeArt.NodeState.Unlocked)
                        ? layout.State
                        : PassiveTreeArt.NodeState.Locked;

                PassiveTreeArt.DrawLink(
                    spriteBatch, ToScreen(treeArea, parent.Spot), to, layout.Color, state, zoom, time, treeArea);
            }
        }

        private static void DrawPassiveNode(
            SpriteBatch spriteBatch, Rectangle treeArea, PassiveLayout layout, bool hovered, float time)
        {
            PassiveTreeArt.DrawSetting(
                spriteBatch,
                layout.Spot.Shape,
                ToScreen(treeArea, layout.Spot),
                layout.Color,
                layout.State,
                hovered,
                zoom,
                time,
                treeArea);
        }

        private static void DrawWords(
            SpriteBatch spriteBatch, Rectangle treeArea, PassiveLayout layout, float fade)
        {
            Point at = ToScreen(treeArea, layout.Spot);

            PassiveTreeArt.DrawName(
                spriteBatch,
                layout.NameLines,
                (int)(layout.Spot.LabelWidth * zoom),
                (int)(NameLineHeight * zoom),
                at,
                (int)(layout.Spot.Radius * zoom),
                layout.State,
                NameScale * zoom,
                fade,
                treeArea);

            if (layout.State != PassiveTreeArt.NodeState.Unlocked)
            {
                PassiveTreeArt.DrawCost(
                    spriteBatch, layout.Node.Cost, layout.Spot.Shape, at, layout.State, zoom, fade, treeArea);
            }
        }

        // Each branch's ribbon: its subclass and count beside its first node; from afar, its icon
        // and count beside its arm.
        private static void DrawBanners(SpriteBatch spriteBatch, Rectangle treeArea, float near)
        {
            foreach (AffinityGroup group in tree.Groups)
            {
                bool close = near > 0.5f;
                Rectangle banner = close ? group.NearBanner : group.FarBanner;

                if (banner.Width <= 0)
                {
                    continue;
                }

                Point corner = ToScreen(treeArea, banner.X, banner.Y);

                PassiveTreeArt.DrawBanner(
                    spriteBatch,
                    new Rectangle(corner.X, corner.Y, (int)(banner.Width * zoom), (int)(banner.Height * zoom)),
                    group.Color,
                    EterniaIcons.OfAffinity(group.Name),
                    close ? SubclassOf(group.Name) : null,
                    $"{group.Owned}/{group.Nodes.Count}",
                    close ? BannerScale * zoom : BannerScale * zoom * 2f,
                    System.Math.Abs(near * 2f - 1f),
                    treeArea);
            }
        }

        private static void DrawLearnedFlash(SpriteBatch spriteBatch, Rectangle treeArea, float time)
        {
            if (learned == null)
            {
                return;
            }

            float progress = (time - learnedAt) / LearnedSeconds;

            // Below 0 the game's clock has started its hour again.
            if (progress < 0f || progress >= 1f)
            {
                learned = null;
                return;
            }

            PassiveTreeArt.DrawLearned(
                spriteBatch, learned.Spot.Shape, ToScreen(treeArea, learned.Spot), learned.Color, progress, zoom, treeArea);
        }

        // ---- Laying it out ------------------------------------------------------------------

        // Lays the Soul's tree out once and keeps it until the Soul or the page's size changes (it
        // was laid out again on every frame), then asks what is owned only when that can have moved.
        private static void PrepareTree(
            List<PassiveNode> currentTree,
            SoulId activeSoul,
            Rectangle treeArea,
            EterniaStatsPlayer stats,
            EterniaLevelPlayer level)
        {
            if (currentTree == null || currentTree.Count == 0)
            {
                tree = null;
                return;
            }

            if (tree == null || tree.Soul != activeSoul || tree.Width != treeArea.Width || tree.Height != treeArea.Height)
            {
                List<AffinityGroup> groups = GroupPassivesByAffinity(currentTree);
                List<PassiveLayout> layouts = BuildLayouts(groups, treeArea);

                if (layouts.Count == 0)
                {
                    tree = null;
                    return;
                }

                LinkParents(activeSoul, layouts);
                tree = new TreeView(activeSoul, treeArea.Width, treeArea.Height, groups, layouts);
                PlaceBanners(treeArea);
                learned = null;
            }

            if (tree.Known &&
                tree.KnownOwned == stats.UnlockedPassives.Count &&
                tree.KnownPoints == level.passivePoints)
            {
                return;
            }

            foreach (AffinityGroup group in tree.Groups)
            {
                group.Owned = 0;
            }

            foreach (PassiveLayout layout in tree.Layouts)
            {
                layout.State = GetPassiveState(layout.Node, stats, level);
                layout.Ready = PassiveRegistry.PrerequisitesMet(activeSoul, layout.Node, stats.UnlockedPassives);

                if (layout.State == PassiveTreeArt.NodeState.Unlocked)
                {
                    layout.Group.Owned++;
                }
            }

            tree.Known = true;
            tree.KnownOwned = stats.UnlockedPassives.Count;
            tree.KnownPoints = level.passivePoints;
        }

        // The least a ring steps out: a keystone needs more sky than the rest. The layout pushes a
        // ring farther still when its nodes or their names would touch the ones before it.
        private static float TierStep(PassiveKind kind) => kind switch
        {
            PassiveKind.Keystone => 66f,
            _ => 50f
        };

        private static List<PassiveLayout> BuildLayouts(
            List<AffinityGroup> groups,
            Rectangle treeArea)
        {
            List<PassiveLayout> layouts =
                new List<PassiveLayout>();

            if (groups.Count == 0 ||
                treeArea.Width <= 0 ||
                treeArea.Height <= 0)
            {
                return layouts;
            }

            // A spiral: each branch is an arm that leaves the core and bends round it, so three
            // branches of thirteen rings fit the page (PassiveTreeLayout, D-073).
            const float hubRadius = PassiveTreeLayout.HubRadius;
            const float laneSpacing = PassiveTreeLayout.LaneSpacing;

            for (int b = 0; b < groups.Count; b++)
            {
                var rings = new List<List<PassiveTreeLayout.Spot>>();
                var steps = new List<float>();

                foreach (List<PassiveNode> tier in PassiveRegistry.BuildTiers(groups[b].Nodes))
                {
                    var ring = new List<PassiveTreeLayout.Spot>();

                    foreach (PassiveNode node in tier)
                    {
                        string[] lines = SplitName(node);
                        float width = 0f;

                        foreach (string line in lines)
                        {
                            width = System.Math.Max(width, FontAssets.MouseText.Value.MeasureString(line).X * NameScale);
                        }

                        var spot = new PassiveTreeLayout.Spot(
                            PassiveTreeLayout.ShapeOf(node.Cost, node.Kind == PassiveKind.Minor, node.Kind == PassiveKind.Keystone),
                            (int)System.Math.Ceiling(width),
                            lines.Length * NameLineHeight);

                        ring.Add(spot);
                        layouts.Add(new PassiveLayout(node, spot, lines, groups[b]));
                    }

                    rings.Add(ring);
                    steps.Add(TierStep(tier[0].Kind));
                }

                PassiveTreeLayout.PlaceBranch(
                    rings, steps, PassiveTreeLayout.AngleOf(b, groups.Count), hubRadius, laneSpacing);
            }

            return layouts;
        }

        // The name under a node, in two even lines when it is long. The affinity prefix is dropped
        // (it's obvious from the branch) so "Bleed Adept" reads as just "Adept".
        private static string[] SplitName(PassiveNode node)
        {
            string name = node.Name.StartsWith(node.AffinityType + " ")
                ? node.Name.Substring(node.AffinityType.Length + 1)
                : node.Name;

            return EterniaUI.SplitInTwo(name);
        }

        private static void LinkParents(SoulId activeSoul, List<PassiveLayout> layouts)
        {
            // Built by hand, not ToDictionary: a duplicate name (a data fault -- the Mage's
            // generated path nodes wrapped and collided until 2026-09-19) used to throw here,
            // and an exception in a layer aborts the rest of the interface, cursor included.
            var byName = new Dictionary<string, PassiveLayout>();

            foreach (PassiveLayout layout in layouts)
            {
                byName.TryAdd(layout.Node.Name, layout);
            }

            foreach (PassiveLayout layout in layouts)
            {
                foreach (string prerequisite in PassiveRegistry.GetPrerequisites(activeSoul, layout.Node))
                {
                    if (byName.TryGetValue(prerequisite, out PassiveLayout parent))
                    {
                        layout.Parents.Add(parent);
                    }
                }
            }
        }

        private const float BannerScale = 0.62f;

        // Finds each ribbon a place on the open sky, once: never over a node or a name.
        private static void PlaceBanners(Rectangle treeArea)
        {
            var nearTaken = new List<PassiveTreeLayout.Box>();
            var farTaken = new List<PassiveTreeLayout.Box>();
            const int Core = PassiveTreeLayout.CoreKeepOut;
            var core = new PassiveTreeLayout.Box(-Core, -Core, Core, Core);
            nearTaken.Add(core);
            farTaken.Add(core);

            foreach (PassiveLayout layout in tree.Layouts)
            {
                nearTaken.Add(layout.Spot.Body);
                nearTaken.Add(layout.Spot.Label);
                farTaken.Add(layout.Spot.Body);
            }

            // The far view shows this much of the canvas; its foot holds the keys and the hint.
            float far = ZoomSteps[0];
            float middleX = (tree.Bounds.Left + tree.Bounds.Right) / 2f;
            float middleY = (tree.Bounds.Top + tree.Bounds.Bottom) / 2f;
            float halfX = (treeArea.Width / 2f - 6f) / far;
            float halfY = (treeArea.Height / 2f - 6f) / far;
            var farLimits = new PassiveTreeLayout.Box(
                middleX - halfX, middleY - halfY, middleX + halfX, middleY + halfY - 36f / far);
            var nearLimits = new PassiveTreeLayout.Box(
                tree.Bounds.Left - 200f, tree.Bounds.Top - 60f, tree.Bounds.Right + 200f, tree.Bounds.Bottom + 60f);

            foreach (AffinityGroup group in tree.Groups)
            {
                List<PassiveLayout> own = tree.Layouts.FindAll(layout => layout.Group == group);

                if (own.Count == 0)
                {
                    continue;
                }

                float words = FontAssets.MouseText.Value.MeasureString(SubclassOf(group.Name) + "  20/20").X * BannerScale;

                group.NearBanner = FindBanner(nearTaken, 46 + (int)words, 28, own[0].Spot, nearLimits);
                group.FarBanner = FindBanner(farTaken, 184, 52, own[own.Count * 4 / 5].Spot, farLimits);
            }
        }

        private static Rectangle FindBanner(
            List<PassiveTreeLayout.Box> taken, int width, int height, PassiveTreeLayout.Spot near, PassiveTreeLayout.Box limits)
        {
            if (!PassiveTreeLayout.FindFree(taken, width, height, near.X, near.Y, limits, out int x, out int y))
            {
                return Rectangle.Empty;
            }

            taken.Add(new PassiveTreeLayout.Box(x, y, x + width, y + height));
            return new Rectangle(x, y, width, height);
        }

        // The subclass a branch leads to.
        private static string SubclassOf(string affinity)
        {
            foreach (KeyValuePair<string, string> pair in ClassPromotionRules.PromotionAffinity)
            {
                if (pair.Value == affinity)
                {
                    return pair.Key;
                }
            }

            return affinity;
        }

        // === v1 subclass gating =====================================================
        // For the v1 release only these affinity branches are shown in the passive tree
        // (and their affinity meters). The rest are HIDDEN, not deleted: the passive
        // data, player mechanics and weapons of the hidden subclasses all stay in the
        // code -- re-enabling one later is just adding its affinity back to this set.
        //   Warrior : Bleed (Swordsman), Combo (Fighter), Defense (Guardian/Escudero)
        //   Mage    : Elemental (5 element chains Fire/Ice/Lightning/Wind/Earth),
        //             Curse, Infinity (Infinity Mage)
        //             (Shadow / Necromancer and Arcane / Arcane Bard hidden: D-061)
        //   Ranger  : Energy, Bow, Gun             (Music / Virtuoso hidden)
        //   Summoner: Beast, Fusion, Tech          (Shadow left with the Necromancer,
        //             a Mage subclass since 2026-07-10, its own route since 2026-09-19)
        private static readonly HashSet<string> V1VisibleAffinities =
            new HashSet<string>
            {
                "Bleed", "Combo", "Defense",
                // Mage: Elemental (the five elements are nodes INSIDE it, not spokes), Curse and
                // Infinity (the Infinity Mage's mana path). Shadow, the Necromancer's route, is
                // closed until the Necromancer is finished (D-061, 2026-12-12).
                "Elemental", "Curse", "Infinity",
                "Energy", "Bow", "Gun",
                "Beast", "Fusion", "Tech"
            };

        // Shown only if it is in the allowlist AND its subclass is finished (D-061): a branch
        // the rules have closed must never be drawn as if it could be bought.
        private static bool IsAffinityVisible(string affinity) =>
            V1VisibleAffinities.Contains(affinity) &&
            ClassPromotionRules.IsAffinityOpen(affinity);

        private static List<AffinityGroup> GroupPassivesByAffinity(
            List<PassiveNode> passives)
        {
            return passives
                .Where(passive => IsAffinityVisible(passive.AffinityType))
                .GroupBy(passive => passive.AffinityType)
                .Select(group => new AffinityGroup(
                    group.Key,
                    group.ToList(),
                    GetAffinityColor(group.Key)))
                .ToList();
        }

        private static PassiveTreeArt.NodeState GetPassiveState(
            PassiveNode passive,
            EterniaStatsPlayer stats,
            EterniaLevelPlayer level)
        {
            if (stats.UnlockedPassives.Contains(passive.Name))
            {
                return PassiveTreeArt.NodeState.Unlocked;
            }

            SoulId soul =
                Main.LocalPlayer.GetModPlayer<EterniaPlayer>().ActiveSoul;

            if (!PassiveRegistry.PrerequisitesMet(soul, passive, stats.UnlockedPassives))
            {
                return PassiveTreeArt.NodeState.Locked;
            }

            if (level.passivePoints < passive.Cost)
            {
                return PassiveTreeArt.NodeState.NoPoints;
            }

            return PassiveTreeArt.NodeState.Available;
        }

        private static bool TryConsumeClick(Rectangle rect)
        {
            if (!rect.Contains(Main.MouseScreen.ToPoint()) ||
                !Main.mouseLeft ||
                !Main.mouseLeftRelease)
            {
                return false;
            }

            Main.mouseLeftRelease = false;
            return true;
        }

        private static IEnumerable<string> GetTooltipLines(
            PassiveNode passive,
            PassiveTreeArt.NodeState state)
        {
            yield return passive.Description;
            yield return passive.Cost == 1 ? "Cost: 1 point" : $"Cost: {passive.Cost} points";
            yield return $"+{passive.AffinityAmount} {passive.AffinityType} affinity: closer to {SubclassOf(passive.AffinityType)}";

            SoulId soul =
                Main.LocalPlayer.GetModPlayer<EterniaPlayer>().ActiveSoul;

            var reqStats =
                Main.LocalPlayer.GetModPlayer<EterniaStatsPlayer>();

            List<string> prereqs =
                PassiveRegistry.GetPrerequisites(soul, passive);

            if (prereqs.Count == 1)
            {
                bool met = reqStats.UnlockedPassives.Contains(prereqs[0]);
                yield return "Requires: " + prereqs[0]
                    + (met ? " (owned)" : "");
            }
            else if (prereqs.Count > 1)
            {
                yield return passive.RequiresAny ? "Requires ANY ONE of:" : "Requires ALL of:";

                foreach (string pr in prereqs)
                {
                    bool met = reqStats.UnlockedPassives.Contains(pr);
                    yield return "  - " + pr + (met ? " (owned)" : "");
                }
            }

            yield return state switch
            {
                PassiveTreeArt.NodeState.Unlocked => "Learned",
                PassiveTreeArt.NodeState.Available => "Click to learn it",
                PassiveTreeArt.NodeState.NoPoints => "You need more points for this one",
                _ => "Locked: learn what it requires first"
            };
        }

        private static IEnumerable<AffinityInfo> GetAffinities(
            SoulId soul,
            EterniaStatsPlayer stats)
        {
            AffinityInfo[] all = soul switch
            {
                SoulId.Warrior => new[]
                {
                    new AffinityInfo("Bleed", stats.BleedAffinity, GetAffinityColor("Bleed")),
                    new AffinityInfo("Combo", stats.ComboAffinity, GetAffinityColor("Combo")),
                    new AffinityInfo("Defense", stats.DefenseAffinity, GetAffinityColor("Defense")),
                    new AffinityInfo("Precision", stats.PrecisionAffinity, GetAffinityColor("Precision")),
                    new AffinityInfo("Rage", stats.RageAffinity, GetAffinityColor("Rage")),
                    new AffinityInfo("Control", stats.ControlAffinity, GetAffinityColor("Control"))
                },
                SoulId.Mage => new[]
                {
                    new AffinityInfo("Elemental", stats.ElementalAffinity, GetAffinityColor("Elemental")),
                    new AffinityInfo("Curse", stats.CurseAffinity, GetAffinityColor("Curse")),
                    new AffinityInfo("Infinity", stats.InfinityAffinity, GetAffinityColor("Infinity")),
                    new AffinityInfo("Shadow", stats.ShadowAffinity, GetAffinityColor("Shadow")),
                    new AffinityInfo("Arcane", stats.ArcaneAffinity, GetAffinityColor("Arcane"))
                },
                SoulId.Ranger => new[]
                {
                    new AffinityInfo("Energy", stats.EnergyAffinity, GetAffinityColor("Energy")),
                    new AffinityInfo("Bow", stats.BowAffinity, GetAffinityColor("Bow")),
                    new AffinityInfo("Gun", stats.GunAffinity, GetAffinityColor("Gun")),
                    new AffinityInfo("Music", stats.MusicAffinity, GetAffinityColor("Music"))
                },
                SoulId.Summoner => new[]
                {
                    new AffinityInfo("Beast", stats.BeastAffinity, GetAffinityColor("Beast")),
                    new AffinityInfo("Fusion", stats.FusionAffinity, GetAffinityColor("Fusion")),
                    new AffinityInfo("Tech", stats.TechAffinity, GetAffinityColor("Tech"))
                },
                _ => new AffinityInfo[0]
            };

            // v1: only the shipped subclass branches get an affinity meter.
            return all.Where(a => IsAffinityVisible(a.Name));
        }

        private static Color GetSoulColor(SoulId soul)
        {
            return soul switch
            {
                SoulId.Warrior => Color.OrangeRed,
                SoulId.Mage => Color.DeepSkyBlue,
                SoulId.Ranger => Color.LimeGreen,
                SoulId.Summoner => Color.MediumPurple,
                _ => Color.Gray
            };
        }

        internal static Color GetAffinityColor(string affinity)
        {
            return affinity switch
            {
                "Bleed" => Color.IndianRed,
                "Combo" => Color.Orange,
                "Defense" => Color.LightSkyBlue,
                "Precision" => Color.LimeGreen,
                "Rage" => Color.Red,
                "Control" => Color.Gold,
                "Elemental" => Color.OrangeRed,
                "Fire" => Color.OrangeRed,
                "Ice" => Color.Cyan,
                "Lightning" => Color.Yellow,
                "Wind" => Color.PaleGreen,
                "Earth" => Color.SandyBrown,
                "Curse" => Color.MediumVioletRed,
                "Infinity" => Color.DeepSkyBlue,
                "Arcane" => Color.Plum,
                "Energy" => Color.Cyan,
                "Bow" => Color.ForestGreen,
                "Gun" => Color.Silver,
                "Music" => Color.MediumPurple,
                "Beast" => Color.SandyBrown,
                "Fusion" => Color.LightSteelBlue,
                "Tech" => Color.LightGray,
                "Shadow" => Color.MediumPurple,
                _ => Color.White
            };
        }

        private sealed class AffinityGroup
        {
            public AffinityGroup(
                string name,
                List<PassiveNode> nodes,
                Color color)
            {
                Name = name;
                Nodes = nodes;
                Color = color;
            }

            public string Name { get; }

            public List<PassiveNode> Nodes { get; }

            public Color Color { get; }

            // How many of its nodes are yours, and where its ribbon hangs (near view, far view).
            public int Owned { get; set; }

            public Rectangle NearBanner { get; set; }

            public Rectangle FarBanner { get; set; }
        }

        // A node laid out: its place, its name cut into lines, what leads to it, and how it stands
        // with the player (asked again only when something changed).
        private sealed class PassiveLayout
        {
            public PassiveLayout(
                PassiveNode node,
                PassiveTreeLayout.Spot spot,
                string[] nameLines,
                AffinityGroup group)
            {
                Node = node;
                Spot = spot;
                NameLines = nameLines;
                Group = group;
            }

            public PassiveNode Node { get; }

            public PassiveTreeLayout.Spot Spot { get; }

            public string[] NameLines { get; }

            public AffinityGroup Group { get; }

            public Color Color => Group.Color;

            public List<PassiveLayout> Parents { get; } = new List<PassiveLayout>();

            public PassiveTreeArt.NodeState State { get; set; }

            public bool Ready { get; set; }
        }

        // A Soul's whole tree, laid out for one size of the page.
        private sealed class TreeView
        {
            public TreeView(
                SoulId soul,
                int width,
                int height,
                List<AffinityGroup> groups,
                List<PassiveLayout> layouts)
            {
                Soul = soul;
                Width = width;
                Height = height;
                Groups = groups;
                Layouts = layouts;
                Bounds = PassiveTreeLayout.BoundsOf(layouts.ConvertAll(layout => layout.Spot));
            }

            public SoulId Soul { get; }

            public int Width { get; }

            public int Height { get; }

            public List<AffinityGroup> Groups { get; }

            public List<PassiveLayout> Layouts { get; }

            public PassiveTreeLayout.Box Bounds { get; }

            public bool Known { get; set; }

            public int KnownOwned { get; set; }

            public int KnownPoints { get; set; }
        }

        private readonly struct AffinityInfo
        {
            public AffinityInfo(
                string name,
                int value,
                Color color)
            {
                Name = name;
                Value = value;
                Color = color;
            }

            public string Name { get; }

            public int Value { get; }

            public Color Color { get; }
        }
    }
}
