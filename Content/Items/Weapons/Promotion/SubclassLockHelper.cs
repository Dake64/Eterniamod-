using System.Collections.Generic;
using Eternia.Content.Progression;
using Eternia.Content.Players;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Promotion
{
    public static class SubclassLockHelper
    {
        public static bool PlayerHasSubclass(
            Player player,
            string requiredSubclass)
        {
            var subclass =
                player.GetModPlayer<SubclassPlayer>();

            var soul =
                player.GetModPlayer<EterniaPlayer>();

            return soul.HasClassSoulNow &&
                ClassPromotionRules.IsPromotionForSoul(
                    soul.ActiveSoul,
                    requiredSubclass) &&
                subclass.CurrentSubclass == requiredSubclass;
        }

        // Is it theirs? If not, it says so over their head (their own client, once a second): a weapon that only does
        // nothing looks broken, and one that vanished in the air did (2026-12-25).
        public static bool Allows(Player player, string requiredSubclass)
        {
            if (string.IsNullOrEmpty(requiredSubclass) || PlayerHasSubclass(player, requiredSubclass))
            {
                return true;
            }

            if (player.whoAmI == Main.myPlayer && !Main.dedServ && Main.GameUpdateCount >= saidUntil)
            {
                saidUntil = Main.GameUpdateCount + 60;
                CombatText.NewText(player.Hitbox, Color.MediumPurple, $"Needs the {requiredSubclass}");
            }

            return false;
        }

        private static uint saidUntil;

        public static void AddTooltip(
            Mod mod,
            List<TooltipLine> tooltips,
            string requiredSubclass)
        {
            var line = new TooltipLine(
                mod,
                "RequiredSubclass",
                $"Requires promotion: {requiredSubclass}"
            )
            {
                OverrideColor = Color.MediumPurple
            };

            tooltips.Add(line);
        }
    }
}
