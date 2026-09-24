using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Post-Plantera: the Elemental Prism and the Primal Convergence set into ONE crystal -- the
    // whole element family on a single slot. What both gave (the Charm counted once): +16% magic
    // damage and 40 mana, the swap almost instant, every Surge 4 seconds longer, every cast
    // charging the Ultimate a tenth more. And what neither had: the Ultimate reaches a fifth
    // further -- the first piece to pull that hook. Two slots become one; that is the reward.
    // Refuses every piece it absorbs (ElementFamily).
    public class ElementalNexus : MageAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/ElementalNexus";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Lime, 420);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var elem = player.GetModPlayer<ElementalistPlayer>();

            // The Charm's share, once
            player.GetDamage(DamageClass.Magic) += 0.05f;
            elem.AccSwitchCooldownCut += 10;
            elem.AccChargeGain += 0.10f;

            // The Prism's share
            player.GetDamage(DamageClass.Magic) += 0.04f;
            elem.AccSwitchCooldownCut += 15;

            // The Convergence's share
            player.GetDamage(DamageClass.Magic) += 0.07f;
            player.statManaMax2 += 40;
            elem.AccSurgeBonusTicks += 240;

            // The crystal's own
            elem.AccUltimateRadius += 0.20f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            ElementFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<ElementalPrism>(1)
                .AddIngredient<PrimalConvergence>(1)
                .AddIngredient(ItemID.Ectoplasm, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
