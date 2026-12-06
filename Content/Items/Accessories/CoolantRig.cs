using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Pre-Hardmode, the root of the reactor family (ReactorFamily, D-051): energy shots heat 10%
    // less, so more of them -- and more stored damage -- fit before the red. The Discharge only opens
    // at the Wall, so the rig also gives a plain +4% ranged crit, to be worth a slot before it.
    public class CoolantRig : RangerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/CoolantRig";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Green, 60);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var energy = player.GetModPlayer<EnergyShooterPlayer>();

            // The rig's own
            energy.AccHeatPerShotMult *= 0.90f;
            player.GetCritChance(DamageClass.Ranged) += 4f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            ReactorFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EnergeticFragment>(12)
                .AddIngredient<DamagedCircuit>(8)
                .AddIngredient(ItemID.Shackle, 1)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
