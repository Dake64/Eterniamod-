using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;
using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.UI
{
    // The Combo's readout. Over the player the count, big and lit in the chain's colour, that POPS on every
    // hit (owner, 2026-09-16: "mejorar lo visual de cuando sale el combo y la barra, siento que esta muy
    // simple"). Beside them, since 2026-12-26 (D-086), a FIST that heats up with the chain, from the wraps
    // to the knuckles, and round it the window as a ring of thirteen links that go out one by one -- and
    // redden and flicker as the drain accelerates (FighterPlayer.ComboDrainRate), so "stop hitting and it
    // bleeds out" is something you see. An open gate paints the fist its colour, sets it alight and puts a
    // second ring outside the first: the time it has left. Until then both were flat meters over the head.
    //
    // Any Warrior with a chain sees it (the Combo and its branch work before the promotion). The gate's
    // word is the promoted Fighter's, like the gates. No key is ever printed: players rebind, and a
    // printed key goes stale.
    public class FighterComboUI : ModSystem
    {
        // The count as it was last frame, to notice a hit; and the pop it starts (ticks left).
        private static int lastCombo;
        private static int popTicks;
        private const int PopLength = 12;

        // The rings: thirteen links, a quarter turn from the top on, clockwise.
        private const int Segments = 13;
        private const int Around = 18;
        private static readonly Vector3[] WindowRing = RingCells(27.5f, 31.5f);
        private static readonly Vector3[] GateRing = RingCells(34f, 38f);

        private static Gauge.Motion motion;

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

            Vector2 drawPosition = EterniaUI.OverPlayer(player);
            drawPosition.Y -= 74f;
            // (The box is the whole readout, gate block and its numbers included.)
            drawPosition = EterniaUI.ClampWorldAnchored(drawPosition, -110, -30, 220, 110);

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

            EterniaUI.DrawCenteredText(
                spriteBatch,
                "COMBO",
                new Rectangle((int)drawPosition.X - 110, (int)drawPosition.Y + 14, 220, 16),
                EterniaUI.MutedText,
                0.5f);

            // =================================================
            // THE FIST: it heats up with the chain
            // =================================================

            motion.Step(gateOpen ? 1f : fraction, atMax || gateOpen);

            // Clear of the count over the head; a Swordsman who punches has the drop of blood on the left,
            // and a Guardian the shield.
            Rectangle at = Gauge.Place(
                player, GaugeArt.Fist, Around + 50, out bool onLeft, Around + 10,
                player.GetModPlayer<SwordsmanPlayer>().IsActiveSwordsman()
                    || player.GetModPlayer<GuardianPlayer>().IsActiveGuardian());
            Rectangle whole = new Rectangle(at.X - Around, at.Y - Around, at.Width + Around * 2, at.Height + Around * 2);

            // A blow landed: it jolts.
            Point fist = new Point(at.X, at.Y - (pop > 0.55f ? GaugeArt.Pixel * 2 : pop > 0.2f ? GaugeArt.Pixel : 0));
            int heated = (int)System.Math.Round(motion.Shown * (GaugeArt.Fist.Tall - 2));

            if (atMax || gateOpen)
            {
                GaugeArt.Fist.DrawHalo(spriteBatch, fist, 0, chainColor * (0.45f + 0.4f * pulse));
            }

            GaugeArt.Fist.Draw(spriteBatch, fist, 0, 0, Color.White);
            GaugeArt.Fist.DrawRows(
                spriteBatch, fist, 1, 0, GaugeArt.Fist.Tall - 1 - heated, heated + 1,
                Color.Lerp(chainColor, Color.White, 0.6f * pop * pop));

            if (gateOpen)
            {
                Gauge.Motes(spriteBatch, new Rectangle(at.X, at.Y - 14, at.Width, at.Height), 10, 0.8f, FighterGates.ColorOf(gates.GateTier));
            }
            else if (atMax)
            {
                Gauge.Burst(spriteBatch, whole, motion.SinceFull, Color.Gold);
            }

            // =================================================
            // THE WINDOW: a ring that empties, and bleeds out faster
            // =================================================

            int window = System.Math.Max(1, fighterPlayer.ComboWindowNow);
            float progress = MathHelper.Clamp(fighterPlayer.ComboTimer / (float)window, 0f, 1f);

            // How hard the drain is running: 0 evenly, 1 at three times the pace.
            float heat = MathHelper.Clamp((fighterPlayer.ComboDrainRate - 1f) / 2f, 0f, 1f);

            // Bleeding out: the ring reddens with the drain and flickers.
            Color meterColor = Color.Lerp(chainColor, new Color(255, 60, 40), heat);
            float flicker = heat > 0f ? 0.8f + 0.2f * (float)System.Math.Sin(time * 16f) : 1f;

            if (fighterPlayer.HoldingPeak)
            {
                meterColor = Color.Lerp(Color.Gold, Color.White, 0.5f * pulse);
                flicker = 1f;
            }

            DrawRing(spriteBatch, WindowRing, at, progress, meterColor * flicker);

            // =================================================
            // THE WORDS: a gate that is ready, or open
            // =================================================

            if (gateOpen)
            {
                DrawGate(spriteBatch, gates, at, whole, onLeft, pulse);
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
                    resting ? new Color(190, 190, 195)
                    : Color.Lerp(gateOpen ? FighterGates.ColorOf(gates.GateTier) : new Color(255, 160, 60), Color.White, 0.5f * pulse);

                Gauge.Word(spriteBatch, whole, onLeft, gateOpen ? 31 : 1, gateTag, tagColor, 0.62f);
            }
            else if (atMax)
            {
                Gauge.Word(spriteBatch, whole, onLeft, 1, "MAX", chainColor, 0.62f);
            }
        }

        // The open gate: its name in its colour, and outside the window's ring a second one -- the time it
        // has left. The chain rebuilds inside it meanwhile.
        private static void DrawGate(SpriteBatch spriteBatch, FighterSkillPlayer gates, Rectangle at, Rectangle whole, bool onLeft, float pulse)
        {
            Color color = FighterGates.ColorOf(gates.GateTier);
            string name = FighterGates.NameOf(gates.GateTier).ToUpper();
            float progress = gates.GateDuration <= 0 ? 0f : MathHelper.Clamp(gates.GateTicksLeft / (float)gates.GateDuration, 0f, 1f);

            DrawRing(spriteBatch, GateRing, at, progress, color);

            Gauge.Word(spriteBatch, whole, onLeft, 1, name, Color.Lerp(color, Color.White, 0.4f * pulse), 0.62f);

            // The power, in numbers, under the timer: a power-up you can read is one you feel
            // (owner, 2026-09-17: "no siento que sea un verdadero powerup").
            int damage = (int)System.Math.Round(gates.GateDamageBonus * 100f);
            int speed = (int)System.Math.Round(gates.GateAttackSpeedBonus * 100f);

            Gauge.Word(
                spriteBatch, whole, onLeft, 17,
                $"+{damage}% DMG  +{speed}% SPD",
                Color.Lerp(color, Color.White, 0.35f + 0.25f * pulse),
                0.5f);
        }

        // A ring round the fist, lit up to a part of it.
        private static void DrawRing(SpriteBatch spriteBatch, Vector3[] cells, Rectangle at, float part, Color color)
        {
            int lit = (int)System.Math.Ceiling(part * Segments);
            Color dark = new Color(26, 22, 34) * 0.85f;

            foreach (Vector3 cell in cells)
            {
                Gauge.Dot(spriteBatch, at.Center.X + cell.X, at.Center.Y + cell.Y, cell.Z < lit ? color with { A = 255 } : dark);
            }
        }

        // The cells of a ring between two radii: where, and of which link; a gap between links.
        private static Vector3[] RingCells(float inner, float outer)
        {
            var cells = new System.Collections.Generic.List<Vector3>();

            for (float y = -outer; y <= outer; y += GaugeArt.Pixel)
            {
                for (float x = -outer; x <= outer; x += GaugeArt.Pixel)
                {
                    float far = (float)System.Math.Sqrt(x * x + y * y);
                    double turn = System.Math.Atan2(y, x) + MathHelper.PiOver2;
                    double link = (turn < 0 ? turn + MathHelper.TwoPi : turn) / MathHelper.TwoPi * Segments;

                    if (far >= inner && far <= outer && link % 1 > 0.16)
                    {
                        cells.Add(new Vector3(x, y, (float)System.Math.Floor(link)));
                    }
                }
            }

            return cells.ToArray();
        }
    }
}
