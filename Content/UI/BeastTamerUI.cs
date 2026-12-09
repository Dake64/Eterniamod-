using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

using Eternia.Content.Players;

namespace Eternia.Content.UI
{
    // The Beast Tamer's bar over the player (D-053 step 4), on the local client only: FEROCITY as
    // it fills with blood; PRIMAL FORM, pulsing, when it is full and the Class Skill key will turn
    // your creature (or the time the form still has to rest); and while the form lasts, how much of
    // it is left, in seconds. It is the shared floating gauge (EterniaUI.DrawFloatingResourceBar),
    // which never prints the key -- players rebind it.
    //
    // Until 2026-12-08 this drew a second Ferocity bar, plus "STABLE n", over the generic one
    // SubclassResourceUI drew for the Beast Tamer: two bars on top of each other. The Beast Tamer
    // is drawn here alone now (as the Infinity Mage is in InfinityOverflowUI), and the Stable has
    // its own page (P).
    public class BeastTamerUI : ModSystem
    {
        private static readonly Color FerocityColor = new Color(255, 150, 40);
        private static readonly Color FormColor = new Color(255, 90, 30);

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
                        "Eternia: Beast Tamer UI",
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

            var beast = player.GetModPlayer<BeastTamerPlayer>();

            if (!beast.IsActiveBeastTamer())
            {
                return true;
            }

            if (beast.InForm)
            {
                int left = (beast.FormTimer + 59) / 60;

                // THE WILD HUNT (the Beast keystone): the prey of the form fill the bar again; full as
                // it ends, the form begins again -- once. How far the hunt has come rides beside the
                // time, while it can still go on.
                int hunt = beast.HuntMayGoOn ? (int)(beast.Ferocity * 100f / BeastTamerPlayer.MaxFerocity) : 0;
                string warning = hunt > 0 ? $"{left}s  hunt {hunt}%" : $"{left}s";

                EterniaUI.DrawFloatingResourceBar(
                    Main.spriteBatch, player, "PRIMAL FORM",
                    beast.FormTimer, System.Math.Max(1, beast.FormDuration), FormColor,
                    ready: true, warning: warning, alwaysShow: true);

                return true;
            }

            int ferocity = (int)beast.Ferocity;
            int max = (int)BeastTamerPlayer.MaxFerocity;
            bool full = ferocity >= max;
            var skill = player.GetModPlayer<SkillPlayer>();

            if (full && !skill.CanUseSkill())
            {
                // Full, but the form is still resting.
                EterniaUI.DrawFloatingResourceBar(
                    Main.spriteBatch, player, "FEROCITY", ferocity, max, FerocityColor,
                    ready: false, warning: $"rest {(skill.SkillCooldown + 59) / 60}s", alwaysShow: true);

                return true;
            }

            EterniaUI.DrawFloatingResourceBar(
                Main.spriteBatch, player, full ? "PRIMAL FORM" : "FEROCITY", ferocity, max, FerocityColor,
                ready: full, warning: full ? "READY" : null, alwaysShow: true);

            return true;
        }
    }
}
