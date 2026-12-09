using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Pre-Hardmode. Each piece of SCRAP fills the bar 30% more (it charged the Power Core 30% faster
    // until 2026-12-09, D-054; the accessory family is reworked in the Tech Summoner's step 7).
    public class CapacitorBank : SummonerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/CapacitorBank";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Green, 60);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<TechSummonerPlayer>().AccScrapGainMult *= 1.30f;

            player.statDefense += 3;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EnergyCrystal>(8)
                .AddIngredient<DamagedCircuit>(10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
