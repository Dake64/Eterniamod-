using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Post-Plantera: the Heat Sink Array and the Refractory Plating wound into ONE arc condenser --
    // the whole reactor family on a single slot (ReactorFamily, D-051). What both gave (the rig
    // counted once): shots heat 10% less, +10% ranged crit, the stored damage cooling a quarter
    // slower, an overheat burning half, +6 defense. And what neither had: the Discharge pays 15%
    // more. Two slots become one; that is the reward. Refuses every piece it absorbs.
    public class ArcCondenser : RangerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/ArcCondenser";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Lime, 420);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var energy = player.GetModPlayer<EnergyShooterPlayer>();

            // The rig's share, once
            energy.AccHeatPerShotMult *= 0.90f;
            player.GetCritChance(DamageClass.Ranged) += 4f;

            // The array's share
            energy.AccStoreKeep += 0.25f;
            player.GetCritChance(DamageClass.Ranged) += 6f;

            // The plating's share
            energy.AccBurnMult *= 0.5f;
            player.statDefense += 6;

            // The condenser's own
            energy.AccDischargePower += 0.15f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            ReactorFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<HeatSinkArray>(1)
                .AddIngredient<RefractoryPlating>(1)
                .AddIngredient(ItemID.ShroomiteBar, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
