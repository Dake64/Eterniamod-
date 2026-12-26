using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Rarities
{
    // WHAT A RARITY LOOKS LIKE ON A BODY (D-081): an enemy, a boss, or a weapon on the ground.
    //
    // Each of the seven has its own way of moving -- not the same glow in another colour and size,
    // which is what the ring of tinted copies was. All of it hangs from the outline of the sprite
    // that is on screen (Silhouette), so it follows a turning eye and a walking zombie alike:
    //   Uncommon    a glint runs across its outline now and then
    //   Rare        two lights circle it, behind and in front
    //   Super Rare  its outline is gold; stars twinkle on it and gold dust falls
    //   Legendary   it burns: fire climbs from every edge that faces up
    //   Mythic      a magic circle turns behind it and crystals orbit
    //   Ancient     stones with glyphs circle it, and it leaves echoes of where it was
    //   Nightmare   it stands in its own dark: black fire, dripping, and eyes that look at you
    //
    // Everything here is a function of the clock and of the body's own seed: no Main.rand, nothing
    // kept, nothing sent. DrawBehind runs before the sprite, DrawInFront after it.
    public static class RarityAura
    {
        public struct RareBody
        {
            // Where the sprite's origin lands on the screen, and that origin in pixels of the frame.
            public Vector2 Pivot;
            public Vector2 Origin;
            public float Rotation;
            public float Scale;
            public SpriteEffects Effects;

            // The outline of what is drawn; null for a body that draws itself in pieces (then Half
            // is its size and the look hangs from an oval).
            public Silhouette Shape;
            public Vector2 Half;

            public float Opacity;
            public int Seed;

            // Where it is going, in pixels a tick: the Ancient's echoes trail behind it.
            public Vector2 Drift;

            // A piece of a longer body (a worm's segment): only the outline.
            public bool Quiet;

            private const int OvalPoints = 44;

            public int EdgeCount => Shape != null ? Shape.Edge.Length : OvalPoints;

            public void EdgeAt(int i, out Vector2 at, out Vector2 normal)
            {
                if (Shape == null)
                {
                    float a = MathHelper.TwoPi * i / OvalPoints;
                    normal = new Vector2((float)Math.Cos(a), (float)Math.Sin(a));
                    at = Pivot + normal * Half * 0.86f;
                    return;
                }

                Silhouette.EdgePoint point = Shape.Edge[i];
                normal = point.Normal;

                if ((Effects & SpriteEffects.FlipHorizontally) != 0)
                {
                    normal.X = -normal.X;
                }

                if (Rotation != 0f)
                {
                    normal = normal.RotatedBy(Rotation);
                }

                at = Place(point.At + Vector2.One);
            }

            // A pixel of the frame, on the screen.
            public Vector2 Place(Vector2 pixel)
            {
                Vector2 v = pixel;

                if ((Effects & SpriteEffects.FlipHorizontally) != 0)
                {
                    v.X = Shape.FrameWidth - v.X;
                }

                v = (v - Origin) * Scale;
                return Pivot + (Rotation == 0f ? v : v.RotatedBy(Rotation));
            }

            public Vector2 Centre => Shape == null ? Pivot : Place(Shape.Body.Center.ToVector2());

            public Vector2 Extent
            {
                get
                {
                    if (Shape == null)
                    {
                        return Half;
                    }

                    Vector2 half = Shape.Body.Size() / 2f * Scale;

                    if (Rotation == 0f)
                    {
                        return half;
                    }

                    float c = Math.Abs((float)Math.Cos(Rotation)), s = Math.Abs((float)Math.Sin(Rotation));
                    return new Vector2(half.X * c + half.Y * s, half.X * s + half.Y * c);
                }
            }
        }

        // A body this wide or more is a boss's: its pieces are more, not bigger.
        private static bool Large(Vector2 half) => Math.Max(half.X, half.Y) > 52f;

        public static void DrawBehind(SpriteBatch spriteBatch, in RareBody body, int tier, float time)
        {
            if (tier < RarityLook.Uncommon || body.Opacity <= 0.02f)
            {
                return;
            }

            RarityLook look = RarityLook.Of(tier);
            float t = time + body.Seed % 97 * 0.37f;

            if (!body.Quiet)
            {
                switch (tier)
                {
                    case RarityLook.Rare:
                        Orbit(spriteBatch, body, look, t, false);
                        break;
                    case RarityLook.Legendary:
                        Fire(spriteBatch, body, look, t);
                        Motes(spriteBatch, body, t, 6, 1.5f, -1f, look.Light, look.Main, 4f);
                        break;
                    case RarityLook.Mythic:
                        Circle(spriteBatch, body, look, t);
                        Crystals(spriteBatch, body, t, false);
                        break;
                    case RarityLook.Ancient:
                        Echoes(spriteBatch, body, look, t);
                        Stones(spriteBatch, body, look, t, false);
                        break;
                    case RarityLook.Nightmare:
                        Dark(spriteBatch, body, look, t);
                        break;
                }
            }

            Rim(spriteBatch, body, tier, look, t);
        }

        public static void DrawInFront(SpriteBatch spriteBatch, in RareBody body, int tier, float time)
        {
            if (tier < RarityLook.Uncommon || body.Opacity <= 0.02f || body.Quiet)
            {
                return;
            }

            RarityLook look = RarityLook.Of(tier);
            float t = time + body.Seed % 97 * 0.37f;

            switch (tier)
            {
                case RarityLook.Uncommon:
                    Glint(spriteBatch, body, look, t);
                    break;
                case RarityLook.Rare:
                    Orbit(spriteBatch, body, look, t, true);
                    break;
                case RarityLook.SuperRare:
                    Motes(spriteBatch, body, t, 5, 1.7f, 0.75f, look.Light, look.Dark, 2f);
                    Twinkles(spriteBatch, body, look, t);
                    break;
                case RarityLook.Legendary:
                    Motes(spriteBatch, body, t + 3f, 4, 1.2f, -1.2f, look.Light, look.Main, 2f);
                    break;
                case RarityLook.Mythic:
                    Crystals(spriteBatch, body, t, true);
                    break;
                case RarityLook.Ancient:
                    Stones(spriteBatch, body, look, t, true);
                    break;
                case RarityLook.Nightmare:
                    Motes(spriteBatch, body, t, 5, 1.4f, 1f, look.Main, look.Dark, 2f, 3);
                    break;
            }
        }

        // ---------------------------------------------------------------------------- the outline

        // How strong each ring of the outline is, by rarity: one art pixel for the low ones, a rim
        // with a halo for the high ones. The same width on a bat and on a boss, so no body is ever
        // wrapped in a shell.
        private static readonly float[] First = { 0f, 0.4f, 0.62f, 0.85f, 0.9f, 0.9f, 0.85f, 0.95f };
        private static readonly float[] Second = { 0f, 0f, 0.16f, 0.28f, 0.34f, 0.4f, 0.34f, 0.5f };
        private static readonly float[] Third = { 0f, 0f, 0f, 0.1f, 0.14f, 0.2f, 0.16f, 0.26f };

        private static void Rim(SpriteBatch spriteBatch, in RareBody body, int tier, RarityLook look, float t)
        {
            if (body.Shape == null)
            {
                return;
            }

            float breath = 0.5f + 0.5f * (float)Math.Sin(t * 2.6f);
            float first = First[tier], second = Second[tier] * (0.55f + 0.45f * breath), third = Third[tier] * (0.35f + 0.65f * breath);
            Color near = look.Main;
            Vector2 shift = Vector2.Zero;

            switch (tier)
            {
                case RarityLook.Legendary:
                    near = Color.Lerp(look.Main, look.Light, 0.35f + 0.25f * breath);
                    break;
                case RarityLook.Nightmare:
                    // It is not quite where it is: for a moment, every few seconds, the edge slips.
                    if (RarityPaint.Hash((int)(t * 11f), 40) > 0.93f)
                    {
                        shift = new Vector2(RarityPaint.Hash((int)(t * 11f), 41) > 0.5f ? 6f : -6f, 0f);
                    }

                    second *= 0.6f + 0.4f * RarityPaint.Hash((int)(t * 9f), 42);
                    break;
            }

            DrawRing(spriteBatch, body, 2, look.Main * (third * body.Opacity), shift, 1f);
            DrawRing(spriteBatch, body, 1, look.Main * (second * body.Opacity), shift, 1f);
            DrawRing(spriteBatch, body, 0, near * (first * body.Opacity), shift, 1f);
        }

        private static void DrawRing(SpriteBatch spriteBatch, in RareBody body, int ring, Color color, Vector2 shift, float grow)
        {
            Rectangle cell = body.Shape.Ring(ring);
            Vector2 origin = body.Origin + new Vector2(Silhouette.Pad);

            if ((body.Effects & SpriteEffects.FlipHorizontally) != 0)
            {
                // The cell is wider than the frame by the same on both sides, but for an odd frame.
                origin.X = cell.Width - Silhouette.Pad - (body.Shape.FrameWidth - body.Origin.X);
            }

            spriteBatch.Draw(body.Shape.Rings, body.Pivot + shift, cell, color, body.Rotation, origin, body.Scale * grow, body.Effects, 0f);
        }

        // ------------------------------------------------------------------------------ Uncommon

        // A band of light that crosses the outline from its lower left, and a star where it leaves.
        private static void Glint(SpriteBatch spriteBatch, in RareBody body, RarityLook look, float t)
        {
            const float Every = 2.8f, Lasts = 0.6f;
            float now = t % Every;
            Vector2 half = body.Extent;

            if (now < Lasts)
            {
                Sweep(spriteBatch, body, look.Light, now / Lasts, 9f);
            }
            else if (now < Lasts + 0.35f)
            {
                float u = (now - Lasts) / 0.35f;
                RarityArt.DrawStar(spriteBatch, RarityPaint.Grid(body.Centre + new Vector2(half.X * 0.7f, -half.Y * 0.75f)),
                    u < 0.25f ? 1 : u < 0.7f ? 2 : 1, look.Light * body.Opacity);
            }
        }

        private static void Sweep(SpriteBatch spriteBatch, in RareBody body, Color light, float u, float width)
        {
            Vector2 half = body.Extent, centre = body.Centre;
            float reach = half.X + half.Y;
            float line = MathHelper.Lerp(-reach - width, reach + width, u);
            int count = body.EdgeCount;

            for (int i = 0; i < count; i++)
            {
                body.EdgeAt(i, out Vector2 at, out _);
                float off = Math.Abs(at.X - centre.X - (at.Y - centre.Y) - line);

                if (off < width)
                {
                    RarityPaint.Block(spriteBatch, at.X - 1f, at.Y - 1f, 2f, 2f, light * ((1f - off / width * 0.6f) * body.Opacity));
                }
            }
        }

        // ---------------------------------------------------------------------------------- Rare

        private static void Orbit(SpriteBatch spriteBatch, in RareBody body, RarityLook look, float t, bool front)
        {
            Vector2 half = body.Extent, centre = body.Centre;
            float rx = half.X + 12f, ry = Math.Max(7f, half.Y * 0.36f);
            int lights = Large(half) ? 3 : 2;
            int tail = Large(half) ? 26 : 15;
            float step = 3f / rx;

            for (int n = 0; n < lights; n++)
            {
                float a = t * 2.9f + MathHelper.TwoPi * n / lights;

                // The tail first, so the light lies on it.
                for (int k = tail; k >= 0; k--)
                {
                    float b = a - k * step;

                    if (Math.Sin(b) > 0f != front)
                    {
                        continue;
                    }

                    Vector2 at = centre + new Vector2((float)Math.Cos(b) * rx, (float)Math.Sin(b) * ry - (float)Math.Cos(b) * half.Y * 0.32f);
                    at = body.Pivot + RarityPaint.Grid(at - body.Pivot);

                    if (k == 0)
                    {
                        RarityArt.DrawStar(spriteBatch, at, 1, look.Main * body.Opacity);
                        RarityPaint.Block(spriteBatch, at.X - 1f, at.Y - 1f, 2f, 2f, Color.White * body.Opacity);
                    }
                    else
                    {
                        float fade = 1f - k / (tail + 1f);
                        RarityPaint.Block(spriteBatch, at.X - 1f, at.Y - 1f, 2f, 2f, Color.Lerp(look.Dark, look.Light, fade) * (fade * body.Opacity));
                    }
                }
            }
        }

        // ---------------------------------------------------------------------------- Super Rare

        private static void Twinkles(SpriteBatch spriteBatch, in RareBody body, RarityLook look, float t)
        {
            int stars = Large(body.Extent) ? 8 : 4;
            const float Lasts = 0.95f;

            for (int n = 0; n < stars; n++)
            {
                float phase = t / Lasts + n * 0.618f;
                int turn = (int)phase;
                float u = phase - turn;
                body.EdgeAt((int)(RarityPaint.Hash(turn * 23 + n, 3) * (body.EdgeCount - 1)), out Vector2 at, out Vector2 normal);
                at += normal * 2f;
                float open = 1f - Math.Abs(u * 2f - 1f);
                int size = open < 0.3f ? 0 : open < 0.6f ? 1 : open < 0.85f ? 2 : n % 2 == 0 ? 3 : 2;
                RarityArt.DrawStar(spriteBatch, at, size, Color.Lerp(look.Main, look.Light, open) * (Math.Min(1f, open * 2f) * body.Opacity));
            }

            Sweep(spriteBatch, body, look.Light, t % 1.9f / 0.8f, 12f);
        }

        // Things that leave the outline and rise or fall: embers, gold dust, drops of the dark.
        private static void Motes(SpriteBatch spriteBatch, in RareBody body, float t, int count, float lasts, float fall,
            Color born, Color dying, float size, int length = 1)
        {
            Vector2 half = body.Extent;
            int many = Large(half) ? count * 2 : count;

            for (int n = 0; n < many; n++)
            {
                float phase = t / lasts + n * 0.618f;
                int turn = (int)phase;
                float u = phase - turn;

                // From a side that faces the way it goes: two tries, the better one.
                int one = (int)(RarityPaint.Hash(turn * 29 + n, 7) * (body.EdgeCount - 1));
                int two = (int)(RarityPaint.Hash(turn * 29 + n, 8) * (body.EdgeCount - 1));
                body.EdgeAt(one, out Vector2 at, out Vector2 normal);
                body.EdgeAt(two, out Vector2 other, out Vector2 otherNormal);

                if (otherNormal.Y * fall > normal.Y * fall)
                {
                    at = other;
                }

                float way = fall < 0f ? u * (46f + half.Y * 0.35f) * -fall : (u * 0.4f + u * u * 0.6f) * (34f + half.Y * 0.3f) * fall;
                at.Y += fall < 0f ? -way : way;
                at.X += (float)Math.Sin(t * 3f + n * 1.7f) * 4f * u * (length > 1 ? 0f : 1f);
                at = body.Pivot + RarityPaint.Grid(at - body.Pivot);
                float s = u > 0.55f ? 2f : size;
                float fade = u < 0.12f ? u / 0.12f : 1f - (u - 0.12f) / 0.88f * ((u - 0.12f) / 0.88f);
                RarityPaint.Block(spriteBatch, at.X, at.Y, s, s * length, Color.Lerp(born, dying, u) * (fade * body.Opacity));
            }
        }

        // ----------------------------------------------------------------------------- Legendary

        private static void Fire(SpriteBatch spriteBatch, in RareBody body, RarityLook look, float t)
        {
            Vector2 half = body.Extent;
            bool large = Large(half);
            float tall = MathHelper.Clamp(half.Y * 0.95f, 36f, 74f);
            Flames(spriteBatch, body, t, tall, large ? 4f : 2f, look.Light, Color.Lerp(look.Light, look.Main, 0.55f), look.Main, look.Dark);
        }

        // Fire from every edge that faces up, taller where it faces the sky.
        private static void Flames(SpriteBatch spriteBatch, in RareBody body, float t, float tall, float width,
            Color core, Color hot, Color flesh, Color tip)
        {
            int count = body.EdgeCount;
            int step = Math.Max(1, count / 220);

            for (int i = 0; i < count; i += step)
            {
                body.EdgeAt(i, out Vector2 at, out Vector2 normal);

                if (normal.Y > 0.25f)
                {
                    continue;
                }

                Vector2 rel = RarityPaint.Grid(at - body.Pivot);
                float up = MathHelper.Clamp(0.35f - normal.Y * 0.75f, 0f, 1f);
                float height = tall * up * RarityPaint.Fire(rel.X * 2f / width + body.Seed % 50, t, 1);
                float lean = (float)Math.Sin(t * 2.2f + rel.X * 0.05f) * height * 0.12f;
                RarityPaint.Tongue(spriteBatch, body.Pivot.X + rel.X - width / 2f, body.Pivot.Y + rel.Y + 2f, height, width, lean, core, hot, flesh, tip, body.Opacity);
            }
        }

        // -------------------------------------------------------------------------------- Mythic

        private static void Circle(SpriteBatch spriteBatch, in RareBody body, RarityLook look, float t)
        {
            Vector2 half = body.Extent, centre = body.Centre;
            float width = Math.Max(half.X, half.Y) * 2f + 34f;
            float breath = 0.75f + 0.25f * (float)Math.Sin(t * 1.8f);
            RarityArt.DrawHalo(spriteBatch, centre, width * 1.1f, RarityPaint.Glow(look.Dark, 0.75f * body.Opacity));
            RarityArt.DrawSeal(spriteBatch, centre, width, t * 0.45f, RarityPaint.Glow(look.Main, 0.8f * breath * body.Opacity));
        }

        private static void Crystals(SpriteBatch spriteBatch, in RareBody body, float t, bool front)
        {
            if (RarityArt.Shards == null)
            {
                return;
            }

            Vector2 half = body.Extent, centre = body.Centre;
            int count = Large(half) ? 8 : 5;
            float rx = half.X + 20f, ry = Math.Max(10f, half.Y * 0.4f);

            for (int n = 0; n < count; n++)
            {
                float a = t * 1.15f + MathHelper.TwoPi * n / count;
                float depth = (float)Math.Sin(a);

                if (depth > 0f != front)
                {
                    continue;
                }

                Vector2 at = centre + new Vector2((float)Math.Cos(a) * rx, depth * ry + (float)Math.Sin(t * 2f + n * 1.3f) * 3f);
                at = body.Pivot + RarityPaint.Grid(at - body.Pivot);
                float lit = 0.72f + 0.28f * depth;
                spriteBatch.Draw(RarityArt.Shards.Value, at, new Rectangle(n % 3 * 16, 0, 16, 24), new Color(lit, lit, lit) * body.Opacity,
                    0f, new Vector2(8f, 12f), 1f, SpriteEffects.None, 0f);

                // Each catches the light in its turn.
                float gleam = (t * 0.9f + n * 0.37f) % 2.2f;

                if (gleam < 0.3f)
                {
                    RarityArt.DrawStar(spriteBatch, at + new Vector2(-2f, -4f), gleam < 0.1f || gleam > 0.2f ? 1 : 2, Color.White * body.Opacity);
                }
            }
        }

        // ------------------------------------------------------------------------------- Ancient

        private static void Echoes(SpriteBatch spriteBatch, in RareBody body, RarityLook look, float t)
        {
            Vector2 half = body.Extent, centre = body.Centre;

            // A slow wave leaves it, as a stone does in water.
            float u = t % 2.6f / 2.6f;
            float r = MathHelper.Lerp(Math.Min(half.X, half.Y) * 0.7f, Math.Max(half.X, half.Y) + 34f, u);
            RarityPaint.Arc(spriteBatch, centre, r, r, 1f, 0f, 2f, look.Main * ((1f - u) * 0.45f * body.Opacity));

            if (body.Shape == null)
            {
                return;
            }

            // Where it was, and where it was before that. Standing still, they sway beside it.
            Vector2 drift = body.Drift.LengthSquared() > 1f ? -body.Drift * 3f : new Vector2((float)Math.Sin(t * 1.3f) * 5f, 0f);

            for (int k = 3; k >= 1; k--)
            {
                DrawRing(spriteBatch, body, 0, Color.Lerp(look.Main, look.Dark, k / 3f) * ((0.75f - k * 0.17f) * body.Opacity), RarityPaint.Grid(drift * k), 1f);
            }
        }

        private static void Stones(SpriteBatch spriteBatch, in RareBody body, RarityLook look, float t, bool front)
        {
            if (RarityArt.Slabs == null)
            {
                return;
            }

            Vector2 half = body.Extent, centre = body.Centre;
            bool large = Large(half);
            int count = large ? 6 : 4;
            float rx = half.X + (large ? 24f : 18f), ry = Math.Max(8f, half.Y * 0.26f);

            for (int n = 0; n < count; n++)
            {
                float a = t * 0.62f + MathHelper.TwoPi * n / count;
                float depth = (float)Math.Sin(a);

                if (depth > 0f != front)
                {
                    continue;
                }

                Vector2 at = centre + new Vector2((float)Math.Cos(a) * rx, depth * ry + (float)Math.Sin(t * 1.1f + n * 2.1f) * 4f);
                at = body.Pivot + RarityPaint.Grid(at - body.Pivot);
                float lit = 0.75f + 0.25f * depth;
                Rectangle stone = large ? new Rectangle(0, n * 32, 24, 32) : new Rectangle(48, n * 32, 16, 32);
                Vector2 origin = stone.Size() / 2f;
                spriteBatch.Draw(RarityArt.Slabs.Value, at, stone, new Color(lit, lit, lit) * body.Opacity,
                    0f, origin, 1f, SpriteEffects.None, 0f);

                // The glyphs answer each other: one wakes as the one before it sleeps.
                float wake = 1f - Math.Abs((t * 0.8f + n) % count / count * 2f - 1f);
                stone.X += stone.Width;
                spriteBatch.Draw(RarityArt.Slabs.Value, at, stone,
                    Color.Lerp(look.Dark, look.Light, wake * wake) * body.Opacity, 0f, origin, 1f, SpriteEffects.None, 0f);
            }
        }

        // ----------------------------------------------------------------------------- Nightmare

        private static void Dark(SpriteBatch spriteBatch, in RareBody body, RarityLook look, float t)
        {
            Vector2 half = body.Extent, centre = body.Centre;
            bool large = Large(half);
            RarityArt.DrawHalo(spriteBatch, centre, Math.Max(half.X, half.Y) * 3.4f + 24f, look.Deep * body.Opacity);

            float tall = MathHelper.Clamp(half.Y * 1.15f, 46f, 90f);
            Color ink = new Color(16, 2, 10);
            Flames(spriteBatch, body, t * 0.6f, tall, large ? 4f : 2f, ink, ink, new Color(58, 4, 20), new Color(156, 14, 36));

            // The eyes: each opens somewhere in that dark, looks at the player, and closes.
            Vector2 player = Main.LocalPlayer.Center - Main.screenPosition;
            int eyes = large ? 7 : 3;

            for (int n = 0; n < eyes; n++)
            {
                const float Lasts = 3.4f;
                float phase = t / Lasts + n * 0.618f;
                int turn = (int)phase;
                float u = (phase - turn) * Lasts;

                if (u > 2.5f)
                {
                    continue;
                }

                float a = (n + RarityPaint.Hash(turn * 41 + n, 11) * 0.7f) / eyes * MathHelper.TwoPi;
                float far = 1.12f + RarityPaint.Hash(turn * 41 + n, 12) * 0.34f;
                Vector2 at = centre + new Vector2((float)Math.Cos(a) * (half.X * far + 12f), (float)Math.Sin(a) * (half.Y * far + 4f) - 4f);
                at = body.Pivot + RarityPaint.Grid(at - body.Pivot);
                int open = u < 0.1f || u > 2.4f ? 0 : u < 0.2f || u > 2.3f ? 1 : u < 0.3f || u > 2.2f ? 2 : 3;
                Vector2 look_ = player - at;
                look_ = look_.LengthSquared() > 1f ? Vector2.Normalize(look_) : Vector2.Zero;
                RarityArt.DrawEye(spriteBatch, at, !large || n % 3 == 0, open, look_, body.Opacity);
            }
        }

        // The column of light over a weapon worth crossing the screen for: a bright thread in a soft
        // band, thinning as it rises, with lights climbing it.
        public static void DrawPillar(SpriteBatch spriteBatch, Vector2 foot, int tier, float time)
        {
            RarityLook look = RarityLook.Of(tier);
            float tall = 130f + (tier - RarityLook.Legendary) * 36f;
            float breath = 0.8f + 0.2f * (float)Math.Sin(time * 2.4f);
            const int Steps = 26;
            float x = RarityPaint.Grid(foot.X);

            for (int i = 0; i < Steps; i++)
            {
                float u = i / (float)Steps, fade = (1f - u) * (1f - u) * breath;
                float h = tall / Steps, y = foot.Y - h * (i + 1);
                float w = RarityPaint.Grid(MathHelper.Lerp(18f, 6f, u));
                RarityPaint.Block(spriteBatch, x - w, y, w * 2f, h, RarityPaint.Glow(look.Dark, 0.5f * fade));
                RarityPaint.Block(spriteBatch, x - w / 2f, y, w, h, RarityPaint.Glow(look.Main, 0.42f * fade));
                RarityPaint.Block(spriteBatch, x - 1f, y, 2f, h, RarityPaint.Glow(look.Light, 0.8f * fade));
            }

            for (int n = 0; n < 6; n++)
            {
                float u = (time * 0.45f + n / 6f) % 1f;
                float side = (float)Math.Sin(time * 3f + n * 2.4f) * MathHelper.Lerp(12f, 4f, u);
                RarityPaint.Block(spriteBatch, x + RarityPaint.Grid(side), RarityPaint.Grid(foot.Y - u * tall), 2f, 2f, look.Light * (1f - u));
            }
        }

        // ------------------------------------------------------------------------- once, not always

        // The moment it is first seen, and the moment it falls: a burst of what it is made of, as
        // large as its rarity. Particles, so it stays in the world when the body is gone.
        public static void Burst(Vector2 at, int tier, float size)
        {
            if (Main.dedServ || tier < RarityLook.Uncommon)
            {
                return;
            }

            RarityLook look = RarityLook.Of(tier);
            ParticleBursts.Ring(at, look.Main, size * 0.4f, size + 26f + tier * 14f, 22 + tier * 2, tier >= RarityLook.Legendary ? 3 : 2);
            ParticleBursts.Sparks(at, look.Light, 4 + tier * 3, 3f + tier * 0.8f, 22);
            ParticleBursts.Motes(at, look.Main, 4 + tier * 2, size * 0.8f, 44);

            if (tier >= RarityLook.Mythic)
            {
                ParticleBursts.Ring(at, look.Light, 6f, size + 60f + tier * 18f, 34, 1);
            }

            if (tier == RarityLook.Nightmare)
            {
                ParticleBursts.Puff(at, look.Deep, 10, 60);
            }
        }
    }
}
