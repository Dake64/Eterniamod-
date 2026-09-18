using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Post-Plantera: the Aegis Core and the Resonating Ward set into ONE stone -- the whole
    // shield family on a single slot. +30% aura damage, the aura pulsing 30% faster and 25%
    // wider, +13 defense (8 + 5), and what neither part had: Guard builds 15% faster, the
    // first accessory to pull that hook. Two slots become one; that is the reward.
    // Refuses every piece it absorbs (ShieldFamily).
    public class Wardstone : WarriorAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/Wardstone";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Lime, 420);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var guardian = player.GetModPlayer<GuardianPlayer>();

            // The Core's share
            guardian.AccAuraDamage += 0.30f;

            // The Ward's share
            guardian.AccAuraPulseMult *= 0.70f;
            guardian.AccAuraRadius += 0.25f;

            player.statDefense += 13;

            // The stone's own
            guardian.AccGuardGainMult *= 1.15f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            ShieldFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<AegisCore>(1)
                .AddIngredient<ResonatingWard>(1)
                .AddIngredient(ItemID.ChlorophyteBar, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
