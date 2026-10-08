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
    // The Gunslinger's readout over the player (2026-10-07, the Gunslinger pass): the stage of its
    // weak points -- WEAK POINT I, II or III -- and DEAD EYE's key: READY, the called shot's seconds
    // while it waits for your trigger, or the rest's seconds, its six bullets filling back one by
    // one. The points themselves are drawn on the foes (WeakPointGlobalNPC). Until 2026-10-07 this
    // was the Gunner's MOMENTUM bar.
    public class GunslingerUI : ModSystem
    {
        public override void ModifyInterfaceLayers(System.Collections.Generic.List<GameInterfaceLayer> layers)
        {
            int mouseTextIndex = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text"));

            if (mouseTextIndex != -1)
            {
                layers.Insert(
                    mouseTextIndex,
                    new LegacyGameInterfaceLayer(
                        "Eternia: Gunslinger UI",
                        () => EterniaUI.GuardedDraw("Gunslinger UI", DrawUI),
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

            var gunslinger = player.GetModPlayer<GunslingerPlayer>();

            if (!gunslinger.IsActiveGunslinger())
            {
                return true;
            }

            SpriteBatch spriteBatch = Main.spriteBatch;
            Texture2D texture = TextureAssets.MagicPixel.Value;
            var skill = player.GetModPlayer<SkillPlayer>();
            int tier = MechanicTier.Current();

            Vector2 drawPos = player.Top - Main.screenPosition + new Vector2(-45, -40);
            drawPos = EterniaUI.ClampWorldAnchored(drawPos, -22, -64, 114, 78);

            // Six bullets: Dead Eye's key, filling back as it rests (all six lit when it is ready).
            int rest = WeakPointRules.RestFor(tier, gunslinger.AccRestCut);
            float fill = skill.CanUseSkill() ? 1f : 1f - skill.SkillCooldown / (float)System.Math.Max(1, rest);
            int lit = (int)System.Math.Floor(fill * 6f + 0.001f);
            float pulse = (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 5f) * 0.5f + 0.5f;
            Color gold = new Color(255, 205, 60);

            for (int i = 0; i < 6; i++)
            {
                Rectangle bullet = new Rectangle((int)drawPos.X + i * 15, (int)drawPos.Y, 10, 14);
                Color color = i < lit ? gold : Color.DarkSlateGray;

                if (gunslinger.CalledTimer > 0)
                {
                    color = Color.Lerp(gold, Color.White, pulse);
                }

                spriteBatch.Draw(texture, bullet, color);
                EterniaUI.DrawBorder(spriteBatch, bullet, EterniaUI.Border * 0.45f);
            }

            EterniaUI.DrawText(spriteBatch, WeakPointRules.TierName(tier), drawPos + new Vector2(4, -20), Color.White, 0.6f);

            // The key's word, above.
            Rectangle pill = new Rectangle((int)drawPos.X - 22, (int)drawPos.Y - 42, 134, 20);

            if (gunslinger.CalledTimer > 0)
            {
                EterniaUI.DrawPill(spriteBatch, pill, $"SHOT CALLED {gunslinger.CalledTimer / 60f:0.0} s", Color.White, 0.48f);
            }
            else if (skill.CanUseSkill())
            {
                EterniaUI.DrawPill(spriteBatch, pill, $"DEAD EYE READY x{WeakPointRules.CalledShotFor(tier):0.#}", gold, 0.48f);
            }
            else
            {
                EterniaUI.DrawPill(spriteBatch, pill, $"DEAD EYE {skill.SkillCooldown / 60f:0.0} s", new Color(170, 170, 175), 0.48f);
            }

            return true;
        }
    }
}
