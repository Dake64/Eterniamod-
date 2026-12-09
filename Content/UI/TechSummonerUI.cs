using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

using Eternia.Content.Players;
using Eternia.Content.Tech;

namespace Eternia.Content.UI
{
    // The Tech Summoner's bar (D-054): SCRAP as it fills; full, ASSEMBLE READY (or the rest left);
    // in the suit, its PLATES, which suit it is and the seconds left (and the Rail's charge). Until
    // 2026-12-09 it showed the Power Core, and SubclassResourceUI drew a second one on top of it.
    public class TechSummonerUI : ModSystem
    {
        private static readonly Color ScrapColor = new Color(120, 220, 255);
        private static readonly Color PlateColor = new Color(170, 200, 220);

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
                        "Eternia: Tech Summoner UI",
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

            var tech = player.GetModPlayer<TechSummonerPlayer>();

            if (!tech.IsActiveTechSummoner())
            {
                return true;
            }

            if (tech.Suited)
            {
                int left = (tech.SuitTimer + 59) / 60;
                string turrets = tech.TurretCount > 0 ? $" +{tech.TurretCount}" : "";
                string state = tech.Suit == SuitKind.Rail && tech.Charge > 0
                    ? $"{tech.Suit}{turrets} {left}s  charge {tech.Charge * 100 / AssembleRules.RailChargeTicks}%"
                    : $"{tech.Suit}{turrets} {left}s";

                EterniaUI.DrawFloatingResourceBar(
                    Main.spriteBatch, player, "PLATES",
                    tech.Plates, System.Math.Max(1, tech.MaxPlates), PlateColor,
                    ready: true, warning: state, alwaysShow: true);

                return true;
            }

            int scrap = (int)tech.Scrap;
            int max = (int)TechSummonerPlayer.MaxScrap;
            bool full = scrap >= max;
            var skill = player.GetModPlayer<SkillPlayer>();

            if (full && !skill.CanUseSkill())
            {
                // Full, but the key is still resting.
                EterniaUI.DrawFloatingResourceBar(
                    Main.spriteBatch, player, "SCRAP", scrap, max, ScrapColor,
                    ready: false, warning: $"rest {(skill.SkillCooldown + 59) / 60}s", alwaysShow: true);

                return true;
            }

            EterniaUI.DrawFloatingResourceBar(
                Main.spriteBatch, player, full ? "ASSEMBLE" : "SCRAP", scrap, max, ScrapColor,
                ready: full, warning: full ? "READY" : null, alwaysShow: true);

            return true;
        }
    }
}
