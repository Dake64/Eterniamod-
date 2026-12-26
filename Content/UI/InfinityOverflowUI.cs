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
    //   THE READOUT  the Overflow gauge -- A WELL THAT FILLS: a drop of mana beside the player,
    //                the mark of the infinite asleep in it, that fills from the bottom as
    //                Overflow builds, its surface rolling, with the well's weight on your spells
    //                under it, a tag at the brim and another when the Overload is ready -- or,
    //                Overloaded, the same drop in white-blue draining as the loop runs down, and
    //                under it what the loop gives RIGHT NOW: free casts, the damage, the drops. A
    //                power you can read is one you feel (the gates taught that). (Drawn from flat
    //                rows over the head until 2026-12-26, D-086.)
    //   THE OPENING  a wash of blue-white, a camera crack that grows with the tier, and the
    //                word over the player with what this tier's Overload costs the well.
    //
    // Nothing prints a key: players rebind, and a printed key goes stale.
    public class InfinityOverflowUI : ModSystem
    {
        // The gauge is a DROP OF MANA (the owner, 2026-09-26: "que sea una gota de mana y no sea un
        // circulo" -- it was an orb). Its rows that hold mana, in art pixels, tip to belly.
        private const int DropTip = 2;
        private const int DropBottom = 28;

        private static Gauge.Motion motion;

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

            GaugeArt art = GaugeArt.Drop;
            Color overflowColor = InfinityOverflow.OverflowColor;
            Color overloadColor = InfinityOverflow.OverloadColor;
            Rectangle at = Gauge.Place(player, art, 46, out bool onLeft);

            if (!mage.Overloaded)
            {
                // --- Overflow: the drop, the tag, the weight -----------------------------------

                float fraction = MathHelper.Clamp(mage.Overflow / InfinityOverflow.Max, 0f, 1f);
                motion.Step(fraction, mage.OverflowFull);

                if (mage.Brimming)
                {
                    float swell = Gauge.Swell(mage.OverflowFull ? 0.8f : 0.5f);
                    art.DrawHalo(spriteBatch, at.Location, 0, (mage.OverflowFull ? overloadColor : overflowColor) * (0.3f + 0.5f * swell));
                }

                art.Draw(spriteBatch, at.Location, 0, 0, Color.White);
                art.Pour(spriteBatch, at.Location, 1, DropTip, DropBottom, motion.Shown, Color.White);

                int under = 31;

                if (mage.OverflowFull)
                {
                    Gauge.Burst(spriteBatch, at, motion.SinceFull, overloadColor);
                    under = Gauge.Ready(spriteBatch, at, onLeft, "OVERLOAD READY", overloadColor);
                }
                else
                {
                    Gauge.Count(
                        spriteBatch, at, onLeft, $"{(int)(fraction * 100f)}%", mage.Brimming ? "BRIMMING" : "OVERFLOW",
                        Color.Lerp(Color.White, overflowColor, 0.7f));
                }

                // The well's weight on every spell, as the stats see it.
                float weight = InfinityOverflow.WeightBonus(mage.Overflow, InfinityOverflow.BrimDamage + mage.AccBrimDamage) * 100f;

                Gauge.Word(spriteBatch, at, onLeft, under, $"+{weight:0}% MAGIC DMG", EterniaUI.MutedText * 0.9f, 0.5f);

                return;
            }

            // --- Overloaded: the drop in white-blue, draining as the loop runs down, the gifts -

            float progress =
                mage.OverloadDuration <= 0 ? 0f
                : MathHelper.Clamp(mage.OverloadTicksLeft / (float)mage.OverloadDuration, 0f, 1f);

            motion.Step(progress, false);

            art.DrawHalo(spriteBatch, at.Location, 0, overloadColor * (0.55f + 0.4f * Gauge.Swell(1.4f)));
            art.Draw(spriteBatch, at.Location, 0, 0, Color.White);
            art.Pour(spriteBatch, at.Location, 2, DropTip, DropBottom, motion.Shown, Color.White, 1.3f);
            Gauge.Motes(spriteBatch, new Rectangle(at.X, at.Y - 12, at.Width, at.Height), 9, 1f, overloadColor);

            Gauge.Word(spriteBatch, at, onLeft, 1, $"OVERLOAD {mage.OverloadTicksLeft / 60f:0.0} s", overloadColor, 0.62f);
            Gauge.Word(spriteBatch, at, onLeft, 17, $"FREE CASTS  +{mage.OverloadDamageBonus() * 100f:0}% DMG", Color.Lerp(overloadColor, Color.White, 0.5f), 0.5f);
            Gauge.Word(
                spriteBatch, at, onLeft, 31,
                $"DROPS {mage.OrbitingDrops().Count}/{InfinityOverflow.DropCapFor(MechanicTier.Current())}  MANA SHIELD",
                EterniaUI.MutedText, 0.45f);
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
            Vector2 anchor = EterniaUI.OverPlayer(player);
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
