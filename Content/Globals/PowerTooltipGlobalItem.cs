using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Globals
{
    // Shows what the Power stat adds, on every weapon. The stat works -- it is generic damage,
    // and the tooltip's damage number already includes it -- but at 0.25% a point it moves an
    // early sword by a fraction the rounded number swallows, and the owner (42 Power, an
    // 11-damage blade) could not tell it did anything. So the line says it out loud:
    // "+10.5% damage from Power (42 pts)", right under the damage.
    public class PowerTooltipGlobalItem : GlobalItem
    {
        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            if (item.damage <= 0 || item.accessory)
            {
                return;
            }

            Player player = Main.LocalPlayer;

            if (player == null || !player.active)
            {
                return;
            }

            var stats = player.GetModPlayer<EterniaStatsPlayer>();

            if (stats.Power <= 0)
            {
                return;
            }

            float bonus = stats.Power * EterniaStatsPlayer.PowerDamagePerPoint * 100f;

            var line = new TooltipLine(
                Mod,
                "EterniaPower",
                $"+{bonus:0.##}% damage from Power ({stats.Power} pts)")
            {
                OverrideColor = new Color(255, 165, 60)
            };

            // Right under the damage line, where the eye already is.
            int at = tooltips.FindIndex(t => t.Mod == "Terraria" && t.Name == "Damage");
            tooltips.Insert(at >= 0 ? at + 1 : tooltips.Count, line);
        }
    }
}
