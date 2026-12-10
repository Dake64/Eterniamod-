using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Hardmode: the Capacitor Bank riveted under plates with plasma cores (TechFamily, D-054, step 7)
    // -- the PLATES. What the Bank gave, a slot, and for a Tech Summoner the suit's plates are 10%
    // thicker. Refuses the Bank.
    //
    // Until 2026-12-10 it was +10 defense, 4% damage reduction and the plates 20% thicker, loose,
    // forged with an Obsidian Shield it did not carry (and, before ASSEMBLE, the Overdrive shield).
    public class ReactivePlating : SummonerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/ReactivePlating";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Pink, 200);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var tech = player.GetModPlayer<TechSummonerPlayer>();

            // The bank's share
            tech.AccScrapGainMult *= 1.30f;
            player.GetDamage(DamageClass.Summon) += 0.05f;

            // The plating's own
            player.maxMinions += 1;
            tech.AccPlateBonus += 0.10f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            TechFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<CapacitorBank>(1)
                .AddIngredient<PlasmaCore>(6)
                .AddIngredient(ItemID.SoulofLight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
