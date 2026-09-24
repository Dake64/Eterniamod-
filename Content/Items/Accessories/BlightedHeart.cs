using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Hardmode: the BURST half of the curse family, the reckless pact -- the Talisman fused to a
    // Philosopher's Stone. It eats 30 of your maximum life for +8% magic damage, and once you are
    // a Cursed Mage your Burst hits a quarter harder and hands back 20 more energy. The Cursed
    // Mage is a risk/reward class; this is the accessory that says so out loud. (It was +70 worn
    // Corruption and +15% for 40 life: with a curse outfit that alone sat past the Collapse line,
    // before worn Corruption was capped at half the scale -- the LOAD is the Pact Seal's half.)
    public class BlightedHeart : MageAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/BlightedHeart";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Yellow, 320);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var cursed = player.GetModPlayer<CursedMagePlayer>();

            // The Talisman's share
            cursed.AccEnergyRegen += 1;
            cursed.BaseCorruption += 15;

            // The Heart's own
            player.GetDamage(DamageClass.Magic) += 0.08f;
            player.statLifeMax2 -= 30;
            cursed.AccBurstDamage += 0.25f;
            cursed.AccBurstRefund += 20;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            HexFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<CursedTalisman>(1)
                .AddIngredient(ItemID.PhilosophersStone, 1)
                .AddIngredient(ItemID.SoulofFright, 12)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
