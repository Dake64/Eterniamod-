using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.GameContent;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Curses
{
    // THE TONES AND SHAPES THE CURSES SHARE (D-077), cell by cell on the art grid: four tones each, brightest
    // first, a skull at any size, a disc, a chain.
    public static class CurseArt
    {
        public static readonly Color[] Violet = { new Color(246, 230, 255), new Color(200, 124, 255), new Color(120, 50, 196), new Color(42, 16, 82) };
        public static readonly Color[] Green = { new Color(240, 255, 196), new Color(164, 250, 84), new Color(62, 168, 52), new Color(18, 62, 42) };
        public static readonly Color[] Bone = { new Color(248, 242, 220), new Color(208, 196, 164), new Color(144, 126, 112), new Color(54, 42, 58) };
        public static readonly Color[] Blood = { new Color(255, 230, 216), new Color(255, 98, 92), new Color(188, 24, 56), new Color(70, 8, 36) };
        public static readonly Color[] Corona = { new Color(255, 244, 222), new Color(255, 190, 122), new Color(216, 92, 128), new Color(74, 22, 72) };
        public static readonly Color[] Ghost = { new Color(230, 255, 238), new Color(124, 255, 174), new Color(40, 168, 122), new Color(12, 62, 64) };

        public static readonly Color Black = new Color(10, 4, 20);

        // A skull seen from the front, turned a little to the side it goes: size is half its width; open (0 to 1) is
        // its jaw; its sockets burn in eye.
        public static void Skull(Vector2 centre, float size, float open, int facing, Color[] tones, Color eye, float opacity = 1f)
        {
            float line = Math.Max(0.1f, 2.4f / size);
            float drop = open * 0.62f;

            SpellArt.Fill(centre, size * 1.1f, size * 2f, (dx, dy) =>
            {
                float x = dx / size, y = dy / size;
                float turn = x - facing * 0.12f;

                // the crown, the cheeks under it
                float crown = (float)Math.Sqrt(x * x + (y + 0.2f) * (y + 0.2f) / 0.72f);
                bool cheeks = Math.Abs(turn) < 0.64f && y > 0.2f && y < 0.82f;

                if (crown < 1f || cheeks)
                {
                    float ex = (Math.Abs(turn) - 0.4f) / 0.27f, ey = (y - 0.06f) / 0.25f, socket = ex * ex + ey * ey;

                    if (socket < 1f)
                    {
                        return socket < 0.22f ? eye : tones[3];
                    }

                    if (Math.Abs(turn) < 0.11f && y > 0.34f && y < 0.52f)
                    {
                        return tones[3];
                    }

                    if (!cheeks && crown > 1f - line || cheeks && crown >= 1f && (Math.Abs(turn) > 0.64f - line || y > 0.82f - line * 0.6f))
                    {
                        return tones[3];
                    }

                    // the upper teeth
                    if (y > 0.6f)
                    {
                        float tooth = (turn + 2f) / 0.24f;
                        return tooth - (float)Math.Floor(tooth) < line * 1.6f ? tones[3] : tones[0];
                    }

                    float light = -x * 0.6f - (y + 0.2f) * 0.8f;
                    return light > 0.42f ? tones[0] : light > -0.18f ? tones[1] : tones[2];
                }

                // the jaw
                float jaw = y - drop;

                if (jaw > 0.86f && jaw < 1.26f && Math.Abs(turn) < 0.56f - Math.Max(0f, jaw - 1.06f))
                {
                    if (jaw < 1.02f)
                    {
                        float tooth = (turn + 2.12f) / 0.24f;
                        return tooth - (float)Math.Floor(tooth) < line * 1.6f ? tones[3] : tones[0];
                    }

                    return jaw > 1.26f - line || Math.Abs(turn) > 0.56f - Math.Max(0f, jaw - 1.06f) - line ? tones[3] : tones[2];
                }

                // what is behind the teeth while they are open
                return open > 0f && y >= 0.8f && jaw <= 0.88f && Math.Abs(turn) < 0.46f ? tones[3] * 0.85f : Color.Transparent;
            }, opacity);
        }

        // A disc of one colour, a row at a time (a great one costs no more than its height).
        public static void Disc(Vector2 centre, float radius, Color color)
        {
            if (Main.dedServ)
            {
                return;
            }

            int cx = (int)Math.Floor((centre.X - Main.screenPosition.X) / Particle.ArtPixel), cy = (int)Math.Floor((centre.Y - Main.screenPosition.Y) / Particle.ArtPixel);
            int r = (int)(radius / Particle.ArtPixel);

            for (int y = -r; y <= r; y++)
            {
                int row = (cy + y) * Particle.ArtPixel;

                if (row < -4 || row > Main.screenHeight + 4)
                {
                    continue;
                }

                int half = (int)Math.Sqrt(r * r - y * y);
                Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Vector2((cx - half) * Particle.ArtPixel, row), new Rectangle(0, 0, 1, 1), color, 0f,
                    Vector2.Zero, new Vector2((half * 2 + 1) * Particle.ArtPixel, Particle.ArtPixel), Microsoft.Xna.Framework.Graphics.SpriteEffects.None, 0f);
            }
        }

        // A chain from here to there, sagging by so many pixels: a link seen from the front, a link on its edge.
        public static void Chain(Vector2 from, Vector2 to, float sag, Color[] tones, Color light)
        {
            float length = Vector2.Distance(from, to) + sag;
            int links = Math.Max(1, (int)(length / 10f));
            ArtCells.Begin();

            for (int i = 0; i <= links; i++)
            {
                float t = i / (float)links;
                Vector2 at = Vector2.Lerp(from, to, t) + new Vector2(0f, sag * 4f * t * (1f - t));
                Vector2 next = Vector2.Lerp(from, to, t + 0.02f) + new Vector2(0f, sag * 4f * (t + 0.02f) * (0.98f - t));
                Vector2 way = (next - at).SafeNormalize(Vector2.UnitX);

                if (i % 2 == 0)
                {
                    ArtCells.Line(at - way * 5f, at + way * 5f, tones[2], 2);
                    ArtCells.Dot(at - way * 2f - new Vector2(1f, 1f), tones[0]);
                }
                else
                {
                    ArtCells.Band(at, 1.5f, 5f, 0f, MathHelper.TwoPi, (_, _) => tones[1]);
                }
            }

            ArtCells.End(light, tones[3]);
        }
    }
}
