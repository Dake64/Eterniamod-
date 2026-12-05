using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI;

namespace Eternia.Content.UI
{
    public class EnergyHeatUI : ModSystem
    {
        public override void ModifyInterfaceLayers(
            System.Collections.Generic.List<GameInterfaceLayer>
            layers)
        {
            int mouseTextIndex =
                layers.FindIndex(
                    layer =>
                    layer.Name.Equals(
                        "Vanilla: Mouse Text"
                    )
                );

            if (mouseTextIndex != -1)
            {
                layers.Insert(
                    mouseTextIndex,
                    new LegacyGameInterfaceLayer(
                        "Eternia: Energy Heat UI",
                        DrawUI,
                        InterfaceScaleType.UI
                    )
                );
            }
        }

        private bool DrawUI()
        {
            Player player = Main.LocalPlayer;

            if (!EterniaUI.ShouldDrawWorldOverlay(player))
            {
                return true;
            }

            var energyPlayer =
                player.GetModPlayer<
                    Eternia.Content.Players.EnergyShooterPlayer>();

            // =============================================
            // ONLY ENERGY GUNNER
            // =============================================

            if (!energyPlayer.IsActiveEnergyGunner())
            {
                return true;
            }

            SpriteBatch spriteBatch =
                Main.spriteBatch;

            Texture2D texture =
                TextureAssets.MagicPixel.Value;

            // =============================================
            // POSITION
            // =============================================

            Vector2 drawPos =
                player.Top
                - Main.screenPosition
                + new Vector2(-55, -40);

            drawPos =
                EterniaUI.ClampWorldAnchored(drawPos, -8, -42, 116, 60);

            // =============================================
            // SETTINGS
            // =============================================

            // THE DISCHARGE (D-051): the bar reads the heat as a charge. A gold mark where the
            // Discharge is ready (EnergyDischargeRules.ReadyPercent, 30%; Capacitor 25%), the RED
            // LINE (RedLinePercent, 90%; Red Zone 85% -- bright once Plantera has fallen: a Discharge
            // past it is an OVERLOAD), and the label says what the next Discharge would pay. The
            // marks sit exactly at their percent, between or inside the segments.
            int totalSegments = 10;

            int filledSegments =
                (int)(
                    (energyPlayer.Heat
                    / energyPlayer.MaxHeat)
                    * totalSegments
                );

            bool redLineOpen =
                Eternia.Content.Progression.MechanicTier.Current() >=
                Eternia.Content.Progression.MechanicTier.Deepened;

            float readyAt = energyPlayer.ReadyPercent;
            float redAt = energyPlayer.RedLine;

            // =============================================
            // DRAW SEGMENTS
            // =============================================

            for (int i = 0; i < totalSegments; i++)
            {
                int x =
                    (int)drawPos.X
                    + (i * 11);

                int y =
                    (int)drawPos.Y;

                Rectangle segment =
                    new Rectangle(
                        x,
                        y,
                        9,
                        14
                    );

                bool filled =
                    i < filledSegments;

                // =========================================
                // COLOR
                // =========================================

                Color color =
                    Color.DarkSlateGray;

                if (filled)
                {
                    // Dim below the Discharge, cyan once it is ready, orange where it turns
                    // critical, red at the red line.
                    float pct = (i + 0.5f) / totalSegments * 100f;

                    color =
                        pct >= redAt ? (redLineOpen ? Color.OrangeRed : Color.Orange) :
                        pct >= Eternia.Content.Progression.EnergyDischargeRules.CriticalPercent ? Color.Orange :
                        pct >= readyAt ? Color.Cyan :
                        new Color(70, 130, 150);
                }

                // =========================================
                // DRAW SEGMENT
                // =========================================

                spriteBatch.Draw(
                    texture,
                    segment,
                    color
                );

                EterniaUI.DrawBorder(
                    spriteBatch,
                    segment,
                    EterniaUI.Border * 0.45f);
            }

            // =============================================
            // MARKS (ready, the red line), at their percent
            // =============================================

            DrawMark(spriteBatch, texture, drawPos, totalSegments, readyAt, Color.Gold);
            DrawMark(spriteBatch, texture, drawPos, totalSegments, redAt, redLineOpen ? Color.Red : Color.Red * 0.35f);

            // =============================================
            // LABEL: what the next Discharge would pay
            // =============================================

            string zoneText;
            Color zoneColor;

            if (energyPlayer.Overheated)
            {
                zoneText = "OVERHEAT";
                zoneColor = Color.Red;
            }
            else if (energyPlayer.DischargeTicks > 0)
            {
                zoneText = "DISCHARGING";
                zoneColor = Color.White;
            }
            else if (energyPlayer.AtRedLine)
            {
                zoneText = $"OVERLOAD {energyPlayer.NextDischarge}";
                zoneColor = Color.OrangeRed;
            }
            else if (energyPlayer.DischargeReady)
            {
                zoneText = $"DISCHARGE {energyPlayer.NextDischarge}";
                zoneColor = Color.Cyan;
            }
            else
            {
                zoneText = $"HEAT {(int)energyPlayer.HeatPercent}%";
                zoneColor = new Color(120, 170, 190);
            }

            EterniaUI.DrawText(
                spriteBatch,
                zoneText,
                drawPos + new Vector2(0, -20),
                zoneColor,
                0.7f
            );

            return true;
        }

        // A thin upright mark at a percent of the bar (each segment is 10%, 11 px with its gap).
        private static void DrawMark(SpriteBatch spriteBatch, Texture2D texture, Vector2 drawPos, int segments, float percent, Color color)
        {
            int x = (int)(drawPos.X + percent / 100f * segments * 11f) - 1;

            spriteBatch.Draw(texture, new Rectangle(x, (int)drawPos.Y - 4, 2, 22), color);
        }
    }
}
