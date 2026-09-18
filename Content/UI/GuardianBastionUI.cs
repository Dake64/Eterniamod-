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
    // The Escudero's readout over the player, and what the screen does at the Bastion.
    //
    //   THE READOUT  the Guard meter (thirteen segments, like the mod's other gauges) with a
    //                tag when the Bastion is ready -- or, planted, the stance's own meter
    //                running down and the count under it: what was absorbed and what the
    //                Retaliation would return RIGHT NOW. A power you can read is one you feel
    //                (the gates taught that). Under it, while the shield is up, what the
    //                reflect does at this tier -- it used to be invisible.
    //   THE PLANTING a wash of gold, a camera thud and the word over the player.
    //   THE BURST    a white-gold flash, a camera blow that grows with the damage, and the
    //                number over the player.
    //
    // Nothing prints a key: players rebind, and a printed key goes stale.
    public class GuardianBastionUI : ModSystem
    {
        private const int Segments = 13;
        private const int SegmentWidth = 6;
        private const int SegmentGap = 1;
        private const int MeterHeight = 7;
        private const int MeterWidth = Segments * SegmentWidth + (Segments - 1) * SegmentGap;

        // The screen effect running: 0 none, 1 the planting, 2 the retaliation.
        private static int kind;
        private static int remainingTicks;
        private static int totalTicks;
        private static int burstDamage;
        private static int burstStruck;

        public static bool IsShowing => remainingTicks > 0;

        public const int PlantTicks = 30;
        public const int BurstTicks = 45;

        public static void FirePlant(Vector2 at)
        {
            kind = 1;
            totalTicks = PlantTicks;
            remainingTicks = totalTicks;

            if (Main.dedServ)
            {
                return;
            }

            Main.instance.CameraModifiers.Add(
                new PunchCameraModifier(at, new Vector2(0f, 1f), 6f, 6f, 14, 1200f, "EterniaBastion"));
        }

        public static void FireRetaliation(int damage, int struck, Vector2 at)
        {
            kind = 2;
            totalTicks = BurstTicks;
            remainingTicks = totalTicks;
            burstDamage = damage;
            burstStruck = struck;

            if (Main.dedServ)
            {
                return;
            }

            // The blow grows with the damage: a thud for a small burst, a quake for a big one.
            float strength = MathHelper.Clamp(4f + damage / 150f, 4f, 16f);

            Main.instance.CameraModifiers.Add(
                new PunchCameraModifier(at, Main.rand.NextVector2Unit(), strength, 7f, 20, 1200f, "EterniaBastion"));
        }

        public override void Unload()
        {
            remainingTicks = 0;
            kind = 0;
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
                        "Eternia: Bastion",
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

            var guardian = player.GetModPlayer<GuardianPlayer>();

            if (!guardian.IsActiveGuardian())
            {
                return;
            }

            var bastion = player.GetModPlayer<GuardianSkillPlayer>();
            bool auraUp = guardian.AuraUp;

            if (guardian.Guard <= 0 && !auraUp && !bastion.Planted)
            {
                return;
            }

            float time = Main.GlobalTimeWrappedHourly;
            float pulse = 0.5f + 0.5f * (float)System.Math.Sin(time * 6f);

            Color guardColor = GuardianBastion.GuardColor;
            Color bastionColor = GuardianBastion.BastionColor;

            Vector2 drawPosition = player.MountedCenter - Main.screenPosition;
            drawPosition.Y -= 74f;
            // (The box is the whole readout, stance block and its numbers included.)
            drawPosition = EterniaUI.ClampWorldAnchored(drawPosition, -110, -30, 220, 110);

            Texture2D pixel = TextureAssets.MagicPixel.Value;

            int tagY = (int)drawPosition.Y - 10;
            int meterX = (int)drawPosition.X - MeterWidth / 2;

            if (!bastion.Planted)
            {
                // --- Guard: the word, the meter, the tag -------------------------------------

                EterniaUI.DrawCenteredText(
                    spriteBatch,
                    "GUARD",
                    new Rectangle((int)drawPosition.X - 110, tagY, 220, 16),
                    EterniaUI.MutedText,
                    0.5f);

                if (guardian.GuardFull)
                {
                    string tag = auraUp ? "BASTION READY" : "RAISE A SHIELD";

                    EterniaUI.DrawPill(
                        spriteBatch,
                        new Rectangle((int)drawPosition.X + 8, tagY - 3, 100, 18),
                        tag,
                        Color.Lerp(auraUp ? bastionColor : guardColor, Color.White, 0.5f * pulse),
                        0.42f);
                }

                float fraction = MathHelper.Clamp(guardian.Guard / (float)GuardianBastion.GuardMax, 0f, 1f);
                Color meterColor = guardian.GuardFull ? Color.Lerp(bastionColor, Color.White, 0.4f * pulse) : guardColor;

                DrawMeter(spriteBatch, meterX, tagY + 20, fraction, meterColor);

                // What the reflect does at this tier, while the shield is up.
                if (auraUp)
                {
                    int tier = MechanicTier.Current();
                    string reflect =
                        tier >= MechanicTier.Perfected ? "REFLECT x1.5, 18 TILES" :
                        tier >= MechanicTier.Deepened ? "REFLECT FULL + STAGGER" :
                        "REFLECT HALF";

                    EterniaUI.DrawCenteredText(
                        spriteBatch,
                        reflect,
                        new Rectangle(meterX - 30, tagY + 20 + MeterHeight + 6, MeterWidth + 60, 14),
                        EterniaUI.MutedText * 0.9f,
                        0.45f);
                }

                return;
            }

            // --- Planted: the stance's meter and the count --------------------------------------

            EterniaUI.DrawPill(
                spriteBatch,
                new Rectangle(meterX - 4, tagY - 4, MeterWidth + 8, 18),
                "BASTION",
                Color.Lerp(bastionColor, Color.White, 0.4f * pulse),
                0.42f);

            float progress =
                bastion.BastionDuration <= 0 ? 0f
                : MathHelper.Clamp(bastion.BastionTicksLeft / (float)bastion.BastionDuration, 0f, 1f);

            DrawMeter(spriteBatch, meterX, tagY + 20, progress, bastionColor);

            int returns = (int)(
                GuardianBastion.RetaliationDamage(bastion.Absorbed, player.statDefense, guardian.AuraDamageMultiplier(), guardian.ReturnMult())
                * guardian.AccRetaliationMult);

            EterniaUI.DrawCenteredText(
                spriteBatch,
                $"ABSORBED {bastion.Absorbed}  ->  RETURNS {returns}",
                new Rectangle(meterX - 40, tagY + 20 + MeterHeight + 6, MeterWidth + 80, 14),
                Color.Lerp(bastionColor, Color.White, 0.35f + 0.25f * pulse),
                0.5f);
        }

        private static void DrawMeter(SpriteBatch spriteBatch, int meterX, int meterY, float fraction, Color color)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;

            Rectangle plate =
                new Rectangle(meterX - 4, meterY - 3, MeterWidth + 8, MeterHeight + 6);

            EterniaUI.FillChamfered(spriteBatch, plate, EterniaUI.PanelOutline * 0.9f, 2);
            EterniaUI.FillChamfered(
                spriteBatch,
                new Rectangle(plate.X + 1, plate.Y + 1, plate.Width - 2, plate.Height - 2),
                EterniaUI.PanelBackground * 0.92f,
                2);

            int lit = (int)System.Math.Ceiling(fraction * Segments);

            for (int i = 0; i < Segments; i++)
            {
                Rectangle seg =
                    new Rectangle(meterX + i * (SegmentWidth + SegmentGap), meterY, SegmentWidth, MeterHeight);

                if (i < lit)
                {
                    spriteBatch.Draw(pixel, seg, color);
                    spriteBatch.Draw(pixel, new Rectangle(seg.X, seg.Y, seg.Width, 1), Color.Lerp(color, Color.White, 0.5f));
                }
                else
                {
                    spriteBatch.Draw(pixel, seg, EterniaUI.PanelShadow * 0.8f);
                }
            }

            EterniaUI.DrawChamferedBorder(spriteBatch, plate, color * 0.6f, 2, 1);
        }

        // =================================================
        // THE SCREEN: the planting and the burst
        // =================================================

        private bool DrawScreen()
        {
            if (remainingTicks <= 0 || kind == 0)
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
            Color color = GuardianBastion.BastionColor;

            float life = remainingTicks / (float)totalTicks;      // 1 at the start, 0 at the end
            float elapsed = 1f - life;

            // The wash: gold for the planting, a white-gold flash for the burst.
            float wash = kind == 1 ? 0.12f : 0.22f;

            spriteBatch.Draw(
                pixel,
                new Rectangle(0, 0, Main.screenWidth, Main.screenHeight),
                color * (wash * life));

            if (kind == 2 && elapsed < 0.15f)
            {
                spriteBatch.Draw(
                    pixel,
                    new Rectangle(0, 0, Main.screenWidth, Main.screenHeight),
                    Color.White * (0.35f * (1f - elapsed / 0.15f)));
            }

            // The word over the player: it rises as it fades. Clamped like every over-the-player
            // readout, so a player at the top edge still reads it.
            Vector2 anchor = player.MountedCenter - Main.screenPosition;
            anchor = EterniaUI.ClampWorldAnchored(anchor, -200, -184, 400, 116);
            float rise = 24f * elapsed;
            float alpha = life < 0.3f ? life / 0.3f : 1f;

            string word = kind == 1 ? "BASTION" : "RETALIATION";
            float wordScale = kind == 1 ? 1.1f : 1.3f;
            int glowCopies = kind == 1 ? 6 : 10;
            float glowSpread = kind == 1 ? 3f : 5f;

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

            string under = kind == 1
                ? "hold the line"
                : burstStruck > 0 ? $"{burstDamage} x {burstStruck}" : $"{burstDamage}";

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
