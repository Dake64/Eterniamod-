using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Hardmode: the FLOW half of the element family -- the Attunement Charm cut into a prism.
    // Element switching is almost instant (25 ticks off in all), built for a mage who weaves all
    // five in a single fight; with the Charm's share, every cast charges the Ultimate a tenth
    // more. The Primal Convergence is the other half (the Surge).
    public class ElementalPrism : MageAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/ElementalPrism";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Pink, 220);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var elem = player.GetModPlayer<ElementalistPlayer>();

            // The Charm's share
            player.GetDamage(DamageClass.Magic) += 0.05f;
            elem.AccSwitchCooldownCut += 10;
            elem.AccChargeGain += 0.10f;

            // The Prism's own
            player.GetDamage(DamageClass.Magic) += 0.04f;
            elem.AccSwitchCooldownCut += 15;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            ElementFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<AttunementCharm>(1)
                .AddIngredient(ItemID.SorcererEmblem, 1)
                .AddIngredient(ItemID.SoulofLight, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
