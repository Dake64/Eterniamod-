using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI;

using Eternia.Content.Players;

namespace Eternia.Content.UI
{
    // The Advanced Summoner's bar over its head (D-052): COMMAND filling while the summons fight --
    // brighter and marked x2 while they hit the foe you marked -- then, full, READY; during the
    // ASCENSION it runs down in the subclass's violet with the seconds left; after it, REST and the
    // seconds until the bar may fill again. Under it, the ARMY: the slots filled out of the cap, the
    // thing that makes the bar fill faster.
    public class AdvancedSummonerUI : ModSystem
    {
        public override void ModifyInterfaceLayers(
            System.Collections.Generic.List<GameInterfaceLayer> layers)
        {
            int mouseTextIndex =
                layers.FindIndex(
                    layer => layer.Name.Equals("Vanilla: Mouse Text"));

            if (mouseTextIndex != -1)
            {
                layers.Insert(
                    mouseTextIndex,
                    new LegacyGameInterfaceLayer(
                        "Eternia: Advanced Summoner UI",
                        DrawUI,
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

            var summoner = player.GetModPlayer<AdvancedSummonerPlayer>();

            if (!summoner.IsActiveAdvancedSummoner())
            {
                return true;
            }

            SpriteBatch spriteBatch = Main.spriteBatch;
            Texture2D texture = TextureAssets.MagicPixel.Value;

            Vector2 drawPos =
                player.Top - Main.screenPosition + new Vector2(-60, -40);

            drawPos = EterniaUI.ClampWorldAnchored(drawPos, -2, -44, 124, 68);

            int rest = player.GetModPlayer<SkillPlayer>().SkillCooldown;
            bool ascended = summoner.Ascended;
            bool resting = !ascended && rest > 0;
            float percent = summoner.Command / AdvancedSummonerPlayer.MaxCommand;
            bool ready = !ascended && !resting && percent >= 1f;

            Rectangle backRect = new Rectangle((int)drawPos.X, (int)drawPos.Y, 120, 12);
            spriteBatch.Draw(texture, backRect, EterniaUI.PanelSurface * 0.86f);

            float fill;
            Color fillColor;
            string title;
            Color titleColor = Color.White;

            if (ascended)
            {
                fill = summoner.AscensionDuration <= 0 ? 0f : summoner.AscensionTicks / (float)summoner.AscensionDuration;
                float pulse = 0.85f + 0.15f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 8f);
                fillColor = AdvancedSummonerPlayer.AscensionColor * pulse;
                title = $"ASCENSION {summoner.AscensionTicks / 60f:0.0}s";
                titleColor = AdvancedSummonerPlayer.AscensionColor;
            }
            else if (resting)
            {
                // Empty, or a quarter with ETERNAL HOST; Fading Glory still burns for a moment.
                fill = percent;
                fillColor = Color.Gray;
                title = $"REST {rest / 60f:0.0}s" + (summoner.GloryTicks > 0 ? "  GLORY" : "");
                titleColor = Color.LightGray;
            }
            else
            {
                fill = percent;
                fillColor = ready ? new Color(225, 180, 255) : summoner.OnMarked ? new Color(170, 120, 240) : Color.SlateBlue;

                var keys = EterniaKeybinds.SkillKey?.GetAssignedKeys();
                bool unbound = keys == null || keys.Count == 0;

                title = ready
                    ? (unbound ? "COMMAND - READY (SET KEY)" : "COMMAND - READY")
                    : $"COMMAND {(int)(percent * 100f)}%" + (summoner.Fighting && summoner.OnMarked ? "  x" + summoner.MarkedMult.ToString("0.#") : "");
                titleColor = ready ? new Color(225, 180, 255) : Color.White;
            }

            Rectangle fillRect = new Rectangle((int)drawPos.X, (int)drawPos.Y, (int)(120 * MathHelper.Clamp(fill, 0f, 1f)), 12);
            spriteBatch.Draw(texture, fillRect, fillColor);

            EterniaUI.DrawBorder(spriteBatch, backRect, ready ? new Color(225, 180, 255) : Color.Silver * 0.55f);

            EterniaUI.DrawText(spriteBatch, title, drawPos + new Vector2(8, -20), titleColor, 0.7f);

            // The ARMY: how many slots are filled out of the cap -- a fuller army fills Command faster.
            int cap = player.maxMinions <= 0 ? 1 : player.maxMinions;

            EterniaUI.DrawText(
                spriteBatch,
                $"ARMY {player.slotsMinions:0.#}/{cap}",
                drawPos + new Vector2(8, 16),
                Color.MediumPurple,
                0.62f);

            return true;
        }
    }
}
