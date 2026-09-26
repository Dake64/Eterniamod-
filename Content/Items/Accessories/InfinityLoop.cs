using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Post-Plantera: the Siphon Ring and the Overload Core closed into ONE loop -- the whole
    // well family on a single slot. What both gave (the Charm counted once): +20 mana, a
    // twentieth off the cost, the well settling 15% slower and filling a quarter faster, +6%
    // magic damage, the Overload a fifth longer and its echo a tenth stronger. And what neither
    // had: a sixth more of the well survives the Overload -- the first piece to pull that hook.
    // Two slots become one; that is the reward. Refuses every piece it absorbs (WellFamily).
    public class InfinityLoop : MageAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/InfinityLoop";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Lime, 420);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var mage = player.GetModPlayer<InfinityMagePlayer>();

            // The Charm's share, once
            player.statManaMax2 += 10;
            player.manaCost -= 0.05f;
            mage.AccOverflowDecayMult *= 0.85f;

            // The Ring's share
            player.statManaMax2 += 10;
            mage.AccOverflowGainMult *= 1.25f;

            // The Core's share
            player.GetDamage(DamageClass.Magic) += 0.06f;
            mage.AccOverloadDurationMult *= 1.20f;
            mage.AccEchoDamage += 0.10f;

            // The loop's own
            mage.AccOverloadKeep += 0.15f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            WellFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<SiphonRing>(1)
                .AddIngredient<OverloadCore>(1)
                .AddIngredient(ItemID.Ectoplasm, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
