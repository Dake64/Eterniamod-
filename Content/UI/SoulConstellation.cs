using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.GameContent;

using Eternia.Content.Passives;
using Eternia.Content.Souls;

namespace Eternia.Content.UI
{
    // WHO YOU ARE, ON THE PASSIVE TREE'S SKY (2026-12-23), the left half of the Soul page. The owner, on
    // the Tree and the Codex: "mejora el indice de soul y stats para que se vean igual". It was three
    // plates of text; now it is your character in a ring of its Soul's light, and round it the
    // affinities of that Soul: the path to each one lights up with how much of it you have, and the
    // one that decides your subclass has gold turning round it. Under them, the road ahead: the
    // bosses that wake your subclass, and later deepen it, in the Codex's own lights.
    //
    // Only drawing: SoulUI says what there is and what a hover means.
    public static class SoulConstellation
    {
        public struct Star
        {
            public string Name;
            public string LeadsTo;
            public int Value;
            public bool Open;      // false: sealed, its subclass is still being built (D-061)
            public bool Chosen;    // your subclass, or the one you are heading for
            public Color Color;
        }

        public struct Step
        {
            public EterniaIcons.Icon Icon;
            public string Name;
            public string Note;
            public bool Lit;
        }

        private const int CaptionHeight = 20;
        private const float NameScale = 0.62f, LeadScale = 0.52f;
        private static readonly Color Dim = new Color(150, 140, 180);

        // What is under the cursor after drawing: a star, a step of the road, or the character.
        public static void Draw(
            SpriteBatch spriteBatch,
            Rectangle area,
            Player player,
            SoulId soul,
            Color accent,
            string caption,
            List<Star> stars,
            Step[] steps,
            Point mouse,
            float time,
            out int starUnder,
            out int stepUnder,
            out bool heroUnder)
        {
            starUnder = -1;
            stepUnder = -1;

            PassiveTreeArt.DrawSky(spriteBatch, area, time * 3f, 0f, time);

            const int RoadHeight = 88;
            Rectangle orbit = new Rectangle(area.X, area.Y + CaptionHeight, area.Width, area.Height - CaptionHeight - RoadHeight);

            // Twice its size, when there is room: four pixels to each of its own, as sharp as in the world.
            int scale = orbit.Height >= 170 && area.Width >= 380 ? 2 : 1;
            int ring = scale == 2 ? 60 : 40;
            Point heart = new Point(area.Center.X / 2 * 2, orbit.Center.Y / 2 * 2);
            Point feet = new Point(heart.X, heart.Y + 28 * scale - 2);

            // --- The light it stands in ---------------------------------------------------------
            PassiveTreeArt.DrawGlow(spriteBatch, heart, accent * 0.14f, scale * 1.1f, area);
            PassiveTreeArt.DrawRing(spriteBatch, heart, ring, 84, time * 0.06f, Color.Lerp(accent, Color.Black, 0.25f), area);
            PassiveTreeArt.DrawRing(spriteBatch, heart, ring + 6, 40, -time * 0.04f, Color.Lerp(accent, Color.Black, 0.5f), area);

            // --- The affinities -------------------------------------------------------------------
            int rows = Math.Max(1, (stars.Count + 1) / 2);
            bool crowded = orbit.Height / rows < 56;
            int words = 0;

            foreach (Star star in stars)
            {
                words = Math.Max(words, (int)Math.Ceiling(Math.Max(
                    WidthOf(ValueOf(star), NameScale) + WidthOf(star.Name, NameScale) + 6f, WidthOf(LeadOf(star), LeadScale))));
            }

            // The words keep what they need and the paths take the rest. With no room for them the
            // stones stand alone, and the hover says it.
            int stone = PassiveTreeLayout.RadiusOf(PassiveTreeLayout.Shape.Master);
            int room = area.Width / 2 - stone - 14;
            bool showWords = room - words >= ring + stone + 12;
            int reach = Math.Min(showWords ? room - words : room, ring + 100);

            for (int i = 0; i < stars.Count; i++)
            {
                Point place = PlaceOf(i, rows, heart, reach, orbit);
                PassiveTreeArt.DrawMist(spriteBatch, place, stars[i].Color, stars[i].Open && stars[i].Value > 0, 0.8f, area);
                DrawBond(spriteBatch, heart, place, ring + 4, stars[i], PassiveTreeLayout.RadiusOf(ShapeOf(stars[i], crowded)), time, area);
            }

            for (int i = 0; i < stars.Count; i++)
            {
                Point place = PlaceOf(i, rows, heart, reach, orbit);
                PassiveTreeLayout.Shape shape = ShapeOf(stars[i], crowded);
                int radius = PassiveTreeLayout.RadiusOf(shape);
                bool hovered = Within(mouse, place, radius + 2);

                if (hovered)
                {
                    starUnder = i;
                }

                DrawStar(spriteBatch, stars[i], shape, place, radius, hovered, time, area);

                if (showWords)
                {
                    DrawStarWords(spriteBatch, stars[i], place, radius, i % 2 == 0);
                }
                else if (!crowded)
                {
                    EterniaUI.DrawCenteredText(
                        spriteBatch,
                        $"{stars[i].Name} {ValueOf(stars[i])}".TrimEnd(),
                        new Rectangle(place.X - 60, place.Y + radius + 6, 120, 12),
                        stars[i].Chosen ? Color.White : Dim,
                        0.54f);
                }
            }

            EterniaUI.DrawCenteredText(
                spriteBatch, caption, new Rectangle(area.X + 6, area.Y + 4, area.Width - 12, 16), Color.Lerp(Dim, accent, 0.3f), 0.54f);

            // --- The character --------------------------------------------------------------------
            heroUnder = starUnder < 0 && Within(mouse, heart, ring);
            PassiveTreeArt.DrawRing(spriteBatch, new Point(feet.X, feet.Y), 24 * scale, 44, time * 0.3f, accent, area, 0.22f);
            PassiveTreeArt.DrawRing(spriteBatch, new Point(feet.X, feet.Y), 16 * scale, 26, -time * 0.4f, Color.Lerp(accent, Color.White, 0.4f), area, 0.22f);
            DrawMotes(spriteBatch, feet, scale, accent, time, area);

            if (!PlayerPortrait.Draw(spriteBatch, player, feet, scale))
            {
                PassiveTreeArt.DrawCore(spriteBatch, heart, soul, accent, 1f, time, area);
            }

            stepUnder = DrawRoad(spriteBatch, area, area.Bottom - RoadHeight + 26, steps, accent, mouse, time);
        }

        private static bool Within(Point mouse, Point center, int radius)
        {
            int dx = mouse.X - center.X, dy = mouse.Y - center.Y;
            return dx * dx + dy * dy <= radius * radius;
        }

        // Two columns, one on each side; the middle row stands a little farther out, so they go round.
        private static Point PlaceOf(int index, int rows, Point heart, int reach, Rectangle orbit)
        {
            int row = index / 2;
            int side = index % 2 == 0 ? -1 : 1;
            int bow = rows == 3 && row != 1 ? 14 : 0;

            return new Point(
                (heart.X + side * (reach - bow)) / 2 * 2,
                (orbit.Y + orbit.Height * (2 * row + 1) / (2 * rows)) / 2 * 2);
        }

        private static PassiveTreeLayout.Shape ShapeOf(Star star, bool crowded) =>
            crowded ? PassiveTreeLayout.Shape.Small :
            star.Chosen ? PassiveTreeLayout.Shape.Master :
            star.Open ? PassiveTreeLayout.Shape.Strong :
            PassiveTreeLayout.Shape.Small;

        // The path from your light to an affinity, lit as far as you have come (100 is all of it).
        private static void DrawBond(SpriteBatch spriteBatch, Point heart, Point place, int from, Star star, int radius, float time, Rectangle clip)
        {
            float dx = place.X - heart.X, dy = place.Y - heart.Y;
            float length = (float)Math.Sqrt(dx * dx + dy * dy);
            float to = length - radius;

            if (to <= from)
            {
                return;
            }

            float come = star.Open && star.Value > 0 ? MathHelper.Clamp(star.Value / 100f, 0.12f, 1f) : 0f;
            Point start = On(from), turn = On(from + (to - from) * come), end = On(to);

            if (come < 1f)
            {
                PassiveTreeArt.DrawLink(spriteBatch, turn, end, star.Color, PassiveTreeArt.NodeState.Locked, 1f, time, clip);
            }

            if (come > 0f)
            {
                PassiveTreeArt.DrawLink(spriteBatch, start, turn, star.Color, PassiveTreeArt.NodeState.Unlocked, 1f, time, clip);
            }

            Point On(float distance) =>
                new Point((int)(heart.X + dx / length * distance) / 2 * 2, (int)(heart.Y + dy / length * distance) / 2 * 2);
        }

        private static void DrawStar(
            SpriteBatch spriteBatch, Star star, PassiveTreeLayout.Shape shape, Point place, int radius, bool hovered, float time, Rectangle clip)
        {
            PassiveTreeArt.NodeState state =
                star.Open && (star.Value > 0 || star.Chosen) ? PassiveTreeArt.NodeState.Unlocked : PassiveTreeArt.NodeState.Locked;

            if (star.Chosen)
            {
                PassiveTreeArt.DrawChosen(spriteBatch, place, radius, EterniaUI.Gold, time, clip);
            }

            PassiveTreeArt.DrawSetting(spriteBatch, shape, place, star.Color, state, hovered, 1f, time, clip);

            EterniaIcons.DrawClipped(
                spriteBatch,
                star.Open ? EterniaIcons.OfAffinity(star.Name) : EterniaIcons.Icon.Lock,
                place.ToVector2(),
                1f,
                state == PassiveTreeArt.NodeState.Unlocked ? 1f : star.Open ? 0.7f : 0.4f,
                clip);
        }

        // Beside its stone, on the outside: the affinity and how much, and the subclass it leads to.
        private static void DrawStarWords(SpriteBatch spriteBatch, Star star, Point place, int radius, bool toTheLeft)
        {
            string value = ValueOf(star);
            string lead = LeadOf(star);
            float gap = value.Length > 0 ? 6f : 0f;
            float nameWidth = WidthOf(star.Name, NameScale);
            float wide = nameWidth + gap + WidthOf(value, NameScale);

            float edge = toTheLeft ? place.X - radius - 10 : place.X + radius + 10;
            int nameX = (int)(toTheLeft ? edge - wide : edge);
            int leadX = (int)(toTheLeft ? edge - WidthOf(lead, LeadScale) : edge);

            Color name = star.Chosen ? Color.White : star.Open ? new Color(206, 198, 222) : new Color(120, 110, 150);

            EterniaUI.DrawText(spriteBatch, star.Name, new Vector2(nameX, place.Y - 17), name, NameScale);
            EterniaUI.DrawText(
                spriteBatch,
                value,
                new Vector2((int)(nameX + nameWidth + gap), place.Y - 17),
                star.Value > 0 ? Color.Lerp(star.Color, Color.White, 0.35f) : Dim,
                NameScale);
            EterniaUI.DrawText(
                spriteBatch,
                lead,
                new Vector2(leadX, place.Y + 2),
                star.Chosen ? EterniaUI.GoldLight : star.Open ? Dim : new Color(120, 110, 150),
                LeadScale);
        }

        private static string ValueOf(Star star) => star.Open ? star.Value.ToString() : "";

        private static string LeadOf(Star star) => star.Open ? star.LeadsTo ?? "" : "sealed";

        private static float WidthOf(string text, float scale) =>
            text.Length == 0 ? 0f : FontAssets.MouseText.Value.MeasureString(text).X * scale;

        // Sparks of the Soul that rise from the ground round it.
        private static void DrawMotes(SpriteBatch spriteBatch, Point feet, int scale, Color accent, float time, Rectangle clip)
        {
            const int Count = 9;

            for (int i = 0; i < Count; i++)
            {
                float age = (time * (0.16f + i % 3 * 0.05f) + i / (float)Count) % 1f;
                float sway = (float)Math.Sin(i * 2.4f + time * 0.9f) * 3f;
                int x = feet.X + (int)((i - (Count - 1) / 2f) * 5.5f * scale + sway) / 2 * 2;
                int y = feet.Y - (int)(age * 58f * scale) / 2 * 2;
                float light = Math.Min(1f, age * 6f) * (1f - age);

                PassiveTreeArt.Fill(spriteBatch, x - 2, y - 2, 6, 6, accent * (0.22f * light), clip);
                PassiveTreeArt.Fill(spriteBatch, x, y, 2, 2, Color.Lerp(accent, Color.White, 0.5f) * light, clip);
            }
        }

        // Three stones on the road. Lit, you have it; the first dark one breathes in gold: it is next.
        private static int DrawRoad(SpriteBatch spriteBatch, Rectangle area, int y, Step[] steps, Color accent, Point mouse, float time)
        {
            int radius = PassiveTreeLayout.RadiusOf(PassiveTreeLayout.Shape.Master);
            int third = area.Width / steps.Length;
            int next = Array.FindIndex(steps, step => !step.Lit);
            int under = -1;

            y = y / 2 * 2;

            for (int i = 1; i < steps.Length; i++)
            {
                PassiveTreeArt.DrawLink(spriteBatch, On(i - 1), On(i), accent, StateOf(i), 1f, time, area);
            }

            for (int i = 0; i < steps.Length; i++)
            {
                Point place = On(i);
                bool hovered = Within(mouse, place, radius + 2);

                if (hovered)
                {
                    under = i;
                }

                if (i == next)
                {
                    PassiveTreeArt.DrawChosen(spriteBatch, place, radius, EterniaUI.Gold, time, area);
                }

                PassiveTreeArt.DrawSetting(spriteBatch, PassiveTreeLayout.Shape.Master, place, accent, StateOf(i), hovered, 1f, time, area);
                EterniaIcons.DrawClipped(spriteBatch, steps[i].Icon, place.ToVector2(), 1f, steps[i].Lit ? 1f : i == next ? 0.85f : 0.5f, area);

                Rectangle caption = new Rectangle(place.X - third / 2 + 2, y + radius + 8, third - 4, 14);
                // A long subclass name ("Advanced Summoner?") steps down a size to fit its third.
                float scale = steps[i].Name.Length > 15 ? 0.54f : 0.62f;

                EterniaUI.DrawCenteredText(
                    spriteBatch, steps[i].Name, caption, steps[i].Lit ? Color.White : i == next ? EterniaUI.GoldLight : Dim, scale);
                EterniaUI.DrawCenteredText(
                    spriteBatch, steps[i].Note, new Rectangle(caption.X, caption.Y + 15, caption.Width, 12), Dim, 0.5f);
            }

            return under;

            Point On(int index) => new Point((area.X + third * index + third / 2) / 2 * 2, y);

            PassiveTreeArt.NodeState StateOf(int index) =>
                steps[index].Lit ? PassiveTreeArt.NodeState.Unlocked :
                index == next ? PassiveTreeArt.NodeState.Available :
                PassiveTreeArt.NodeState.Locked;
        }
    }
}
