using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Taming;

namespace Eternia.Content.Globals
{
    // A Lens, a Stinger, a bat's wing: to a Summoner who has that lesson to learn, it says who wants it and how many (D-104).
    // It goes away once learned.
    public class BeastLessonGlobalItem : GlobalItem
    {
        private static readonly Color Line = new Color(232, 190, 120);

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            if (Main.gameMenu)
            {
                return;
            }

            TameSpecies species = BeastLessons.PaidWith(item.type);
            Player player = Main.LocalPlayer;

            if (species == null || !TamingGlobalNPC.CanTame(player, species) ||
                player.GetModPlayer<BeastTamingPlayer>().Knows(species))
            {
                return;
            }

            tooltips.Add(new TooltipLine(Mod, "BeastLesson", Language.GetTextValue(
                "Mods.ETERNIA.BeastGuide.ItemLine", BeastLessons.Of(species).Count, species.DisplayName))
            {
                OverrideColor = Line
            });
        }
    }
}
