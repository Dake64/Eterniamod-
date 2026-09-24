using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.DamageClasses;

namespace Eternia.Content.Globals
{
    // The damage line of a weapon's tooltip ("42 melee damage") in its class's colour, the same
    // colour its numbers wear when it hits (see DamageColors). Only vanilla's own Damage line, and
    // nothing while Colored Damage Types is loaded.
    public class DamageColorGlobalItem : GlobalItem
    {
        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            if (!DamageColors.Active || item.damage <= 0)
            {
                return;
            }

            TooltipLine line = tooltips.Find(t => t.Mod == "Terraria" && t.Name == "Damage");

            if (line != null && DamageColors.TryGet(item.DamageType, out Color hit, out _))
            {
                line.OverrideColor = hit;
            }
        }
    }
}
