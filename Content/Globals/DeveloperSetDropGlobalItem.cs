using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Armor.Developer;

namespace Eternia.Content.Globals
{
    // Developer sets drop the way vanilla's do: any boss Treasure Bag, 1 in 20, the whole set
    // at once. Bags only exist in Expert and Master, so that is the gate too. Not craftable.
    public class DeveloperSetDropGlobalItem : GlobalItem
    {
        public const int SetChanceDenominator = 20;

        public override void ModifyItemLoot(Item item, ItemLoot itemLoot)
        {
            if (!ItemID.Sets.BossBag[item.type])
            {
                return;
            }

            // One roll for the crown; the mantle and greaves ride on its success so the set
            // never arrives in pieces.
            IItemDropRule set = ItemDropRule.Common(ModContent.ItemType<DakesSovereignCrown>(), SetChanceDenominator);
            set.OnSuccess(ItemDropRule.Common(ModContent.ItemType<DakesSovereignMantle>()));
            set.OnSuccess(ItemDropRule.Common(ModContent.ItemType<DakesSovereignGreaves>()));
            itemLoot.Add(set);
        }
    }
}
