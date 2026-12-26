using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.UI
{
    // The Archer's gauge (D-086): a hawk's EYE beside the player. CONCENTRATION opens it, lid by lid; full
    // with the key ready it is wide open, gold, and blinks; while the HAWK'S EYE runs it burns, slit-eyed,
    // and closes as its seconds go; full while the key rests, half shut. PREY over it while a foe is
    // marked (the prey's reticle sits on the foe itself, ArcherPreyGlobalNPC). Until 2026-12-26 it was five
    // squares in a row; until 2026-10-02 it said PERFECT READY: the next arrow at a full bar fired the
    // Perfect Shot by itself.
    public class ArcherFocusUI : ModSystem
    {
        private static Gauge.Motion motion;

        public override void ModifyInterfaceLayers(System.Collections.Generic.List<GameInterfaceLayer> layers)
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
            var skill = player.GetModPlayer<SkillPlayer>();
            bool resting = !archer.Eye && archer.FocusFull && !skill.CanUseSkill();

            motion.Step(
                archer.Eye ? archer.EyeTimer / (float)System.Math.Max(1, archer.EyeTicksTotal) : archer.Focus / ArcherPlayer.MaxFocus,
                archer.EyeReady);

            Rectangle at = Gauge.Place(player, GaugeArt.HawkEye, 32, out bool onLeft);

            // How far the lids are up, 0 to 6.
            int open = archer.Eye ? 1 + (int)System.Math.Round(motion.Shown * 5f)
                : resting ? 2
                : (int)(motion.Shown * 6f + 0.01f);

            // Wide open and waiting, it blinks.
            if (archer.EyeReady)
            {
                float blink = Gauge.Time % 3.4f;
                open = blink < 0.05f || (blink > 0.13f && blink < 0.18f) ? 3 : blink < 0.13f ? 1 : 6;
            }

            int look = archer.Eye ? 2 : archer.EyeReady ? 1 : 0;

            if (look > 0)
            {
                Color glow = archer.Eye ? ArcherHunt.EyeColor : Color.Gold;
                GaugeArt.HawkEye.DrawHalo(spriteBatch, at.Location, 0, glow * (0.35f + 0.5f * Gauge.Swell(archer.Eye ? 1.6f : 0.8f)));
            }

            GaugeArt.HawkEye.Draw(spriteBatch, at.Location, open, look, Color.White);

            if (archer.Eye)
            {
                Gauge.Motes(spriteBatch, new Rectangle(at.X + 6, at.Y - 16, at.Width - 12, 26), 6, 1.1f, ArcherHunt.EyeColor);
                Gauge.Word(spriteBatch, at, onLeft, 1, $"HAWK'S EYE {archer.EyeTimer / 60f:0.0} s", ArcherHunt.EyeColor, 0.62f);
            }
            else if (archer.EyeReady)
            {
                Gauge.Burst(spriteBatch, at, motion.SinceFull, Color.Gold);
                Gauge.Ready(spriteBatch, at, onLeft, "HAWK'S EYE READY", Color.Gold);
            }
            else if (resting)
            {
                Gauge.Word(spriteBatch, at, onLeft, 1, $"EYE RESTS {skill.SkillCooldown / 60f:0.0} s", new Color(170, 170, 175), 0.62f);
            }
            else
            {
                Gauge.Count(spriteBatch, at, onLeft, $"{(int)(archer.Focus * 100f / ArcherPlayer.MaxFocus)}%", "FOCUS", Color.Lerp(Color.White, Color.Gold, motion.Shown));
            }

            // A foe is marked.
            if (archer.PreyNpc != null)
            {
                Gauge.Word(spriteBatch, at, onLeft, -at.Height - 15, "PREY", ArcherHunt.HuntColor, 0.6f);
            }

            return true;
        }
    }
}
