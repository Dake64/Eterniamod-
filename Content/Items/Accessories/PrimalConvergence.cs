using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Hardmode: the SURGE half of the element family -- the Attunement Charm bound to a Mana
    // Flower. Every switch Surge lasts 4 seconds longer (Momentum Shift's Surge: commit to an
    // element and ride the wave), with more mana to ride it on; with the Charm's share, a faster
    // swap and a tenth more charge per cast. The Elemental Prism is the other half (the flow).
    public class PrimalConvergence : MageAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/PrimalConvergence";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Yellow, 300);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var elem = player.GetModPlayer<ElementalistPlayer>();

            // The Charm's share
            player.GetDamage(DamageClass.Magic) += 0.05f;
            elem.AccSwitchCooldownCut += 10;
            elem.AccChargeGain += 0.10f;

            // The Convergence's own
            player.GetDamage(DamageClass.Magic) += 0.07f;
            player.statManaMax2 += 40;
            elem.AccSurgeBonusTicks += 240; // +4s
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            ElementFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<AttunementCharm>(1)
                .AddIngredient(ItemID.ManaFlower, 1)
                .AddIngredient(ItemID.SoulofSight, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
