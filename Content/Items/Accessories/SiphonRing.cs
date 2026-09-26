using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Hardmode: the Starwell Charm set in a ring that drinks -- THE WELL'S half of the family.
    // The Charm's share (+10 mana, a twentieth off the cost, the well settling 15% slower) and
    // the ring's own: every spell overfills the well a quarter more. +10 mana more. Refuses the
    // Charm it was made from (WellFamily).
    public class SiphonRing : MageAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/SiphonRing";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.LightRed, 200);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var mage = player.GetModPlayer<InfinityMagePlayer>();

            // The Charm's share
            player.statManaMax2 += 10;
            player.manaCost -= 0.05f;
            mage.AccOverflowDecayMult *= 0.85f;

            // The ring's own
            player.statManaMax2 += 10;
            mage.AccOverflowGainMult *= 1.25f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            WellFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<StarwellCharm>(1)
                .AddIngredient(ItemID.SoulofLight, 10)
                .AddIngredient(ItemID.CrystalShard, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
