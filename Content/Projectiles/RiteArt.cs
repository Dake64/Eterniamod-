using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.GameContent;

using Eternia.Content.Particles;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Tech;
using Eternia.Content.UI;

namespace Eternia.Content.Projectiles
{
    // How each class skill opens, round the one who uses it (SkillRite, D-086). Everything is asked cell by
    // cell of the art grid (SpellArt.Fill) or put down as cells of it; colours with no alpha are light. Each
    // opens once and goes: nothing here blinks.
    public static class RiteArt
    {
        private const int Pixel = Particle.ArtPixel;

        // How long the crown takes to go out once the Ascension ends.
        public const int CrownFades = 24;

        private static readonly Color Gold = new Color(255, 205, 70);
        private static readonly Color Ink = new Color(18, 10, 16);
        private static readonly Color Violet = new Color(190, 110, 255);
        private static readonly Color Plasma = new Color(90, 225, 255);
        private static readonly Color OverloadHeat = new Color(255, 110, 40);
        private static readonly Color Ember = new Color(255, 130, 40);
        private static readonly Color Blood = new Color(225, 40, 30);

        public static int LifeOf(RiteKind kind) => kind switch
        {
            RiteKind.HawkEye => 56,
            RiteKind.DeadEye => 44,
            RiteKind.Discharge => 24,
            RiteKind.Ascension => 60,
            RiteKind.PrimalForm => 46,
            RiteKind.Execution => 38,
            _ => 48,
        };

        public static Color LightOf(RiteKind kind, float value, float other) => kind switch
        {
            RiteKind.HawkEye => ArcherHunt.EyeColor,
            RiteKind.DeadEye => Gold,
            RiteKind.Discharge => other > 0f ? OverloadHeat : Plasma,
            RiteKind.Ascension => Violet,
            RiteKind.PrimalForm => Ember,
            RiteKind.Execution => Blood,
            RiteKind.Gate => FighterGates.ColorOf((int)value),
            RiteKind.Bastion => Gold,
            RiteKind.Overload => InfinityOverflow.OverloadColor,
            RiteKind.Burst => Violet,
            RiteKind.Infusion => ElementalAttunement.ColorOf((int)value),
            _ => AssembleRules.SuitColor((SuitKind)(int)value),
        };

        public static void Draw(RiteKind kind, Vector2 centre, int age, int closing, float value, float other, Vector2 way)
        {
            if (Main.dedServ)
            {
                return;
            }

            switch (kind)
            {
                case RiteKind.HawkEye: HawkEye(centre, age); break;
                case RiteKind.DeadEye: DeadEye(centre, age); break;
                case RiteKind.Discharge: Discharge(centre, age, value, other > 0f, way); break;
                case RiteKind.Ascension: Ascension(centre, age, closing); break;
                case RiteKind.PrimalForm: PrimalForm(centre, age); break;
                case RiteKind.Execution: Execution(centre, age); break;
                case RiteKind.Gate: Gate(centre, age, (int)value); break;
                case RiteKind.Bastion: Bastion(centre, age); break;
                case RiteKind.Overload: Endless(centre, age); break;
                case RiteKind.Burst: BlackSun(centre, age); break;
                case RiteKind.Infusion: Infusion(centre, age, (int)value); break;
                case RiteKind.Assemble: Assemble(centre, age, LightOf(kind, value, other)); break;
            }
        }

        private static float Unit(float v) => MathHelper.Clamp(v, 0f, 1f);

        // Fast, then gently home.
        private static float Ease(float v) => 1f - (float)Math.Pow(1f - Unit(v), 3);

        private static Color Glow(Color color, float strength) => (color * Unit(strength)) with { A = 0 };

        // Light with some body: pure light goes white against a day sky.
        private static Color Beam(Color color, float strength) => (color * Unit(strength)) with { A = (byte)(150f * Unit(strength)) };

        // A square of cells at a point of the world.
        private static void Dot(Vector2 world, Color color, int size = 1)
        {
            float x = (float)Math.Floor((world.X - Main.screenPosition.X) / Pixel) * Pixel;
            float y = (float)Math.Floor((world.Y - Main.screenPosition.Y) / Pixel) * Pixel;

            Main.spriteBatch.Draw(
                TextureAssets.MagicPixel.Value, new Vector2(x, y), new Rectangle(0, 0, 1, 1), color, 0f,
                Vector2.Zero, new Vector2(size * Pixel), SpriteEffects.None, 0f);
        }

        // --- Archer ------------------------------------------------------------------------------------

        // A hawk's eye as wide as a house opens behind the archer, who stands in its pupil; gold feathers
        // come loose from it.
        private static void HawkEye(Vector2 centre, int age)
        {
            float open = Ease(age / 14f) * (1f - Ease((age - 42) / 14f));
            float fade = 1f - Unit((age - 36) / 20f);
            float tall = 56f * open;
            Vector2 at = centre + new Vector2(0f, -10f);

            SpellArt.Fill(at, 124f, 62f, (x, y) =>
            {
                float u = x / 118f;
                float room = 1f - u * u;

                if (room <= 0f)
                {
                    return Color.Transparent;
                }

                // The upper lid arches over the lower one, and both lean to the beak.
                float edge = tall * (float)Math.Pow(room, y < 0f ? 0.72f : 1.05f) * (y < 0f ? 1f : 0.82f);
                float past = Math.Abs(y - 7f * u) - edge;

                if (past > 5f)
                {
                    return Color.Transparent;
                }

                if (past > -1f)
                {
                    return past > 3f ? Ink * 0.8f : Glow(Gold, 0.95f);
                }

                float far = (float)Math.Sqrt(x * x + y * y);

                if (Math.Abs(y) < 44f && Math.Abs(x) < 9f * (1f - y * y / (44f * 44f)))
                {
                    return Ink * 0.92f;
                }

                if (far < 46f)
                {
                    float fibre = 0.1f * (float)Math.Cos(Math.Atan2(y, x) * 22f);
                    float light = 1f - Math.Abs(far - 20f) / 34f + fibre - (x + y) * 0.002f;
                    return light > 0.86f ? new Color(255, 246, 190) * 0.9f
                        : light > 0.62f ? new Color(255, 206, 84) * 0.88f
                        : light > 0.4f ? new Color(240, 140, 44) * 0.86f
                        : new Color(150, 58, 26) * 0.84f;
                }

                return far < 52f ? Ink * 0.75f : new Color(74, 18, 22) * (0.62f - 0.18f * Math.Abs(u));
            }, fade);

            for (int i = 0; i < 12; i++)
            {
                float side = i % 2 == 0 ? 1f : -1f;
                float out1 = 26f + 96f * Gauge.Hash(i * 7 + 3);
                float fall = Math.Max(0f, age - 6 - i);
                float sway = (float)Math.Sin(fall * 0.16f + i) * 8f;
                Vector2 feather = at + new Vector2(side * out1 + sway, -40f + 24f * Gauge.Hash(i * 5) + fall * 1.5f);
                Vector2 quill = new Vector2(side * 0.8f, 0.6f + 0.5f * (float)Math.Cos(fall * 0.16f + i));
                float left = Ease(fall / 6f) * (1f - Unit((age - 30) / 24f));

                for (int k = 0; k < 6; k++)
                {
                    Dot(feather + quill * k * 2.4f, (k < 2 ? new Color(150, 80, 30) : Gold) * left, k is 1 or 2 or 3 ? 2 : 1);
                }
            }
        }

        // --- Gunslinger ---------------------------------------------------------------------------------

        // A cylinder closes round the gunslinger, turns once, and stops with a round under the hammer.
        private static void DeadEye(Vector2 centre, int age)
        {
            float inTime = Ease(age / 10f);
            float turn = (1f - Ease(age / 22f)) * MathHelper.TwoPi;
            float fade = inTime * (1f - Unit((age - 28) / 16f));
            float wide = 38f + 34f * (1f - inTime);
            float struck = age < 20 ? 0f : 1f - Unit((age - 20) / 14f);

            SpellArt.Fill(centre, wide + 22f, wide + 22f, (x, y) =>
            {
                float far = (float)Math.Sqrt(x * x + y * y);

                if (Math.Abs(far - wide - 16f) < 1.6f)
                {
                    return Glow(Gold, 0.85f);
                }

                float angle = (float)Math.Atan2(y, x) + MathHelper.PiOver2 - turn;
                int chamber = (int)Math.Round(angle / (MathHelper.TwoPi / 6f));
                float middle = chamber * MathHelper.TwoPi / 6f + turn - MathHelper.PiOver2;
                float dx = x - (float)Math.Cos(middle) * wide;
                float dy = y - (float)Math.Sin(middle) * wide;
                float e = (float)Math.Sqrt(dx * dx + dy * dy);

                if (e < 11f)
                {
                    bool under = (chamber % 6 + 6) % 6 == 0;

                    if (e > 9f)
                    {
                        return Ink * 0.9f;
                    }

                    Color brass = e < 2.6f ? new Color(120, 70, 30)
                        : e > 7f ? (dx + dy < 0f ? new Color(255, 226, 130) : new Color(170, 104, 40))
                        : dx + dy < -3f ? new Color(244, 196, 92) : new Color(214, 154, 62);
                    return under ? Color.Lerp(brass, Color.White, struck) : brass;
                }

                return far < wide + 13f && far > wide - 13f ? new Color(40, 42, 56) * 0.55f : Color.Transparent;
            }, fade);

            // The sight, closing on you with it.
            for (int arm = 0; arm < 4; arm++)
            {
                Vector2 way = (arm * MathHelper.PiOver2).ToRotationVector2();

                for (float d = wide + 20f; d < wide + 44f; d += Pixel)
                {
                    Dot(centre + way * d, Glow(Gold, fade * (1f - (d - wide - 20f) / 30f)));
                }
            }
        }

        // --- Energy Gunner ------------------------------------------------------------------------------

        // The heat leaves through the barrel: three rings of shock along the ray, one after another, and
        // out of the back a blast of steam. How much, by the heat it spent.
        private static void Discharge(Vector2 centre, int age, float heat, bool overload, Vector2 way)
        {
            float spent = MathHelper.Clamp(heat / 100f, 0.3f, 1f);
            Color tone = overload ? OverloadHeat : Plasma;
            way = way.SafeNormalize(Vector2.UnitX);
            Vector2 across = new Vector2(-way.Y, way.X);

            for (int ring = 0; ring < (overload ? 4 : 3); ring++)
            {
                float t = (age - ring * 2) / 16f;

                if (t <= 0f || t >= 1f)
                {
                    continue;
                }

                float radius = (12f + (34f - ring * 5f) * Ease(t)) * (0.6f + 0.6f * spent);
                Vector2 at = centre + way * (38f + ring * 44f + 10f * t);

                SpellArt.Fill(at, radius + 6f, radius + 6f, (x, y) =>
                {
                    float along = (x * way.X + y * way.Y) / 0.3f;
                    float side = x * across.X + y * across.Y;
                    float past = Math.Abs((float)Math.Sqrt(along * along + side * side) - radius);
                    return past < 2.2f ? Glow(Color.White, 1f - t) : past < 5.5f ? Beam(tone, 0.9f * (1f - t)) : Color.Transparent;
                });
            }

            // Billows, the far ones first; each has its own ragged edge, lit from above.
            for (int i = 7 + (int)(6 * spent); i >= 0; i--)
            {
                float t = age / (13f + 11f * Gauge.Hash(i * 3 + 1));

                if (t >= 1f)
                {
                    continue;
                }

                int seed = i;
                float spread = (Gauge.Hash(i * 11 + 5) - 0.5f) * 0.8f;
                Vector2 at = centre - way.RotatedBy(spread) * (8f + (10f + 7f * i) * (0.5f + 0.5f * spent) * Ease(t));
                at.Y -= 12f * t * t;
                float radius = (7f + 13f * Ease(t)) * (0.7f + 0.4f * spent);
                Color hot = Color.Lerp(Color.Lerp(tone, Color.White, 0.5f), new Color(214, 218, 228), Unit(t * 3f));
                Color cool = Color.Lerp(tone, new Color(142, 148, 164), Unit(t * 3f));

                SpellArt.Fill(at, radius * 1.3f, radius * 1.3f, (x, y) =>
                {
                    float far = (float)Math.Sqrt(x * x + y * y);
                    float edge = radius * (0.72f + 0.56f * SpellArt.Lumps((float)Math.Atan2(y, x), seed, age * 0.12f));

                    if (far > edge)
                    {
                        return Color.Transparent;
                    }

                    float lit = -(x * 0.5f + y) / radius + 0.7f * (1f - far / edge);
                    return (lit > 0.75f ? hot : lit > 0.1f ? Color.Lerp(hot, cool, 0.5f) : cool) * (0.7f * (1f - t));
                });
            }
        }

        // --- Advanced Summoner --------------------------------------------------------------------------

        // Light falls on the summoner and the crown comes down in it; a circle turns at their feet. The
        // crown stays on them while the Ascension lasts.
        private static void Ascension(Vector2 centre, int age, int closing)
        {
            float shaft = Ease(age / 8f) * (1f - Ease((age - 26) / 26f));
            float gone = closing / (float)CrownFades;
            float time = Main.GlobalTimeWrappedHourly;

            if (shaft > 0.01f)
            {
                float half = 30f * shaft;

                SpellArt.Fill(centre + new Vector2(0f, -300f), half + 2f, 322f, (x, y) =>
                {
                    float k = 1f - Math.Abs(x) / half;

                    if (k <= 0f)
                    {
                        return Color.Transparent;
                    }

                    // Threads of light running down in it.
                    int thread = (int)Math.Floor(x / 4f);
                    float run = (y * 0.006f - age * 0.045f + Gauge.Hash(thread * 13 + 700)) % 1f;
                    run = run < 0f ? run + 1f : run;
                    float light = 0.24f + 0.5f * k + (run > 0.72f ? 0.26f : 0f);
                    return light > 0.86f ? Beam(new Color(240, 220, 255), 0.85f * shaft) : Beam(Violet, (light > 0.6f ? 0.72f : light > 0.42f ? 0.52f : 0.3f) * shaft);
                });
            }

            // The circle on the ground, seen flat.
            float circle = Ease((age - 6) / 14f) * (age < 40 ? 1f : 1f - 0.62f * Unit((age - 40) / 16f)) * (1f - gone);

            if (circle > 0.01f)
            {
                float wide = 30f + 34f * Ease((age - 6) / 18f);

                SpellArt.Fill(centre + new Vector2(0f, 22f), wide + 4f, wide * 0.28f + 4f, (x, y) =>
                {
                    float deep = y / 0.26f;
                    float far = (float)Math.Sqrt(x * x + deep * deep);

                    if (Math.Abs(far - wide) < 3f || Math.Abs(far - wide * 0.7f) < 2.4f)
                    {
                        return Beam(Violet, circle);
                    }

                    if (far < wide * 0.94f && far > wide * 0.76f)
                    {
                        float sign = ((float)Math.Atan2(deep, x) / MathHelper.TwoPi + time * 0.12f) * 14f;
                        return sign - Math.Floor(sign) < 0.45f ? Beam(new Color(230, 190, 255), 0.85f * circle) : Color.Transparent;
                    }

                    return far < wide * 0.7f ? Glow(Violet, 0.16f * circle) : Color.Transparent;
                });
            }

            // The crown.
            float down = Ease((age - 8) / 26f);
            float seen = Unit((age - 8) / 8f) * (1f - gone);

            if (seen > 0f)
            {
                float bob = age < 34 ? 0f : 2f * (float)Math.Round(Math.Sin(time * 2.4f));
                Vector2 corner = centre + new Vector2(-GaugeArt.Crown.Wide * Pixel / 2f, -72f - 120f * (1f - down) + bob - 14f * gone) - Main.screenPosition;
                Point at = new Point((int)Math.Floor(corner.X / Pixel) * Pixel, (int)Math.Floor(corner.Y / Pixel) * Pixel);

                GaugeArt.Crown.DrawHalo(Main.spriteBatch, at, 0, Glow(Violet, seen * (0.6f + 0.3f * (float)Math.Sin(time * 5f))));
                GaugeArt.Crown.Draw(Main.spriteBatch, at, 2, 0, Color.White * seen);
            }
        }

        // --- Beast Tamer --------------------------------------------------------------------------------

        // Each toe of the paw: where, and how far it leans.
        private static readonly Vector3[] Toes =
        {
            new Vector3(-44f, -8f, -0.42f), new Vector3(-16f, -34f, -0.12f), new Vector3(16f, -34f, 0.12f), new Vector3(44f, -8f, 0.42f),
        };

        // A paw stamped in fire behind the tamer, claws out, and the ground answering it.
        private static void PrimalForm(Vector2 centre, int age)
        {
            float size = 1f + 0.7f * (1f - Ease(age / 7f));
            float fade = Unit(age / 3f) * (1f - Unit((age - 22) / 24f));
            float burnt = Unit((age - 6) / 34f);
            Vector2 at = centre + new Vector2(0f, -8f);

            SpellArt.Fill(at, 78f * size, 84f * size, (x, y) =>
            {
                x /= size;
                y /= size;

                // How deep inside the nearest part of the paw: 1 in its middle, 0 at its edge.
                float deep = 1f - Math.Min(
                    Oval(x, y, 0f, 26f, 32f, 22f),
                    Math.Min(Oval(x, y, -20f, 42f, 18f, 14f), Oval(x, y, 20f, 42f, 18f, 14f)));

                foreach (Vector3 toe in Toes)
                {
                    float cos = (float)Math.Cos(toe.Z), sin = (float)Math.Sin(toe.Z);
                    float dx = x - toe.X, dy = y - toe.Y;
                    float side = dx * cos + dy * sin, up = dx * sin - dy * cos;
                    deep = Math.Max(deep, 1f - (float)Math.Sqrt(side * side / 169f + up * up / 361f));

                    // Its claw, hooked.
                    float along = up - 19f;

                    if (along > 0f && along < 26f && Math.Abs(side + along * along * 0.012f * Math.Sign(toe.X)) < 6.5f * (1f - along / 28f))
                    {
                        return along < 20f ? new Color(255, 236, 190) * 0.95f : Color.White;
                    }
                }

                if (deep <= 0f)
                {
                    return Color.Transparent;
                }

                // It burns out from the middle: what is left is its edge.
                float lump = 0.16f * (float)(Math.Sin(x * 0.21f + age * 0.2f) * Math.Sin(y * 0.24f - age * 0.26f));
                float left = deep + lump;

                return left > 1.1f - burnt ? new Color(70, 10, 12) * (0.5f * (1f - burnt))
                    : left < 0.12f ? new Color(255, 214, 120)
                    : left < 0.3f ? Ember
                    : left < 0.56f ? Blood
                    : new Color(150, 20, 26) * 0.92f;
            }, fade);

            // The ring on the ground.
            float ring = age / 22f;

            if (ring < 1f)
            {
                float wide = 24f + 120f * Ease(ring);

                SpellArt.Fill(centre + new Vector2(0f, 21f), wide + 4f, wide * 0.24f + 4f, (x, y) =>
                {
                    float deep = y / 0.22f;
                    float past = Math.Abs((float)Math.Sqrt(x * x + deep * deep) - wide);
                    return past < 3f ? Glow(new Color(255, 200, 120), 1f - ring) : past < 9f ? Glow(Blood, 0.8f * (1f - ring)) : Color.Transparent;
                });
            }

            for (int i = 0; i < 18; i++)
            {
                float t = age / (22f + 20f * Gauge.Hash(i * 5 + 2));

                if (t < 1f)
                {
                    float x = (Gauge.Hash(i * 9 + 4) - 0.5f) * 130f + 5f * (float)Math.Sin(t * 7f + i);
                    Dot(centre + new Vector2(x, 26f - (70f + 40f * Gauge.Hash(i * 3)) * t), Glow(Color.Lerp(new Color(255, 220, 130), Blood, t), 1f - t * t), i % 3 == 0 ? 2 : 1);
                }
            }
        }

        private static float Oval(float x, float y, float cx, float cy, float rx, float ry)
        {
            float dx = (x - cx) / rx, dy = (y - cy) / ry;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        // --- Tech Summoner ------------------------------------------------------------------------------

        // A frame closes on the pilot and a line of light reads them from the feet up; behind it eight
        // plates fly in and lock.
        private static void Assemble(Vector2 centre, int age, Color tone)
        {
            float close = Ease(age / 12f);
            float fade = Unit(age / 4f) * (1f - Unit((age - 34) / 14f));
            float half = 26f + 30f * (1f - close);
            float tall = 34f + 30f * (1f - close);
            float line = 30f - 62f * Unit((age - 8) / 20f);

            // What the line has already read stays as a net.
            SpellArt.Fill(centre, half + 2f, tall + 2f, (x, y) =>
            {
                bool side = Math.Abs(x) > half - 2f, end = Math.Abs(y) > tall - 2f;

                if (side || end)
                {
                    // Only the corners of the frame.
                    return Math.Abs(x) > half - 12f && Math.Abs(y) > tall - 12f ? Glow(tone, 1f) : Color.Transparent;
                }

                if (age >= 8 && Math.Abs(y - line) < 1.6f)
                {
                    return Glow(Color.White, 0.95f);
                }

                if (age < 8 || y < line)
                {
                    return Color.Transparent;
                }

                int column = (int)Math.Floor(x / Pixel), row = (int)Math.Floor(y / Pixel);
                float behind = y - line;
                return column % 5 == 0 || row % 5 == 0 ? Glow(tone, 0.4f - 0.004f * behind) : Glow(tone, Math.Max(0.06f, 0.26f - 0.012f * behind));
            }, fade);

            // The plates, two by two from the feet up, with the line.
            for (int i = 0; i < 8; i++)
            {
                float t = (age - 6 - i / 2 * 4) / 12f;

                if (t <= 0f || age > 46)
                {
                    continue;
                }

                float side = i % 2 == 0 ? 1f : -1f;
                Vector2 home = new Vector2(side * (i >= 6 ? 7f : 10f), 18f - i / 2 * 15f);
                Vector2 from = home + new Vector2(side * (110f + 20f * Gauge.Hash(i)), (Gauge.Hash(i * 3 + 1) - 0.5f) * 120f);
                float near = 1f - (float)Math.Pow(1f - Unit(t), 2);
                Vector2 at = centre + Vector2.Lerp(from, home, near);
                float left = t < 1f ? Unit(t * 3f) : 1f - Unit((t - 1f) / 0.9f);
                float locked = t < 1f ? 0f : 1f - Unit((t - 1f) / 0.5f);

                if (left <= 0f)
                {
                    continue;
                }

                for (int trail = 1; trail < 6 && t < 1f; trail++)
                {
                    Dot(at + new Vector2(side * trail * 8f, (from.Y - home.Y) * 0.06f * trail), Glow(tone, 0.5f * left * (1f - trail / 6f)), 2);
                }

                // A curved shell, cut at its outer corner, with a line of the suit's light down it.
                SpellArt.Fill(at, 11f, 13f, (x, y) =>
                {
                    float bowed = x * side + y * y * 0.022f;
                    float cut = Math.Max(Math.Abs(bowed) - 7f, Math.Max(Math.Abs(y) - 11f, (bowed + Math.Abs(y) - 13f) * 0.8f));

                    if (cut > 2f)
                    {
                        return Color.Transparent;
                    }

                    Color metal = cut > 0f ? Ink
                        : bowed > -4f && bowed < -1f ? tone
                        : bowed > 4f ? new Color(238, 243, 250)
                        : y < -4f ? new Color(196, 206, 224)
                        : y < 4f ? new Color(154, 166, 190) : new Color(108, 118, 146);
                    return Color.Lerp(metal, Color.White, locked);
                }, left);
            }

            // All on: a pulse of the suit's colour.
            float pulse = (age - 32) / 14f;

            if (pulse > 0f && pulse < 1f)
            {
                float wide = 20f + 54f * Ease(pulse);

                SpellArt.Fill(centre, wide + 4f, wide + 4f, (x, y) =>
                {
                    // A hexagon, like the core of the gear.
                    float far = Math.Max(Math.Abs(y), Math.Abs(x) * 0.866f + Math.Abs(y) * 0.5f);
                    float past = Math.Abs(far - wide);
                    return past < 1.6f ? Glow(Color.White, 1f - pulse) : past < 4f ? Glow(tone, 0.8f * (1f - pulse)) : Color.Transparent;
                });
            }
        }

        // --- Swordsman ----------------------------------------------------------------------------------

        private static readonly Vector3[] Craters =
        {
            new Vector3(-20f, -16f, 13f), new Vector3(16f, -26f, 8f), new Vector3(24f, 8f, 11f), new Vector3(-8f, 22f, 9f), new Vector3(-32f, 12f, 6f), new Vector3(6f, -4f, 5f),
        };

        // A crimson moon rises behind the swordsman, and is cut in two.
        private static void Execution(Vector2 centre, int age)
        {
            const float Radius = 54f;

            float rise = Ease(age / 7f);
            float cut = Ease((age - 9) / 18f);
            float fade = Unit(age / 3f) * (1f - Unit((age - 22) / 14f));
            float cos = (float)Math.Cos(-0.42f), sin = (float)Math.Sin(-0.42f);

            SpellArt.Fill(centre + new Vector2(0f, -18f + 26f * (1f - rise)), 104f, 92f, (x, y) =>
            {
                // Along the cut and across it; each half slides its own way.
                float along = x * cos + y * sin, across = y * cos - x * sin;
                float side = across < 0f ? -1f : 1f;
                float gap = age < 9 ? 0f : 2f + 9f * cut;

                if (age >= 9 && Math.Abs(across) < gap)
                {
                    float line = 1f - Math.Abs(across) / 4f;
                    return line > 0f && Math.Abs(along) < 100f * Ease((age - 8) / 4f)
                        ? Glow(line > 0.4f ? Color.White : new Color(255, 90, 80), 1f - cut * 0.8f)
                        : Color.Transparent;
                }

                along -= side * 12f * cut;
                across -= side * gap;
                float px = along * cos - across * sin, py = along * sin + across * cos;
                float far = (float)Math.Sqrt(px * px + py * py);

                if (far > Radius)
                {
                    return far < Radius + 3f ? Glow(new Color(255, 60, 50), 0.9f) : far < Radius + 12f ? Glow(new Color(200, 20, 30), 0.42f * (1f - (far - Radius - 3f) / 10f)) : Color.Transparent;
                }

                float light = 0.62f - (px + py) / 190f + 0.1f * (far / Radius);

                foreach (Vector3 crater in Craters)
                {
                    float d = (float)Math.Sqrt((px - crater.X) * (px - crater.X) + (py - crater.Y) * (py - crater.Y)) / crater.Z;
                    light -= d < 0.82f ? 0.2f : d < 1f ? (px - crater.X + py - crater.Y < 0f ? 0.3f : -0.12f) : 0f;
                }

                return light > 0.78f ? new Color(255, 128, 104)
                    : light > 0.6f ? new Color(232, 58, 58)
                    : light > 0.42f ? new Color(180, 24, 42)
                    : light > 0.24f ? new Color(122, 12, 36) : new Color(74, 8, 30);
            }, fade);
        }

        // --- Fighter ------------------------------------------------------------------------------------

        // A gate of stone stands up behind the fighter and its leaves swing open on the light of that gate; on
        // its lintel, a seal lit for every gate that is open.
        private static void Gate(Vector2 centre, int age, int gate)
        {
            Color light = FighterGates.ColorOf(gate);
            float up = Ease(age / 8f);
            float open = Ease((age - 7) / 16f);
            float fade = Unit(age / 3f) * (1f - Unit((age - 32) / 14f));
            float leaf = 45f * (1f - 0.78f * open);

            // Its middle, above the feet.
            Vector2 at = centre + new Vector2(0f, 21f - 60f + 34f * (1f - up));

            SpellArt.Fill(at, 66f, 60f, (x, y) =>
            {
                float side = Math.Abs(x);
                float lit = (x < 0f ? 0.1f : -0.06f) - y * 0.0016f;

                // The lintel, wider than the rest, with its five seals.
                if (y < -40f)
                {
                    if (side > 62f - (y < -56f ? 5f : 0f))
                    {
                        return Color.Transparent;
                    }

                    int seal = (int)Math.Round(x / 21f);
                    float round = Math.Abs(x - seal * 21f) + Math.Abs(y + 49f);

                    if (Math.Abs(seal) <= 2 && round < 7f)
                    {
                        return seal + 2 < gate ? (round < 3f ? Color.White : light) : new Color(38, 34, 46);
                    }

                    return Stone(0.52f + lit + (y < -57f ? 0.26f : y > -43f ? -0.26f : 0f), light, 0f);
                }

                if (side > 57f)
                {
                    return Color.Transparent;
                }

                // The posts, in courses.
                if (side > 45f)
                {
                    int course = (int)Math.Floor((y + 40f) / 16f);
                    bool joint = (y + 40f) - course * 16f < 2f;
                    return Stone(joint ? 0.12f : 0.46f + lit + (side > 54f ? -0.14f : side < 48f ? 0.2f * open : 0f) + 0.08f * (course % 2), light, side < 48f ? open : 0f);
                }

                // The leaves, thinner as they swing; iron bands and studs.
                if (side > 45f - leaf)
                {
                    float in1 = (45f - side) / leaf;
                    bool band = Math.Abs(y + 22f) < 4f || Math.Abs(y - 26f) < 4f;
                    bool stud = band && (int)(in1 * 6f) % 2 == 1 && in1 * 6f % 1f > 0.3f;
                    return in1 > 0.94f ? Color.Lerp(new Color(60, 44, 40), light, 0.7f)
                        : stud ? new Color(196, 190, 200)
                        : band ? new Color(70, 68, 82)
                        : in1 * 4f % 1f < 0.12f ? new Color(38, 24, 24)
                        : Color.Lerp(new Color(104, 66, 48), light, 0.3f * open * in1) with { A = 255 };
                }

                // The light behind them.
                float middle = 1f - side / Math.Max(4f, 45f - leaf);
                float streak = 0.16f * (float)Math.Sin(x * 0.5f + age * 0.3f) * (float)Math.Sin(y * 0.05f + age * 0.2f);
                return middle + streak > 0.62f ? new Color(255, 252, 240) : middle + streak > 0.3f ? Color.Lerp(light, Color.White, 0.4f) : light;
            }, fade);

            // And what comes out of it, over the ground.
            float spill = open * (1f - Unit((age - 26) / 16f));

            if (spill > 0f)
            {
                SpellArt.Fill(centre + new Vector2(0f, 23f), 100f, 7f, (x, y) =>
                {
                    float k = 1f - Math.Abs(x) / (100f * open) - Math.Abs(y) / 12f;
                    return k > 0f ? Glow(light, 0.7f * spill * Math.Min(1f, k * 1.6f)) : Color.Transparent;
                });
            }
        }

        private static Color Stone(float value, Color light, float share)
        {
            Color stone = value > 0.7f ? new Color(176, 172, 188) : value > 0.5f ? new Color(134, 130, 150) : value > 0.32f ? new Color(94, 90, 112) : value > 0.18f ? new Color(62, 58, 80) : new Color(36, 32, 48);
            return share > 0f ? Color.Lerp(stone, light, 0.55f * share) : stone;
        }

        // --- Guardian -----------------------------------------------------------------------------------

        // A tower shield falls behind the guardian and plants itself: the ground cracks and answers.
        private static void Bastion(Vector2 centre, int age)
        {
            const int Lands = 9;

            float fall = Unit(age / (float)Lands);
            float above = age < Lands ? 170f * (1f - fall * fall) : 4f * (float)Math.Sin(Math.Min(age - Lands, 6) * 1.05f) * (age < Lands + 6 ? -1f : 0f);
            float fade = Unit(age / 3f) * (1f - Unit((age - 32) / 14f));
            Color steel = new Color(150, 162, 188);

            SpellArt.Fill(centre + new Vector2(0f, -28f - above), 48f, 62f, (x, y) =>
            {
                // Flat above, a point below.
                float half = y < 8f ? 40f + 2f * (float)Math.Cos((y + 60f) * 0.09f) : 42f * (float)Math.Sqrt(Math.Max(0f, 1f - (y - 8f) * (y - 8f) / (50f * 50f)));
                float crest = -54f + Math.Abs(x) * 0.1f;
                float inside = Math.Min(half - Math.Abs(x), y - crest);

                if (inside < 0f || y > 58f)
                {
                    return Color.Transparent;
                }

                if (inside < 2f)
                {
                    return Ink;
                }

                float lit = 0.6f - (x + y * 0.6f) / 130f;

                if (inside < 9f)
                {
                    return lit > 0.72f ? new Color(255, 236, 160) : lit > 0.45f ? new Color(236, 184, 74) : lit > 0.22f ? new Color(182, 122, 44) : new Color(116, 70, 34);
                }

                // The keep on its face: a tower with three merlons.
                bool tower = Math.Abs(x) < 13f && y > -20f && y < 22f && !(y < -12f && Math.Abs(x) > 3f && Math.Abs(x) < 8f);

                if (tower)
                {
                    return Math.Abs(x) < 4f && y > 8f ? new Color(60, 44, 40) : lit > 0.5f ? new Color(255, 222, 130) : new Color(214, 158, 62);
                }

                Color face = lit > 0.78f ? new Color(214, 224, 240) : lit > 0.56f ? steel : lit > 0.36f ? new Color(104, 116, 146) : new Color(66, 74, 104);
                return Math.Abs(x) < 1.6f ? Color.Lerp(face, Color.White, 0.3f) : face;
            }, fade);

            int since = age - Lands;

            if (since < 0)
            {
                return;
            }

            float t = Unit(since / 24f);
            Color crack = new Color(255, 214, 110);

            for (int arm = 0; arm < 8; arm++)
            {
                float side = arm % 2 == 0 ? 1f : -1f;
                Vector2 at = centre + new Vector2(side * (6f + arm * 2f), 22f);
                float reach = (40f + 74f * Gauge.Hash(arm * 7 + 1)) * Ease(since / 8f);

                for (float d = 0f; d < reach; d += Pixel)
                {
                    at.X += side * Pixel;
                    at.Y += Gauge.Hash(arm * 31 + (int)d) > 0.72f ? (Gauge.Hash(arm * 17 + (int)d) > 0.45f ? Pixel : -Pixel) : 0f;
                    at.Y = MathHelper.Clamp(at.Y, centre.Y + 19f, centre.Y + 31f);
                    Dot(at, Glow(d / Math.Max(1f, reach) < 0.4f ? Color.White : crack, 1f - t), d < reach * 0.3f ? 2 : 1);
                }
            }

            // Stones thrown up.
            for (int i = 0; i < 14; i++)
            {
                float time = since;
                float speed = (Gauge.Hash(i * 5 + 1) - 0.5f) * 7f;
                float y = 20f - (2.6f + 3.2f * Gauge.Hash(i * 9 + 2)) * time + 0.24f * time * time;

                if (y < 24f)
                {
                    Dot(centre + new Vector2(speed * time * 0.8f + Math.Sign(speed) * 20f, y), (i % 3 == 0 ? crack : new Color(122, 112, 116)) * (1f - t), i % 3 == 1 ? 3 : 2);
                }
            }
        }

        // --- Infinity Mage ------------------------------------------------------------------------------

        // Two lights run the sign of infinity behind the mage and close it; then it opens outward and goes.
        private static void Endless(Vector2 centre, int age)
        {
            const int Steps = 150;

            float drawn = Ease(age / 22f);
            float swell = 1f + 0.35f * Ease((age - 30) / 18f);
            float fade = 1f - Unit((age - 30) / 18f);
            Color deep = new Color(70, 130, 255), sky = InfinityOverflow.OverloadColor;
            Vector2 at = centre + new Vector2(0f, -8f);

            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 0; i < Steps; i++)
                {
                    float share = i / (float)Steps;

                    // Each light does its own half.
                    if (share * 2f % 1f > drawn)
                    {
                        continue;
                    }

                    float turn = share * MathHelper.TwoPi + MathHelper.PiOver2;
                    float sin = (float)Math.Sin(turn), cos = (float)Math.Cos(turn);
                    float under = 1f + sin * sin;
                    Vector2 spot = at + new Vector2(98f * cos / under, 98f * sin * cos / under) * swell;

                    // Thick where it turns, thin where it crosses, and a bright run going round it.
                    float body = 2f + 2.4f * Math.Abs(cos);
                    float run = (share - age * 0.02f) % 1f;
                    run = run < 0f ? run + 1f : run;
                    float shine = Math.Max(0f, run - 0.6f) / 0.4f;

                    if (pass == 0)
                    {
                        Dot(spot - new Vector2(body + 2f), Glow(deep, 0.34f * fade), (int)body + 3);
                    }
                    else
                    {
                        Dot(spot - new Vector2(body - 1f), Beam(Color.Lerp(deep, sky, 0.35f + 0.65f * shine), fade), Math.Max(1, (int)(body * 0.9f)));

                        if (shine > 0.3f || age < 22)
                        {
                            Dot(spot, Glow(Color.White, fade * Math.Max(shine, age < 22 ? 0.6f : 0f)), 1);
                        }
                    }
                }
            }

            // The heads of the two lights while they run.
            if (age < 24)
            {
                for (int head = 0; head < 2; head++)
                {
                    float turn = (head * 0.5f + drawn * 0.5f) * MathHelper.TwoPi + MathHelper.PiOver2;
                    float sin = (float)Math.Sin(turn), cos = (float)Math.Cos(turn);
                    Vector2 spot = at + new Vector2(98f * cos / (1f + sin * sin), 98f * sin * cos / (1f + sin * sin));

                    SpellArt.Fill(spot, 12f, 12f, (x, y) =>
                    {
                        float star = Math.Min(Math.Abs(x), Math.Abs(y)) * 2.4f + Math.Max(Math.Abs(x), Math.Abs(y));
                        return star < 5f ? Color.White : star < 12f ? Glow(sky, 0.9f) : Color.Transparent;
                    });
                }
            }

            // Drops of mana that fall up.
            for (int i = 0; i < 16; i++)
            {
                float t = Unit((age - 8 - i % 5) / (22f + 16f * Gauge.Hash(i * 3 + 7)));

                if (t > 0f && t < 1f)
                {
                    Vector2 from = new Vector2((Gauge.Hash(i * 7 + 2) - 0.5f) * 190f, 20f * (Gauge.Hash(i * 5) - 0.5f));
                    Dot(at + from - new Vector2(0f, 70f * t), Glow(Color.Lerp(sky, deep, t), 1f - t), i % 3 == 0 ? 2 : 1);
                }
            }
        }

        // --- Cursed Mage --------------------------------------------------------------------------------

        // What the curse is made of is drawn in, and a black sun opens behind the mage; the air cracks round it.
        private static void BlackSun(Vector2 centre, int age)
        {
            const int Opens = 11;

            Color violet = new Color(176, 70, 255), dark = new Color(58, 20, 92);
            Vector2 at = centre + new Vector2(0f, -10f);

            // Drawn in.
            for (int i = 0; i < 26 && age < Opens + 3; i++)
            {
                float t = Unit((age - i % 4) / (float)Opens);
                float turn = i * 2.399f + 1.6f * t * t;
                float far = 26f + 110f * (0.6f + 0.4f * Gauge.Hash(i)) * (1f - t * t);
                Vector2 spot = at + turn.ToRotationVector2() * far;
                Vector2 tail = at + (turn - 0.1f).ToRotationVector2() * (far + 10f);
                Dot(tail, Glow(violet, 0.4f * t), 1);
                Dot(spot, i % 2 == 0 ? dark * Unit(t * 2f) : Glow(violet, t), 2);
            }

            if (age < Opens)
            {
                return;
            }

            int since = age - Opens;
            float grown = Ease(since / 9f);
            float fade = 1f - Unit((since - 20) / 16f);
            float radius = 40f * grown * (1f - 0.35f * Unit((since - 22) / 14f));

            // The cracks, behind it.
            for (int arm = 0; arm < 9; arm++)
            {
                float turn = arm * MathHelper.TwoPi / 9f + 0.5f * Gauge.Hash(arm * 3 + 5);
                float reach = (58f + 58f * Gauge.Hash(arm * 13 + 2)) * grown;
                Vector2 spot = at + turn.ToRotationVector2() * (radius - 4f);

                for (float d = 0f; d < reach; d += Pixel)
                {
                    float bend = Gauge.Hash(arm * 41 + (int)(d / 14f)) - 0.5f;
                    spot += (turn + bend * 1.7f).ToRotationVector2() * Pixel;
                    float left = 1f - d / reach;
                    Dot(spot, dark * (0.8f * fade * left), left > 0.5f ? 3 : 2);
                    Dot(spot, Beam(left > 0.6f ? new Color(236, 200, 255) : violet, fade * left), 1);
                }
            }

            SpellArt.Fill(at, radius + 26f, radius + 26f, (x, y) =>
            {
                float far = (float)Math.Sqrt(x * x + y * y);
                float flame = SpellArt.Lumps((float)Math.Atan2(y, x), 5, age * 0.16f);
                float crown = radius + 5f + 18f * flame * flame;

                return far < radius - 3f ? new Color(8, 2, 14)
                    : far < radius ? new Color(255, 236, 255)
                    : far < radius + (crown - radius) * 0.45f ? Beam(violet, 1f)
                    : far < crown ? Beam(new Color(110, 34, 178), 0.85f)
                    : Color.Transparent;
            }, fade);
        }

        // --- Elementalist -------------------------------------------------------------------------------

        // The element itself comes up round the mage: a pyre, a wave that closes over them, a whirlwind, or
        // the rock that breaks the ground.
        private static void Infusion(Vector2 centre, int age, int element)
        {
            Color[] tones = SpellArt.Tones(element);
            float grown = Ease(age / 14f);
            float fade = 1f - Unit((age - 30) / 18f);

            if (element == ElementalAttunement.Fire)
            {
                float tall = 156f * grown;

                SpellArt.Fill(centre + new Vector2(0f, 24f - tall / 2f), 82f, tall / 2f + 2f, (x, y) =>
                {
                    float up = 0.5f - y / Math.Max(1f, tall);
                    float deep = 0f;

                    // Five tongues out of one bed, each licking at its own pace.
                    for (int i = 0; i < 5; i++)
                    {
                        float side = i - 2f;
                        float reach = (1f - 0.17f * Math.Abs(side)) * (0.86f + 0.14f * (float)Math.Sin(age * 0.31f + i * 2.1f));
                        float k = up / reach;

                        if (k >= 1f)
                        {
                            continue;
                        }

                        float lean = side * 25f * (1f - 0.35f * k) + 11f * k * (float)Math.Sin(k * 5.5f - age * 0.27f + i * 1.7f);
                        float half = 25f * (float)Math.Pow(1f - k, 0.75f) * (0.8f + 0.2f * (float)Math.Sin(k * 12f - age * 0.5f + i));
                        deep = Math.Max(deep, (1f - Math.Abs(x - lean) / Math.Max(1f, half)) * (1f - 0.45f * k));
                    }

                    return deep <= 0f ? Color.Transparent
                        : deep < 0.2f ? tones[3] * 0.9f
                        : deep < 0.46f ? tones[2] * 0.95f
                        : deep < 0.7f ? tones[1] * 0.95f
                        : tones[0] * 0.92f;
                }, fade);

                for (int i = 0; i < 18; i++)
                {
                    float life = Unit((age - i % 7) / (20f + 14f * Gauge.Hash(i * 3 + 1)));

                    if (life > 0f && life < 1f)
                    {
                        Vector2 spot = centre + new Vector2((Gauge.Hash(i * 5) - 0.5f) * 130f + 8f * (float)Math.Sin(life * 9f + i), 10f - 170f * life);
                        Dot(spot, tones[life < 0.4f ? 0 : life < 0.7f ? 1 : 2] * (1f - life), i % 3 == 0 ? 2 : 1);
                    }
                }

                return;
            }

            if (element == ElementalAttunement.Water)
            {
                float reach = MathHelper.Pi * 0.9f * Ease(age / 20f);

                // Two waves, up each side, that curl in over the mage.
                SpellArt.Fill(centre + new Vector2(0f, -22f), 88f, 88f, (x, y) =>
                {
                    float far = (float)Math.Sqrt(x * x + y * y);
                    float turn = Math.Abs((float)Math.Atan2(x, y));
                    float left = (reach - turn) / MathHelper.Pi;

                    if (left <= 0f)
                    {
                        return Color.Transparent;
                    }

                    // The crest: thick, and folding inward at its tip.
                    float tip = Math.Max(0f, 1f - left * 5f);
                    float outside = 76f - 20f * tip * tip + 1.5f * (float)Math.Sin(turn * 5f - age * 0.3f);
                    float thick = (13f + 17f * (float)Math.Sin(Math.Min(1f, left * 1.7f) * MathHelper.Pi * 0.62f)) * (float)Math.Sqrt(Math.Min(1f, left * 7f));
                    float across = (outside - far) / Math.Max(1f, thick);

                    // The foam: bubbles along the back, heavy at the crest.
                    float bubble = 4f + 5f * tip + 3f * SpellArt.Lumps(turn * (x < 0f ? 2f : -2f), 9, age * 0.1f);

                    if (across > 1f)
                    {
                        return Color.Transparent;
                    }

                    if (across < 0f)
                    {
                        return outside - far > -bubble * 0.5f ? tones[0] : Color.Transparent;
                    }

                    // Long lines that run up it.
                    float line = (across * 3.4f + 0.5f * (float)Math.Sin(turn * 3f - age * 0.16f)) % 1f;

                    return (outside - far) < bubble * 0.6f || left < 0.03f ? tones[0]
                        : line > 0f && line < 0.2f ? tones[1]
                        : across < 0.62f ? tones[2]
                        : tones[3];
                }, fade * 0.96f);

                for (int i = 0; i < 16; i++)
                {
                    float t = Unit((age - 10 - i % 6) / 18f);
                    float side = i % 2 == 0 ? 1f : -1f;

                    if (t > 0f && t < 1f)
                    {
                        Vector2 spot = centre + new Vector2(side * (20f + 60f * Gauge.Hash(i * 3)), -80f + 40f * Gauge.Hash(i * 7) - 34f * t + 90f * t * t);
                        Dot(spot, tones[i % 3] * (1f - t), i % 3 == 0 ? 2 : 1);
                    }
                }

                return;
            }

            if (element == ElementalAttunement.Wind)
            {
                float tall = 150f * grown;

                SpellArt.Fill(centre + new Vector2(0f, 24f - tall / 2f), 78f, tall / 2f + 4f, (x, y) =>
                {
                    float up = 0.5f - y / Math.Max(1f, tall);

                    if (up < 0f || up > 1f)
                    {
                        return Color.Transparent;
                    }

                    float lean = 10f * up * (float)Math.Sin(up * 5f - age * 0.24f);
                    float wide = 16f + 14f * up + 46f * up * up;
                    float round = (x - lean) / wide;

                    if (Math.Abs(round) > 1.12f)
                    {
                        return Color.Transparent;
                    }

                    // Rings that wind round it, each of its own width and with its own gap: the near side of
                    // each bows down, the far side is dim.
                    float bow = wide * 0.3f * (float)Math.Sqrt(Math.Max(0f, 1f - round * round));
                    float near = (y - bow) / 19f + age * 0.05f;
                    float back = (y + bow) / 19f + age * 0.05f;
                    int ring = (int)Math.Floor(near), behind = (int)Math.Floor(back);
                    near -= ring;
                    back -= behind;

                    float turn = round * 0.5f + 0.5f - age * (0.05f + 0.03f * Gauge.Hash(ring * 3 + 90)) + Gauge.Hash(ring * 7 + 40);
                    turn -= (float)Math.Floor(turn);
                    float body = (0.24f + 0.2f * Gauge.Hash(ring * 5 + 60)) * Math.Min(1f, 4f * Math.Min(turn, 0.84f - turn));

                    if (turn < 0.84f && near < body)
                    {
                        return near < body * 0.42f ? tones[0] : near < body * 0.8f ? tones[1] : tones[2];
                    }

                    return Math.Abs(round) > 1f ? Color.Transparent
                        : back < 0.16f + 0.1f * Gauge.Hash(behind * 5 + 61) ? tones[3] * 0.55f
                        : tones[2] * (0.1f + 0.08f * (1f - Math.Abs(round)));
                }, fade);

                // What it has picked up.
                for (int i = 0; i < 12; i++)
                {
                    float up = (0.1f + 0.075f * i + 0.004f * age) % 1f * grown;
                    float turn = age * (0.24f + 0.06f * Gauge.Hash(i)) + i * 2.1f;
                    Vector2 spot = centre + new Vector2((20f + 14f * up + 48f * up * up) * (float)Math.Cos(turn), 24f - 150f * up + 8f * (float)Math.Sin(turn));
                    Dot(spot, tones[Math.Sin(turn) > 0f ? 0 : 2] * fade, i % 3 == 0 ? 3 : 2);
                }

                return;
            }

            // Earth.
            for (int i = 6; i >= 0; i--)
            {
                float side = (i - 3) / 3f;
                float grow = Ease((age - Math.Abs(i - 3) * 2) / 9f) * (1f - Ease((age - 32) / 14f));
                float tall = (118f - 62f * Math.Abs(side) + 14f * Gauge.Hash(i * 3)) * grow;
                float wide = 16f - 5f * Math.Abs(side);
                int seed = i * 23 + 7;

                if (tall < 4f)
                {
                    continue;
                }

                SpellArt.Fill(centre + new Vector2(side * 62f, 25f - tall / 2f), wide + tall * 0.24f + 4f, tall / 2f + 2f, (x, y) =>
                {
                    float up = 0.5f - y / tall;
                    float u = x - side * 0.4f * up * tall * 0.5f;

                    // Broken rock: sides that step, a tip off its middle, and faces that meet along a ridge.
                    float chip = 2.6f * (Gauge.Hash(seed + (int)(up * tall / 13f)) - 0.5f);
                    float tip = (Gauge.Hash(seed + 90) - 0.5f) * wide * 1.1f;
                    float shoulder = 0.52f + 0.2f * Gauge.Hash(seed + 91);
                    float k = up < shoulder ? 0f : (up - shoulder) / (1f - shoulder);
                    float low = -wide * (1f - 0.12f * up) + chip, high = wide * (1f - 0.12f * up) + chip;
                    low += (tip - low) * k * (0.55f + 0.45f * k);
                    high += (tip - high) * (float)Math.Pow(k, 0.8f);

                    if (up < 0f || u < low || u > high)
                    {
                        return Color.Transparent;
                    }

                    if (u < low + 2f || u > high - 2f)
                    {
                        return Ink;
                    }

                    float ridge = MathHelper.Lerp(-wide * 0.18f, tip, up) + chip;
                    float crack = u - ridge - (up * tall % 31f - 15f) * 0.5f;

                    return Math.Abs(crack) < 1f && u > ridge ? tones[3]
                        : u < ridge ? (up > shoulder ? tones[0] : tones[1])
                        : u < ridge + wide * 0.5f ? tones[2]
                        : Color.Lerp(tones[2], tones[3], 0.6f);
                }, Unit((float)(48 - age) / 6f));
            }

            for (int i = 0; i < 14; i++)
            {
                float time = Math.Max(0, age - i % 4);
                float speed = (Gauge.Hash(i * 5 + 3) - 0.5f) * 8f;
                float y = 20f - (3f + 3f * Gauge.Hash(i * 9 + 4)) * time + 0.22f * time * time;

                if (y < 24f && time > 0f)
                {
                    Dot(centre + new Vector2(speed * time * 0.7f, y), tones[1 + i % 3], i % 3 == 1 ? 3 : 2);
                }
            }
        }
    }
}
