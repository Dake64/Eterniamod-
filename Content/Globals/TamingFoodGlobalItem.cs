using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Taming;

namespace Eternia.Content.Globals
{
    // While the cursor is on your subdued creature, a meal in hand is FED to it
    // (BeastTamingPlayer.ProcessTriggers), never eaten by you or released (a bunny, a worm).
    public class TamingFoodGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation) =>
            lateInstantiation && TameFood.IsFood(entity.type);

        public override bool CanUseItem(Item item, Player player)
        {
            return player.whoAmI != Main.myPlayer ||
                TamingGlobalNPC.FindFeedTarget(player, item.type) == null;
        }
    }
}
