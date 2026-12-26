using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;

namespace Eternia.Content.Rarities
{
    // THE SIX SCENES OF A RARE BOSS (D-081). One each, because a rarity is an event and an event has
    // its own shape: the same title card in six colours taught nobody which one they had met.
    //
    //   Rare        two sparks cross the screen, meet, and open the name between them
    //   Super Rare  a star falls where the name will be; gold rays, gold rain
    //   Legendary   fire climbs from the bottom of the screen and the name burns
    //   Mythic      a circle is traced in the air, crystals lock into it, the name opens inside
    //   Ancient     two halves of a carved stone slide in and close; its glyphs wake one by one
    //   Nightmare   the dark comes in from the edges, full of eyes; then one great eye opens
    //
    // The fight has already begun under them, so they live on the EDGES and behind the name, high on
    // the screen: nothing covers the middle, and only the Nightmare darkens it, before its name.
    // Everything is a function of the tick: no dice, no state, the same on every machine.
    public static class BossRarityScenes
    {
        public struct Shot
        {
            // Ticks since it began, when the name lands, and when it is over.
            public int Tick;
            public int Omen;
            public int Total;

            // The clock, for what loops.
            public float Time;

            public int Width;
            public int Height;

            // The middle of the rarity's word, and how wide that word is.
            public Vector2 Name;
            public float NameWidth;

            // 0..1 up to the moment the name lands.
            public float Rise => MathHelper.Clamp(Tick / (float)Omen, 0f, 1f);

            // Ticks since it landed (below zero: not yet).
            public int After => Tick - Omen;

            // 1, and down to 0 in the last half second.
            public float Out => MathHelper.Clamp((Total - Tick) / 30f, 0f, 1f);

            public float Since(int ticks, float lasts) => MathHelper.Clamp((After - ticks) / lasts, 0f, 1f);
        }

        private static float EaseOut(float u) => 1f - (1f - u) * (1f - u) * (1f - u);

        private static float EaseIn(float u) => u * u * u;

        public static void Draw(SpriteBatch spriteBatch, in Shot shot, int tier)
        {
            RarityLook look = RarityLook.Of(tier);

            switch (tier)
            {
                case RarityLook.Uncommon:
                case RarityLook.Rare:
                    Rare(spriteBatch, shot, look);
                    break;
                case RarityLook.SuperRare:
                    SuperRare(spriteBatch, shot, look);
                    break;
                case RarityLook.Legendary:
                    Legendary(spriteBatch, shot, look);
                    break;
                case RarityLook.Mythic:
                    Mythic(spriteBatch, shot, look);
                    break;
                case RarityLook.Ancient:
                    Ancient(spriteBatch, shot, look);
                    break;
                case RarityLook.Nightmare:
                    Nightmare(spriteBatch, shot, look);
                    break;
            }
        }

        // A soft dark cloud behind the words, so they read over a bright sky: ovals of the same shade
        // inside one another, in rows of four pixels. A box there reads as a panel of the interface.
        private static void Veil(SpriteBatch spriteBatch, in Shot shot, RarityLook look, float amount, float half)
        {
            float open = EaseOut(shot.Since(0, 16f)) * shot.Out;
            const int Layers = 9;
            const float Tall = 100f;

            if (open <= 0f)
            {
                return;
            }

            for (int i = 0; i < Layers; i++)
            {
                // The outer ones barely there: no edge to be seen.
                float size = 1f - i * 0.095f;
                float tall = Tall * size;
                Color shade = look.Deep * (amount * (0.05f + i * 0.022f) * open);

                for (float y = -tall; y < tall; y += 4f)
                {
                    float u = (y + 2f) / tall;
                    float w = RarityPaint.Grid(half * size * open * (float)Math.Sqrt(1f - u * u));
                    RarityPaint.Block(spriteBatch, RarityPaint.Grid(shot.Name.X) - w, RarityPaint.Grid(shot.Name.Y + 24f + y), w * 2f, 4f, shade);
                }
            }
        }

        // -------------------------------------------------------------------------------- Rare

        private static void Rare(SpriteBatch spriteBatch, in Shot shot, RarityLook look)
        {
            float y = RarityPaint.Grid(shot.Name.Y + 32f);
            float reach = shot.NameWidth / 2f + 90f;
            Veil(spriteBatch, shot, look, 0.75f, reach + 60f);

            for (int side = -1; side <= 1; side += 2)
            {
                float x;

                if (shot.After < 0)
                {
                    // In from the edge, faster and faster.
                    x = MathHelper.Lerp(shot.Width / 2f + 60f, 0f, shot.Rise * shot.Rise);
                }
                else
                {
                    x = reach * EaseOut(shot.Since(0, 20f)) * EaseOut(shot.Out);
                }

                float at = shot.Name.X + side * x;

                // The tail: behind it while it comes, the line of the name once it opens.
                int length = shot.After < 0 ? 70 : (int)(x / 2f);

                for (int k = 0; k < length; k++)
                {
                    float fade = 1f - k / (float)length;
                    float tx = shot.After < 0 ? at + side * k * 2f : at - side * k * 2f;
                    float bright = shot.After < 0 ? fade * fade : 0.55f + 0.45f * fade;
                    float wide = shot.After < 0 && k < 26 ? 4f : 2f;
                    RarityPaint.Block(spriteBatch, RarityPaint.Grid(tx), y - (wide - 2f) / 2f, 2f, wide, Color.Lerp(look.Dark, look.Light, bright) * (bright * shot.Out));
                }

                RarityArt.DrawStar(spriteBatch, new Vector2(at, y + 1f), 3, look.Light * shot.Out, shot.After < 0 ? 2f : 1f);
            }

            Scatter(spriteBatch, new Vector2(shot.Name.X, y), shot.After, 22, 26, 4.6f, look.Light, look.Main, 3);
        }

        // Blocks thrown from a point, falling.
        private static void Scatter(SpriteBatch spriteBatch, Vector2 from, int tick, int count, int lasts, float speed, Color born, Color dying, int salt)
        {
            if (tick < 0 || tick >= lasts)
            {
                return;
            }

            float u = tick / (float)lasts;

            for (int n = 0; n < count; n++)
            {
                float a = RarityPaint.Hash(n, salt) * MathHelper.TwoPi, v = speed * (0.35f + 0.65f * RarityPaint.Hash(n, salt + 1));
                float drag = (1f - (float)Math.Pow(0.93, tick)) / 0.07f;
                Vector2 at = from + new Vector2((float)Math.Cos(a), (float)Math.Sin(a) * 0.8f) * v * drag + new Vector2(0f, 0.05f * tick * tick);
                float s = u < 0.4f ? 4f : 2f;
                RarityPaint.Block(spriteBatch, RarityPaint.Grid(at.X), RarityPaint.Grid(at.Y), s, s, Color.Lerp(born, dying, u) * (1f - u * u));
            }
        }

        // -------------------------------------------------------------------------- Super Rare

        private static void SuperRare(SpriteBatch spriteBatch, in Shot shot, RarityLook look)
        {
            Vector2 at = shot.Name;
            Veil(spriteBatch, shot, look, 0.8f, shot.NameWidth / 2f + 190f);

            if (shot.After < 0)
            {
                // The star, down its line, and the stars it leaves.
                Vector2 from = at + new Vector2(-shot.Width * 0.42f, -shot.Name.Y - 60f);
                float u = shot.Rise * shot.Rise;

                for (int k = 26; k >= 0; k--)
                {
                    float w = u - k * 0.012f;

                    if (w < 0f)
                    {
                        continue;
                    }

                    Vector2 p = Vector2.Lerp(from, at, w) + new Vector2(0f, RarityPaint.Hash(k, 6) * 10f - 5f) * (k / 26f);
                    float fade = 1f - k / 27f;

                    if (k == 0)
                    {
                        RarityArt.DrawStar(spriteBatch, p, 3, look.Light, 3f);
                    }
                    else
                    {
                        RarityArt.DrawStar(spriteBatch, RarityPaint.Grid(p), k < 7 ? 2 : k < 16 ? 1 : 0, Color.Lerp(look.Dark, look.Main, fade) * fade, k < 7 ? 2f : 1f);
                    }
                }
            }
            else
            {
                Rays(spriteBatch, shot, look, 14, 250f, 0.42f);
            }

            // The gold rain, over the upper half only.
            float rain = EaseOut(shot.Since(-6, 24f)) * shot.Out;

            for (int n = 0; n < 60; n++)
            {
                float speed = 0.16f + RarityPaint.Hash(n, 14) * 0.2f;
                float fall = (shot.Time * speed + RarityPaint.Hash(n, 15)) % 1f;
                float x = RarityPaint.Hash(n, 16) * shot.Width + (float)Math.Sin(shot.Time * 1.4f + n) * 16f;
                float y = fall * shot.Height * 0.62f;
                float fade = (float)Math.Sin(fall * Math.PI) * rain;
                float glint = (float)Math.Sin(shot.Time * 7f + n * 2.1f);

                if (glint > 0.8f && n % 3 == 0)
                {
                    RarityArt.DrawStar(spriteBatch, RarityPaint.Grid(new Vector2(x, y)), 1, look.Light * fade);
                }
                else
                {
                    RarityPaint.Block(spriteBatch, RarityPaint.Grid(x), RarityPaint.Grid(y), 2f, 2f, Color.Lerp(look.Dark, look.Light, 0.5f + 0.5f * glint) * fade);
                }
            }

            Scatter(spriteBatch, at, shot.After, 40, 34, 7f, look.Light, look.Main, 9);

            // Stars that keep the name company.
            for (int n = 0; n < 6 && shot.After >= 0; n++)
            {
                float phase = shot.Time * 1.1f + n * 0.618f;
                float open = 1f - Math.Abs(phase % 1f * 2f - 1f);
                int turn = (int)phase;
                var p = new Vector2(at.X + (RarityPaint.Hash(turn * 7 + n, 17) - 0.5f) * (shot.NameWidth + 60f), at.Y - 26f + RarityPaint.Hash(turn * 7 + n, 18) * 58f);
                RarityArt.DrawStar(spriteBatch, RarityPaint.Grid(p), open < 0.35f ? 0 : open < 0.65f ? 1 : open < 0.88f ? 2 : 3, look.Light * (open * shot.Out), 2f);
            }
        }

        // Rays out of the name, turning slowly, flattened: the name stands high on the screen.
        private static void Rays(SpriteBatch spriteBatch, in Shot shot, RarityLook look, int rays, float reach, float flat)
        {
            float open = EaseOut(shot.Since(0, 22f)) * shot.Out;

            for (int n = 0; n < rays; n++)
            {
                float a = MathHelper.TwoPi * n / rays + shot.Time * 0.16f;
                float far = reach * open * (n % 2 == 0 ? 1f : 0.62f);
                var way = new Vector2((float)Math.Cos(a) * 1.5f, (float)Math.Sin(a) * flat * 1.5f);

                // Walked along its longer axis, four pixels at a time, so no two blocks overlap: a ray
                // is one flat light that thins out, not a row of beads.
                bool wide = Math.Abs(way.X) >= Math.Abs(way.Y);
                float major = Math.Max(Math.Abs(way.X), Math.Abs(way.Y));

                for (float r = 20f; r < far; r += 4f / major)
                {
                    float w = 4f + RarityPaint.Grid(r * 0.07f);
                    Vector2 p = RarityPaint.Grid(shot.Name + way * r);
                    float fade = 1f - r / far;
                    RarityPaint.Block(spriteBatch, wide ? p.X : p.X - w / 2f, wide ? p.Y - w / 2f : p.Y, wide ? 4f : w, wide ? w : 4f,
                        RarityPaint.Glow(look.Main, 0.4f * fade * open));
                }
            }
        }

        // --------------------------------------------------------------------------- Legendary

        private static void Legendary(SpriteBatch spriteBatch, in Shot shot, RarityLook look)
        {
            // How high the fire stands: it climbs until the name lands, roars, and sinks.
            float high = shot.After < 0 ? EaseOut(shot.Rise) : 1f - 0.86f * EaseOut(shot.Since(16, 80f));
            high *= shot.Out;
            float tall = shot.Height * 0.34f * high;

            // Its light on the bottom of the screen.
            for (int i = 0; i < 14; i++)
            {
                float h = tall * 1.3f * (1f - i / 14f);
                RarityPaint.Block(spriteBatch, 0f, shot.Height - h, shot.Width, h, RarityPaint.Glow(look.Dark, 0.034f * high));
            }

            Color hot = Color.Lerp(look.Light, look.Main, 0.5f);

            for (int row = 0; row < 2; row++)
            {
                // Two fires: a dark one behind, slower and taller; the bright one in front.
                for (float x = 0f; x < shot.Width; x += 4f)
                {
                    // Taller at the corners, so the middle, where the fight is, stays clear.
                    float side = Math.Abs(x / shot.Width * 2f - 1f);
                    float h = tall * (0.4f + 0.46f * side * side) * RarityPaint.Fire(x * 0.32f + row * 300f, shot.Time * (row == 0 ? 0.7f : 1f), 21 + row) * (row == 0 ? 1.25f : 1f);
                    float lean = (float)Math.Sin(shot.Time * 2f + x * 0.02f) * h * 0.08f;

                    // Six wide on a step of four: neighbours lean differently, and a gap between them
                    // would show as a dark scratch.
                    if (row == 0)
                    {
                        RarityPaint.Tongue(spriteBatch, x, shot.Height, h, 6f, lean, look.Dark, look.Dark, look.Dark, look.Deep, 1f);
                    }
                    else
                    {
                        RarityPaint.Tongue(spriteBatch, x, shot.Height, h, 6f, lean, look.Light, hot, look.Main, look.Dark, 1f);
                    }
                }
            }

            // Embers, up the whole screen.
            float loose = EaseOut(shot.Since(-26, 30f)) * shot.Out;

            for (int n = 0; n < 70; n++)
            {
                float rise = (shot.Time * (0.12f + RarityPaint.Hash(n, 24) * 0.2f) + RarityPaint.Hash(n, 25)) % 1f;
                float x = RarityPaint.Hash(n, 26) * shot.Width + (float)Math.Sin(shot.Time * 1.7f + n) * 26f * rise;
                float s = n % 5 == 0 && rise < 0.5f ? 4f : 2f;
                RarityPaint.Block(spriteBatch, RarityPaint.Grid(x), RarityPaint.Grid(shot.Height * (1f - rise)), s, s,
                    Color.Lerp(look.Light, look.Main, rise) * ((float)Math.Sin(rise * Math.PI) * loose));
            }

            Veil(spriteBatch, shot, look, 0.9f, shot.NameWidth / 2f + 170f);

            if (shot.After < 0)
            {
                return;
            }

            // The name's own fire, behind the letters, spreading with them from left to right.
            float half = shot.NameWidth / 2f + 26f, foot = shot.Name.Y + 34f;
            float spread = shot.Since(0, 26f);

            for (float x = -half; x < half; x += 4f)
            {
                float along = (x + half) / (half * 2f);
                float lit = MathHelper.Clamp((spread * 1.4f - along) * 4f, 0f, 1f);
                float ends = MathHelper.Clamp(Math.Min(x + half, half - x) / 60f, 0.15f, 1f);
                float h = 104f * ends * lit * RarityPaint.Fire(x * 0.9f + 700f, shot.Time, 31) * shot.Out;
                RarityPaint.Tongue(spriteBatch, shot.Name.X + x, foot, h, 4f, 0f, hot, look.Main, look.Main, look.Dark, 0.92f * shot.Out);
            }

            RarityPaint.Block(spriteBatch, shot.Name.X - half, foot, half * 2f * Math.Min(1f, spread * 1.4f), 4f, look.Main * shot.Out);
            RarityPaint.Block(spriteBatch, shot.Name.X - half, foot, half * 2f * Math.Min(1f, spread * 1.4f), 2f, look.Light * shot.Out);
        }

        // ------------------------------------------------------------------------------ Mythic

        private static void Mythic(SpriteBatch spriteBatch, in Shot shot, RarityLook look)
        {
            Vector2 at = shot.Name;
            const float Outer = 126f, Inner = 106f;

            // The two sides of the screen, in its light.
            float sides = EaseOut(shot.Rise) * shot.Out;

            for (int i = 0; i < 12; i++)
            {
                float w = shot.Width * 0.15f * (1f - i / 12f) * sides;
                Color c = RarityPaint.Glow(look.Dark, 0.034f * sides);
                RarityPaint.Block(spriteBatch, 0f, 0f, w, shot.Height, c);
                RarityPaint.Block(spriteBatch, shot.Width - w, 0f, w, shot.Height, c);
            }

            RarityArt.DrawHalo(spriteBatch, at, 330f, look.Deep * (0.9f * EaseOut(shot.Rise) * shot.Out));

            if (shot.After < 0)
            {
                // Traced: the rings first, then the star inside them.
                float ring = MathHelper.Clamp(shot.Rise * 1.5f, 0f, 1f);
                RarityPaint.Arc(spriteBatch, at, Outer, Outer, ring, 0f, 2f, look.Main);
                RarityPaint.Arc(spriteBatch, at, Inner, Inner, ring, MathHelper.Pi, 2f, look.Main);

                for (int k = 0; k < 6; k++)
                {
                    float line = MathHelper.Clamp(shot.Rise * 3f - 1.2f - k * 0.22f, 0f, 1f);

                    if (line > 0f)
                    {
                        Vector2 a = at + (MathHelper.TwoPi * k / 6f - MathHelper.PiOver2).ToRotationVector2() * Inner;
                        Vector2 b = at + (MathHelper.TwoPi * (k + 2) / 6f - MathHelper.PiOver2).ToRotationVector2() * Inner;
                        RarityPaint.Line(spriteBatch, a, Vector2.Lerp(a, b, line), 2f, look.Main);
                        RarityArt.DrawStar(spriteBatch, Vector2.Lerp(a, b, line), 1, look.Light);
                    }
                }

                // The point of light that draws them.
                float tip = MathHelper.TwoPi * ring - MathHelper.PiOver2;
                RarityArt.DrawStar(spriteBatch, at + tip.ToRotationVector2() * Outer, 3, Color.White, 2f);
                RarityArt.DrawStar(spriteBatch, at + (tip + MathHelper.Pi).ToRotationVector2() * Inner, 3, look.Light);
            }
            else
            {
                // Closed: it flares once, and turns.
                float flare = 1f - shot.Since(0, 26f);
                float bright = (0.62f + 0.38f * flare) * shot.Out;
                RarityArt.DrawSeal(spriteBatch, at, 258f, shot.After * 0.008f, RarityPaint.Glow(Color.Lerp(look.Main, look.Light, flare * 0.6f), bright));
                RarityPaint.Arc(spriteBatch, at, Outer + shot.After * 7f, (Outer + shot.After * 7f) * 0.8f, 1f, 0f, 4f, RarityPaint.Glow(look.Main, 0.7f * (1f - shot.Since(0, 34f))));
            }

            // Eight crystals, from beyond the screen to their place on the circle.
            if (RarityArt.Shards != null)
            {
                for (int n = 0; n < 8; n++)
                {
                    float come = MathHelper.Clamp((shot.Tick - 10f - n * 3f) / Math.Max(1f, shot.Omen - 34f), 0f, 1f);
                    float a = MathHelper.TwoPi * (n + 0.5f) / 8f + Math.Max(0, shot.After) * 0.008f + (1f - EaseOut(come)) * 1.6f;
                    float r = MathHelper.Lerp(shot.Width * 0.62f, Outer + 24f, EaseOut(come));

                    if (shot.Out < 1f)
                    {
                        r += (1f - shot.Out) * 90f;
                    }

                    Vector2 p = RarityPaint.Grid(at + a.ToRotationVector2() * r);
                    Texture2D shards = RarityArt.Shards.Value;
                    spriteBatch.Draw(shards, p, new Rectangle(n % 3 * 16, 0, 16, 24), Color.White * (come > 0f ? shot.Out : 0f), 0f,
                        new Vector2(8f, 12f), 2f, SpriteEffects.None, 0f);

                    float gleam = (shot.Time * 0.8f + n * 0.31f) % 2f;

                    if (gleam < 0.26f && come >= 1f)
                    {
                        RarityArt.DrawStar(spriteBatch, p + new Vector2(-4f, -8f), gleam < 0.08f || gleam > 0.18f ? 1 : 3, Color.White * shot.Out);
                    }
                }
            }

            Scatter(spriteBatch, at, shot.After, 44, 40, 8f, look.Light, look.Main, 33);
            Veil(spriteBatch, shot, look, 0.8f, shot.NameWidth / 2f + 60f);
        }

        // ----------------------------------------------------------------------------- Ancient

        // The stone the name is carved on, 464x124, and how far below the word its middle is.
        public const float TabletHalf = 62f;

        private static void Ancient(SpriteBatch spriteBatch, in Shot shot, RarityLook look)
        {
            Vector2 at = new Vector2(RarityPaint.Grid(shot.Name.X), RarityPaint.Grid(shot.Name.Y));

            // Before it: time gathers to the place, in rings that close.
            if (shot.After < 8)
            {
                for (int n = 0; n < 4; n++)
                {
                    float u = (shot.Rise * 2.2f + n / 4f) % 1f;
                    float r = MathHelper.Lerp(shot.Width * 0.4f, 30f, EaseOut(u));
                    RarityPaint.Arc(spriteBatch, at, r, r * 0.42f, 1f, 0f, 4f, look.Main * (0.5f * u * shot.Rise * (1f - shot.Since(0, 8f))));
                }
            }

            if (RarityArt.Tablet == null)
            {
                return;
            }

            Texture2D stone = RarityArt.Tablet.Value;
            float apart = (1f - EaseIn(shot.Rise)) * (shot.Width / 2f + 20f);
            float shake = shot.After >= 0 && shot.After < 10 ? (shot.After % 2 == 0 ? 2f : -2f) : 0f;

            // At the end the crack opens and the two halves drop away.
            float fall = 1f - shot.Out;
            RarityArt.DrawHalo(spriteBatch, at + new Vector2(0f, 10f), 560f, look.Deep * (0.5f * shot.Rise * shot.Out));

            for (int side = 0; side < 2; side++)
            {
                float dir = side == 0 ? -1f : 1f;
                Vector2 p = at + new Vector2(dir * (apart + fall * 26f) + shake, fall * fall * 120f);
                var half = new Rectangle(side * 232, 0, 232, 124);
                var origin = new Vector2(side == 0 ? 232f : 0f, TabletHalf);
                float turn = dir * fall * fall * 0.16f;
                spriteBatch.Draw(stone, p, half, Color.White * shot.Out, turn, origin, 1f, SpriteEffects.None, 0f);

                // The glyphs, two rows of them, waking from the crack outward, then breathing.
                for (int g = 0; g < 11; g++)
                {
                    int gx = side == 0 ? 232 - (g + 1) * 22 + 10 : 232 + g * 22 - 10;
                    int gw = 22;

                    if (gx < side * 232)
                    {
                        gw -= side * 232 - gx;
                        gx = side * 232;
                    }

                    gw = Math.Min(gw, (side + 1) * 232 - gx);

                    if (gw <= 0)
                    {
                        continue;
                    }

                    float wake = shot.Since(6 + g * 4, 10f);
                    float breath = 0.6f + 0.4f * (float)Math.Sin(shot.Time * 2.6f - g * 0.6f);
                    Color c = Color.Lerp(look.Dark * 0.7f, Color.Lerp(look.Main, look.Light, breath), wake) * shot.Out;
                    var cell = new Rectangle(gx, 124, gw, 124);
                    spriteBatch.Draw(stone, p, cell, c, turn, new Vector2(origin.X - (gx - side * 232), TabletHalf), 1f, SpriteEffects.None, 0f);
                }
            }

            // What the blow shakes loose.
            if (shot.After >= 0 && shot.After < 46)
            {
                float u = shot.After / 46f;

                for (int n = 0; n < 46; n++)
                {
                    float x = at.X + (n < 20 ? (RarityPaint.Hash(n, 50) - 0.5f) * 30f : (RarityPaint.Hash(n, 50) - 0.5f) * 440f);
                    float y = at.Y - (n < 20 ? 50f : -56f) + shot.After * (0.4f + RarityPaint.Hash(n, 51)) + 0.06f * shot.After * shot.After * (0.5f + RarityPaint.Hash(n, 52));
                    float s = n % 4 == 0 ? 4f : 2f;
                    Color dust = n % 5 == 0 ? look.Main : new Color(132, 150, 154);
                    RarityPaint.Block(spriteBatch, RarityPaint.Grid(x), RarityPaint.Grid(y), s, s, dust * (1f - u));
                }
            }
        }

        // --------------------------------------------------------------------------- Nightmare

        // The heart that beats while the dark comes in, ever sooner.
        public static readonly int[] Heartbeats = { 4, 30, 52, 68 };

        private static float Beat(int tick)
        {
            float strongest = 0f;

            foreach (int beat in Heartbeats)
            {
                if (tick >= beat && tick < beat + 14)
                {
                    strongest = Math.Max(strongest, 1f - (tick - beat) / 14f);
                }
            }

            return strongest;
        }

        private static void Nightmare(SpriteBatch spriteBatch, in Shot shot, RarityLook look)
        {
            float beat = Beat(shot.Tick);
            float close = shot.After < 0
                ? EaseOut(shot.Rise) * 0.88f + 0.12f * beat
                : MathHelper.Lerp(1f, 0.42f, EaseOut(shot.Since(20, 70f)));
            close *= EaseOut(shot.Out);
            Color ink = new Color(6, 1, 6);

            // The middle dims only while it comes, and is clear again soon after the name.
            float dim = shot.After < 0 ? 0.42f * shot.Rise : 0.42f * (1f - shot.Since(4, 40f));
            RarityPaint.Block(spriteBatch, 0f, 0f, shot.Width, shot.Height, ink * dim);

            // Three depths of dark, each with a more broken edge than the last: it grows in spines.
            for (int layer = 0; layer < 3; layer++)
            {
                float deep = close * (1.3f - layer * 0.2f);
                Color c = (layer == 0 ? Color.Lerp(ink, look.Dark, 0.28f + 0.3f * beat) : ink) * (layer == 0 ? 0.5f : layer == 1 ? 0.72f : 0.96f);

                for (float x = 0f; x < shot.Width; x += 8f)
                {
                    float spine = Spine(x * 0.02f, shot.Time, 60 + layer);
                    float corner = Math.Abs(x / shot.Width * 2f - 1f);
                    float up = shot.Height * (0.17f + 0.13f * corner * corner + 0.16f * spine) * deep;
                    float down = shot.Height * (0.12f + 0.15f * corner * corner + 0.13f * Spine(x * 0.02f + 40f, shot.Time, 64 + layer)) * deep;
                    RarityPaint.Block(spriteBatch, x, 0f, 8f, RarityPaint.Grid(up), c);
                    RarityPaint.Block(spriteBatch, x, shot.Height - RarityPaint.Grid(down), 8f, RarityPaint.Grid(down), c);
                }

                for (float y = 0f; y < shot.Height; y += 8f)
                {
                    float left = shot.Width * (0.06f + 0.09f * Spine(y * 0.02f + 80f, shot.Time, 68 + layer)) * deep;
                    float right = shot.Width * (0.06f + 0.09f * Spine(y * 0.02f + 120f, shot.Time, 72 + layer)) * deep;
                    RarityPaint.Block(spriteBatch, 0f, y, RarityPaint.Grid(left), 8f, c * 0.8f);
                    RarityPaint.Block(spriteBatch, shot.Width - RarityPaint.Grid(right), y, RarityPaint.Grid(right), 8f, c * 0.8f);
                }
            }

            // The eyes in it. They open one after another, all looking at the middle of the screen,
            // where the player is; they shut together, a breath before the great one opens.
            var middle = new Vector2(shot.Width / 2f, shot.Height / 2f);
            const int Eyes = 26;

            for (int n = 0; n < Eyes; n++)
            {
                float opens = 10f + n * 2.1f;
                float shuts = shot.Omen - 12f;
                float since = shot.Tick - opens;
                float left = shuts - shot.Tick;

                // A few come back while the dark goes, low in the corners.
                if (shot.After > 0 && n % 3 == 0)
                {
                    since = shot.After - 46f - n * 1.6f;
                    left = shot.Total - 34f - shot.Tick;
                }

                if (since < 0f || left < 0f)
                {
                    continue;
                }

                float along = (n + RarityPaint.Hash(n, 81) * 0.8f) / Eyes;
                float inset = 0.03f + RarityPaint.Hash(n, 82) * 0.11f;
                Vector2 p = Border(along, inset, shot.Width, shot.Height);
                int open = (int)Math.Min(3f, Math.Min(since / 2.5f, left / 1.5f));
                Vector2 toPlayer = Vector2.Normalize(middle - p);
                RarityArt.DrawEye(spriteBatch, RarityPaint.Grid(p), false, open, toPlayer, 1f, n % 4 == 0 ? 2f : 1f);
            }

            if (shot.After >= -4)
            {
                GreatEye(spriteBatch, shot, look, new Vector2(shot.Name.X, shot.Name.Y - 118f));
            }
        }

        // Sharp peaks between long hollows, sliding slowly.
        private static float Spine(float x, float time, int salt)
        {
            float broad = RarityPaint.Noise(x * 1.1f, time * 0.5f, salt);
            float fine = 1f - Math.Abs(RarityPaint.Noise(x * 1.9f, time * 0.8f, salt + 100) * 2f - 1f);
            return broad * 0.5f + fine * fine * fine * 0.9f;
        }

        // A point on the way round the screen, that far in.
        private static Vector2 Border(float along, float inset, int width, int height)
        {
            float round = (width + height) * 2f * along;

            if (round < width)
            {
                return new Vector2(round, height * inset);
            }

            round -= width;

            if (round < height)
            {
                return new Vector2(width * (1f - inset * 0.7f), round);
            }

            round -= height;

            if (round < width)
            {
                return new Vector2(width - round, height * (1f - inset));
            }

            return new Vector2(width * inset * 0.7f, height - (round - width));
        }

        private static void GreatEye(SpriteBatch spriteBatch, in Shot shot, RarityLook look, Vector2 at)
        {
            if (RarityArt.GreatEye == null)
            {
                return;
            }

            // Opens in a sixth of a second, stares, and closes before the name goes.
            const int Closes = 96;
            int frame = shot.After < Closes ? Math.Min(4, (shot.After + 4) / 3) : 4 - (shot.After - Closes) / 3;

            if (frame < 0)
            {
                return;
            }

            float seen = MathHelper.Clamp((shot.After + 5) / 4f, 0f, 1f) * (frame == 0 && shot.After > Closes ? 0.6f : 1f);
            RarityArt.DrawHalo(spriteBatch, at, 420f, new Color(6, 1, 6) * seen);
            RarityArt.DrawHalo(spriteBatch, at, 300f, RarityPaint.Glow(look.Main, 0.32f * seen));
            at = RarityPaint.Grid(at);
            spriteBatch.Draw(RarityArt.GreatEye.Value, at, new Rectangle(0, frame * 132, 224, 132), Color.White * seen, 0f,
                new Vector2(113f, 83f), 1f, SpriteEffects.None, 0f);

            if (frame >= 2)
            {
                // The pupil: a slit that finds the light and narrows, never quite still.
                float narrow = MathHelper.Lerp(18f, 8f, shot.Since(2, 18f));
                float tall = frame == 4 ? 40f : frame == 3 ? 32f : 20f;
                int jump = shot.After / 7;
                float x = RarityPaint.Grid((RarityPaint.Hash(jump, 90) - 0.5f) * 7f), y = 2f;

                for (float h = -tall / 2f; h < tall / 2f; h += 2f)
                {
                    float w = RarityPaint.Grid(narrow * (1f - Math.Abs(h) / (tall / 2f) * 0.85f)) + 2f;
                    RarityPaint.Block(spriteBatch, at.X + x - w / 2f, at.Y + y + h, w, 2f, new Color(8, 0, 6) * seen);
                }

                RarityPaint.Block(spriteBatch, at.X + x - 14f, at.Y + y - 14f, 6f, 6f, new Color(255, 236, 224) * (0.9f * seen));
            }
        }
    }
}
