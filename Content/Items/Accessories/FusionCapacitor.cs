using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Hardmode. Scrap fills the bar 60% faster AND the suit holds 4 seconds longer -- the uptime
    // build. (The Power Core and the Overdrive Protocol until 2026-12-09, D-054.)
    public class FusionCapacitor : SummonerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/FusionCapacitor";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Pink, 200);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var tech = player.GetModPlayer<TechSummonerPlayer>();

            tech.AccScrapGainMult *= 1.60f;
            tech.AccSuitBonusTicks += 240; // +4s
        }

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
