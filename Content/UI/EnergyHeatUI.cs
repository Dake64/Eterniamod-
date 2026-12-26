using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.UI
{
    // The Energy Gunner's gauge (D-086): a CELL OF PLASMA beside the player. The heat is what is in it
    // (THE DISCHARGE, D-051: the heat is a charge). Two notches on its side: gold where the Discharge is
    // ready (EnergyDischargeRules.ReadyPercent, 30%; Capacitor 25%), red at the RED LINE (RedLinePercent,
    // 90%; Red Zone 85% -- bright once Plantera has fallen: a Discharge past it is an OVERLOAD). Dim blue
    // below the first, cyan once it is ready, orange where it turns critical, red and arcing at the red
    // line; overheated, it steams. The words say what the next Discharge would pay. Until 2026-12-26 it was
    // ten rectangles over the head.
    public class EnergyHeatUI : ModSystem
    {
        private static Gauge.Motion motion;

        // The glass, in art pixels of the cell (GLASS in tools/gen_gauges.js).
        private const int GlassLeft = 4;
        private const int GlassTop = 6;
        private const int GlassWide = 7;
        private const int GlassTall = 18;

        private static Color shownTone = Cold;

        private static readonly Color Cold = new Color(60, 118, 150);
        private static readonly Color Charged = new Color(70, 225, 255);
        private static readonly Color Critical = new Color(255, 160, 40);
        private static readonly Color Red = new Color(255, 70, 30);

        public override void ModifyInterfaceLayers(System.Collections.Generic.List<GameInterfaceLayer> layers)
        {
            int mouseTextIndex = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text"));

            if (mouseTextIndex != -1)
            {
                layers.Insert(
                    mouseTextIndex,
                    new LegacyGameInterfaceLayer(
                        "Eternia: Energy Heat UI",
                        () => EterniaUI.GuardedDraw("Energy Heat UI", DrawUI),
                        InterfaceScaleType.UI));
            }
        }

        private bool DrawUI()
        {
            Player player = Main.LocalPlayer;

            if (!EterniaUI.ShouldDrawWorldOverlay(player))
            {
                return true;
            }

            var energyPlayer = player.GetModPlayer<EnergyShooterPlayer>();

            // ONLY ENERGY GUNNER
            if (!energyPlayer.IsActiveEnergyGunner())
            {
                return true;
            }

            SpriteBatch spriteBatch = Main.spriteBatch;
            bool redLineOpen = MechanicTier.Current() >= MechanicTier.Deepened;
            float percent = energyPlayer.HeatPercent;

            motion.Step(percent / 100f, energyPlayer.DischargeReady && !energyPlayer.Overheated);

            Color tone =
                energyPlayer.Overheated || (redLineOpen && percent >= energyPlayer.RedLine) ? Red
                : percent >= EnergyDischargeRules.CriticalPercent ? Critical
                : percent >= energyPlayer.ReadyPercent ? Charged
                : Cold;

            shownTone = Color.Lerp(shownTone, tone, 0.15f);

            Rectangle at = Gauge.Place(player, GaugeArt.Cell, 32, out bool onLeft);
            bool live = energyPlayer.DischargeReady && !energyPlayer.Overheated;

            if (live)
            {
                GaugeArt.Cell.DrawHalo(spriteBatch, at.Location, 0, shownTone * (0.3f + 0.45f * Gauge.Swell(energyPlayer.AtRedLine ? 1.8f : 0.8f)));
            }

            GaugeArt.Cell.Draw(spriteBatch, at.Location, 0, 0, Color.White);
            Pour(spriteBatch, at, motion.Shown, shownTone, live, energyPlayer.Overheated);
            GaugeArt.Cell.Draw(spriteBatch, at.Location, 1, 0, Color.White * 0.5f);

            // Where it is ready, and the red line, at their percent.
            DrawMark(spriteBatch, at, energyPlayer.ReadyPercent, Color.Gold);
            DrawMark(spriteBatch, at, energyPlayer.RedLine, redLineOpen ? Red : Red * 0.4f);

            if (energyPlayer.AtRedLine && !energyPlayer.Overheated)
            {
                Arcs(spriteBatch, at);
            }

            if (energyPlayer.Overheated)
            {
                Gauge.Motes(spriteBatch, new Rectangle(at.X + 4, at.Y - 26, at.Width - 8, 32), 9, 0.9f, new Color(215, 215, 220) * 0.7f);
            }

            // What the next Discharge would pay.
            if (energyPlayer.Overheated)
            {
                Gauge.Word(spriteBatch, at, onLeft, 1, "OVERHEAT", Red, 0.62f);
            }
            else if (energyPlayer.DischargeTicks > 0)
            {
                Gauge.Word(spriteBatch, at, onLeft, 1, "DISCHARGING", Color.White, 0.62f);
            }
            else if (energyPlayer.AtRedLine)
            {
                Gauge.Burst(spriteBatch, at, motion.SinceFull, Charged);
                Gauge.Word(spriteBatch, at, onLeft, 1, $"OVERLOAD {energyPlayer.NextDischarge}", Color.Lerp(Color.OrangeRed, Color.White, 0.35f * Gauge.Swell(1.8f)), 0.62f);
            }
            else if (energyPlayer.DischargeReady)
            {
                Gauge.Burst(spriteBatch, at, motion.SinceFull, Charged);
                Gauge.Word(spriteBatch, at, onLeft, 1, $"DISCHARGE {energyPlayer.NextDischarge}", Color.Cyan, 0.62f);
            }
            else
            {
                Gauge.Count(spriteBatch, at, onLeft, $"{(int)percent}%", "HEAT", new Color(150, 200, 220));
            }

            return true;
        }

        // The plasma: lit along its left, its surface rolling, bubbles rising in it.
        private static void Pour(SpriteBatch spriteBatch, Rectangle at, float fill, Color tone, bool live, bool overheated)
        {
            const int Pixel = GaugeArt.Pixel;

            if (fill <= 0.01f)
            {
                return;
            }

            float time = Gauge.Time * (live ? 5f : 2.5f);

            for (int x = 0; x < GlassWide; x++)
            {
                float roll = 0.7f * (float)System.Math.Sin(time + x * 0.9f) * (fill > 0.96f ? 0.3f : 1f);
                int rows = System.Math.Clamp((int)System.Math.Round(fill * GlassTall + roll), 1, GlassTall);
                float light = x == 0 ? 0.62f : x == 1 ? 1.12f : x < 4 ? 1f : x == GlassWide - 1 ? 0.55f : 0.8f;

                for (int y = 0; y < rows; y++)
                {
                    bool top = y == rows - 1;
                    bool bubble = !top && y > 0 && Gauge.Hash(x * 57 + (int)(y - Gauge.Time * (overheated ? 3f : 7f)) * 131) > 0.94f;
                    Color cell = Color.Lerp(Color.Black, tone, System.Math.Min(1f, light * (0.62f + 0.38f * y / GlassTall)));

                    if (top || bubble)
                    {
                        cell = Color.Lerp(tone, Color.White, top ? 0.6f : 0.4f);
                    }

                    Gauge.Dot(
                        spriteBatch,
                        at.X + (GlassLeft + x) * Pixel,
                        at.Y + (GlassTop + GlassTall - 1 - y) * Pixel,
                        cell with { A = 255 });
                }
            }
        }

        // A notch on the cell's side, away from its light, at a percent of the glass.
        private static void DrawMark(SpriteBatch spriteBatch, Rectangle at, float percent, Color color)
        {
            int row = GlassTop + GlassTall - (int)System.Math.Round(percent / 100f * GlassTall);

            for (int i = 0; i < 3; i++)
            {
                Gauge.Dot(spriteBatch, at.X + (GlassLeft + GlassWide + 1 + i) * GaugeArt.Pixel, at.Y + row * GaugeArt.Pixel, color);
            }

            Gauge.Dot(spriteBatch, at.X + (GlassLeft + GlassWide - 1) * GaugeArt.Pixel, at.Y + row * GaugeArt.Pixel, color * 0.6f);
        }

        // At the red line: two sparks jump off its caps, a new way three times a second.
        private static void Arcs(SpriteBatch spriteBatch, Rectangle at)
        {
            int beat = (int)(Gauge.Time * 3f);
            float fade = 1f - Gauge.Time * 3f % 1f;

            for (int arc = 0; arc < 2; arc++)
            {
                float x = arc == 0 ? at.X : at.Right;
                float y = at.Y + 6 + Gauge.Hash(beat * 7 + arc) * (at.Height - 20);

                for (int i = 0; i < 7; i++)
                {
                    Gauge.Dot(spriteBatch, x, y, Color.Lerp(Critical, Color.White, 0.6f) * fade);
                    x += (arc == 0 ? -1 : 1) * (Gauge.Hash(beat * 13 + i * 3 + arc) > 0.4f ? GaugeArt.Pixel : 0);
                    y += Gauge.Hash(beat * 5 + i * 11 + arc) > 0.5f ? GaugeArt.Pixel : -GaugeArt.Pixel;
                }
            }
        }
    }
}
