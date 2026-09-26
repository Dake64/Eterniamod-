using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Hardmode: the Starwell Charm fused to a Sorcerer Emblem -- THE OVERLOAD'S half of the
    // family. The Charm's share (+10 mana, a twentieth off the cost, the well settling 15%
    // slower) and the core's own: +6% magic damage, the Arcane Overload runs a fifth longer and
    // its echo carries a tenth more. Refuses the Charm it was made from (WellFamily).
    public class OverloadCore : MageAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/OverloadCore";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.LightRed, 220);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var mage = player.GetModPlayer<InfinityMagePlayer>();

            // The Charm's share
            player.statManaMax2 += 10;
            player.manaCost -= 0.05f;
            mage.AccOverflowDecayMult *= 0.85f;

            // The core's own
            player.GetDamage(DamageClass.Magic) += 0.06f;
            mage.AccOverloadDurationMult *= 1.20f;
            mage.AccEchoDamage += 0.10f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            WellFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<StarwellCharm>(1)
                .AddIngredient(ItemID.SorcererEmblem, 1)
                .AddIngredient(ItemID.SoulofNight, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
