using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI;

using Eternia.Content.Players;

namespace Eternia.Content.UI
{
    // The Swordsman's Crimson Trail: A DROP OF BLOOD THAT GETS BLOODIER (2026-12-19; the owner:
    // "que el crimsom trail no solo sea una barra ... que sea una gota y cada vez se vea mas
    // sangrienta", then "la B pero agregarle gotas de diferentes tamaños alrededor"). It replaced
    // the blood-themed resource bar that used to float over the head.
    //
    //   * The drop fills from the bottom as the Trail builds, the blood darkening from bright red to
    //     deep crimson and clotting as it fills; the level rises smoothly and its surface ripples.
    //   * Every 20 Trail another drop splashes down beside it, each its own size: alone at 0, ringed
    //     with blood at 100. They share the drop's colour; spending the Trail bursts them.
    //   * From 35 it runs down its front. Once the execution can be paid -- the notch on its right
    //     marks the REAL cost (EffectiveCost: Merciless and the Hemorrhagic Frenzy keystone move it)
    //     -- the notch turns gold, it beats like a heart and drips; full, it spills over the tip.
    //   * Under it, the number. It never prints the skill key (players rebind; a printed key goes
    //     stale); it only says SET KEY when the key is genuinely unbound.
    //
    // It sits BESIDE the player, at the head, not over it: the Warrior's Combo (FighterComboUI, any
    // Warrior) fills the space over the head while you fight, and the old bar sat under it.
    // Drawn from art pixels at the mod's 2x2 scale, like the Infinity Mage's drop -- but this blood
    // is opaque, clots, runs and drips, and the drops round it make it its own.
    public class CrimsonTrailUI : ModSystem
    {
        // Small, on purpose (2026-12-20, the owner on seeing it full: "hazla mas pequeña, siento q no
        // queda bien"): it was 15x21 with drops up to 9x13 round it, nearly a player tall.
        private const int ArtPixel = 2;
        private const int DropWidth = 9;
        private const int DropHeight = 13;
        private const int DropPixelsWide = DropWidth * ArtPixel;
        private const int DropPixelsTall = DropHeight * ArtPixel;

        // How far the cluster (the drop and the drops round it, their stroke included) reaches left
        // and right of the drop's centre, in screen pixels, and the gap it keeps from the player.
        private const int ClusterLeft = 38;
        private const int ClusterRight = 28;
        private const int ClusterGap = 12;

        // The drops round it: (the Trail that brings it, width, height, left and top from the big
        // drop's box), in art pixels. Each a different size, placed so that none touches another
        // (three art pixels apart at least, so their strokes do not merge either) nor the notch.
        private static readonly (int At, int Width, int Height, int Left, int Top)[] Splashes =
        {
            (20, 3, 5, -5, 8),
            (40, 5, 7, 11, 6),
            (60, 3, 4, -4, 0),
            (80, 5, 6, 12, -3),
            (100, 5, 8, -13, 3),
        };

        // Clots in the blood, 2x2 art pixels: (column from the centre, row, the fill they show from).
        private static readonly (int Column, int Row, float From)[] Clots =
        {
            (-2, 9, 0.35f),
            (1, 7, 0.6f),
            (-1, 5, 0.9f),
        };

        private static readonly Color Bright = new Color(236, 64, 64);
        private static readonly Color Deep = new Color(120, 6, 20);
        private static readonly Color Rim = new Color(70, 8, 16);
        private static readonly Color Trough = new Color(46, 26, 40);
        private static readonly Color Clot = new Color(50, 0, 8);
        private static readonly Color Glint = new Color(255, 170, 170);
        private static readonly Color ReadyNotch = new Color(255, 215, 120);
        private static readonly Color Notch = new Color(200, 200, 210);

        // The level drawn, easing toward the real one, so the blood rises instead of jumping.
        private static float shown;
        private static int lastTrail;
        private static int clock;

        // Ticks since each drop round it landed (it lands pale and darkens into the blood); -1: none.
        private static readonly int[] splashAge = { -1, -1, -1, -1, -1 };

        // Falling blood, in screen pixels from the big drop's box, so it travels with the player.
        private struct Droplet
        {
            public Vector2 At;
            public Vector2 Velocity;
            public int Life;
            public int MaxLife;
        }

        private static readonly List<Droplet> droplets = new List<Droplet>();
        private const int MaxDroplets = 48;

        public override void Unload()
        {
            Reset();
        }

        public override void OnWorldUnload()
        {
            Reset();
        }

        private static void Reset()
        {
            shown = 0f;
            lastTrail = 0;
            droplets.Clear();

            for (int i = 0; i < splashAge.Length; i++)
            {
                splashAge[i] = -1;
            }
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int mouseTextIndex = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text"));

            if (mouseTextIndex != -1)
            {
                layers.Insert(
                    mouseTextIndex,
                    new LegacyGameInterfaceLayer(
                        "Eternia: Crimson Trail UI",
                        () => EterniaUI.GuardedDraw("Crimson Trail", DrawUI),
                        InterfaceScaleType.UI));
            }
        }

        // =================================================
        // THE LIVING PART: the level, the drops round it, the falling blood (once a tick)
        // =================================================

        public override void UpdateUI(GameTime gameTime)
        {
            Player player = Main.LocalPlayer;

            if (Main.gameMenu || player == null || !player.active || !player.GetModPlayer<SwordsmanPlayer>().IsActiveSwordsman())
            {
                Reset();
                return;
            }

            int trail = player.GetModPlayer<CrimsonTrailPlayer>().CrimsonTrail;
            int cost = player.GetModPlayer<SwordsmanSkillPlayer>().EffectiveCost();
            float fill = MathHelper.Clamp(trail / (float)CrimsonTrailPlayer.MaxCrimsonTrail, 0f, 1f);

            clock++;
            shown += (fill - shown) * 0.12f;

            if (System.Math.Abs(fill - shown) < 0.002f)
            {
                shown = fill;
            }

            // The execution spends it all at once: the blood bursts out of the drop.
            if (trail <= lastTrail - 20)
            {
                Burst(new Vector2(DropPixelsWide / 2f, DropPixelsTall * 0.62f), 7, 1.8f);
            }

            for (int i = 0; i < Splashes.Length; i++)
            {
                if (trail >= Splashes[i].At)
                {
                    if (splashAge[i] < 0)
                    {
                        splashAge[i] = 0;
                        Burst(SplashCentre(i), 2, 1.2f);
                    }
                    else if (splashAge[i] < 60)
                    {
                        splashAge[i]++;
                    }
                }
                else if (splashAge[i] >= 0)
                {
                    splashAge[i] = -1;
                    Burst(SplashCentre(i), 3, 1.6f);
                }
            }

            // From 35 a drop leaves the end of the run now and then; payable, the drop drips from
            // its bottom; full, it spills over the tip.
            if (trail >= 35 && clock % 90 == 0)
            {
                Drip(new Vector2((RunColumn + 0.5f) * ArtPixel, (RunTop + RunLength(shown)) * ArtPixel), new Vector2(0f, 0.6f));
            }

            if (trail >= cost && clock % 40 == 0)
            {
                Drip(new Vector2((Centre + Main.rand.Next(-1, 2)) * ArtPixel, (DropHeight + 1) * ArtPixel), new Vector2(0f, 0.8f));
            }

            if (trail >= CrimsonTrailPlayer.MaxCrimsonTrail && clock % 24 == 0)
            {
                Drip(new Vector2((Centre + 0.5f) * ArtPixel, -ArtPixel), new Vector2(Main.rand.NextBool() ? -1f : 1f, -1.2f));
            }

            for (int i = droplets.Count - 1; i >= 0; i--)
            {
                Droplet d = droplets[i];
                d.Velocity.Y += 0.12f;
                d.At += d.Velocity;
                d.Life--;

                if (d.Life <= 0)
                {
                    droplets.RemoveAt(i);
                }
                else
                {
                    droplets[i] = d;
                }
            }

            lastTrail = trail;
        }

        private static Vector2 SplashCentre(int i) =>
            new Vector2((Splashes[i].Left + Splashes[i].Width / 2f) * ArtPixel, (Splashes[i].Top + Splashes[i].Height * 0.6f) * ArtPixel);

        private static void Drip(Vector2 at, Vector2 velocity)
        {
            if (droplets.Count < MaxDroplets)
            {
                droplets.Add(new Droplet { At = at, Velocity = velocity, Life = 34, MaxLife = 34 });
            }
        }

        private static void Burst(Vector2 at, int count, float speed)
        {
            for (int k = 0; k < count && droplets.Count < MaxDroplets; k++)
            {
                Vector2 velocity = Main.rand.NextVector2Unit() * Main.rand.NextFloat(0.5f, 1f) * speed;
                velocity.Y -= 1f;
                droplets.Add(new Droplet { At = at, Velocity = velocity, Life = 30, MaxLife = 30 });
            }
        }

        // The drop's centre column, and where the runs down its front start (art pixels).
        private const int Centre = (DropWidth - 1) / 2;
        private const int RunColumn = 1;
        private const int RunTop = 9;
        private const int ReadyRunColumn = DropWidth - 2;
        private const int ReadyRunTop = 8;

        // How far down its front the blood runs, in art pixels: further the fuller it is.
        private static int RunLength(float fill) => 2 + (int)(3f * fill);

        // A heartbeat: two swells a second (lub-dub) -- a swell of light, never a flash.
        private static float Heartbeat(float time)
        {
            float t = time % 1f;
            float lub = System.Math.Max(0f, 1f - System.Math.Abs(t - 0.08f) / 0.08f);
            float dub = System.Math.Max(0f, 1f - System.Math.Abs(t - 0.3f) / 0.08f) * 0.6f;
            return lub + dub;
        }

        // =================================================
        // THE DRAWING
        // =================================================

        private bool DrawUI()
        {
            Player player = Main.LocalPlayer;

            if (!EterniaUI.ShouldDrawWorldOverlay(player))
            {
                return true;
            }

            var swordsman = player.GetModPlayer<SwordsmanPlayer>();

            if (!swordsman.IsActiveSwordsman())
            {
                return true;
            }

            var crimson = player.GetModPlayer<CrimsonTrailPlayer>();

            // Read the REAL cost, so Merciless and the Hemorrhagic Frenzy keystone move the notch on
            // the drop instead of leaving it at a number that no longer applies.
            int cost = player.GetModPlayer<SwordsmanSkillPlayer>().EffectiveCost();
            int trail = crimson.CrimsonTrail;
            bool ready = trail >= cost;
            bool full = trail >= CrimsonTrailPlayer.MaxCrimsonTrail;

            // The genuinely broken state only: tModLoader does not force a mod keybind's default onto
            // an existing controls profile, so the key can sit unbound and the skill "does nothing".
            var keys = EterniaKeybinds.SkillKey?.GetAssignedKeys();
            bool unbound = keys == null || keys.Count == 0;

            // Beside the player at the head, a gap clear of its body, where the player really is on
            // the screen (the game's zoom and the interface scale both move it). On its left; where
            // the left has no room (a screen edge), on its right -- never pushed onto the player.
            Vector2 leftEdge = EterniaUI.WorldToUI(player.Left);
            Vector2 rightEdge = EterniaUI.WorldToUI(player.Right);
            Vector2 head = EterniaUI.WorldToUI(player.Top + new Vector2(0f, 10f));

            float anchorX = leftEdge.X - ClusterGap - ClusterRight;

            if (anchorX - ClusterLeft < 8f)
            {
                anchorX = rightEdge.X + ClusterGap + ClusterLeft;
            }

            Vector2 anchor = new Vector2(anchorX, head.Y - DropPixelsTall / 2f);
            anchor = EterniaUI.ClampWorldAnchored(anchor, -ClusterLeft, -10, ClusterLeft + ClusterRight, 92);

            int x = (int)anchor.X - DropPixelsWide / 2;
            int y = (int)anchor.Y;

            SpriteBatch spriteBatch = Main.spriteBatch;
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            float time = Main.GlobalTimeWrappedHourly;
            float beat = ready ? Heartbeat(time) : 0f;

            Color blood = Color.Lerp(Bright, Deep, System.Math.Min(1f, shown * 1.1f));
            Color lit = Color.Lerp(blood, Bright, 0.3f * beat);
            Color rim = ready ? Color.Lerp(Rim, Bright, 0.3f + 0.35f * beat) : Rim;

            // The drops round it. So small, they are mostly rim: a rim halfway to the blood keeps them
            // reading as blood, not as dark specks.
            for (int i = 0; i < Splashes.Length; i++)
            {
                if (splashAge[i] < 0)
                {
                    continue;
                }

                var s = Splashes[i];
                Color landed = splashAge[i] < 10 ? Color.Lerp(Glint, lit, splashAge[i] / 10f) : lit;
                DrawDrop(spriteBatch, pixel, x + s.Left * ArtPixel, y + s.Top * ArtPixel, s.Width, s.Height, 1f, landed, Color.Lerp(landed, rim, 0.5f), false, time);
            }

            // The drop.
            DrawDrop(spriteBatch, pixel, x, y, DropWidth, DropHeight, shown, lit, rim, true, time);

            // The notch at the cost, on its right.
            int innerRows = DropHeight - 2;
            int notchRow = 1 + (int)(innerRows * (1f - cost / (float)CrimsonTrailPlayer.MaxCrimsonTrail));
            int notchX = x + (Centre + Half(notchRow, DropWidth, DropHeight) + 2) * ArtPixel;
            Color notch = ready ? Color.Lerp(ReadyNotch, Color.White, 0.3f * beat) : Notch * 0.8f;
            spriteBatch.Draw(pixel, new Rectangle(notchX, y + notchRow * ArtPixel, 2 * ArtPixel, ArtPixel), notch);

            // From 35 it runs down its front; payable, a second run.
            if (trail >= 35)
            {
                Run(spriteBatch, pixel, x + RunColumn * ArtPixel, y + RunTop * ArtPixel, RunLength(shown), Color.Lerp(lit, Deep, 0.3f));
            }

            if (ready)
            {
                Run(spriteBatch, pixel, x + ReadyRunColumn * ArtPixel, y + ReadyRunTop * ArtPixel, 4, lit);
            }

            // Full: it spills over the tip.
            if (full)
            {
                foreach ((int cx, int cy) in new[] { (Centre - 1, -1), (Centre + 1, -1), (Centre - 2, 0), (Centre + 2, 0) })
                {
                    spriteBatch.Draw(pixel, new Rectangle(x + cx * ArtPixel, y + cy * ArtPixel, ArtPixel, ArtPixel), lit);
                }
            }

            // The falling blood.
            foreach (Droplet d in droplets)
            {
                float fade = MathHelper.Clamp(d.Life / (float)d.MaxLife * 1.5f, 0f, 1f);
                int px = x + (int)d.At.X / ArtPixel * ArtPixel;
                int py = y + (int)d.At.Y / ArtPixel * ArtPixel;
                spriteBatch.Draw(pixel, new Rectangle(px, py, ArtPixel, ArtPixel), lit * fade);
            }

            // Under it: the number (big enough to read at a glance: 0.42 was too small, the owner on
            int underY = y + DropPixelsTall + 4;
            Color numberColor = ready ? Color.Lerp(Bright, Color.White, 0.25f + 0.25f * beat) : EterniaUI.MutedText;

            EterniaUI.DrawCenteredText(
                spriteBatch,
                full ? "MAX" : trail.ToString(),
                new Rectangle(x - 30, underY, DropPixelsWide + 60, 18),
                numberColor,
                0.7f);

            if (unbound)
            {
                EterniaUI.DrawPill(
                    spriteBatch,
                    new Rectangle(x + DropPixelsWide / 2 - 34, underY + 22, 68, 18),
                    "SET KEY",
                    Bright,
                    0.42f);
            }

            return true;
        }

        // A run of blood down the drop's front, an art pixel wide.
        private static void Run(SpriteBatch spriteBatch, Texture2D pixel, int x, int y, int length, Color color)
        {
            spriteBatch.Draw(pixel, new Rectangle(x, y, ArtPixel, length * ArtPixel), color);
        }

        // =================================================
        // A DROP, from art pixels
        // =================================================

        // The silhouette, row by row: how many art pixels each side of the centre column. The belly
        // is a circle as wide as the drop resting on the bottom edge; above it, the cone from the tip
        // tangent to the belly (the Infinity Mage's drop, for any size).
        private static int Half(int row, int width, int height)
        {
            float radius = width / 2f;
            float centre = height - radius;
            float y = row + 0.5f;
            float leg = (float)System.Math.Sqrt(centre * centre - radius * radius);
            float tangentY = leg * leg / centre;
            float half = y < tangentY
                ? y * radius / leg
                : (float)System.Math.Sqrt(System.Math.Max(0f, radius * radius - (y - centre) * (y - centre)));

            return (int)System.Math.Min((width - 1) / 2, System.Math.Round(half - 0.5f));
        }

        // The face inside the rim: one art pixel in from the silhouette on every side.
        private static int InnerHalf(int row, int width, int height)
        {
            if (row <= 0 || row >= height - 1)
            {
                return -1;
            }

            return System.Math.Min(Half(row - 1, width, height), System.Math.Min(Half(row, width, height), Half(row + 1, width, height))) - 1;
        }

        private static void Row(SpriteBatch spriteBatch, Texture2D pixel, int x, int y, int width, int half, Color color)
        {
            if (half < 0)
            {
                return;
            }

            spriteBatch.Draw(pixel, new Rectangle(x + ((width - 1) / 2 - half) * ArtPixel, y, (2 * half + 1) * ArtPixel, ArtPixel), color);
        }

        // A drop filling from the bottom: the stroke (the silhouette shifted an art pixel each way,
        // in the panel outline) keeps it readable over any background; then the rim, the face (the
        // trough, the blood below the level), the surface rippling at the level, the clots, a glint.
        private static void DrawDrop(SpriteBatch spriteBatch, Texture2D pixel, int x, int y, int width, int height,
            float fill, Color blood, Color rim, bool clots, float time)
        {
            Color stroke = EterniaUI.PanelOutline * 0.9f;

            foreach ((int dx, int dy) in new[] { (-ArtPixel, 0), (ArtPixel, 0), (0, -ArtPixel), (0, ArtPixel) })
            {
                for (int row = 0; row < height; row++)
                {
                    Row(spriteBatch, pixel, x + dx, y + dy + row * ArtPixel, width, Half(row, width, height), stroke);
                }
            }

            for (int row = 0; row < height; row++)
            {
                Row(spriteBatch, pixel, x, y + row * ArtPixel, width, Half(row, width, height), rim);
            }

            int innerRows = height - 2;
            int filled = (int)System.Math.Clamp(System.Math.Ceiling(fill * innerRows), 0, innerRows);
            Color surface = Color.Lerp(blood, Glint, 0.45f);

            for (int row = 1; row < height - 1; row++)
            {
                int fromBottom = height - 1 - row;
                Row(spriteBatch, pixel, x, y + row * ArtPixel, width, InnerHalf(row, width, height), fromBottom <= filled ? blood : Trough);
            }

            // The surface, rippling: a lighter row at the level, some of it lapping a row higher.
            if (filled > 0 && filled < innerRows)
            {
                int row = height - 1 - filled;
                int half = InnerHalf(row, width, height);
                Row(spriteBatch, pixel, x, y + row * ArtPixel, width, half, surface);

                int above = InnerHalf(row - 1, width, height);

                for (int column = -above; column <= above; column++)
                {
                    if (System.Math.Sin(time * 5f + column * 1.3f) > 0.55)
                    {
                        spriteBatch.Draw(pixel, new Rectangle(x + ((width - 1) / 2 + column) * ArtPixel, y + (row - 1) * ArtPixel, ArtPixel, ArtPixel), surface);
                    }
                }
            }

            if (clots)
            {
                foreach (var clot in Clots)
                {
                    int fromBottom = height - 1 - clot.Row;

                    if (fill >= clot.From && fromBottom <= filled)
                    {
                        spriteBatch.Draw(
                            pixel,
                            new Rectangle(x + ((width - 1) / 2 + clot.Column) * ArtPixel, y + clot.Row * ArtPixel, 2 * ArtPixel, 2 * ArtPixel),
                            Color.Lerp(blood, Clot, 0.55f));
                    }
                }
            }

            // The glint: just inside the belly's upper-left curve.
            int glintRow = (int)(height * 0.62f);
            int glintColumn = (width - 1) / 2 - System.Math.Max(0, InnerHalf(glintRow, width, height) - 1);
            Color glint = Glint * (fill > 0f ? 0.8f : 0.4f);
            spriteBatch.Draw(pixel, new Rectangle(x + glintColumn * ArtPixel, y + glintRow * ArtPixel, ArtPixel, ArtPixel), glint);

            if (height >= 13)
            {
                spriteBatch.Draw(pixel, new Rectangle(x + glintColumn * ArtPixel, y + (glintRow + 1) * ArtPixel, ArtPixel, ArtPixel), glint);
            }
        }
    }
}
