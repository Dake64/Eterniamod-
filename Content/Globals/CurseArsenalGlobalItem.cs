using System.Collections.Generic;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Globals
{
    // Only curse spells draw on Cursed Energy (CurseArsenal, 2026-09-30). For a Soul whose mana Dark
    // Ritual turned, every other magic weapon stays quiet and its tooltip says why; the vanilla curse
    // spells say they run on it, and price themselves in it. The mod's curse weapons print their own
    // price (CurseWeapon, the Cursed Apprentice Tome). Nothing changes for any other Soul.
    public class CurseArsenalGlobalItem : GlobalItem
    {
        public const string CurseText = "CURSE - it runs on your Cursed Energy";
        public const string BarredText = "Your mana is Cursed Energy: only curse spells draw on it";

        public override bool CanUseItem(Item item, Player player) =>
            !CurseArsenal.IsBarredFor(player, item);

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            Player player = Main.LocalPlayer;

            if (player == null || !player.active || item.damage <= 0 || item.ModItem is ICurseWeapon
                || !item.DamageType.CountsAsClass(DamageClass.Magic)
                || !player.GetModPlayer<CursedMagePlayer>().EnergyUnlocked)
            {
                return;
            }

            if (CurseArsenal.VanillaCurses.Contains(item.type))
            {
                TooltipLine mana = tooltips.Find(t => t.Mod == "Terraria" && t.Name == "UseMana");

                if (mana != null)
                {
                    mana.Text = $"Uses {player.GetManaCost(item)} Cursed Energy";
                }

                tooltips.Add(new TooltipLine(Mod, "EterniaCurseSpell", CurseText) { OverrideColor = CurseWeapon.CurseCostColor });
            }
            else
            {
                tooltips.Add(new TooltipLine(Mod, "EterniaCurseBarred", BarredText) { OverrideColor = CurseWeapon.CurseLockedColor });
            }
        }
    }
}
