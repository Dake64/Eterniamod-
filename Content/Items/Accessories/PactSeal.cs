using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Hardmode: the LOAD half of the curse family -- the Talisman sealed to a Sorcerer Emblem.
    // 40 worn Corruption in all (your Cursed Burst starts loaded, and the weapons that scale with
    // Corruption come online immediately) and every cast builds a tenth more; +6% magic damage
    // for anyone. It was +10% and the worn Corruption only; the family's plain damage is kept low
    // because the Cursed Mage's power is the Corruption itself (a point of it is a quarter of a
    // percent of magic damage).
    public class PactSeal : MageAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/PactSeal";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Pink, 220);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var cursed = player.GetModPlayer<CursedMagePlayer>();

            // The Talisman's share
            cursed.AccEnergyRegen += 1;
            cursed.BaseCorruption += 15;

            // The Seal's own
            player.GetDamage(DamageClass.Magic) += 0.06f;
            cursed.BaseCorruption += 25;
            cursed.AccCorruptionGain += 0.10f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            HexFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<CursedTalisman>(1)
                .AddIngredient(ItemID.SorcererEmblem, 1)
                .AddIngredient(ItemID.SoulofNight, 12)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
