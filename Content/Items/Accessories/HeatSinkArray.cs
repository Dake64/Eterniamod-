using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Hardmode: the Coolant Rig built out into a heat sink (ReactorFamily, D-051). What the rig gave,
    // and its own: as the heat cools, what it stored cools a quarter slower -- a pause between fights
    // costs the Discharge less -- and +6% ranged crit. Refuses the rig it was forged from.
    public class HeatSinkArray : RangerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/HeatSinkArray";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Pink, 200);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var energy = player.GetModPlayer<EnergyShooterPlayer>();

            // The rig's share
            energy.AccHeatPerShotMult *= 0.90f;
            player.GetCritChance(DamageClass.Ranged) += 4f;

            // The array's own
            energy.AccStoreKeep += 0.25f;
            player.GetCritChance(DamageClass.Ranged) += 6f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            ReactorFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<CoolantRig>(1)
                .AddIngredient(ItemID.RangerEmblem, 1)
                .AddIngredient<AncientBattery>(8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
