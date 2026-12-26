using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

using Eternia.Content.Players;

namespace Eternia.Content.UI
{
    // The Beast Tamer's gauge (D-053 step 4, D-086), on the local client only: a PAW beside the player.
    // FEROCITY fills it like blood, from the pad up; full, the claws come out and it burns: the PRIMAL FORM
    // is ready (or it still has to rest); while the form lasts it is red and runs dry with the seconds.
    //
    // THE WILD HUNT (the Beast keystone): the prey of the form fill the bar again; full as it ends, the
    // form begins again -- once. How far the hunt has come rides under the time, while it can still go on.
    //
    // Until 2026-12-26 it was the shared floating bar; until 2026-12-08 two of them, one of
    // SubclassResourceUI's under this one. The Stable has its own page (P).
    public class BeastTamerUI : ModSystem
    {
        private static Gauge.Motion motion;

        private static readonly Color FerocityColor = new Color(255, 150, 40);
        private static readonly Color FormColor = new Color(255, 90, 30);

        public override void ModifyInterfaceLayers(System.Collections.Generic.List<GameInterfaceLayer> layers)
        {
            int mouseTextIndex = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text"));

            if (mouseTextIndex != -1)
            {
                layers.Insert(
                    mouseTextIndex,
                    new LegacyGameInterfaceLayer(
                        "Eternia: Beast Tamer UI",
                        () => EterniaUI.GuardedDraw("Beast Tamer UI", DrawUI),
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

            var beast = player.GetModPlayer<BeastTamerPlayer>();

            if (!beast.IsActiveBeastTamer())
            {
                return true;
            }

            SpriteBatch spriteBatch = Main.spriteBatch;
            GaugeArt art = GaugeArt.Paw;
            var skill = player.GetModPlayer<SkillPlayer>();
            float ferocity = beast.Ferocity / BeastTamerPlayer.MaxFerocity;
            bool full = beast.Ferocity >= BeastTamerPlayer.MaxFerocity;
            bool ready = !beast.InForm && full && skill.CanUseSkill();

            motion.Step(beast.InForm ? beast.FormTimer / (float)System.Math.Max(1, beast.FormDuration) : ferocity, ready);

            Rectangle at = Gauge.Place(player, art, 32, out bool onLeft);
            int claws = ready || beast.InForm ? 1 : 0;

            // The claws have just come out: it rears.
            Point paw = at.Location;

            if (ready && motion.SinceFull < 0.4f)
            {
                paw.Y -= GaugeArt.Pixel * 2;
            }

            if (claws == 1)
            {
                Color glow = beast.InForm ? FormColor : FerocityColor;
                art.DrawHalo(spriteBatch, paw, 1, glow * (0.4f + 0.5f * Gauge.Swell(beast.InForm ? 1.8f : 0.8f)));
            }

            // Dark, and over it what is lit, from the pad up.
            int lit = (int)System.Math.Round(motion.Shown * (art.Tall - 2));
            art.Draw(spriteBatch, paw, 0, claws, Color.White);
            art.DrawRows(spriteBatch, paw, beast.InForm ? 2 : 1, claws, art.Tall - 1 - lit, lit + 1, Color.White);

            if (beast.InForm)
            {
                int left = (beast.FormTimer + 59) / 60;
                int hunt = beast.HuntMayGoOn ? (int)(beast.Ferocity * 100f / BeastTamerPlayer.MaxFerocity) : 0;

                Gauge.Motes(spriteBatch, new Rectangle(at.X, at.Y - 14, at.Width, at.Height), 10, 0.9f, FormColor);
                Gauge.Word(spriteBatch, at, onLeft, 1, $"PRIMAL FORM {left}s", FormColor, 0.62f);

                if (hunt > 0)
                {
                    Gauge.Word(spriteBatch, at, onLeft, 17, $"hunt {hunt}%", FerocityColor, 0.55f);
                }
            }
            else if (ready)
            {
                Gauge.Burst(spriteBatch, at, motion.SinceFull, FerocityColor);
                Gauge.Ready(spriteBatch, at, onLeft, "PRIMAL FORM", FerocityColor);
            }
            else if (full)
            {
                // Full, but the form is still resting.
                Gauge.Word(spriteBatch, at, onLeft, 1, $"FORM RESTS {(skill.SkillCooldown + 59) / 60}s", new Color(190, 180, 175), 0.62f);
            }
            else
            {
                Gauge.Count(spriteBatch, at, onLeft, $"{(int)(ferocity * 100f)}%", "FEROCITY", Color.Lerp(Color.White, FerocityColor, motion.Shown));
            }

            return true;
        }
    }
}
