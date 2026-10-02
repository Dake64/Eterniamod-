using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI;

using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.UI
{
    // The Archer's readout over the player: CONCENTRATION in five diamonds -- the HAWK'S EYE's
    // seconds draining through them while it runs -- and above them the hunt's word: HAWK'S EYE
    // READY at a full bar with the key ready, the eye's seconds while it runs, the rest's seconds
    // when the bar is full and the key is not, and a small PREY tag while a foe is marked. The
    // prey's reticle sits on the foe itself (ArcherPreyGlobalNPC). Until 2026-10-02 it said
    // PERFECT READY: the next arrow at a full bar fired the Perfect Shot by itself.
    public class ArcherFocusUI : ModSystem
    {
        public override void ModifyInterfaceLayers(
            System.Collections.Generic.List<GameInterfaceLayer> layers)
        {
            int mouseTextIndex = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text"));

            if (mouseTextIndex != -1)
            {
                layers.Insert(
                    mouseTextIndex,
                    new LegacyGameInterfaceLayer(
                        "Eternia: Archer Focus UI",
                        () => EterniaUI.GuardedDraw("Archer Focus UI", DrawUI),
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

            var archer = player.GetModPlayer<ArcherPlayer>();

            if (!archer.IsActiveArcher())
            {
                return true;
            }

            SpriteBatch spriteBatch = Main.spriteBatch;
            Texture2D texture = TextureAssets.MagicPixel.Value;

            Vector2 drawPos = player.Top - Main.screenPosition + new Vector2(-45, -40);
            drawPos = EterniaUI.ClampWorldAnchored(drawPos, -22, -64, 114, 78);

            // The diamonds: Concentration -- or, while the Hawk's Eye runs, its seconds left.
            const int totalSegments = 5;
            float fill = archer.Eye
                ? archer.EyeTimer / (float)System.Math.Max(1, archer.EyeTicksTotal)
                : archer.Focus / ArcherPlayer.MaxFocus;
            int filledSegments = (int)System.Math.Ceiling(fill * totalSegments - 0.001f);
            float pulse = (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 5f) * 0.5f + 0.5f;

            for (int i = 0; i < totalSegments; i++)
            {
                Rectangle diamond = new Rectangle((int)drawPos.X + i * 18, (int)drawPos.Y, 14, 14);
                bool filled = i < filledSegments;

                Color color = !filled ? Color.DarkSlateGray
                    : archer.Eye ? ArcherHunt.EyeColor
                    : Color.Gold;

                // A full bar with the key ready glows.
                if (archer.EyeReady)
                {
                    color = Color.Lerp(Color.Gold, Color.White, pulse);
                }

                spriteBatch.Draw(texture, diamond, color);
                EterniaUI.DrawBorder(spriteBatch, diamond, EterniaUI.Border * 0.45f);
            }

            EterniaUI.DrawText(spriteBatch, "FOCUS", drawPos + new Vector2(8, -20), Color.White, 0.7f);

            // The hunt's word, above.
            Rectangle pill = new Rectangle((int)drawPos.X - 22, (int)drawPos.Y - 42, 134, 20);
            var skill = player.GetModPlayer<SkillPlayer>();

            if (archer.Eye)
            {
                EterniaUI.DrawPill(spriteBatch, pill, $"HAWK'S EYE {archer.EyeTimer / 60f:0.0} s", ArcherHunt.EyeColor, 0.48f);
            }
            else if (archer.EyeReady)
            {
                EterniaUI.DrawPill(spriteBatch, pill, "HAWK'S EYE READY", Color.Gold, 0.48f);
            }
            else if (archer.FocusFull && !skill.CanUseSkill())
            {
                EterniaUI.DrawPill(spriteBatch, pill, $"EYE RESTS {skill.SkillCooldown / 60f:0.0} s", new Color(170, 170, 175), 0.48f);
            }

            // A foe is marked.
            if (archer.PreyNpc != null)
            {
                EterniaUI.DrawText(spriteBatch, "PREY", drawPos + new Vector2(64, -20), ArcherHunt.HuntColor, 0.6f);
            }

            return true;
        }
    }
}
