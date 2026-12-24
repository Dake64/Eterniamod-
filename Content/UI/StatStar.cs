using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.GameContent;

using Eternia.Content.Passives;
using Eternia.Content.Progression;
using Eternia.Content.Souls;

namespace Eternia.Content.UI
{
    // THE STAR OF YOUR FIVE STATS (2026-12-23), the left half of the Stats page, on the Passive Tree's
    // sky. The owner, on the Tree and the Codex: "mejora el indice de soul y stats para que se vean
    // igual". Each stat is a stone at a point of the star, and the figure inside reaches toward the
    // stones you have fed: its shape IS your build, read at a glance. The heart holds the points that
    // wait to be spent.
    //
    // The figure is measured against your highest stat (points have no ceiling), so it shows how you
    // share them, not how many you have: the number under each stone says that.
    //
    // Only drawing: StatsUI decides what a click spends.
    public static class StatStar
    {
        private const PassiveTreeLayout.Shape Heart = PassiveTreeLayout.Shape.Master;
        private const int WordsHeight = 34;

        // A stat with nothing in it still shows a point of the figure.
        private const float Least = 0.08f;

        private static readonly Point[] places = new Point[5];
        private static readonly Point[] figure = new Point[5];
        private static readonly float[] shown = new float[5];
        private static Point heart;
        private static int radius;

        // Big gems when there is sky for them; on a small window, the tree's own stones.
        private static PassiveTreeLayout.Shape stoneShape;

        // The figure unfolds from the heart when the page opens.
        public static void Fold() => Array.Clear(shown, 0, shown.Length);

        // =====================================================
        // WHERE EVERYTHING GOES
        // =====================================================

        public static void Place(Rectangle area)
        {
            stoneShape = PassiveTreeLayout.Shape.Keystone;
            radius = Reach(area);

            if (radius < 140)
            {
                stoneShape = PassiveTreeLayout.Shape.Master;
                radius = Reach(area);
            }
            heart = new Point(
                area.Center.X / 2 * 2,
                (area.Y + (area.Height - WordsHeight - (int)(1.809f * radius)) / 2 + radius) / 2 * 2);

            for (int i = 0; i < places.Length; i++)
            {
                places[i] = On(i, radius);
            }
        }

        // A five-pointed star stands 1.809 of its radius tall and 1.902 wide.
        private static int Reach(Rectangle area)
        {
            int stone = PassiveTreeLayout.RadiusOf(stoneShape);

            return Math.Min(
                (int)((area.Height - stone * 2 - WordsHeight - 16) / 1.809f),
                (int)((area.Width - stone * 2 - 16) / 1.902f));
        }

        private static Point On(int index, float distance)
        {
            double angle = -Math.PI / 2 + index * Math.PI * 2 / places.Length;

            return new Point(
                heart.X + 2 * (int)Math.Round(Math.Cos(angle) * distance / 2.0),
                heart.Y + 2 * (int)Math.Round(Math.Sin(angle) * distance / 2.0));
        }

        // The stone under the cursor, or -1.
        public static int Under(Point mouse)
        {
            for (int i = 0; i < places.Length; i++)
            {
                if (Math.Abs(mouse.X - places[i].X) + Math.Abs(mouse.Y - places[i].Y) <= PassiveTreeLayout.RadiusOf(stoneShape) + 4)
                {
                    return i;
                }
            }

            return -1;
        }

        // =====================================================
        // THE DRAWING
        // =====================================================

        public static void Draw(
            SpriteBatch spriteBatch,
            Rectangle area,
            int[] values,
            SoulId soul,
            Color accent,
            int unspent,
            int hovered,
            int spentOn,
            float spentProgress,
            float time)
        {
            PassiveTreeArt.DrawSky(spriteBatch, area, time * 3f, 0f, time);

            float inner = PassiveTreeLayout.RadiusOf(Heart) + 6;
            float outer = Math.Max(inner + 10, radius - PassiveTreeLayout.RadiusOf(stoneShape) - 6);

            int highest = 1;

            foreach (int value in values)
            {
                highest = Math.Max(highest, value);
            }

            for (int i = 0; i < places.Length; i++)
            {
                float share = Math.Max(Least, values[i] / (float)highest);
                shown[i] += (share - shown[i]) * 0.14f;
                figure[i] = On(i, inner + (outer - inner) * shown[i]);
                PassiveTreeArt.DrawMist(spriteBatch, places[i], StatCatalog.All[i].Color, values[i] > 0, 1.1f, area);
            }

            // --- The measure: the star's own outline, and half of it -----------------------------
            for (int i = 0; i < places.Length; i++)
            {
                int after = (i + 1) % places.Length;
                Dots(spriteBatch, On(i, outer), On(after, outer), new Color(104, 94, 140), area);
                Dots(spriteBatch, On(i, (inner + outer) / 2f), On(after, (inner + outer) / 2f), new Color(66, 60, 96), area);
            }

            // --- The figure ------------------------------------------------------------------------
            FillFigure(spriteBatch, Color.Lerp(accent, Color.White, 0.15f) * 0.2f, area);

            for (int i = 0; i < places.Length; i++)
            {
                Edge(spriteBatch, figure[i], figure[(i + 1) % places.Length], EterniaUI.GoldLight, area);
            }

            for (int i = 0; i < places.Length; i++)
            {
                StatDefinition stat = StatCatalog.All[i];
                bool matters = stat.Matters(soul);

                // What is left of the way to the stone: gold and walking when a point can go there.
                PassiveTreeArt.DrawLink(
                    spriteBatch,
                    figure[i],
                    places[i],
                    stat.Color,
                    matters && unspent > 0 ? PassiveTreeArt.NodeState.Available : PassiveTreeArt.NodeState.Locked,
                    1f,
                    time,
                    area);
                PassiveTreeArt.DrawLink(
                    spriteBatch,
                    On(i, inner - 6),
                    figure[i],
                    stat.Color,
                    values[i] > 0 ? PassiveTreeArt.NodeState.Unlocked : PassiveTreeArt.NodeState.Locked,
                    1f,
                    time,
                    area);
                PassiveTreeArt.DrawGem(spriteBatch, figure[i], matters ? stat.Color : new Color(96, 90, 116), area);
            }

            // --- The heart ----------------------------------------------------------------------------
            if (unspent > 0)
            {
                PassiveTreeArt.DrawChosen(spriteBatch, heart, PassiveTreeLayout.RadiusOf(Heart), EterniaUI.Gold, time, area);
                PassiveTreeArt.DrawHeart(spriteBatch, Heart, heart, unspent > 999 ? "999" : unspent.ToString(), accent, time, area);
            }
            else
            {
                PassiveTreeArt.DrawSetting(spriteBatch, Heart, heart, accent, PassiveTreeArt.NodeState.Unlocked, false, 1f, time, area);
                EterniaIcons.DrawClipped(spriteBatch, EterniaIcons.OfSoul(soul), heart.ToVector2(), 1f, 1f, area);
            }

            // --- The five stones -----------------------------------------------------------------------
            for (int i = 0; i < places.Length; i++)
            {
                StatDefinition stat = StatCatalog.All[i];
                bool matters = stat.Matters(soul);
                PassiveTreeArt.NodeState state =
                    values[i] > 0 && matters ? PassiveTreeArt.NodeState.Unlocked :
                    unspent > 0 && matters ? PassiveTreeArt.NodeState.Available :
                    PassiveTreeArt.NodeState.Locked;

                PassiveTreeArt.DrawSetting(spriteBatch, stoneShape, places[i], stat.Color, state, i == hovered, 1f, time, area);
                EterniaIcons.DrawClipped(
                    spriteBatch, StatsUI.IconOf(stat.Id), places[i].ToVector2(), stoneShape == PassiveTreeLayout.Shape.Keystone ? 2f : 1f, matters ? (values[i] > 0 ? 1f : 0.8f) : 0.42f, area);

                if (i == spentOn && spentProgress >= 0f && spentProgress < 1f)
                {
                    PassiveTreeArt.DrawLearned(spriteBatch, stoneShape, places[i], stat.Color, spentProgress, 1f, area);
                }
            }

            for (int i = 0; i < places.Length; i++)
            {
                DrawWords(spriteBatch, StatCatalog.All[i], places[i], values[i], StatCatalog.All[i].Matters(soul), i == hovered, area);
            }
        }

        // Under its stone: the stat and the points it has.
        private static void DrawWords(
            SpriteBatch spriteBatch, StatDefinition stat, Point place, int value, bool matters, bool hovered, Rectangle clip)
        {
            const float NameScale = 0.72f, ValueScale = 0.9f;

            string points = value.ToString();
            float nameWidth = FontAssets.MouseText.Value.MeasureString(stat.Name).X * NameScale;
            float valueWidth = FontAssets.MouseText.Value.MeasureString(points).X * ValueScale;
            int x = (int)(place.X - (nameWidth + 7 + valueWidth) / 2f);
            int y = place.Y + PassiveTreeLayout.RadiusOf(stoneShape) + 4;

            PassiveTreeArt.DrawNight(
                spriteBatch, new Rectangle(x - 4, y, (int)(nameWidth + 7 + valueWidth) + 8, 22), 0.55f, clip);
            EterniaUI.DrawText(
                spriteBatch, stat.Name, new Vector2(x, y + 3), hovered ? Color.White : matters ? new Color(214, 206, 230) : new Color(120, 110, 150), NameScale);
            EterniaUI.DrawText(
                spriteBatch,
                points,
                new Vector2((int)(x + nameWidth + 7), y),
                !matters ? new Color(120, 110, 150) : value > 0 ? Color.Lerp(stat.Color, Color.White, 0.35f) : new Color(150, 140, 180),
                ValueScale);
        }

        private static void Dots(SpriteBatch spriteBatch, Point from, Point to, Color color, Rectangle clip)
        {
            int steps = Math.Max(Math.Abs(to.X - from.X), Math.Abs(to.Y - from.Y)) / 2;

            for (int k = 0; k < steps; k += 4)
            {
                PassiveTreeArt.Fill(
                    spriteBatch,
                    from.X + 2 * (int)Math.Round((to.X - from.X) * k / (2.0 * steps)) - 1,
                    from.Y + 2 * (int)Math.Round((to.Y - from.Y) * k / (2.0 * steps)) - 1,
                    2,
                    2,
                    color,
                    clip);
            }
        }

        private static void Edge(SpriteBatch spriteBatch, Point from, Point to, Color color, Rectangle clip)
        {
            int steps = Math.Max(1, Math.Max(Math.Abs(to.X - from.X), Math.Abs(to.Y - from.Y)) / 2);

            for (int k = 0; k <= steps; k++)
            {
                int x = from.X + 2 * (int)Math.Round((to.X - from.X) * k / (2.0 * steps));
                int y = from.Y + 2 * (int)Math.Round((to.Y - from.Y) * k / (2.0 * steps));
                PassiveTreeArt.Fill(spriteBatch, x - 3, y - 3, 6, 6, color * 0.12f, clip);
                PassiveTreeArt.Fill(spriteBatch, x - 1, y - 1, 2, 2, color * 0.9f, clip);
            }
        }

        // The inside of the figure, line by line, two pixels at a time. It may be bent inwards (one
        // stat fed and its neighbours not), so a line can cross it twice.
        private static readonly float[] crossings = new float[5];

        private static void FillFigure(SpriteBatch spriteBatch, Color color, Rectangle clip)
        {
            int top = figure[0].Y, bottom = figure[0].Y;

            foreach (Point point in figure)
            {
                top = Math.Min(top, point.Y);
                bottom = Math.Max(bottom, point.Y);
            }

            for (int y = top; y < bottom; y += 2)
            {
                int count = 0;
                float line = y + 1f;

                for (int i = 0; i < figure.Length; i++)
                {
                    Point a = figure[i], b = figure[(i + 1) % figure.Length];

                    if (a.Y <= line != b.Y <= line)
                    {
                        crossings[count++] = a.X + (line - a.Y) * (b.X - a.X) / (b.Y - a.Y);
                    }
                }

                Array.Sort(crossings, 0, count);

                for (int i = 0; i + 1 < count; i += 2)
                {
                    int left = (int)crossings[i] / 2 * 2, right = (int)crossings[i + 1] / 2 * 2;
                    PassiveTreeArt.Fill(spriteBatch, left, y, right - left, 2, color, clip);
                }
            }
        }
    }
}
