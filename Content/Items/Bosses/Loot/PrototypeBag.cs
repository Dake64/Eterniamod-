using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.NPCs.Bosses;

namespace Eternia.Content.Items.Bosses.Loot
{
    // A Prototype's TREASURE BAG (2026-12-11, D-059): what the boss drops in Expert and Master,
    // one per player, the way vanilla's bosses do. It holds the boss's own spoils -- the very
    // rules it drops loose outside Expert (PrototypeBoss.Spoils) -- its mask at the same odds,
    // and the coins the kill is worth (ExampleMod's MinionBossBag). BossBag makes it shine on the
    // ground and lets the developer sets roll in it (vanilla's, and Eternia's own:
    // DeveloperSetDropGlobalItem); a pre-Hardmode bag rolls vanilla's only on the special seeds.
    public abstract class PrototypeBag<TBoss> : ModItem where TBoss : PrototypeBoss
    {
        protected abstract bool PreHardmode { get; }

        public override void SetStaticDefaults()
        {
            ItemID.Sets.BossBag[Type] = true;
            ItemID.Sets.PreHardmodeLikeBossBag[Type] = PreHardmode;
            Item.ResearchUnlockCount = 3;
        }

        public override void SetDefaults()
        {
            Item.maxStack = Item.CommonMaxStack;
            Item.consumable = true;
            Item.width = 32;
            Item.height = 32;
            Item.rare = ItemRarityID.Purple;
            Item.expert = true;
        }

        public override bool CanRightClick() => true;

        public override void ModifyItemLoot(ItemLoot itemLoot)
        {
            TBoss boss = ModContent.GetInstance<TBoss>();
            itemLoot.Add(ItemDropRule.NotScalingWithLuck(boss.MaskType, PrototypeBoss.MaskChance));
            foreach (IItemDropRule rule in boss.Spoils())
            {
                itemLoot.Add(rule);
            }

            itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(ModContent.NPCType<TBoss>()));
        }
    }
}
