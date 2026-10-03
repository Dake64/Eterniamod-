using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Eternia.Content.Players;
using Eternia.Content.Progression;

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
            // An open gate paints everything in the gate's colour instead.
            var gates = player.GetModPlayer<FighterSkillPlayer>();
            bool gateOpen = gates.GateOpen;

            Color chainColor =
                gateOpen ? Color.Lerp(FighterGates.ColorOf(gates.GateTier), Color.White, 0.3f * pulse) :
                atMax ? Color.Lerp(Color.Gold, Color.White, 0.25f * pulse) :
                fraction >= 0.7f ? Color.OrangeRed :
                fraction >= 0.35f ? Color.Orange :
                new Color(235, 225, 200);

            // =================================================
            // POSITION (over the player, kept on screen)
            // =================================================

            Vector2 drawPosition = player.MountedCenter - Main.screenPosition;
            drawPosition.Y -= 74f;
            // (The box is the whole readout, gate block and its numbers included.)
            drawPosition = EterniaUI.ClampWorldAnchored(drawPosition, -110, -30, 220, 110);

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

            // The gate is the promoted Fighter's; the tag says a sacrifice is ready -- the first
            // gate, the NEXT one on top of the open ones, or a stoke at the world's last gate --
            // never which key. It reads at MAX Combo, whatever the cap is. While the gates rest
            // (ten seconds since 2026-10-03) it counts the rest down instead of promising a gate.
            if (fighterPlayer.IsActiveFighter() && fighterPlayer.AtMaxCombo)
            {
                var skill = player.GetModPlayer<SkillPlayer>();
                bool resting = !gateOpen && !skill.CanUseSkill();

                string gateTag =
                    resting ? $"REST {(skill.SkillCooldown + 59) / 60}s"
                    : !gateOpen ? "GATE READY"
                    : gates.GateTier < FighterGates.HighestFor(MechanicTier.Current()) ? "NEXT GATE"
                    : "BURN ON";

                Color tagColor =
                    resting ? new Color(170, 170, 175)
                    : Color.Lerp(gateOpen ? FighterGates.ColorOf(gates.GateTier) : new Color(255, 160, 60), Color.White, 0.5f * pulse);

                EterniaUI.DrawPill(
                    spriteBatch,
                    new Rectangle((int)drawPosition.X - 100, tagY - 3, 70, 18),
                    gateTag,
                    tagColor,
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

            if (gateOpen)
            {
                DrawGate(spriteBatch, gates, meterX, meterY + MeterHeight + 8, pulse);
            }
        }

        // The open gate: its name in its colour, and under it a second meter -- the time it has
        // left -- that runs down in the gate's colour. The chain rebuilds above it meanwhile.
        private static void DrawGate(SpriteBatch spriteBatch, FighterSkillPlayer gates, int meterX, int y, float pulse)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Color color = FighterGates.ColorOf(gates.GateTier);
            string name = FighterGates.NameOf(gates.GateTier).ToUpper();

            EterniaUI.DrawPill(
                spriteBatch,
                new Rectangle(meterX - 4, y, MeterWidth + 8, 18),
                name,
                Color.Lerp(color, Color.White, 0.4f * pulse),
                0.42f);

            int gateY = y + 22;
            float progress = gates.GateDuration <= 0 ? 0f : MathHelper.Clamp(gates.GateTicksLeft / (float)gates.GateDuration, 0f, 1f);
            int lit = (int)System.Math.Ceiling(progress * Segments);

            Rectangle plate = new Rectangle(meterX - 4, gateY - 3, MeterWidth + 8, MeterHeight + 6);

            EterniaUI.FillChamfered(spriteBatch, plate, EterniaUI.PanelOutline * 0.9f, 2);
            EterniaUI.FillChamfered(
                spriteBatch,
                new Rectangle(plate.X + 1, plate.Y + 1, plate.Width - 2, plate.Height - 2),
                EterniaUI.PanelBackground * 0.92f,
                2);

            for (int i = 0; i < Segments; i++)
            {
                Rectangle seg = new Rectangle(meterX + i * (SegmentWidth + SegmentGap), gateY, SegmentWidth, MeterHeight);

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

            // The power, in numbers, under the timer: a power-up you can read is one you feel
            // (owner, 2026-09-17: "no siento que sea un verdadero powerup").
            int damage = (int)System.Math.Round(gates.GateDamageBonus * 100f);
            int speed = (int)System.Math.Round(gates.GateAttackSpeedBonus * 100f);

            EterniaUI.DrawCenteredText(
                spriteBatch,
                $"+{damage}% DMG  +{speed}% SPD",
                new Rectangle(meterX - 30, plate.Bottom + 1, MeterWidth + 60, 14),
                Color.Lerp(color, Color.White, 0.35f + 0.25f * pulse),
                0.5f);
        }
    }
}
