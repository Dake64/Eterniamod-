using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Accessories
{
    // Post-Moon Lord. The Summoner's capstone -- it drives all three Summoner mechanics at once
    // (Ferocity, Scrap and the suit, Command). The Covenant of the Host carries it (HostFamily, D-052),
    // and so do the Covenant of the Wild (PackFamily, D-053) and the Covenant of the Machine
    // (TechFamily, D-054): the Crown refuses all three.
    public class EternalCrown : SummonerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/EternalCrown";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Red, 600);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            // Beast Tamer
            var tamer = player.GetModPlayer<Players.BeastTamerPlayer>();
            tamer.AccFerocityGainMult *= 1.30f;
            tamer.AccFrenzyDamage += 0.12f;

            // Tech Summoner
            var tech = player.GetModPlayer<Players.TechSummonerPlayer>();
            tech.AccScrapGainMult *= 1.30f;
            tech.AccPlateBonus += 0.10f;

            // Advanced Summoner
            var legion = player.GetModPlayer<Players.AdvancedSummonerPlayer>();
            legion.AccCommandRateMult *= 1.30f;
            legion.AccEchoShare += 0.05f; // the echoes carry 5% more of the hit (D-052)

            player.GetDamage(DamageClass.Summon) += 0.14f;
            player.maxMinions += 2;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            HostFamily.CanEquipTogether(equippedItem, incomingItem) && PackFamily.CanEquipTogether(equippedItem, incomingItem) &&
            TechFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<SoulOfThePack>(1)
                .AddIngredient(ItemID.AvengerEmblem, 1)
                .AddIngredient(ItemID.LunarBar, 12)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
