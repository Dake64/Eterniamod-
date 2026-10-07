using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.CameraModifiers;
using Terraria.ModLoader;
using Terraria.UI;

namespace Eternia.Content.UI
{
    // LIMIT BROKEN, as a picture: what the screen does when a boss's first fall raises the
    // world's level cap (LevelCaps; EterniaLevelPlayer.PostUpdate fires it). Owner, 2026-10-06:
    // "agregale animacion para dar entender que ya puedes subir mas". The banner
    // (LevelUpBannerUI) says it in words; this shows it, in three places at once:
    //
    //   - over the player, a golden PADLOCK with the old cap on it appears and shakes harder and
    //     harder, then BREAKS -- the shackle flies off, the body splits in two, shards scatter,
    //     a ring of light runs outward -- and out of it the cap counts up to the new one, glowing
    //     (LEVEL CAP, 20 -> 22);
    //   - the screen flashes and the camera takes the blow;
    //   - the EXP bar glows and a light sweeps across it, twice (ExpBarUI reads BarGlow and
    //     BarSweep).
    //
    // It scales with the step, like the gate openings: King Slime's +2 is a crack and a flicker,
    // the Wall's +10 and the Moon Lord's +13 a blast. The world side -- the dust thrown off the
    // body, the sounds of a lock giving way -- and the levels the kept EXP buys land at the
    // break, in EterniaLevelPlayer. The local player's screen only.
    public class LimitBreakUI : ModSystem
    {
        // The seal shakes for BreakAt ticks, breaks, the new cap counts up over CountTicks, and the
        // whole of it is gone by TotalTicks (about two and a half seconds).
        public const int BreakAt = 34;
        public const int CountTicks = 40;
        public const int TotalTicks = 150;

        private const int ShardCount = 24;

        private static int elapsed = -1;   // -1 = not showing
        private static int oldCap;
        private static int newCap;
        private static float power;        // 0.4 (a +2 step) .. 1.3 (the Moon Lord's +13)
        private static Vector2 worldAt;

        private static readonly Vector2[] shardVelocity = new Vector2[ShardCount];
        private static readonly float[] shardSpin = new float[ShardCount];
        private static readonly float[] shardSize = new float[ShardCount];

        public static bool IsShowing => elapsed >= 0;

        // How strongly a step this size is shown: +4 is the middle, +10 and up the most.
        public static float PowerFor(int step) => MathHelper.Clamp(step / 10f, 0.4f, 1.3f);

        // The EXP bar's glow (0..1): lit at the break, fading to the end.
        public static float BarGlow =>
            elapsed < BreakAt || elapsed >= TotalTicks
                ? 0f
                : 1f - (elapsed - BreakAt) / (float)(TotalTicks - BreakAt);

        // Where the sweep of light is along the EXP bar (0..1), twice after the break, or -1.
        public static float BarSweep
        {
            get
            {
                int since = elapsed - BreakAt;
                return since < 0 || since >= 90 ? -1f : (since % 45) / 45f;
            }
        }

        public static void Fire(int fromCap, int toCap, Vector2 at)
        {
            if (Main.dedServ)
            {
                return;
            }

            oldCap = fromCap;
            newCap = toCap;
            power = PowerFor(toCap - fromCap);
            worldAt = at;
            elapsed = 0;

            // The shards: thrown mostly up and out, a few down, each its own speed and spin.
            for (int i = 0; i < ShardCount; i++)
            {
                float angle = -MathHelper.PiOver2 + Main.rand.NextFloat(-2.3f, 2.3f);
                float speed = Main.rand.NextFloat(1.5f, 4.5f) * (0.7f + 0.5f * power);

                shardVelocity[i] = angle.ToRotationVector2() * speed;
                shardSpin[i] = Main.rand.NextFloat(-0.35f, 0.35f);
                shardSize[i] = Main.rand.NextFloat(3f, 6f) * (0.8f + 0.3f * power);
            }
        }

        public override void Unload()
        {
            elapsed = -1;
        }

        public override void UpdateUI(GameTime gameTime)
        {
            if (elapsed < 0)
            {
                return;
            }

            elapsed++;

            // The blow lands with the break: a nudge for King Slime, a hit for the Moon Lord.
            if (elapsed == BreakAt)
            {
                Main.instance.CameraModifiers.Add(
                    new PunchCameraModifier(
                        worldAt,
                        Main.rand.NextVector2Unit(),
                        2f + 5f * power,
                        6f,
                        (int)(10 + 14 * power),
                        1200f,
                        "EterniaLimitBreak"));
            }

            if (elapsed >= TotalTicks)
            {
                elapsed = -1;
            }
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text"));

            if (index != -1)
            {
                layers.Insert(
                    index,
                    new LegacyGameInterfaceLayer(
                        "Eternia: Limit Break",
                        () => EterniaUI.GuardedDraw("Limit Break", Draw),
                        InterfaceScaleType.UI));
            }
        }

        private static readonly Color Gold = new Color(255, 205, 90);
        private static readonly Color DeepGold = new Color(150, 95, 25);
        private static readonly Color Spark = new Color(170, 230, 255);

        private static bool Draw()
        {
            if (elapsed < 0)
            {
                return true;
            }

            Player player = Main.LocalPlayer;

            if (!EterniaUI.ShouldDrawWorldOverlay(player))
            {
                return true;
            }

            SpriteBatch spriteBatch = Main.spriteBatch;
            Texture2D pixel = TextureAssets.MagicPixel.Value;

            // Over the head, clamped like every over-the-player readout -- and never up under the
            // LIMIT BROKEN banner (LevelUpBannerUI, a fifth of the way down the screen), which
            // shows at the same moment and would hide the cap counting up on a short screen.
            Vector2 anchor = player.MountedCenter - Main.screenPosition;
            anchor = EterniaUI.ClampWorldAnchored(anchor, -160, -200, 320, 150);
            Vector2 lockAt = anchor + new Vector2(0f, -112f);
            lockAt.Y = System.Math.Max(lockAt.Y, LevelUpBannerUI.BottomY + 64f);

            float fadeOut = elapsed > TotalTicks - 30 ? (TotalTicks - elapsed) / 30f : 1f;

            if (elapsed < BreakAt)
            {
                // THE SEAL: it fades in, then shakes harder and harder.
                float fadeIn = System.Math.Min(1f, elapsed / 6f);
                float tension = elapsed / (float)BreakAt;
                Vector2 shake = Main.rand.NextVector2Circular(1f, 1f) * (0.5f + 3.5f * tension * power);

                DrawGlow(spriteBatch, pixel, lockAt + shake, 28f + 10f * tension, Gold * (0.18f * fadeIn * (0.6f + 0.4f * tension)));
                DrawPadlock(spriteBatch, pixel, lockAt + shake, 1f, fadeIn);
                return true;
            }

            int since = elapsed - BreakAt;
            float broken = MathHelper.Clamp(since / 30f, 0f, 1f);

            // THE BREAK: a flash over the screen, gone in a third of a second.
            if (since < 20)
            {
                spriteBatch.Draw(
                    pixel,
                    new Rectangle(0, 0, Main.screenWidth, Main.screenHeight),
                    Color.Lerp(Color.White, Gold, since / 20f) * (0.28f * power * (1f - since / 20f)));
            }

            // A ring of light running outward from the lock.
            if (since < 26)
            {
                float t = since / 26f;
                DrawRing(spriteBatch, lockAt, 8f + (90f + 70f * power) * t, Color.Lerp(Color.White, Gold, t) * (1f - t), 2f + 2f * (1f - t));
            }

            // The shackle flies up and spins away; the body splits and falls apart.
            if (broken < 1f)
            {
                float alpha = 1f - broken;
                DrawBrokenPadlock(spriteBatch, pixel, lockAt, broken, alpha);
            }

            // The shards, under their own little gravity.
            if (since < 60)
            {
                float alpha = 1f - since / 60f;

                for (int i = 0; i < ShardCount; i++)
                {
                    Vector2 at = lockAt + shardVelocity[i] * since + new Vector2(0f, 0.06f * since * since);
                    Color color = (i % 3) switch { 0 => Gold, 1 => Color.White, _ => Spark };

                    DrawRect(spriteBatch, pixel, at, new Vector2(shardSize[i], shardSize[i] * 0.6f), shardSpin[i] * since, color * alpha);
                }
            }

            // THE NEW LIMIT: out of the broken lock the cap counts up from the old to the new and
            // rises slowly, glowing, until it fades.
            if (since >= 4)
            {
                int counting = since - 4;
                float ease = 1f - (float)System.Math.Pow(1f - MathHelper.Clamp(counting / (float)CountTicks, 0f, 1f), 3);
                int shown = oldCap + (int)System.Math.Round((newCap - oldCap) * ease);
                float appear = MathHelper.Clamp(counting / 8f, 0f, 1f);
                float alpha = appear * fadeOut;
                float rise = 0.12f * counting;

                float scale = 1.25f + 0.25f * power;
                Rectangle numberRect = new Rectangle((int)lockAt.X - 120, (int)(lockAt.Y - 22f - rise), 240, 44);
                string number = shown.ToString();

                int copies = 6 + (int)(6 * power);

                for (int i = 0; i < copies; i++)
                {
                    Vector2 off = (MathHelper.TwoPi * i / copies).ToRotationVector2() * (2.5f + 2f * power);

                    EterniaUI.DrawCenteredText(
                        spriteBatch,
                        number,
                        new Rectangle(numberRect.X + (int)off.X, numberRect.Y + (int)off.Y, numberRect.Width, numberRect.Height),
                        Gold * (0.28f * alpha),
                        scale);
                }

                EterniaUI.DrawCenteredText(spriteBatch, number, numberRect, Color.Lerp(Gold, Color.White, 0.6f) * alpha, scale);

                EterniaUI.DrawCenteredText(
                    spriteBatch,
                    "LEVEL CAP",
                    new Rectangle(numberRect.X, numberRect.Y - 20, numberRect.Width, 18),
                    Gold * (0.9f * alpha),
                    0.55f);

                // Where it came from, under it while it counts.
                if (counting < CountTicks + 20)
                {
                    float oldAlpha = alpha * (counting < CountTicks ? 1f : 1f - (counting - CountTicks) / 20f);
                    Rectangle oldRect = new Rectangle(numberRect.X, numberRect.Bottom + 2, numberRect.Width, 18);

                    EterniaUI.DrawCenteredText(spriteBatch, $"was {oldCap}", oldRect, EterniaUI.MutedText * oldAlpha, 0.5f);
                }
            }

            return true;
        }

        // The padlock, whole: a shackle (an arch of three bars) over a body with the old cap on it.
        private static void DrawPadlock(SpriteBatch spriteBatch, Texture2D pixel, Vector2 at, float scale, float alpha)
        {
            DrawShackle(spriteBatch, pixel, at + new Vector2(0f, -14f), 0f, alpha);
            DrawBodyHalf(spriteBatch, pixel, at + new Vector2(-11f, 6f), 0f, alpha, left: true);
            DrawBodyHalf(spriteBatch, pixel, at + new Vector2(11f, 6f), 0f, alpha, left: false);

            EterniaUI.DrawCenteredText(
                spriteBatch,
                oldCap.ToString(),
                new Rectangle((int)at.X - 22, (int)at.Y - 4, 44, 22),
                DeepGold * alpha,
                0.62f);
        }

        // The padlock, breaking (0 = whole, 1 = gone): the shackle up and spinning, the halves out
        // and down, turning.
        private static void DrawBrokenPadlock(SpriteBatch spriteBatch, Texture2D pixel, Vector2 at, float broken, float alpha)
        {
            Vector2 shackleAt = at + new Vector2(6f * broken, -14f - 46f * broken * power);
            DrawShackle(spriteBatch, pixel, shackleAt, 1.4f * broken * power, alpha);

            float drop = 24f * broken * broken;
            DrawBodyHalf(spriteBatch, pixel, at + new Vector2(-11f - 28f * broken * power, 6f + drop), -0.7f * broken, alpha, left: true);
            DrawBodyHalf(spriteBatch, pixel, at + new Vector2(11f + 28f * broken * power, 6f + drop), 0.7f * broken, alpha, left: false);
        }

        // The shackle: two posts and the bar across them, turned about its middle.
        private static void DrawShackle(SpriteBatch spriteBatch, Texture2D pixel, Vector2 at, float rotation, float alpha)
        {
            Color color = Color.Lerp(Gold, Color.White, 0.25f) * alpha;

            DrawRect(spriteBatch, pixel, at + Rotate(new Vector2(-12f, 0f), rotation), new Vector2(5f, 22f), rotation, color);
            DrawRect(spriteBatch, pixel, at + Rotate(new Vector2(12f, 0f), rotation), new Vector2(5f, 22f), rotation, color);
            DrawRect(spriteBatch, pixel, at + Rotate(new Vector2(0f, -11f), rotation), new Vector2(29f, 5f), rotation, color);
        }

        // One half of the body: gold with a darker rim, its outer edge a little lighter.
        private static void DrawBodyHalf(SpriteBatch spriteBatch, Texture2D pixel, Vector2 center, float rotation, float alpha, bool left)
        {
            DrawRect(spriteBatch, pixel, center, new Vector2(24f, 30f), rotation, DeepGold * alpha);
            DrawRect(spriteBatch, pixel, center, new Vector2(20f, 26f), rotation, Gold * alpha);
            DrawRect(
                spriteBatch,
                pixel,
                center + Rotate(new Vector2(left ? -7f : 7f, -6f), rotation),
                new Vector2(3f, 10f),
                rotation,
                Color.White * (0.55f * alpha));
        }

        // A soft square glow: a few widening, fading squares.
        private static void DrawGlow(SpriteBatch spriteBatch, Texture2D pixel, Vector2 at, float radius, Color color)
        {
            for (int i = 1; i <= 4; i++)
            {
                float r = radius * i / 4f;
                DrawRect(spriteBatch, pixel, at, new Vector2(r * 2f, r * 2f), 0f, color * (1f / i));
            }
        }

        // A ring: short segments around a circle.
        private static void DrawRing(SpriteBatch spriteBatch, Vector2 at, float radius, Color color, float thickness)
        {
            const int segments = 40;

            for (int i = 0; i < segments; i++)
            {
                Vector2 a = at + (MathHelper.TwoPi * i / segments).ToRotationVector2() * radius;
                Vector2 b = at + (MathHelper.TwoPi * (i + 1) / segments).ToRotationVector2() * radius;

                EterniaUI.DrawLine(spriteBatch, a, b, color, thickness);
            }
        }

        // A filled rectangle of the given size, centred on a point and turned about it.
        private static void DrawRect(SpriteBatch spriteBatch, Texture2D pixel, Vector2 center, Vector2 size, float rotation, Color color)
        {
            spriteBatch.Draw(
                pixel,
                center,
                null,
                color,
                rotation,
                new Vector2(pixel.Width / 2f, pixel.Height / 2f),
                new Vector2(size.X / pixel.Width, size.Y / pixel.Height),
                SpriteEffects.None,
                0f);
        }

        private static Vector2 Rotate(Vector2 v, float rotation) => v.RotatedBy(rotation);
    }
}
