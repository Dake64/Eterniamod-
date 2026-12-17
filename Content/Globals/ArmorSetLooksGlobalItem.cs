using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Systems;

namespace Eternia.Content.Globals
{
    // Hands the game our armour sets as VANITY sets, so their full-set look (ArmorSetLooks) plays
    // when the three pieces show on the body -- worn, or in the social slots -- the way vanilla's
    // set effects do. Nothing here touches stats: the set bonuses stay in each <Set>Set.cs.
    public class ArmorSetLooksGlobalItem : GlobalItem
    {
        public override string IsVanitySet(int head, int body, int legs) =>
            ArmorSetLooks.Find(head, body, legs)?.Name ?? "";

        public override void UpdateVanitySet(Player player, string set)
        {
            if (Main.dedServ || player.dead || player.invis)
            {
                return;
            }

            ArmorSetLook look = ArmorSetLooks.Named(set);

            if (look != null)
            {
                ArmorSetFx.Play(player, look);
            }
        }
    }
}
