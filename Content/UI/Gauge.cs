using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.GameContent;

using Eternia.Content.Players;

namespace Eternia.Content.UI
{
    // What the subclasses' drawn gauges share (D-086): their place beside the player -- where the
    // Swordsman's drop of blood already sat (the owner, 2026-12-20: small, off the body, with a number
    // that can be read) --, their words, and the small lights round them. What each one IS lives in its
    // own file.
    public static class Gauge
    {
        private const int Air = 14;        // between the player and the art
        private const int Overhang = 62;   // how far the words may reach past the art, away from the player
        private const int Margin = 8;

        public static float Time => Main.GlobalTimeWrappedHourly;

        // A slow swell, 0 to 1: a light that breathes, never a flash.
        public static float Swell(float perSecond = 1f) =>
            0.5f + 0.5f * (float)Math.Sin(Time * MathHelper.TwoPi * perSecond);

        // On the player's left at the head; where the left has no room (a screen edge), on its right.
        // under: the room its words need below the art; around: what it draws outside the art, each side;
        // taken: the left is another gauge's, so it goes on the right.
        public static Rectangle Place(Player player, GaugeArt art, int under, out bool onLeft, int around = 0, bool taken = false)
        {
            int wide = art.Wide * GaugeArt.Pixel;
            int tall = art.Tall * GaugeArt.Pixel;
            Vector2 head = EterniaUI.WorldToUI(player.Top + new Vector2(0f, 10f));

            float x = EterniaUI.WorldToUI(player.Left).X - Air - around - wide;
            onLeft = !taken && x - Overhang >= Margin;

            if (!onLeft)
            {
                x = EterniaUI.WorldToUI(player.Right).X + Air + around;
            }

            Vector2 at = EterniaUI.ClampWorldAnchored(
                new Vector2(x, head.Y - tall / 2f), onLeft ? -Overhang : 0, -20, wide + Overhang, tall + under + 20);

            // On the art grid, so that what the code adds in dots meets what is drawn.
            return new Rectangle((int)at.X & ~1, (int)at.Y & ~1, wide, tall);
        }

        // A line of words under the art (or over it: y below zero), centred on it; one longer than the
        // art grows away from the player, never over its body.
        public static void Word(SpriteBatch spriteBatch, Rectangle art, bool onLeft, int y, string text, Color color, float scale)
        {
            Vector2 size = FontAssets.MouseText.Value.MeasureString(text) * scale;
            float x = art.X + (art.Width - size.X) / 2f;
            x = onLeft ? Math.Min(x, art.Right - size.X) : Math.Max(x, art.X);

            EterniaUI.DrawText(spriteBatch, text, new Vector2((int)x, art.Bottom + y), color, scale);
        }

        // The number, big enough to read at a glance, and what it is a number of.
        public static void Count(SpriteBatch spriteBatch, Rectangle art, bool onLeft, string number, string name, Color color)
        {
            Word(spriteBatch, art, onLeft, 0, number, color, 0.72f);
            Word(spriteBatch, art, onLeft, 17, name, EterniaUI.MutedText, 0.5f);
        }

        // The skill is there to be used: its name, and -- the one broken state worth a warning, since
        // tModLoader does not put a mod's default key on an old controls profile -- that it has no key.
        // Answers the height of the next free line.
        public static int Ready(SpriteBatch spriteBatch, Rectangle art, bool onLeft, string text, Color color)
        {
            Word(spriteBatch, art, onLeft, 1, text, Color.Lerp(color, Color.White, 0.35f * Swell()), 0.62f);

            var keys = EterniaKeybinds.SkillKey?.GetAssignedKeys();

            if (keys == null || keys.Count == 0)
            {
                Word(spriteBatch, art, onLeft, 17, "SET ITS KEY", new Color(255, 120, 110), 0.5f);
                return 31;
            }

            return 17;
        }

        // A square of light on the art grid.
        public static void Dot(SpriteBatch spriteBatch, float x, float y, Color color, int size = 1)
        {
            const int Pixel = GaugeArt.Pixel;

            spriteBatch.Draw(
                TextureAssets.MagicPixel.Value,
                new Rectangle((int)Math.Floor(x / Pixel) * Pixel, (int)Math.Floor(y / Pixel) * Pixel, size * Pixel, size * Pixel),
                new Rectangle(0, 0, 1, 1),
                color);
        }

        // Motes that rise out of an area and go out, always the same ones: no list to keep.
        public static void Motes(SpriteBatch spriteBatch, Rectangle area, int count, float seconds, Color color)
        {
            for (int i = 0; i < count; i++)
            {
                float t = Time / seconds + i * 0.618f;
                int life = (int)Math.Floor(t);
                float up = t - life;
                float x = area.X + Hash(i * 31 + life * 17) * area.Width + 3f * (float)Math.Sin(up * 6f + i);

                Dot(spriteBatch, x, area.Bottom - up * area.Height, color * (up < 0.15f ? up / 0.15f : 1f - up));
            }
        }

        // The moment it fills: sparks thrown outward. age: 0 to 1.
        public static void Burst(SpriteBatch spriteBatch, Rectangle art, float age, Color color)
        {
            if (age < 0f || age >= 1f)
            {
                return;
            }

            float far = art.Width * (0.4f + 0.55f * (1f - (1f - age) * (1f - age)));
            Vector2 centre = art.Center.ToVector2();

            for (int i = 0; i < 12; i++)
            {
                Vector2 way = (MathHelper.TwoPi * i / 12f).ToRotationVector2();
                Vector2 at = centre + way * far * (i % 2 == 0 ? 1f : 0.82f);
                Dot(spriteBatch, at.X, at.Y, color * (1f - age), age < 0.4f ? 2 : 1);
            }
        }

        public static float Hash(int n)
        {
            unchecked
            {
                uint h = (uint)n * 2654435761u;
                h ^= h >> 15;
                h *= 2246822519u;
                h ^= h >> 13;
                return (h & 0xFFFFFF) / (float)0x1000000;
            }
        }

        // What a gauge shows on its way to what is: it eases there, and remembers when it filled.
        public struct Motion
        {
            public float Shown;
            private bool full;
            private int since;

            public float SinceFull => full ? since / 26f : -1f;

            public void Step(float value, bool ready)
            {
                value = MathHelper.Clamp(value, 0f, 1f);
                Shown = Math.Abs(value - Shown) < 0.004f ? value : Shown + (value - Shown) * 0.18f;
                since = ready == full ? Math.Min(since + 1, 1000) : 0;
                full = ready;
            }
        }
    }
}
