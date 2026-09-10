using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI;

using Eternia.Content.Players;
using Eternia.Content.Souls;

namespace Eternia.Content.UI
{
    // The level-up banner.
    //
    // What it used to be: a flat rectangle with a 1px border that faded in over twelve ticks
    // and rose twelve pixels. That is an animation in the sense that something moved, but a
    // level-up is the single moment the whole progression system exists for and it went past
    // more quietly than a chest opening.
    //
    // What it is now, on a 150-tick timeline:
    //
    //   0-14    SNAP IN. The panel overshoots to 112% and settles, so it arrives with weight
    //           instead of materialising. A burst of rays fires out behind it.
    //   14-110  HOLD. A specular sweep crosses the plate once, the way light runs across
    //           struck metal, and the title breathes.
    //   110-150 LEAVE. It fades and drifts up, which reads as finished rather than cut off.
    //
    // It is also drawn with the shared panel chrome now, so it has the same cut corners, set
    // stones and filigree as every other window -- it was one of the last flat rectangles
    // left. And its accent is the player's own Soul colour rather than a fixed gold.
    public class LevelUpBannerUI : ModSystem
    {
        private const int DisplayTicks = 150;
        private const int SnapTicks = 14;
        private const int FadeOutTicks = 40;

        private const int SweepStart = 26;
        private const int SweepTicks = 46;

        private static int remainingTicks;
        private static int bannerLevel;
        private static int pendingStats;
        private static int pendingPassives;

        public static void Show(int level, int statGain, int passiveGain)
        {
            // Multiple level-ups in one burst accumulate their rewards.
            if (remainingTicks > 0)
            {
                pendingStats += statGain;
                pendingPassives += passiveGain;
            }
            else
            {
                pendingStats = statGain;
                pendingPassives = passiveGain;
            }

            bannerLevel = level;
            remainingTicks = DisplayTicks;
        }

        public override void Unload()
        {
            remainingTicks = 0;
        }

        public override void UpdateUI(GameTime gameTime)
        {
            if (remainingTicks > 0)
            {
                remainingTicks--;
            }
        }

        public override void ModifyInterfaceLayers(
            List<GameInterfaceLayer> layers)
        {
            int index =
                layers.FindIndex(
                    layer => layer.Name.Equals("Vanilla: Mouse Text"));

            if (index != -1)
            {
                layers.Insert(
                    index,
                    new LegacyGameInterfaceLayer(
                        "Eternia: Level Up Banner",
                        DrawBanner,
                        InterfaceScaleType.UI));
            }
        }

        // Overshoot and settle. A plain 0->1 ramp arrives with no weight; going past the
        // target and coming back is what makes it land.
        //
        // Back-easing, not a hand-rolled curve. The first version reached 0.82 just before
        // t=1 and then returned a hard 1.0, so the banner finished its landing with a jump --
        // the exact opposite of the weight the overshoot is there to give it.
        private static float SnapScale(float t)
        {
            if (t >= 1f)
            {
                return 1f;
            }

            const float Overshoot = 3.0f;
            const float C3 = Overshoot + 1f;

            float p = t - 1f;
            float back = 1f + C3 * p * p * p + Overshoot * p * p;

            return 0.55f + 0.45f * back;
        }

        private bool DrawBanner()
        {
            if (remainingTicks <= 0)
            {
                return true;
            }

            Player player = Main.LocalPlayer;

            if (!EterniaUI.ShouldDrawPlayerUI(player))
            {
                return true;
            }

            int elapsed = DisplayTicks - remainingTicks;

            float alpha =
                elapsed < 8
                    ? elapsed / 8f
                    : remainingTicks < FadeOutTicks
                        ? remainingTicks / (float)FadeOutTicks
                        : 1f;

            float scale = SnapScale(elapsed / (float)SnapTicks);

            // Rises on the way in, drifts up again on the way out.
            float rise =
                (1f - System.Math.Min(1f, elapsed / (float)SnapTicks)) * 18f
                + (remainingTicks < FadeOutTicks ? (FadeOutTicks - remainingTicks) * 0.22f : 0f);

            SpriteBatch spriteBatch = Main.spriteBatch;
            Texture2D pixel = TextureAssets.MagicPixel.Value;

            Color accent =
                EterniaUI.SoulColor(
                    player.GetModPlayer<EterniaPlayer>().ActiveSoul);

            const int BaseWidth = 340;
            const int BaseHeight = 104;

            int width = (int)(BaseWidth * scale);
            int height = (int)(BaseHeight * scale);

            Rectangle panel =
                new Rectangle(
                    (Main.screenWidth - width) / 2,
                    (int)(Main.screenHeight * 0.2f - rise),
                    width,
                    height);

            DrawRays(spriteBatch, pixel, panel.Center, elapsed, accent, alpha);

            EterniaUI.DrawPanel(spriteBatch, panel, accent, 0.94f * alpha);

            DrawSweep(spriteBatch, pixel, panel, elapsed, alpha);

            // The title breathes rather than sitting still.
            float breathe =
                0.95f + 0.05f * (float)System.Math.Sin(elapsed * 0.16f);

            EterniaUI.DrawCenteredText(
                spriteBatch,
                "LEVEL UP!",
                new Rectangle(panel.X, panel.Y + (int)(12 * scale), panel.Width, (int)(32 * scale)),
                accent * alpha,
                1.05f * scale * breathe);

            EterniaUI.DrawCenteredText(
                spriteBatch,
                $"Level {bannerLevel}",
                new Rectangle(panel.X, panel.Y + (int)(48 * scale), panel.Width, (int)(24 * scale)),
                Color.White * alpha,
                0.72f * scale);

            EterniaUI.DrawCenteredText(
                spriteBatch,
                $"+{pendingStats} Stats      +{pendingPassives} Passives",
                new Rectangle(panel.X, panel.Y + (int)(74 * scale), panel.Width, (int)(22 * scale)),
                new Color(150, 255, 150) * alpha,
                0.62f * scale);

            return true;
        }

        // A burst of beams out of the panel, thrown at the moment it lands and gone within
        // about half a second. They are what makes the arrival read as an event.
        private static void DrawRays(
            SpriteBatch spriteBatch,
            Texture2D pixel,
            Point centre,
            int elapsed,
            Color accent,
            float alpha)
        {
            const int RayTicks = 34;

            if (elapsed > RayTicks)
            {
                return;
            }

            float t = elapsed / (float)RayTicks;
            float fade = (1f - t) * alpha;
            float reach = 60f + t * 190f;

            for (int i = 0; i < 12; i++)
            {
                float angle =
                    MathHelper.TwoPi * i / 12f + t * 0.35f;

                // Alternating lengths, so it reads as a starburst and not a wheel.
                float length =
                    reach * (i % 2 == 0 ? 1f : 0.62f);

                spriteBatch.Draw(
                    pixel,
                    new Vector2(centre.X, centre.Y),
                    null,
                    accent * (0.42f * fade),
                    angle,
                    new Vector2(0f, 0.5f),
                    new Vector2(length, 3f + (1f - t) * 4f),
                    SpriteEffects.None,
                    0f);
            }
        }

        // A specular running across the plate, clipped to the panel. Metal catches light when
        // it moves; a flat fill never does.
        private static void DrawSweep(
            SpriteBatch spriteBatch,
            Texture2D pixel,
            Rectangle panel,
            int elapsed,
            float alpha)
        {
            if (elapsed < SweepStart || elapsed > SweepStart + SweepTicks)
            {
                return;
            }

            float t = (elapsed - SweepStart) / (float)SweepTicks;
            int head = panel.X - 40 + (int)((panel.Width + 80) * t);

            for (int i = 0; i < 26; i++)
            {
                int x = head - i;

                if (x < panel.X + 3 || x >= panel.Right - 3)
                {
                    continue;
                }

                // Brightest at the leading edge, trailing off behind it.
                float strength = (1f - i / 26f);

                spriteBatch.Draw(
                    pixel,
                    new Rectangle(x, panel.Y + 3, 1, panel.Height - 6),
                    Color.White * (0.17f * strength * strength * alpha));
            }
        }
    }
}
