using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Hardmode: the Capacitor Bank fused into a Summoner's emblem (TechFamily, D-054, step 7) -- the
    // SUIT. What the Bank gave, a slot, and for a Tech Summoner the suit lasts 2 seconds longer.
    // Refuses the Bank.
    //
    // Until 2026-12-10 it was scrap 60% faster and the suit 4 seconds longer, loose (and, before
    // ASSEMBLE, the Power Core and the Overdrive Protocol).
    public class FusionCapacitor : SummonerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/FusionCapacitor";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Pink, 200);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var tech = player.GetModPlayer<TechSummonerPlayer>();

            // The bank's share
            tech.AccScrapGainMult *= 1.30f;
            player.GetDamage(DamageClass.Summon) += 0.05f;

            // The capacitor's own
            player.maxMinions += 1;
            tech.AccSuitBonusTicks += 120;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            TechFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<CapacitorBank>(1)
                .AddIngredient(ItemID.SummonerEmblem, 1)
                .AddIngredient<AncientBattery>(10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
