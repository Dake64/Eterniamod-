using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.GameContent;

using Eternia.Content.Particles;
using Eternia.Content.Progression;

namespace Eternia.Content.Projectiles.Mage
{
    // The big shapes of the staves' spells -- a blast, a cloud, a sky full of circle -- asked cell by cell
    // of the art grid like ArtCells, and drawn in whole runs of the same colour, so a wide one stays cheap.
    public static class SpellArt
    {
        private const int Pixel = Particle.ArtPixel;

        // Every cell of a box round a point: shade gets how far from it the cell's middle is (pixels) and
        // answers its colour, or a fully transparent one for none. Colours with no alpha are light.
        public static void Fill(Vector2 centre, float halfWide, float halfTall, Func<float, float, Color> shade, float opacity = 1f)
        {
            if (Main.dedServ || opacity <= 0f)
            {
                return;
            }

            int left = (int)Math.Floor((centre.X - halfWide - Main.screenPosition.X) / Pixel);
            int right = (int)Math.Ceiling((centre.X + halfWide - Main.screenPosition.X) / Pixel);
            int top = (int)Math.Floor((centre.Y - halfTall - Main.screenPosition.Y) / Pixel);
            int bottom = (int)Math.Ceiling((centre.Y + halfTall - Main.screenPosition.Y) / Pixel);

            // (nothing off the screen)
            left = Math.Max(left, -2);
            top = Math.Max(top, -2);
            right = Math.Min(right, Main.screenWidth / Pixel + 2);
            bottom = Math.Min(bottom, Main.screenHeight / Pixel + 2);

            Texture2D pixel = TextureAssets.MagicPixel.Value;

            for (int y = top; y <= bottom; y++)
            {
                float dy = (y + 0.5f) * Pixel + Main.screenPosition.Y - centre.Y;
                Color run = Color.Transparent;
                int from = left;

                for (int x = left; x <= right + 1; x++)
                {
                    Color color = x > right ? Color.Transparent : shade((x + 0.5f) * Pixel + Main.screenPosition.X - centre.X, dy);

                    if (color == run)
                    {
                        continue;
                    }

                    if (run != Color.Transparent)
                    {
                        Main.spriteBatch.Draw(pixel, new Vector2(from * Pixel, y * Pixel), new Rectangle(0, 0, 1, 1), run * opacity, 0f,
                            Vector2.Zero, new Vector2((x - from) * Pixel, Pixel), SpriteEffects.None, 0f);
                    }

                    run = color;
                    from = x;
                }
            }
        }

        // A lumpy line round a circle: 0 to 1, the same all the way round (no seam), turning with time.
        public static float Lumps(float angle, int seed, float time) =>
            0.5f + 0.25f * (float)Math.Sin(angle * 3f + seed + time) + 0.15f * (float)Math.Sin(angle * 7f - seed * 1.7f - time * 1.6f)
            + 0.1f * (float)Math.Sin(angle * 13f + seed * 2.9f + time * 2.3f);

        private const int Round = 256;
        private static readonly float[] lumps = new float[Round + 1];

        // A burst of fire (or of anything with four tones, brightest first): it swells, opens in the middle
        // and goes out as its last tone. t goes from 0 to 1.
        // other: the tones of its right half, for a burst of two (they mix down the middle).
        public static void Blast(Vector2 centre, float radius, float t, int seed, Color[] tones, Color[] other = null)
        {
            // (the lumps round it are worked out once: a great blast asks for them in every cell)
            for (int i = 0; i <= Round; i++)
            {
                lumps[i] = Lumps(MathHelper.TwoPi * (i / (float)Round - 0.5f), seed, t * 3f);
            }

            float swell = 1f - (float)Math.Pow(1f - Math.Min(1f, t * 1.5f), 3);
            float hollow = Math.Max(0f, (t - 0.3f) / 0.7f);

            Fill(centre, radius, radius, (dx, dy) =>
            {
                float away = (float)Math.Sqrt(dx * dx + dy * dy) / radius;

                if (away > 1f)
                {
                    return Color.Transparent;
                }

                float lump = lumps[(int)(((float)Math.Atan2(dy, dx) / MathHelper.TwoPi + 0.5f) * Round)];
                float edge = swell * (0.66f + 0.34f * lump);
                float hole = hollow * (0.5f + 0.62f * (1f - lump));

                if (away > edge || away < hole)
                {
                    return Color.Transparent;
                }

                float depth = away / Math.Max(0.01f, edge) + t * 0.85f - 0.12f * lump;
                Color[] half = other != null && dx > radius * 0.3f * (float)Math.Sin(dy * 0.09f + seed) ? other : tones;
                return depth < 0.5f ? half[0] : depth < 0.82f ? half[1] : depth < 1.18f ? half[2] : half[3];
            }, t > 0.75f ? (1f - t) * 4f : 1f);
        }

        // Four tones, brightest first: each element's.
        public static readonly Color[] Fire =
        {
            new Color(255, 246, 196), new Color(255, 190, 72), new Color(248, 108, 34), new Color(134, 38, 28),
        };

        public static readonly Color[] Water =
        {
            new Color(240, 252, 255), new Color(142, 218, 250), new Color(58, 144, 226), new Color(28, 62, 146),
        };

        public static readonly Color[] Wind =
        {
            new Color(246, 255, 246), new Color(188, 240, 214), new Color(104, 200, 170), new Color(38, 104, 104),
        };

        public static readonly Color[] Earth =
        {
            new Color(246, 222, 164), new Color(202, 154, 94), new Color(140, 94, 62), new Color(66, 42, 40),
        };

        public static Color[] Tones(int element) => element switch
        {
            ElementalAttunement.Fire => Fire,
            ElementalAttunement.Water => Water,
            ElementalAttunement.Wind => Wind,
            _ => Earth,
        };

        // The same asking, gathered in ArtCells: a smaller shape that wants an outline.
        public static void Cells(Vector2 centre, float halfWide, float halfTall, Func<float, float, Color> shade)
        {
            float x0 = (float)Math.Floor((centre.X - halfWide - Main.screenPosition.X) / Pixel) * Pixel + Main.screenPosition.X + Pixel / 2f;
            float y0 = (float)Math.Floor((centre.Y - halfTall - Main.screenPosition.Y) / Pixel) * Pixel + Main.screenPosition.Y + Pixel / 2f;

            for (float y = y0; y <= centre.Y + halfTall; y += Pixel)
            {
                for (float x = x0; x <= centre.X + halfWide; x += Pixel)
                {
                    Color color = shade(x - centre.X, y - centre.Y);

                    if (color != Color.Transparent)
                    {
                        ArtCells.Dot(new Vector2(x, y), color);
                    }
                }
            }
        }

        // An element's old sign: a triangle, up for fire and air, down for water and earth, barred for air
        // and earth. element -1: a mere dot, where one is still to come.
        public static void Sign(Vector2 centre, float radius, int element, float opacity)
        {
            if (element < 0)
            {
                Fill(centre, radius, radius, (dx, dy) => dx * dx + dy * dy < radius * radius ? new Color(220, 214, 235) : Color.Transparent, opacity);
                return;
            }

            Color[] tones = Tones(element);
            bool up = element is ElementalAttunement.Fire or ElementalAttunement.Wind, bar = element is ElementalAttunement.Wind or ElementalAttunement.Earth;
            ArtCells.Begin();
            Cells(centre, radius * 1.05f, radius * 1.1f, (dx, dy) =>
            {
                float x = Math.Abs(dx) / radius, u = (up ? -dy : dy) / radius;
                float d = (Math.Max(x * 0.866f + u * 0.5f, -u) - 0.5f) * radius;

                if (bar && Math.Abs(u - 0.1f) * radius < 1.1f && x < 0.8f)
                {
                    return tones[0];
                }

                return d > 0.6f ? Color.Transparent : d > -1.9f ? tones[0] : d > -4.2f && radius > 11.5f ? tones[1] : tones[3];
            });
            ArtCells.End(Color.White, tones[2], opacity);
        }

        // Lightning from here to there: it goes by joints, throws out branches that come to nothing, and cracks
        // anew with every seed. Four tones, brightest first.
        public static void Lightning(Vector2 from, Vector2 to, float width, int seed, float jag, float branches, Color[] tones, float opacity)
        {
            Vector2 way = to - from, along = way.SafeNormalize(Vector2.UnitY), side = along.RotatedBy(MathHelper.PiOver2);
            int joints = Math.Max(3, (int)(way.Length() / 26f));
            jag = Math.Min(jag, way.Length() * 0.4f);
            Vector2 last = from;
            ArtCells.Begin();

            for (int i = 1; i <= joints; i++)
            {
                Vector2 next = Vector2.Lerp(from, to, i / (float)joints) + side * (i == joints ? 0f : (Hash(seed + i) - 0.5f) * jag);
                Limb(last, next, width, tones);

                if (i < joints && Hash(seed + i * 3 + 1) < branches)
                {
                    float out1 = Hash(seed + i * 5) < 0.5f ? -1f : 1f;
                    Vector2 mid = next + (along * 0.8f + side * out1).SafeNormalize(side) * (14f + 14f * Hash(seed + i));
                    Limb(next, mid, width * 0.5f, tones);
                    Limb(mid, mid + (along + side * out1 * 0.3f).SafeNormalize(side) * 14f, width * 0.35f, tones);
                }

                last = next;
            }

            ArtCells.End(Color.White, tones[3], opacity);
        }

        private static void Limb(Vector2 from, Vector2 to, float width, Color[] tones)
        {
            Vector2 along = to - from;
            float length = along.Length();

            if (length >= 1f)
            {
                ArtCells.Strip(from, along / length, length + 1f, width + 1.5f, (s, b) =>
                    Math.Abs(b) < width * 0.42f + 0.4f ? tones[0] : Math.Abs(b) < width * 0.8f + 0.4f ? tones[1] : Math.Abs(b) < width + 0.8f ? tones[2] : Color.Transparent);
            }
        }

        private static float Hash(int i)
        {
            float s = (float)Math.Sin(i * 127.1f + 11.7f) * 43758.547f;
            return s - (float)Math.Floor(s);
        }

        // A ball of an element, in its own matter: fire licks back off it, water rolls, wind winds round, earth
        // is a cracked stone. way: where it is going (the light is always from above, to the left).
        public static void Orb(Vector2 centre, float radius, int element, float time, Vector2 way)
        {
            Color[] tones = Tones(element);
            Vector2 along = way.SafeNormalize(Vector2.UnitX);
            float reach = radius * 2.1f;
            ArtCells.Begin();
            Cells(centre, reach, reach, (dx, dy) =>
            {
                float s = dx * along.X + dy * along.Y, b = dy * along.X - dx * along.Y;
                float away = (float)Math.Sqrt(dx * dx + dy * dy) / radius;
                float light = (-dx * 0.62f - dy * 0.78f) / radius;

                if (element == ElementalAttunement.Fire && s < 0f)
                {
                    // the tongues that stream behind it: three, and they never keep still
                    float back = -s / radius;
                    float tongue = 0.62f + 0.38f * (float)Math.Cos(b / radius * 6.2f + 0.7f * (float)Math.Sin(time * 0.35f));
                    float reachBack = 1f + 0.95f * tongue * (0.8f + 0.2f * (float)Math.Sin(time * 0.6f + b));
                    float side = Math.Abs(b) / radius;
                    away = (float)Math.Sqrt(side * side + back * back / (reachBack * reachBack));
                }

                if (away > 1f)
                {
                    return Color.Transparent;
                }

                switch (element)
                {
                    case ElementalAttunement.Fire:
                        return away < 0.36f ? tones[0] : away < 0.64f ? tones[1] : away < 0.88f ? tones[2] : tones[3];

                    case ElementalAttunement.Water:
                        float wave = light + 0.42f * (float)Math.Sin(dy * 0.55f + (float)Math.Sin(dx * 0.35f + time * 0.12f) * 1.6f + time * 0.18f);
                        return wave > 0.72f ? tones[0] : wave > 0.16f ? tones[1] : wave > -0.6f ? tones[2] : tones[3];

                    case ElementalAttunement.Wind:
                        float turn = (float)Math.Atan2(dy, dx) - away * 3.4f + time * 0.22f;
                        float arm = (float)Math.Sin(turn * 3f);
                        return away < 0.22f || arm > 0.62f ? tones[0] : arm > 0f ? tones[1] : arm > -0.7f ? tones[2] : tones[3];

                    default:
                        float spin = time * 0.09f;
                        float rx = dx * (float)Math.Cos(spin) + dy * (float)Math.Sin(spin), ry = dy * (float)Math.Cos(spin) - dx * (float)Math.Sin(spin);
                        bool crack = Math.Abs(rx - 2.4f * (float)Math.Sin(ry * 0.42f)) < 1f || Math.Abs(ry + 1.8f * (float)Math.Sin(rx * 0.5f)) < 1f && rx > 0f;

                        if (away > 0.86f + 0.14f * (float)Math.Sin(5f * ((float)Math.Atan2(ry, rx))))
                        {
                            return Color.Transparent;
                        }

                        return crack ? tones[3] : light > 0.42f ? tones[0] : light > -0.12f ? tones[1] : tones[2];
                }
            });
            ArtCells.End(Color.White, Color.Lerp(tones[3], Color.Black, 0.35f));
        }
    }
}
