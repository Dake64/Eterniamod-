using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria.GameContent;

namespace Eternia.Content.Rarities
{
    // The brushes the rarities are painted with: squares of art pixels (2x2), tongues of fire, and
    // a noise that is a pure function of its input -- nothing here touches Main.rand, so a look is
    // the same on every machine and the game's own dice are never moved by a drawing.
    public static class RarityPaint
    {
        public const float Px = 2f;

        private static readonly Rectangle Dot = new Rectangle(0, 0, 1, 1);

        // Light instead of paint: it adds to what is behind it.
        public static Color Glow(Color color, float amount)
        {
            Color c = color * amount;
            c.A = 0;
            return c;
        }

        public static float Grid(float v) => (float)Math.Floor(v / Px) * Px;

        public static Vector2 Grid(Vector2 v) => new Vector2(Grid(v.X), Grid(v.Y));

        public static void Block(SpriteBatch spriteBatch, float x, float y, float w, float h, Color color)
        {
            spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Vector2(x, y), Dot, color, 0f, Vector2.Zero,
                new Vector2(w, h), SpriteEffects.None, 0f);
        }

        // A straight line of art pixels, by its steps, so it never blurs.
        public static void Line(SpriteBatch spriteBatch, Vector2 from, Vector2 to, float width, Color color)
        {
            Vector2 way = to - from;
            int steps = Math.Max(1, (int)(Math.Max(Math.Abs(way.X), Math.Abs(way.Y)) / width));

            for (int i = 0; i <= steps; i++)
            {
                Vector2 at = from + way * (i / (float)steps);
                Block(spriteBatch, (float)Math.Floor(at.X / width) * width, (float)Math.Floor(at.Y / width) * width, width, width, color);
            }
        }

        // An arc of an ellipse, from the top, clockwise: `part` of it (0..1).
        public static void Arc(SpriteBatch spriteBatch, Vector2 centre, float rx, float ry, float part, float turn, float width, Color color)
        {
            int steps = Math.Max(8, (int)((rx + ry) * Math.PI / width));
            int shown = (int)(steps * MathHelper.Clamp(part, 0f, 1f));

            for (int i = 0; i < shown; i++)
            {
                float a = turn - MathHelper.PiOver2 + MathHelper.TwoPi * i / steps;
                Block(spriteBatch, (float)Math.Floor((centre.X + Math.Cos(a) * rx) / width) * width,
                    (float)Math.Floor((centre.Y + Math.Sin(a) * ry) / width) * width, width, width, color);
            }
        }

        // One tongue of fire: a column rising from its root in four bands, the hot one lowest, each
        // band a little farther with the wind than the one under it.
        public static void Tongue(SpriteBatch spriteBatch, float x, float root, float height, float width, float lean,
            Color core, Color hot, Color body, Color tip, float opacity)
        {
            if (height < Px)
            {
                return;
            }

            float a = Grid(height * 0.3f), b = Grid(height * 0.58f), c = Grid(height * 0.82f), d = Math.Max(Px, Grid(height));
            Band(spriteBatch, x + Grid(lean), root - d, width, d - c, tip * opacity);
            Band(spriteBatch, x + Grid(lean * 0.6f), root - c, width, c - b, body * opacity);
            Band(spriteBatch, x + Grid(lean * 0.25f), root - b, width, b - a, hot * opacity);
            Band(spriteBatch, x, root - a, width, a, core * opacity);
        }

        private static void Band(SpriteBatch spriteBatch, float x, float y, float w, float h, Color color)
        {
            if (h > 0f)
            {
                Block(spriteBatch, x, y, w, h, color);
            }
        }

        // 0..1, the same for the same number, always.
        public static float Hash(int i, int salt = 0)
        {
            unchecked
            {
                uint h = (uint)(i * 374761393 + salt * 668265263);
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                return (h & 0xFFFFFF) / 16777216f;
            }
        }

        // Smooth noise over a plane, 0..1.
        public static float Noise(float x, float y, int salt = 0)
        {
            int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y);
            float fx = x - ix, fy = y - iy;
            fx = fx * fx * (3f - 2f * fx);
            fy = fy * fy * (3f - 2f * fy);
            float top = MathHelper.Lerp(Hash(ix + iy * 7919, salt), Hash(ix + 1 + iy * 7919, salt), fx);
            float low = MathHelper.Lerp(Hash(ix + (iy + 1) * 7919, salt), Hash(ix + 1 + (iy + 1) * 7919, salt), fx);
            return MathHelper.Lerp(top, low, fy);
        }

        // How high a fire stands at x now, 0..1: broad tongues with quick tips. It climbs, so the
        // noise slides with time instead of boiling in place.
        public static float Fire(float x, float time, int salt = 0)
        {
            float broad = Noise(x * 0.055f + salt, time * 2.1f, salt);
            float quick = Noise(x * 0.16f - salt, time * 5.2f, salt + 1);
            float h = broad * 0.62f + quick * 0.38f;
            return h * h * 1.65f;
        }
    }
}
