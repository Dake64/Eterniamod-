using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Tech;

namespace Eternia.Content.Items.Accessories
{
    // Post-Moon Lord: the Assembly Core and the Eternal Crown bound into ONE covenant -- the whole tech
    // family, and the Summoner capstone with it, on a single slot (TechFamily, D-054, step 7).
    // Everything the Core gave (the Bank once, +2 minions, a longer suit, thicker plates, a shorter
    // rest), everything the Crown gives (+14% summon damage, +2 minions, the scrap and the plates, and
    // its gifts to the other Summoners -- the Beast Tamer's Ferocity and form, the Advanced Summoner's
    // Command and echoes -- so it stays a capstone whichever subclass you took), and the covenant's
    // own: the suit's weapon and its turrets hit 10% harder. Two slots become one. Refuses every piece
    // it absorbs, and the Covenants of the Host and the Wild (all three carry the Crown).
    public class MachineCovenant : SummonerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/MachineCovenant";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Purple, 900);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var tech = player.GetModPlayer<TechSummonerPlayer>();

            // The core's share (the bank once, the capacitor's, the plating's, the core's own)
            tech.AccScrapGainMult *= 1.30f;
            player.GetDamage(DamageClass.Summon) += 0.05f;
            player.maxMinions += 2;
            tech.AccSuitBonusTicks += 120;
            tech.AccPlateBonus += 0.10f;
            tech.AccRestCutTicks += AssembleRules.CoreRestCutTicks;

            // The crown's share: the Beast Tamer and the Advanced Summoner...
            var tamer = player.GetModPlayer<BeastTamerPlayer>();
            tamer.AccFerocityGainMult *= 1.30f;
            tamer.AccFrenzyDamage += 0.12f;

            var host = player.GetModPlayer<AdvancedSummonerPlayer>();
            host.AccCommandRateMult *= 1.30f;
            host.AccEchoShare += 0.05f;

            // ...the Tech Summoner, and every Summoner
            tech.AccScrapGainMult *= 1.30f;
            tech.AccPlateBonus += 0.10f;
            player.GetDamage(DamageClass.Summon) += 0.14f;
            player.maxMinions += 2;

            // The covenant's own
            tech.AccSuitDamage += 0.10f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            TechFamily.CanEquipTogether(equippedItem, incomingItem) &&
            HostFamily.CanEquipTogether(equippedItem, incomingItem) &&
            PackFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<AssemblyCore>(1)
                .AddIngredient<EternalCrown>(1)
                .AddIngredient(ItemID.LunarBar, 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
