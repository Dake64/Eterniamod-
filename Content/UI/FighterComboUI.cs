using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Eternia.Content.Players;

namespace Eternia.Content.UI
{
    // The Combo readout over the player: the count, big and lit in the chain's colour, that
    // POPS on every hit; a tag for the peak ("MAX") and for a Remate that is ready; and under
    // them the window as a segmented meter that empties -- and reddens and flickers as the
    // drain accelerates (FighterPlayer.ComboDrainRate), so "stop hitting and it bleeds out"
    // is something you see, not something you read. Owner, 2026-09-16: "mejorar lo visual de
    // cuando sale el combo y la barra, siento que esta muy simple".
    //
    // Any Warrior with a chain sees it (the Combo and its branch work before the promotion).
    // The Remate tag is the promoted Fighter's, like the Remate. No key is ever printed: players
    // rebind, and a printed key goes stale.
    public class FighterComboUI : ModSystem
    {
        // The count as it was last frame, to notice a hit; and the pop it starts (ticks left).
        private static int lastCombo;
        private static int popTicks;
        private const int PopLength = 12;

        // The window meter: thirteen segments, like the mod's other gauges.
        private const int Segments = 13;
        private const int SegmentWidth = 6;
        private const int SegmentGap = 1;
        private const int MeterHeight = 7;
        private const int MeterWidth = Segments * SegmentWidth + (Segments - 1) * SegmentGap;

        public override void PostDrawInterface(SpriteBatch spriteBatch)
        {
            Player player = Main.LocalPlayer;

            if (!EterniaUI.ShouldDrawWorldOverlay(player))
            {
                return;
            }

            var fighterPlayer = player.GetModPlayer<FighterPlayer>();

            // =================================================
            // ANY WARRIOR (the Combo and its branch work before the promotion; 2026-09-16)
            // =================================================

            if (!fighterPlayer.IsActiveWarrior())
            {
                lastCombo = 0;
                return;
            }

            int combo = fighterPlayer.Combo;

            if (combo <= 0)
            {
                lastCombo = 0;
                popTicks = 0;
                return;
            }

            // A hit landed: start the pop. (Drawing runs once a frame, so this is the tick.)
            if (combo > lastCombo)
            {
                popTicks = PopLength;
            }
            else if (popTicks > 0)
            {
                popTicks--;
            }

            lastCombo = combo;

            int max = fighterPlayer.EffectiveMaxCombo;
            float fraction = max <= 0 ? 0f : MathHelper.Clamp(combo / (float)max, 0f, 1f);
            bool atMax = fighterPlayer.AtMaxCombo;

            float time = Main.GlobalTimeWrappedHourly;
            float pulse = 0.5f + 0.5f * (float)System.Math.Sin(time * 6f);

            // The chain's colour climbs with it: bone -> orange -> red-orange -> gold at the peak.
            Color chainColor =
                atMax ? Color.Lerp(Color.Gold, Color.White, 0.25f * pulse) :
                fraction >= 0.7f ? Color.OrangeRed :
                fraction >= 0.35f ? Color.Orange :
                new Color(235, 225, 200);

            // =================================================
            // POSITION (over the player, kept on screen)
            // =================================================

            Vector2 drawPosition = player.MountedCenter - Main.screenPosition;
            drawPosition.Y -= 74f;
            drawPosition = EterniaUI.ClampWorldAnchored(drawPosition, -110, -30, 220, 70);

            Texture2D pixel = TextureAssets.MagicPixel.Value;

            // =================================================
            // THE COUNT: big, lit, and it pops on every hit
            // =================================================

            float pop = popTicks / (float)PopLength;
            float scale = 1f + 0.4f * fraction + 0.45f * pop * pop;

            string countText = combo.ToString();

            Rectangle countRect =
                new Rectangle((int)drawPosition.X - 110, (int)drawPosition.Y - 26, 220, 40);

            // A glow of the chain's colour behind the number, wider while it pops.
            int spread = 2 + (int)(2 * pop);

            for (int i = 0; i < 8; i++)
            {
                float angle = MathHelper.TwoPi * i / 8f;
                Vector2 off = angle.ToRotationVector2() * spread;

                EterniaUI.DrawCenteredText(
                    spriteBatch,
                    countText,
                    new Rectangle(countRect.X + (int)off.X, countRect.Y + (int)off.Y, countRect.Width, countRect.Height),
                    chainColor * (0.28f + 0.3f * pop),
                    scale);
            }

            // The number itself flashes white on the hit and settles into its colour.
            EterniaUI.DrawCenteredText(
                spriteBatch,
                countText,
                countRect,
                Color.Lerp(chainColor, Color.White, 0.35f + 0.65f * pop),
                scale);

            // =================================================
            // TAGS: the word, the peak, a Remate that is ready
            // =================================================

            int tagY = (int)drawPosition.Y + 14;

            EterniaUI.DrawCenteredText(
                spriteBatch,
                "COMBO",
                new Rectangle((int)drawPosition.X - 110, tagY, 220, 16),
                EterniaUI.MutedText,
                0.5f);

            if (atMax)
            {
                EterniaUI.DrawPill(
                    spriteBatch,
                    new Rectangle((int)drawPosition.X + 30, tagY - 3, 44, 18),
                    "MAX",
                    chainColor,
                    0.42f);
            }

            // The Remate is the promoted Fighter's; the tag says it is ready, never which key.
            if (fighterPlayer.IsActiveFighter() && combo >= FighterSkillPlayer.MinCombo)
            {
                EterniaUI.DrawPill(
                    spriteBatch,
                    new Rectangle((int)drawPosition.X - 88, tagY - 3, 58, 18),
                    "REMATE",
                    Color.Lerp(new Color(255, 160, 60), Color.White, 0.5f * pulse),
                    0.42f);
            }

            // =================================================
            // THE WINDOW: a segmented meter that empties, and bleeds out faster
            // =================================================

            int window = System.Math.Max(1, fighterPlayer.ComboWindowNow);
            float progress = MathHelper.Clamp(fighterPlayer.ComboTimer / (float)window, 0f, 1f);

            // How hard the drain is running: 0 evenly, 1 at three times the pace.
            float heat = MathHelper.Clamp((fighterPlayer.ComboDrainRate - 1f) / 2f, 0f, 1f);
            bool holding = fighterPlayer.HoldingPeak;

            int meterX = (int)drawPosition.X - MeterWidth / 2;
            int meterY = tagY + 20;

            Rectangle plate =
                new Rectangle(meterX - 4, meterY - 3, MeterWidth + 8, MeterHeight + 6);

            EterniaUI.FillChamfered(spriteBatch, plate, EterniaUI.PanelOutline * 0.9f, 2);
            EterniaUI.FillChamfered(
                spriteBatch,
                new Rectangle(plate.X + 1, plate.Y + 1, plate.Width - 2, plate.Height - 2),
                EterniaUI.PanelBackground * 0.92f,
                2);

            // Bleeding out: the meter reddens with the drain and its lit segments flicker.
            Color meterColor = Color.Lerp(chainColor, new Color(255, 60, 40), heat);
            float flicker = heat > 0f ? 0.75f + 0.25f * (float)System.Math.Sin(time * 40f) : 1f;

            if (holding)
            {
                meterColor = Color.Lerp(Color.Gold, Color.White, 0.5f * pulse);
                flicker = 1f;
            }

            int lit = (int)System.Math.Ceiling(progress * Segments);

            for (int i = 0; i < Segments; i++)
            {
                Rectangle seg =
                    new Rectangle(meterX + i * (SegmentWidth + SegmentGap), meterY, SegmentWidth, MeterHeight);

                if (i < lit)
                {
                    spriteBatch.Draw(pixel, seg, meterColor * flicker);
                    spriteBatch.Draw(pixel, new Rectangle(seg.X, seg.Y, seg.Width, 1), Color.Lerp(meterColor, Color.White, 0.5f) * flicker);
                }
                else
                {
                    spriteBatch.Draw(pixel, seg, EterniaUI.PanelShadow * 0.8f);
                }
            }

            // A soft wash around the meter while it drains fast: the alarm.
            if (heat > 0.25f && !holding)
            {
                spriteBatch.Draw(
                    pixel,
                    new Rectangle(plate.X - 2, plate.Y - 2, plate.Width + 4, plate.Height + 4),
                    new Color(255, 60, 40) * (0.12f * heat * flicker));
            }

            EterniaUI.DrawChamferedBorder(spriteBatch, plate, meterColor * 0.55f, 2, 1);
        }
    }
}
