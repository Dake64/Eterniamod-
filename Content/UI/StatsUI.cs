using System.Collections.Generic;
using Eternia.Content.Players;
using Eternia.Content.Passives;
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
    //
    // Since 2026-12-23 (owner, on the Passive Tree and the Codex: "mejora el indice de soul y stats
    // para que se vean igual") the left half is the star of the five stats (StatStar) and the cards
    // stand beside it; a stone of the star and the key of its card spend the same way.
    public class StatsUI : ModSystem
    {
        public static bool Visible;

        // Bulk spending (2026-09-17): right-click is ten, Shift-click is everything.
        private const int RightClickPoints = 10;

        // The stone that last took a point, and when: it flashes once.
        private const float SpentSeconds = 0.7f;
        private static int spentOn = -1;
        private static float spentAt;

        // Each panel owns how it opens; the hub tab only decides WHICH one, so the "opening me
        // closes the others" rule lives with the panel rather than in the navigation layer.
        internal static void OpenPanel()
        {
            Visible = true;
            spentOn = -1;
            StatStar.Fold();

            EterniaUI.CloseMajorPanelsExcept(
                EterniaUI.MajorPanel.Stats);
        }

        public override void Unload()
        {
            Visible = false;
            spentOn = -1;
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
            // mas grande"). The size is the hub page's (EterniaUI.HubPageWidth x HubPageHeight): the
            // hub anchors its tab strip just above that, and a taller page would slide up under the
            // tabs -- it did, at 660 ("ahora tapa con lo de arriba"). On a small screen the cards
            // shrink and go compact.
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

            Rectangle content =
                new Rectangle(panel.X + 18, panel.Y + 68, panel.Width - 36, panel.Height - 68 - 18);

            // Too narrow for both halves, the cards stay: they are what spends.
            bool starFits = content.Width >= 600;
            int leftWidth = starFits ? System.Math.Clamp((int)(content.Width * (content.Width >= 860 ? 0.46f : 0.41f)), 250, 428) : content.Width;

            Rectangle left = new Rectangle(content.X, content.Y, leftWidth, content.Height);
            Rectangle right =
                starFits
                    ? new Rectangle(left.Right + 16, content.Y, content.Right - left.Right - 16, content.Height)
                    : new Rectangle(content.X, content.Y + 30, content.Width, content.Height - 30);

            // --- Left: the level, the key to your passive points, the star -------------------------
            EterniaUI.DrawProgressBar(
                spriteBatch,
                new Rectangle(left.X, left.Y, left.Width, 22),
                level.expToNextLevel <= 0
                    ? 0f
                    : System.Math.Clamp(level.currentExp / (float)level.expToNextLevel, 0f, 1f),
                Color.DeepSkyBlue,
                $"Level {level.level}   ·   EXP {level.currentExp} / {level.expToNextLevel}");

            // The rows come from the catalogue: one per stat, in its order, with its colour.
            StatRow[] rows = new StatRow[StatCatalog.All.Length];
            int[] values = new int[rows.Length];

            for (int i = 0; i < rows.Length; i++)
            {
                StatDefinition stat = StatCatalog.All[i];
                values[i] = StatCatalog.PointsIn(stats, stat.Id);
                rows[i] = new StatRow(stat, values[i]);
            }

            Point mouse = Main.MouseScreen.ToPoint();
            float time = Main.GlobalTimeWrappedHourly;
            int unspent = stats.StatPoints;
            int stone = -1;
            int skyTop = left.Y + 32;

            if (starFits)
            {
                if (level.passivePoints > 0)
                {
                    if (EterniaUI.DrawGoldButton(
                        spriteBatch,
                        new Rectangle(left.X, left.Y + 28, left.Width, 32),
                        EterniaIcons.Icon.Passives,
                        level.passivePoints == 1 ? "1 passive point" : $"{level.passivePoints} passive points",
                        "Open Passives  >"))
                    {
                        PassiveUI.OpenPanel();
                        return true;
                    }

                    skyTop = left.Y + 70;
                }

                Rectangle sky = new Rectangle(left.X + 2, skyTop, left.Width - 4, left.Bottom - 2 - skyTop);
                StatStar.Place(sky);
                stone = StatStar.Under(mouse);

                float since = (time - spentAt) / SpentSeconds;

                StatStar.Draw(
                    spriteBatch, sky, values, soul, SoulColor(soul), unspent, stone >= 0 ? stone : CardUnder(right, rows.Length, mouse), spentOn, since, time);
            }

            // --- Right: what to raise, for the class and subclass you are (StatCatalog.Advice) -------
            EterniaUI.DrawTrimmedText(
                spriteBatch,
                StatCatalog.Advice(soul, subclass),
                new Vector2(right.X + 2, right.Y + 3),
                right.Width - 4,
                Color.Lerp(EterniaUI.MutedText, Color.White, 0.5f),
                0.58f);

            for (int i = 0; i < rows.Length; i++)
            {
                Rectangle card = CardAt(right, rows.Length, i);

                if (card.Height < 24)
                {
                    break;
                }

                DrawStatCard(spriteBatch, player, card, rows[i].Stat, i, rows[i].Value, soul, StatCatalog.TotalInvested(stats), i == stone);
            }

            // A stone of the star spends as its card's key does; one that is no use to your class does
            // not, so nobody wastes a point on a stray click.
            if (stone >= 0)
            {
                bool can = unspent > 0 && rows[stone].Stat.Matters(soul);
                bool clicked = can && Main.mouseLeft && Main.mouseLeftRelease;

                if (clicked)
                {
                    Main.mouseLeftRelease = false;
                }

                Spend(player, rows[stone].Stat, stone, clicked, true, can);
                QueueStatTooltip(rows[stone].Stat, rows[stone].Value, soul, unspent);
            }

            DrawFootHints(spriteBatch, new Rectangle(right.X, right.Bottom - HintHeight, right.Width, HintHeight));

            EterniaUI.DrawQueuedTooltip(spriteBatch);

            return true;
        }

        // The foot of the cards: how to spend, and that spending is for keeps.
        private const int HintHeight = 40;

        private static Rectangle CardAt(Rectangle column, int count, int index)
        {
            const int AdviceHeight = 26;
            int rowGap = column.Height < 400 ? 5 : 9;
            int availableRowsHeight = System.Math.Max(0, column.Height - AdviceHeight - HintHeight - 6);
            int fittedRowHeight = (availableRowsHeight - rowGap * (count - 1)) / count;
            int rowHeight = System.Math.Clamp(fittedRowHeight, 28, 84);
            int y = column.Y + AdviceHeight + index * (rowHeight + rowGap);

            return new Rectangle(column.X, y, column.Width, System.Math.Min(rowHeight, column.Bottom - HintHeight - y));
        }

        private static int CardUnder(Rectangle column, int count, Point mouse)
        {
            for (int i = 0; i < count; i++)
            {
                if (CardAt(column, count, i).Contains(mouse))
                {
                    return i;
                }
            }

            return -1;
        }

        private static Color SoulColor(SoulId soul) => soul switch
        {
            SoulId.Warrior => Color.OrangeRed,
            SoulId.Mage => Color.DeepSkyBlue,
            SoulId.Ranger => Color.LimeGreen,
            SoulId.Summoner => Color.MediumPurple,
            _ => Color.Gray
        };

        private static void DrawFootHints(SpriteBatch spriteBatch, Rectangle rect)
        {
            EterniaUI.DrawTrimmedText(
                spriteBatch,
                $"Click +1  ·  Right-click +{RightClickPoints}  ·  Shift-click: all",
                new Vector2(rect.X + 2, rect.Y + 2),
                rect.Width - 4,
                Color.Lerp(EterniaUI.MutedText, Color.White, 0.4f),
                0.58f);

            EterniaUI.DrawTrimmedText(
                spriteBatch,
                "Stat points are permanent: the Soul Reforge refunds passives, not stats.",
                new Vector2(rect.X + 2, rect.Y + 22),
                rect.Width - 4,
                EterniaUI.MutedText,
                0.52f);
        }

        // Click +1, right-click +10, Shift-click everything (2026-09-17), on a card's key or a stone.
        private static void Spend(Player player, StatDefinition stat, int index, bool clicked, bool over, bool canSpend)
        {
            bool shift =
                Main.keyState.IsKeyDown(Keys.LeftShift) ||
                Main.keyState.IsKeyDown(Keys.RightShift);

            int toSpend = 0;

            if (clicked)
            {
                toSpend = shift ? int.MaxValue : 1;
            }
            else if (canSpend && over && Main.mouseRight && Main.mouseRightRelease)
            {
                Main.mouseRightRelease = false;
                toSpend = shift ? int.MaxValue : RightClickPoints;
            }

            if (toSpend > 0 &&
                ProgressionService.TrySpendStatPoints(player, stat.Id, toSpend) > 0)
            {
                SoundEngine.PlaySound(SoundID.MenuTick);
                spentOn = index;
                spentAt = Main.GlobalTimeWrappedHourly;
            }
        }

        private static void DrawStatCard(
            SpriteBatch spriteBatch,
            Player player,
            Rectangle rect,
            StatDefinition stat,
            int index,
            int value,
            SoulId soul,
            int totalInvested,
            bool lit)
        {
            int unspent = player.GetModPlayer<EterniaStatsPlayer>().StatPoints;
            bool canSpend = unspent > 0;
            bool compact = rect.Height < 52;
            bool threeLines = rect.Height >= 70;
            bool hover = rect.Contains(Main.MouseScreen.ToPoint());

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
                hover || lit
                    ? EterniaUI.PanelSurfaceAlt * 0.94f
                    : EterniaUI.PanelSurface * (matters ? 0.82f : 0.7f),
                false);

            // --- Its stone, the same as on the star -------------------------------------------------
            Point stone = new Point((rect.X + (compact ? 26 : 40)) / 2 * 2, rect.Center.Y / 2 * 2);
            float time = Main.GlobalTimeWrappedHourly;

            if (!compact)
            {
                PassiveTreeArt.DrawSetting(
                    spriteBatch,
                    threeLines ? PassiveTreeLayout.Shape.Master : PassiveTreeLayout.Shape.Small,
                    stone,
                    stat.Color,
                    matters && value > 0 ? PassiveTreeArt.NodeState.Unlocked :
                    matters && canSpend ? PassiveTreeArt.NodeState.Available :
                    PassiveTreeArt.NodeState.Locked,
                    hover || lit,
                    1f,
                    time,
                    rect);
            }

            EterniaIcons.DrawClipped(spriteBatch, IconOf(stat.Id), stone.ToVector2(), 1f, matters ? 1f : 0.45f, rect);

            // --- What it has and the key that feeds it, on the right ---------------------------------
            int buttonSize = compact ? 22 : 30;

            Rectangle button =
                new Rectangle(
                    rect.Right - 12 - buttonSize,
                    rect.Center.Y - buttonSize / 2,
                    buttonSize,
                    buttonSize);

            float valueScale = compact ? 0.72f : 1f;
            string points = value.ToString();
            int valueWidth = (int)(FontAssets.MouseText.Value.MeasureString(points).X * valueScale);

            EterniaUI.DrawText(
                spriteBatch,
                points,
                new Vector2(button.X - 14 - valueWidth, rect.Center.Y - (compact ? 10 : 13)),
                !matters ? EterniaUI.MutedText : value > 0 ? Color.Lerp(accent, Color.White, 0.3f) : new Color(150, 140, 180),
                valueScale);

            int textX = rect.X + (compact ? 48 : 78);
            int textWidth = button.X - 22 - System.Math.Max(valueWidth, 30) - textX;

            float titleScale =
                compact ? 0.58f : 0.78f;

            EterniaUI.DrawTrimmedText(
                spriteBatch,
                stat.Name,
                new Vector2(textX, rect.Y + (compact ? 6 : 8)),
                textWidth,
                matters ? Color.White : EterniaUI.MutedText,
                titleScale);

            // An idle stat wears a tag by its name; the reason is the line below and the tooltip.
            if (!matters && !compact)
            {
                int nameWidth =
                    (int)(FontAssets.MouseText.Value.MeasureString(stat.Name).X * titleScale);

                if (nameWidth + 134 <= textWidth)
                {
                    EterniaUI.DrawPill(
                        spriteBatch,
                        new Rectangle(textX + nameWidth + 10, rect.Y + 9, 122, 18),
                        "NO EFFECT FOR YOU",
                        EterniaUI.MutedText,
                        0.42f);
                }
            }

            // Primary line: what this stat is ALREADY giving you.
            EterniaUI.DrawTrimmedText(
                spriteBatch,
                value > 0
                    ? stat.Describe(value)
                    : matters || compact || threeLines
                        ? "Not invested yet"
                        : $"Does nothing for you: {idle}.",
                new Vector2(textX, rect.Y + (compact ? 24 : 32)),
                textWidth,
                value > 0
                    ? Color.Lerp(accent, Color.White, 0.55f)
                    : EterniaUI.MutedText,
                compact ? 0.5f : 0.64f);

            // Secondary line: with points waiting, what the NEXT one leaves you with -- before you click,
            // not only in the tooltip (2026-12-20); the rate per point without; or why it is idle.
            if (threeLines)
            {
                EterniaUI.DrawTrimmedText(
                    spriteBatch,
                    !matters
                        ? $"Does nothing for you: {idle}."
                        : canSpend
                            ? $"next: {stat.Describe(value + 1)}"
                            : $"{stat.PerPoint} per point",
                    new Vector2(textX, rect.Y + 52),
                    textWidth,
                    matters ? (canSpend ? EterniaUI.GoldLight * 0.85f : EterniaUI.MutedText * 0.9f) : EterniaUI.MutedText * 0.9f,
                    0.54f);

                // The share of everything you have invested that sits in this stat.
                if (rect.Height >= 78 && totalInvested > 0)
                {
                    PassiveTreeArt.DrawVein(
                        spriteBatch,
                        new Rectangle(textX, rect.Bottom - 13, textWidth, 10),
                        value / (float)totalInvested,
                        accent);
                }
            }

            // Nudge the eye toward "+" while points are waiting to be spent.
            if (canSpend && matters)
            {
                float pulse =
                    0.5f + 0.5f * (float)System.Math.Sin(time * 4f);

                Rectangle buttonGlow = button;
                buttonGlow.Inflate(4, 4);

                EterniaUI.DrawBorder(spriteBatch, buttonGlow, EterniaUI.GoldLight * (0.2f + 0.5f * pulse), 2);
            }

            bool overKey = button.Contains(Main.MouseScreen.ToPoint());
            bool clicked = EterniaUI.DrawButton(spriteBatch, button, "", accent, canSpend);
            DrawPlus(spriteBatch, button, canSpend ? Color.White : new Color(120, 116, 134));
            Spend(player, stat, index, clicked, overKey, canSpend);

            if (hover)
            {
                QueueStatTooltip(stat, value, soul, unspent);
            }
        }

        // The font's own "+" is a speck at a key's size: this one is drawn, in pixels of 2x2.
        private static void DrawPlus(SpriteBatch spriteBatch, Rectangle key, Color color)
        {
            Point center = key.Center;
            int arm = key.Width >= 28 ? 7 : 5;

            Bar(center.X - arm - 2, center.Y - 4, arm * 2 + 4, 8, new Color(20, 14, 34));
            Bar(center.X - 4, center.Y - arm - 2, 8, arm * 2 + 4, new Color(20, 14, 34));
            Bar(center.X - arm, center.Y - 2, arm * 2, 4, color);
            Bar(center.X - 2, center.Y - arm, 4, arm * 2, color);

            void Bar(int x, int y, int width, int height, Color shade) =>
                spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(x, y, width, height), shade);
        }

        private static void QueueStatTooltip(StatDefinition stat, int value, SoulId soul, int unspent)
        {
            string idle = stat.IdleFor(soul);

            var lines = new List<string>
            {
                value > 0
                    ? $"Now: {stat.Describe(value)}"
                    : "Not invested yet.",
                $"Per point: {stat.PerPoint}",
                unspent > 0
                    ? $"Next point: {stat.Describe(value + 1)}"
                    : "No stat points available."
            };

            if (unspent >= 2)
            {
                int bulk = System.Math.Min(RightClickPoints, unspent);
                lines.Add($"+{bulk} points: {stat.Describe(value + bulk)}");
            }

            lines.Add(
                idle == null
                    ? "Counts for your class."
                    : $"Does nothing for your class: {idle}.");

            lines.Add($"Click +1, right-click +{RightClickPoints}, Shift-click all. Points are permanent.");

            EterniaUI.QueueTooltip(stat.Name, lines, stat.Color);
        }

        internal static EterniaIcons.Icon IconOf(StatId id) => id switch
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
