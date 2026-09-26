using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Globals
{
    // What a magic weapon is to an Infinity Mage, said on its tooltip. The well is the ARSENAL's
    // (InfinityOverflow.IsArsenal): the Infinity weapons, vanilla's (the owner, 2026-09-26: "haz
    // que tambien las armas que ya existen del vanilla sean parte del mago infinito") and any magic
    // weapon that is not another subclass's. The Infinity weapons print their own line
    // (InfinityWeapon, the Infinity Tome); every other magic weapon tells an Infinity Mage -- and
    // only an Infinity Mage -- whether its casts fill the well.
    public class InfinityArsenalGlobalItem : GlobalItem
    {
        public const string FillsText = "INFINITY - its casts fill your well and carry its power";
        public const string ForeignText = "Another subclass's weapon: it does not fill your well";

        public static readonly Color ForeignColor = new Color(175, 150, 165);

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            if (item.damage <= 0 || !item.DamageType.CountsAsClass(DamageClass.Magic)
                || item.ModItem is Eternia.Content.Items.Weapons.Magic.InfinityWeapon
                || item.ModItem is Eternia.Content.Items.Weapons.Promotion.InfinityTome)
            {
                return;
            }

            Player player = Main.LocalPlayer;

            if (player == null || !player.active || !player.GetModPlayer<InfinityMagePlayer>().IsActiveInfinityMage())
            {
                return;
            }

            if (InfinityOverflow.IsOtherSubclassWeapon(item))
            {
                tooltips.Add(new TooltipLine(Mod, "EterniaInfinityForeign", ForeignText)
                {
                    OverrideColor = ForeignColor
                });
            }
            else if (item.mana > 0)
            {
                tooltips.Add(new TooltipLine(Mod, "EterniaInfinityArsenal", FillsText)
                {
                    OverrideColor = InfinityOverflow.OverflowColor
                });
            }
        }
    }
}
