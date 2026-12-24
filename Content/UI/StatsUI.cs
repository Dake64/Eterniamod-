using System.Collections.Generic;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Souls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace Eternia.Content.UI
{
    // THE STAT PANEL. Owner, 2026-09-17, on a screenshot with 66 points in Precision: "crees que
    // esto se puede mejorar?" -- what it did not do:
    //   - spend more than one point per click (66 points were 66 clicks): click is +1,
    //     right-click +10, Shift-click everything, and a hint line says so;
    //   - say which stat is worth anything to YOUR class (a Warrior saw Focus next to Power as
    //     equals; a Summoner saw Precision, and minions never crit): an idle stat is dimmed and
    //     says why, and an advice line names your subclass's order;
    //   - read its numbers from one place: every rate is StatCatalog's, the same the maths
    //     applies, so the panel cannot lie by drift;
    //   - say that stat points are permanent (the Soul Reforge refunds passives, not stats).
    public class StatsUI : ModSystem
    {
        public static bool Visible;

        // Bulk spending (2026-09-17): right-click is ten, Shift-click is everything.
        private const int RightClickPoints = 10;

        // Each panel owns how it opens; the hub tab only decides WHICH one, so the "opening me
        // closes the others" rule lives with the panel rather than in the navigation layer.
        internal static void OpenPanel()
        {
            Visible = true;

            EterniaUI.CloseMajorPanelsExcept(
                EterniaUI.MajorPanel.Stats);
        }

        public override void Unload()
        {
            Visible = false;
        }

        public override void ModifyInterfaceLayers(
            List<GameInterfaceLayer> layers)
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
                        "Eternia: Stats UI",
                        () => EterniaUI.GuardedDraw("Stats UI", DrawUI),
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

            SoulId soul =
                player.GetModPlayer<EterniaPlayer>().ActiveSoul;

            string subclass =
                player.GetModPlayer<SubclassPlayer>().CurrentSubclass;

            SpriteBatch spriteBatch =
                Main.spriteBatch;

            // Roomier since 2026-09-17 (owner: "se ve muy amontonado... toda la letra un poquito
            // mas grande"): five cards of ~69 px, text a size up everywhere; 560 wide until
            // 2026-12-20, the hub page width (EterniaUI.HubPageWidth) since. The
            // height is the hub page height (628, the tallest page): the hub anchors its tab
            // strip just above that, and a taller page would slide up under the tabs -- it did,
            // at 660 ("ahora tapa con lo de arriba"). On a small screen the cards shrink and go
            // compact as before.
            Rectangle panel =
                EterniaUI.GetCenteredPanel(EterniaUI.HubPageWidth, EterniaUI.HubPageHeight, 32);

            if (panel.Contains(Main.MouseScreen.ToPoint()))
            {
                Main.LocalPlayer.mouseInterface = true;
            }

            Color accent =
                Color.Gold;

            EterniaUI.DrawPanel(spriteBatch, panel, accent);

            // The page's title (D-072): what waits to be spent, said plainly.
            EterniaUI.DrawPageTitle(
                spriteBatch,
                panel,
                EterniaIcons.Icon.Stats,
                "Character Stats",
                stats.StatPoints > 0
                    ? (stats.StatPoints == 1 ? "1 point to spend: every point is for keeps." : $"{stats.StatPoints} points to spend: every point is for keeps.")
                    : "No points to spend: every level brings more.",
                accent);

            if (EterniaUI.DrawCloseButton(spriteBatch, panel, accent))
            {
                Visible = false;
                return true;
            }

            // The point bar: the pills, the EXP bar, and the advice line for your class.
            Rectangle pointBar =
                new Rectangle(panel.X + 18, panel.Y + 80, panel.Width - 36, 84);

            Texture2D pixel =
                TextureAssets.MagicPixel.Value;

            // No bullet: this one holds the summary pills, and a stone next to them would
            // just be another thing competing for the left edge.
            EterniaUI.DrawInsetPlate(
                spriteBatch,
                pointBar,
                EterniaUI.Brand,
                EterniaUI.PanelSurface * 0.78f,
                false);

            DrawSummaryPills(
                spriteBatch,
                pointBar,
                level,
                stats);

            // Progress toward the next level, shown right where you spend the points.
            Rectangle expBar =
                new Rectangle(
                    pointBar.X + 10,
                    pointBar.Y + 38,
                    pointBar.Width - 20,
                    16);

            float expPercent =
                level.expToNextLevel <= 0
                    ? 0f
                    : System.Math.Clamp(
                        level.currentExp / (float)level.expToNextLevel, 0f, 1f);

            EterniaUI.DrawProgressBar(
                spriteBatch,
                expBar,
                expPercent,
                Color.DeepSkyBlue,
                $"EXP {level.currentExp} / {level.expToNextLevel}");

            // What to raise, for the class and subclass you are (StatCatalog.Advice).
            EterniaUI.DrawTrimmedText(
                spriteBatch,
                StatCatalog.Advice(soul, subclass),
                new Vector2(pointBar.X + 10, pointBar.Y + 62),
                pointBar.Width - 20,
                Color.Lerp(EterniaUI.MutedText, Color.White, 0.4f),
                0.56f);

            // The foot of the panel: how to spend, and that spending is for keeps.
            const int HintHeight = 40;

            int rowsTop =
                panel.Y + 176;

            int rowGap =
                panel.Height < 460 ? 6 : 12;

            int rowWidth = panel.Width - 36;
            int x = panel.X + 18;

            // The rows come from the catalogue: one per stat, in its order, with its colour.
            StatRow[] rows = new StatRow[StatCatalog.All.Length];

            for (int i = 0; i < rows.Length; i++)
            {
                StatDefinition stat = StatCatalog.All[i];
                rows[i] = new StatRow(stat, StatCatalog.PointsIn(stats, stat.Id));
            }

            int availableRowsHeight =
                System.Math.Max(
                    0,
                    panel.Bottom - rowsTop - 18 - HintHeight);

            int fittedRowHeight =
                (availableRowsHeight - rowGap * (rows.Length - 1)) /
                rows.Length;

            int rowHeight =
                System.Math.Clamp(fittedRowHeight, 28, 84);

            int totalInvested =
                StatCatalog.TotalInvested(stats);

            int lastBottom = rowsTop;

            for (int i = 0; i < rows.Length; i++)
            {
                int y =
                    rowsTop + i * (rowHeight + rowGap);

                int fittedHeight =
                    System.Math.Min(
                        rowHeight,
                        panel.Bottom - 12 - HintHeight - y);

                if (fittedHeight < 24)
                {
                    break;
                }

                DrawStatCard(
                    spriteBatch,
                    player,
                    new Rectangle(x, y, rowWidth, fittedHeight),
                    rows[i].Stat,
                    rows[i].Value,
                    soul,
                    totalInvested);

                lastBottom = y + fittedHeight;
            }

            DrawFootHints(
                spriteBatch,
                new Rectangle(x, System.Math.Max(lastBottom + 8, panel.Bottom - 14 - HintHeight), rowWidth, HintHeight));

            EterniaUI.DrawQueuedTooltip(spriteBatch);

            return true;
        }

        private static void DrawFootHints(SpriteBatch spriteBatch, Rectangle rect)
        {
            EterniaUI.DrawTrimmedText(
                spriteBatch,
                $"Click +1  ·  Right-click +{RightClickPoints}  ·  Shift-click: all",
                new Vector2(rect.X + 2, rect.Y),
                rect.Width - 4,
                Color.Lerp(EterniaUI.MutedText, Color.White, 0.4f),
                0.58f);

            EterniaUI.DrawTrimmedText(
                spriteBatch,
                "Stat points are permanent: the Soul Reforge refunds passives, not stats.",
                new Vector2(rect.X + 2, rect.Y + 20),
                rect.Width - 4,
                EterniaUI.MutedText,
                0.52f);
        }

        private static void DrawSummaryPills(
            SpriteBatch spriteBatch,
            Rectangle pointBar,
            EterniaLevelPlayer level,
            EterniaStatsPlayer stats)
        {
            string[] labels =
            {
                $"Level {level.level}",
                stats.StatPoints == 1 ? "1 point to spend" : $"{stats.StatPoints} points to spend",
                level.passivePoints == 1 ? "1 passive point" : $"{level.passivePoints} passive points"
            };

            // Each chip read by its picture first (2026-12-20).
            EterniaIcons.Icon[] icons =
            {
                EterniaIcons.OfSoul(Main.LocalPlayer.GetModPlayer<EterniaPlayer>().ActiveSoul),
                EterniaIcons.Icon.Stats,
                EterniaIcons.Icon.Passives
            };

            Color[] colors =
            {
                Color.DeepSkyBlue,
                Color.LightGreen,
                Color.MediumPurple
            };

            // Unspent points pulse, so you notice you have something to spend.
            bool[] unspent =
            {
                false,
                stats.StatPoints > 0,
                level.passivePoints > 0
            };

            Texture2D pixel =
                TextureAssets.MagicPixel.Value;

            float pulse =
                0.5f + 0.5f * (float)System.Math.Sin(
                    Main.GlobalTimeWrappedHourly * 3.5f);

            int gap = 8;
            int x = pointBar.X + 10;
            int width =
                System.Math.Max(
                    70,
                    (pointBar.Width - 20 - gap * (labels.Length - 1)) /
                    labels.Length);

            for (int i = 0; i < labels.Length; i++)
            {
                int pillRight =
                    i == labels.Length - 1
                        ? pointBar.Right - 10
                        : x + width;

                Rectangle pill =
                    new Rectangle(
                        x,
                        pointBar.Y + 7,
                        System.Math.Max(48, pillRight - x),
                        28);

                if (unspent[i])
                {
                    Rectangle glow = pill;
                    glow.Inflate(3, 3);

                    spriteBatch.Draw(
                        pixel,
                        glow,
                        colors[i] * (0.16f + 0.22f * pulse));
                }

                EterniaUI.DrawIconPill(
                    spriteBatch,
                    pill,
                    icons[i],
                    labels[i],
                    colors[i],
                    0.6f);

                x += width + gap;
            }
        }

        private static void DrawStatCard(
            SpriteBatch spriteBatch,
            Player player,
            Rectangle rect,
            StatDefinition stat,
            int value,
            SoulId soul,
            int totalInvested)
        {
            Texture2D pixel =
                TextureAssets.MagicPixel.Value;

            var stats =
                player.GetModPlayer<EterniaStatsPlayer>();

            bool canSpend =
                stats.StatPoints > 0;

            bool compact =
                rect.Height < 52;

            bool hover =
                rect.Contains(Main.MouseScreen.ToPoint());

            if (hover)
            {
                Main.LocalPlayer.mouseInterface = true;
            }

            // A stat that does nothing for your class is dimmed, and says why below.
            string idle = stat.IdleFor(soul);
            bool matters = idle == null;

            Color accent =
                matters
                    ? stat.Color
                    : Color.Lerp(stat.Color, new Color(110, 112, 120), 0.6f);

            EterniaUI.DrawInsetPlate(
                spriteBatch,
                rect,
                accent,
                hover
                    ? EterniaUI.PanelSurfaceAlt * 0.94f
                    : EterniaUI.PanelSurface * (matters ? 0.82f : 0.7f));

            int actionWidth =
                System.Math.Clamp(rect.Width / 3, 88, 126);

            int buttonSize =
                compact ? 22 : 28;

            int actionY =
                rect.Y + System.Math.Max(4, (rect.Height - buttonSize) / 2 - (compact ? 0 : 5));

            Rectangle button =
                new Rectangle(
                    rect.Right - 14 - buttonSize,
                    actionY,
                    buttonSize + 10,
                    buttonSize);

            Rectangle valuePill =
                new Rectangle(
                    rect.Right - actionWidth,
                    actionY,
                    System.Math.Max(34, actionWidth - button.Width - 8),
                    buttonSize);

            // The stat's icon (2026-12-20), twice the size on a full card; the words move over.
            int iconScale = compact ? 1 : 2;
            int iconSize = EterniaIcons.Cell * iconScale;

            EterniaIcons.Draw(
                spriteBatch,
                IconOf(stat.Id),
                new Vector2(rect.X + 10, rect.Y + (rect.Height - iconSize) / 2),
                iconScale,
                matters ? 1f : 0.45f);

            int textX = rect.X + 10 + iconSize + 8;

            float titleScale =
                compact ? 0.58f : 0.78f;

            EterniaUI.DrawTrimmedText(
                spriteBatch,
                stat.Name,
                new Vector2(
                    textX,
                    rect.Y + (compact ? 6 : 9)),
                rect.Right - actionWidth - 10 - textX,
                matters ? Color.White : EterniaUI.MutedText,
                titleScale);

            // An idle stat wears a tag by its name; the reason is the line below and the tooltip.
            if (!matters && !compact)
            {
                int nameWidth =
                    (int)(FontAssets.MouseText.Value.MeasureString(stat.Name).X * titleScale);

                EterniaUI.DrawPill(
                    spriteBatch,
                    new Rectangle(textX + nameWidth + 10, rect.Y + 10, 122, 18),
                    "NO EFFECT FOR YOU",
                    EterniaUI.MutedText,
                    0.42f);
            }

            // Primary line: what this stat is ALREADY giving you.
            string effectText =
                value > 0
                    ? stat.Describe(value)
                    : "Not invested yet";

            EterniaUI.DrawTrimmedText(
                spriteBatch,
                effectText,
                new Vector2(textX, rect.Y + (compact ? 26 : 33)),
                rect.Right - actionWidth - 12 - textX,
                value > 0
                    ? Color.Lerp(accent, Color.White, 0.55f)
                    : EterniaUI.MutedText,
                compact ? 0.5f : 0.64f);

            // Secondary line: the rate per point -- or, for an idle stat, why it is idle.
            if (!compact)
            {
                EterniaUI.DrawTrimmedText(
                    spriteBatch,
                    // With points waiting, the card says what the NEXT one gives -- before you
                    // click, not only in the tooltip (2026-12-20).
                    !matters
                        ? $"Does nothing for you: {idle}. ({stat.PerPoint} per point)"
                        : canSpend
                            ? $"{stat.PerPoint} per point   ·   with the next one: {stat.Describe(value + 1)}"
                            : $"{stat.PerPoint} per point",
                    new Vector2(textX, rect.Y + 55),
                    rect.Right - actionWidth - 12 - textX,
                    matters ? EterniaUI.MutedText * 0.9f : Color.Lerp(stat.Color, Color.White, 0.3f) * 0.9f,
                    0.52f);
            }

            EterniaUI.DrawPill(
                spriteBatch,
                valuePill,
                value.ToString(),
                accent,
                compact ? 0.56f : 0.72f);

            // The share of everything you have invested that sits in this stat.
            if (!compact && totalInvested > 0)
            {
                Rectangle share =
                    new Rectangle(valuePill.X, valuePill.Bottom + 6, valuePill.Width, 4);

                spriteBatch.Draw(pixel, share, EterniaUI.PanelShadow * 0.8f);

                int lit =
                    (int)System.Math.Round(share.Width * (value / (float)totalInvested));

                if (lit > 0)
                {
                    spriteBatch.Draw(
                        pixel,
                        new Rectangle(share.X, share.Y, lit, share.Height),
                        accent * 0.9f);
                }
            }

            // Nudge the eye toward "+" while points are waiting to be spent.
            if (canSpend)
            {
                float pulse =
                    0.5f + 0.5f * (float)System.Math.Sin(
                        Main.GlobalTimeWrappedHourly * 4f);

                Rectangle buttonGlow = button;
                buttonGlow.Inflate(3, 3);

                spriteBatch.Draw(
                    pixel,
                    buttonGlow,
                    accent * (0.16f + 0.22f * pulse));
            }

            // Click +1, right-click +10, Shift-click everything (2026-09-17).
            bool shift =
                Main.keyState.IsKeyDown(Keys.LeftShift) ||
                Main.keyState.IsKeyDown(Keys.RightShift);

            bool hoverButton =
                button.Contains(Main.MouseScreen.ToPoint());

            int toSpend = 0;

            if (EterniaUI.DrawButton(
                spriteBatch,
                button,
                "+",
                accent,
                canSpend))
            {
                toSpend = shift ? int.MaxValue : 1;
            }
            else if (canSpend && hoverButton && Main.mouseRight && Main.mouseRightRelease)
            {
                Main.mouseRightRelease = false;
                toSpend = shift ? int.MaxValue : RightClickPoints;
            }

            if (toSpend > 0 &&
                ProgressionService.TrySpendStatPoints(player, stat.Id, toSpend) > 0)
            {
                SoundEngine.PlaySound(SoundID.MenuTick);
            }

            if (hover)
            {
                var lines = new List<string>
                {
                    value > 0
                        ? $"Now: {stat.Describe(value)}"
                        : "Not invested yet.",
                    $"Per point: {stat.PerPoint}",
                    canSpend
                        ? $"Next point: {stat.Describe(value + 1)}"
                        : "No stat points available."
                };

                if (stats.StatPoints >= 2)
                {
                    int bulk = System.Math.Min(RightClickPoints, stats.StatPoints);
                    lines.Add($"+{bulk} points: {stat.Describe(value + bulk)}");
                }

                lines.Add(
                    matters
                        ? "Counts for your class."
                        : $"Does nothing for your class: {idle}.");

                lines.Add($"Click +1, right-click +{RightClickPoints}, Shift-click all. Points are permanent.");

                EterniaUI.QueueTooltip(
                    stat.Name,
                    lines,
                    accent);
            }
        }

        private static EterniaIcons.Icon IconOf(StatId id) => id switch
        {
            StatId.Vitality => EterniaIcons.Icon.Heart,
            StatId.Power => EterniaIcons.Icon.Star,
            StatId.Precision => EterniaIcons.Icon.Crosshair,
            StatId.Agility => EterniaIcons.Icon.Dash,
            _ => EterniaIcons.Icon.ManaStar,
        };

        private readonly struct StatRow
        {
            public StatRow(StatDefinition stat, int value)
            {
                Stat = stat;
                Value = value;
            }

            public StatDefinition Stat { get; }

            public int Value { get; }
        }
    }
}
