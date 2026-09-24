using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Post-Plantera: the Pact Seal and the Blighted Heart set into ONE stone -- the whole curse
    // family on a single slot. What both gave (the Talisman counted once): a Cursed Energy more
    // a second, +14% magic damage for 30 of your maximum life, 40 worn Corruption, every cast
    // building a tenth more, the Burst a quarter harder and 20 more energy back. And what
    // neither had: the Collapse line 10 points higher -- the first piece to pull that hook.
    // Two slots become one; that is the reward. Refuses every piece it absorbs (HexFamily).
    public class Ruinstone : MageAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/Ruinstone";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Lime, 420);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var cursed = player.GetModPlayer<CursedMagePlayer>();

            // The Talisman's share, once
            cursed.AccEnergyRegen += 1;
            cursed.BaseCorruption += 15;

            // The Seal's share
            player.GetDamage(DamageClass.Magic) += 0.06f;
            cursed.BaseCorruption += 25;
            cursed.AccCorruptionGain += 0.10f;

            // The Heart's share
            player.GetDamage(DamageClass.Magic) += 0.08f;
            player.statLifeMax2 -= 30;
            cursed.AccBurstDamage += 0.25f;
            cursed.AccBurstRefund += 20;

            // The stone's own
            cursed.AccCollapseHeadroom += 10;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            HexFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<PactSeal>(1)
                .AddIngredient<BlightedHeart>(1)
                .AddIngredient(ItemID.Ectoplasm, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
