using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Tech;

namespace Eternia.Content.Items.Accessories
{
    // After Plantera: the Fusion Capacitor and the Reactive Plating built into one core (TechFamily,
    // D-054, step 7). What both gave -- the Capacitor Bank once, the capacitor's slot and its longer
    // suit, the plating's slot and its thicker plates -- and its own: after the suit the key rests two
    // seconds less. Two slots become one. Refuses every piece it absorbs.
    public class AssemblyCore : SummonerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/AssemblyCore";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Lime, 500);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var tech = player.GetModPlayer<TechSummonerPlayer>();

            // The bank's share, once
            tech.AccScrapGainMult *= 1.30f;
            player.GetDamage(DamageClass.Summon) += 0.05f;

            // The capacitor's share
            player.maxMinions += 1;
            tech.AccSuitBonusTicks += 120;

            // The plating's share
            player.maxMinions += 1;
            tech.AccPlateBonus += 0.10f;

            // The core's own
            tech.AccRestCutTicks += AssembleRules.CoreRestCutTicks;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            TechFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<FusionCapacitor>(1)
                .AddIngredient<ReactivePlating>(1)
                .AddIngredient(ItemID.Ectoplasm, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
