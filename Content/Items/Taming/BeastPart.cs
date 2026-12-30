using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Taming
{
    // What the Beastkeeper takes for a lesson from the eight creatures that dropped nothing of their own (D-104). It falls only
    // for a Summoner who still has to learn that creature (LessonDropCondition), and is good for nothing else: it sells for
    // little. Drawn by tools/gen_beast_parts.js.
    public abstract class BeastPart : ModItem
    {
        protected virtual int Rarity => ItemRarityID.White;
        protected virtual int SellCopper => 50;

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 3;
        }

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 24;
            Item.maxStack = 9999;
            Item.rare = Rarity;
            Item.value = Item.sellPrice(copper: SellCopper);
        }
    }
}
