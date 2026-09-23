using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.CameraModifiers;
using Terraria.ModLoader;
using Terraria.UI;

using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.UI
{
    // The Infinity Mage's readout over the player, and what the screen does at the Overload.
    //
    //   THE READOUT  the Overflow gauge -- A WELL THAT FILLS: an orb of mana drawn from art
    //                pixels that fills from the bottom as Overflow builds, with the well's
    //                weight on your spells under it, a tag at the brim and another when the
    //                Overload is ready -- or, Overloaded, the same orb in white-blue draining
    //                as the loop runs down, and under it what the loop gives RIGHT NOW: free
    //                casts, the damage, the echo. A power you can read is one you feel (the
    //                gates taught that). It replaces the generic bar SubclassResourceUI drew.
    //   THE OPENING  a wash of blue-white, a camera crack that grows with the tier, and the
    //                word over the player with what this tier's Overload costs the well.
    //
    // Nothing prints a key: players rebind, and a printed key goes stale.
    public class InfinityOverflowUI : ModSystem
    {
        // The orb: nineteen art pixels across (odd, so the pole sits on the centre column),
        // drawn at the mod's 2x2 scale from MagicPixel rows -- a circle, row by row.
        private const int OrbSize = 19;
        private const int ArtPixel = 2;
        private const int OrbPixels = OrbSize * ArtPixel;

        // The screen effect running.
        private static int remainingTicks;
        private static int totalTicks;
        private static int openedTier;

        public static bool IsShowing => remainingTicks > 0;

        public const int OverloadTicks = 40;

        public static void FireOverload(int tier, Vector2 at)
        {
            openedTier = tier;
            totalTicks = OverloadTicks;
            remainingTicks = totalTicks;

            if (Main.dedServ)
            {
                return;
            }

            // The crack grows with the tier: a thud at the Awakening, a quake at the end.
            float strength = tier >= MechanicTier.Perfected ? 10f : tier >= MechanicTier.Deepened ? 7f : 5f;

            Main.instance.CameraModifiers.Add(
                new PunchCameraModifier(at, Main.rand.NextVector2Unit(), strength, 6f, 16, 1200f, "EterniaOverload"));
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

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text"));

            if (index != -1)
            {
                layers.Insert(
                    index,
                    new LegacyGameInterfaceLayer(
                        "Eternia: Overload",
                        DrawScreen,
                        InterfaceScaleType.UI));
            }
        }

        // =================================================
        // THE READOUT
        // =================================================

        public override void PostDrawInterface(SpriteBatch spriteBatch)
        {
            Player player = Main.LocalPlayer;

            if (!EterniaUI.ShouldDrawWorldOverlay(player))
            {
                return;
            }

            var mage = player.GetModPlayer<InfinityMagePlayer>();

            if (!mage.IsActiveInfinityMage())
            {
                return;
            }

            if (mage.Overflow <= 0f && !mage.Overloaded)
            {
                return;
            }

            float time = Main.GlobalTimeWrappedHourly;
            float pulse = 0.5f + 0.5f * (float)System.Math.Sin(time * 6f);

            Color overflowColor = InfinityOverflow.OverflowColor;
            Color overloadColor = InfinityOverflow.OverloadColor;

            Vector2 drawPosition = player.MountedCenter - Main.screenPosition;
            // High enough that the orb and the line under it clear the head.
            drawPosition.Y -= 96f;
            // (The box is the whole readout, the Overload block and its numbers included.)
            drawPosition = EterniaUI.ClampWorldAnchored(drawPosition, -110, -30, 220, 110);

            int tagY = (int)drawPosition.Y - 10;
            int orbX = (int)drawPosition.X - OrbPixels / 2;
            int orbY = tagY + 18;
            int underY = orbY + OrbPixels + 4;

            if (!mage.Overloaded)
            {
                // --- Overflow: the word, the orb, the tag, the weight --------------------------

                EterniaUI.DrawCenteredText(
                    spriteBatch,
                    "OVERFLOW",
                    new Rectangle((int)drawPosition.X - 110, tagY, 220, 16),
                    EterniaUI.MutedText,
                    0.5f);

                if (mage.OverflowFull)
                {
                    EterniaUI.DrawPill(
                        spriteBatch,
                        new Rectangle((int)drawPosition.X + 8, tagY - 3, 108, 18),
                        "OVERLOAD READY",
                        Color.Lerp(overloadColor, Color.White, 0.5f * pulse),
                        0.42f);
                }
                else if (mage.Brimming)
                {
                    EterniaUI.DrawPill(
                        spriteBatch,
                        new Rectangle((int)drawPosition.X + 8, tagY - 3, 80, 18),
                        "BRIMMING",
                        Color.Lerp(overflowColor, Color.White, 0.3f * pulse),
                        0.42f);
                }

                float fraction = MathHelper.Clamp(mage.Overflow / InfinityOverflow.Max, 0f, 1f);
                Color meterColor = mage.OverflowFull ? Color.Lerp(overloadColor, Color.White, 0.4f * pulse) : overflowColor;

                DrawOrb(spriteBatch, orbX, orbY, fraction, meterColor);

                // The well's weight on every spell, as the stats see it.
                float weight = InfinityOverflow.WeightBonus(mage.Overflow, InfinityOverflow.BrimDamage + mage.AccBrimDamage) * 100f;

                EterniaUI.DrawCenteredText(
                    spriteBatch,
                    $"+{weight:0}% MAGIC DMG",
                    new Rectangle(orbX - 70, underY, OrbPixels + 140, 14),
                    EterniaUI.MutedText * 0.9f,
                    0.45f);

                return;
            }

            // --- Overloaded: the orb in white-blue, draining as the loop runs down, the gifts --

            EterniaUI.DrawPill(
                spriteBatch,
                new Rectangle((int)drawPosition.X - 44, tagY - 4, 88, 18),
                "OVERLOAD",
                Color.Lerp(overloadColor, Color.White, 0.4f * pulse),
                0.42f);

            float progress =
                mage.OverloadDuration <= 0 ? 0f
                : MathHelper.Clamp(mage.OverloadTicksLeft / (float)mage.OverloadDuration, 0f, 1f);

            DrawOrb(spriteBatch, orbX, orbY, progress, overloadColor);

            EterniaUI.DrawCenteredText(
                spriteBatch,
                $"{mage.OverloadTicksLeft / 60f:0.0} s  FREE CASTS  +{mage.OverloadDamageBonus() * 100f:0}% DMG  ECHO {mage.EchoFraction() * 100f:0}%",
                new Rectangle(orbX - 110, underY, OrbPixels + 220, 14),
                Color.Lerp(overloadColor, Color.White, 0.35f + 0.25f * pulse),
                0.5f);
        }

        // =================================================
        // THE WELL GAUGE
        // =================================================

        // The silhouette, row by row: how many art pixels each side of the centre column.
        private static int HalfWidth(int row)
        {
            float c = (OrbSize - 1) / 2f;
            float r = c + 0.5f;
            float dy = row - c;
            float half = (float)System.Math.Sqrt(System.Math.Max(0f, r * r - dy * dy));

            return (int)System.Math.Min((OrbSize - 1) / 2, System.Math.Round(half - 0.5f));
        }

        // The face inside the rim: one art pixel in from the silhouette on every side.
        private static int InnerHalfWidth(int row)
        {
            if (row <= 0 || row >= OrbSize - 1)
            {
                return -1;
            }

            return System.Math.Min(HalfWidth(row - 1), System.Math.Min(HalfWidth(row), HalfWidth(row + 1))) - 1;
        }

        private static void DrawRow(SpriteBatch spriteBatch, Texture2D pixel, int orbX, int y, int halfWidth, Color color)
        {
            if (halfWidth < 0)
            {
                return;
            }

            spriteBatch.Draw(
                pixel,
                new Rectangle(orbX + ((OrbSize - 1) / 2 - halfWidth) * ArtPixel, y, (2 * halfWidth + 1) * ArtPixel, ArtPixel),
                color);
        }

        // An orb that fills from the bottom up: fraction 0 is an empty face, 1 a full one. The
        // stroke (the silhouette shifted an art pixel each way, in the panel outline) keeps it
        // readable over any background; the rim is the gauge's colour; the face is the trough,
        // and the filled rows the colour with a lighter surface on top, like water in a well.
        private static void DrawOrb(SpriteBatch spriteBatch, int orbX, int orbY, float fraction, Color color)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Color stroke = EterniaUI.PanelOutline * 0.9f;
            Color trough = EterniaUI.PanelShadow * 0.85f;

            foreach ((int dx, int dy) in new[] { (-ArtPixel, 0), (ArtPixel, 0), (0, -ArtPixel), (0, ArtPixel) })
            {
                for (int row = 0; row < OrbSize; row++)
                {
                    DrawRow(spriteBatch, pixel, orbX + dx, orbY + dy + row * ArtPixel, HalfWidth(row), stroke);
                }
            }

            for (int row = 0; row < OrbSize; row++)
            {
                DrawRow(spriteBatch, pixel, orbX, orbY + row * ArtPixel, HalfWidth(row), color * 0.85f);
            }

            int innerRows = OrbSize - 2;
            int filled = (int)System.Math.Clamp(System.Math.Ceiling(fraction * innerRows), 0, innerRows);

            for (int row = 1; row < OrbSize - 1; row++)
            {
                int halfWidth = InnerHalfWidth(row);
                int fromBottom = OrbSize - 1 - row;   // 1 at the row just above the bottom
                bool lit = fromBottom <= filled;

                DrawRow(spriteBatch, pixel, orbX, orbY + row * ArtPixel, halfWidth, lit ? color : trough);

                if (lit && fromBottom == filled)
                {
                    DrawRow(spriteBatch, pixel, orbX, orbY + row * ArtPixel, halfWidth, Color.Lerp(color, Color.White, 0.5f));
                }
            }
        }

        // =================================================
        // THE SCREEN: the opening
        // =================================================

        private bool DrawScreen()
        {
            if (remainingTicks <= 0)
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
            Color color = InfinityOverflow.OverloadColor;

            float life = remainingTicks / (float)totalTicks;      // 1 at the start, 0 at the end
            float elapsed = 1f - life;

            // The wash: blue-white, deeper with the tier.
            float wash = openedTier >= MechanicTier.Perfected ? 0.24f : openedTier >= MechanicTier.Deepened ? 0.18f : 0.14f;

            spriteBatch.Draw(
                pixel,
                new Rectangle(0, 0, Main.screenWidth, Main.screenHeight),
                color * (wash * life));

            if (elapsed < 0.12f)
            {
                spriteBatch.Draw(
                    pixel,
                    new Rectangle(0, 0, Main.screenWidth, Main.screenHeight),
                    Color.White * (0.3f * (1f - elapsed / 0.12f)));
            }

            // The word over the player: it rises as it fades. Clamped like every over-the-player
            // readout, so a player at the top edge still reads it.
            Vector2 anchor = player.MountedCenter - Main.screenPosition;
            anchor = EterniaUI.ClampWorldAnchored(anchor, -200, -184, 400, 116);
            float rise = 24f * elapsed;
            float alpha = life < 0.3f ? life / 0.3f : 1f;

            const string word = "ARCANE OVERLOAD";
            float wordScale = openedTier >= MechanicTier.Perfected ? 1.3f : 1.15f;
            int glowCopies = 6 + 2 * openedTier;
            float glowSpread = 3f + openedTier;

            Rectangle wordRect =
                new Rectangle((int)anchor.X - 200, (int)(anchor.Y - 130f - rise), 400, 40);

            for (int i = 0; i < glowCopies; i++)
            {
                float angle = MathHelper.TwoPi * i / glowCopies;
                Vector2 off = angle.ToRotationVector2() * glowSpread;

                EterniaUI.DrawCenteredText(
                    spriteBatch,
                    word,
                    new Rectangle(wordRect.X + (int)off.X, wordRect.Y + (int)off.Y, wordRect.Width, wordRect.Height),
                    color * (0.3f * alpha),
                    wordScale);
            }

            EterniaUI.DrawCenteredText(
                spriteBatch,
                word,
                wordRect,
                Color.Lerp(color, Color.White, 0.55f) * alpha,
                wordScale);

            string under =
                openedTier >= MechanicTier.Perfected ? "the well never empties"
                : openedTier >= MechanicTier.Deepened ? "half the well survives"
                : "the well burns";

            EterniaUI.DrawCenteredText(
                spriteBatch,
                under,
                new Rectangle(wordRect.X, wordRect.Bottom + 2, wordRect.Width, 20),
                EterniaUI.MutedText * alpha,
                0.6f);

            return true;
        }
    }
}
