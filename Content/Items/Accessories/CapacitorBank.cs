using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Pre-Hardmode: the root of the TECH family (TechFamily, D-054, step 7) -- the SCRAP. Each piece
    // fills the bar 30% more for a Tech Summoner, +5% summon damage for any Summoner. The Fusion
    // Capacitor and the Reactive Plating are both forged from it.
    //
    // Until 2026-12-10 it was the same scrap and +3 defense (and, before ASSEMBLE, the Power Core
    // charging 30% faster).
    public class CapacitorBank : SummonerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/CapacitorBank";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Green, 60);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var tech = player.GetModPlayer<TechSummonerPlayer>();

            // The bank's own
            tech.AccScrapGainMult *= 1.30f;
            player.GetDamage(DamageClass.Summon) += 0.05f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            TechFamily.CanEquipTogether(equippedItem, incomingItem);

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
