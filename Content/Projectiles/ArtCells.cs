using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.GameContent;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles
{
    // SOLID THINGS DRAWN CELL BY CELL (D-077, 2026-12-23): what changes shape as it moves -- a blade of
    // mercury, the page of a giant book -- cannot be a sprite, and ShotFx only draws light. Here the
    // cells of the art grid (2x2 screen pixels) are gathered with their colour and drawn once: solid
    // ones lit by the world, with a dark outline like a sprite's (one cell, outside the shape), and
    // glowing ones (a colour with no alpha) added on top at full strength.
    //
    //   ArtCells.Begin();  ArtCells.Dot(...) / Line(...) / Strip(...);  ArtCells.End(light, rim);
    //
    // For PreDraw, on the game's one drawing thread; the grid is reused, so drawing makes no garbage.
    public static class ArtCells
    {
        private const int ArtPixel = Particle.ArtPixel;

        private static readonly Dictionary<long, Color> cells = new();
        private static readonly HashSet<long> rims = new();

        public static void Begin() => cells.Clear();

        private static long Key(int x, int y) => ((long)x << 32) | (uint)y;

        private static int Column(float worldX) => (int)Math.Floor((worldX - Main.screenPosition.X) / ArtPixel);

        private static int Row(float worldY) => (int)Math.Floor((worldY - Main.screenPosition.Y) / ArtPixel);

        // A square of size cells at a point of the world (the last one gathered wins).
        public static void Dot(Vector2 world, Color color, int size = 1)
        {
            int x0 = Column(world.X) - size / 2;
            int y0 = Row(world.Y) - size / 2;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    cells[Key(x0 + x, y0 + y)] = color;
                }
            }
        }

        // A box of the world, whole cells.
        public static void Box(Vector2 topLeft, int columns, int rows, Color color)
        {
            int x0 = Column(topLeft.X);
            int y0 = Row(topLeft.Y);

            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    cells[Key(x0 + x, y0 + y)] = color;
                }
            }
        }

        public static void Line(Vector2 from, Vector2 to, Color color, int width = 1)
        {
            float length = Vector2.Distance(from, to);
            int steps = Math.Max(1, (int)(length / ArtPixel));

            for (int i = 0; i <= steps; i++)
            {
                Dot(Vector2.Lerp(from, to, i / (float)steps), color, width);
            }
        }

        // A straight strip along a direction, asked cell by cell: shade gets how far along (pixels
        // from its start) and how far across (pixels, + to the right of the way it points) the cell's
        // middle is, and answers its colour, or a fully transparent one for none. No holes at any angle.
        public static void Strip(Vector2 from, Vector2 along, float length, float halfWidth, Func<float, float, Color> shade)
        {
            Vector2 across = new Vector2(-along.Y, along.X);
            int around = (int)Math.Ceiling(halfWidth / ArtPixel) + 1;
            int steps = (int)Math.Ceiling(length / ArtPixel);

            for (int i = 0; i <= steps; i++)
            {
                Vector2 middle = from + along * (i * ArtPixel);
                int cx = Column(middle.X);
                int cy = Row(middle.Y);

                for (int y = cy - around; y <= cy + around; y++)
                {
                    for (int x = cx - around; x <= cx + around; x++)
                    {
                        long key = Key(x, y);

                        if (cells.ContainsKey(key))
                        {
                            continue;
                        }

                        Vector2 offset = new Vector2((x + 0.5f) * ArtPixel, (y + 0.5f) * ArtPixel) + Main.screenPosition - from;
                        float s = Vector2.Dot(offset, along);
                        float b = Vector2.Dot(offset, across);

                        if (s < 0f || s > length || Math.Abs(b) > halfWidth)
                        {
                            continue;
                        }

                        Color color = shade(s, b);

                        if (color != Color.Transparent)
                        {
                            cells[key] = color;
                        }
                    }
                }
            }
        }

        // A band round a point, from one angle to another (either way round), asked cell by cell: shade
        // gets how far along the band (0 to 1) and how far across (0 inner edge, 1 outer edge).
        public static void Band(Vector2 centre, float inner, float outer, float from, float to, Func<float, float, Color> shade)
        {
            float turn = to - from;

            if (outer <= inner || Math.Abs(turn) < 0.001f)
            {
                return;
            }

            int cx = Column(centre.X), cy = Row(centre.Y);
            int around = (int)Math.Ceiling(outer / ArtPixel) + 1;
            float whole = Math.Min(Math.Abs(turn), MathHelper.TwoPi);

            for (int y = cy - around; y <= cy + around; y++)
            {
                for (int x = cx - around; x <= cx + around; x++)
                {
                    float dx = (x + 0.5f) * ArtPixel + Main.screenPosition.X - centre.X;
                    float dy = (y + 0.5f) * ArtPixel + Main.screenPosition.Y - centre.Y;
                    float square = dx * dx + dy * dy;

                    if (square < inner * inner || square > outer * outer)
                    {
                        continue;
                    }

                    float past = ((float)Math.Atan2(dy, dx) - from) * Math.Sign(turn);
                    past -= (float)Math.Floor(past / MathHelper.TwoPi) * MathHelper.TwoPi;

                    if (past > whole)
                    {
                        continue;
                    }

                    Color color = shade(past / whole, ((float)Math.Sqrt(square) - inner) / (outer - inner));

                    if (color != Color.Transparent)
                    {
                        cells[Key(x, y)] = color;
                    }
                }
            }
        }

        // Draws what was gathered: the outline (rim; none if it is transparent), the solid cells lit
        // by light, the glowing ones over them. opacity fades the whole.
        public static void End(Color light, Color rim, float opacity = 1f)
        {
            if (Main.dedServ || cells.Count == 0)
            {
                cells.Clear();
                return;
            }

            if (rim.A > 0)
            {
                rims.Clear();
                Color edge = Lit(rim, light) * opacity;

                foreach (KeyValuePair<long, Color> cell in cells)
                {
                    if (cell.Value.A == 0)
                    {
                        continue;
                    }

                    int x = (int)(cell.Key >> 32);
                    int y = (int)(cell.Key & 0xFFFFFFFFL);
                    Rim(x - 1, y, edge);
                    Rim(x + 1, y, edge);
                    Rim(x, y - 1, edge);
                    Rim(x, y + 1, edge);
                }
            }

            foreach (KeyValuePair<long, Color> cell in cells)
            {
                Color color = cell.Value.A == 0 ? cell.Value : Lit(cell.Value, light);
                Draw((int)(cell.Key >> 32), (int)(cell.Key & 0xFFFFFFFFL), color * opacity);
            }

            cells.Clear();
        }

        private static void Rim(int x, int y, Color color)
        {
            long key = Key(x, y);

            if (!cells.ContainsKey(key) && rims.Add(key))
            {
                Draw(x, y, color);
            }
        }

        private static Color Lit(Color color, Color light) =>
            new Color(color.R * light.R / 255, color.G * light.G / 255, color.B * light.B / 255, color.A);

        private static void Draw(int x, int y, Color color) =>
            Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Vector2(x * ArtPixel, y * ArtPixel), new Rectangle(0, 0, 1, 1),
                color, 0f, Vector2.Zero, ArtPixel, SpriteEffects.None, 0f);
    }
}
