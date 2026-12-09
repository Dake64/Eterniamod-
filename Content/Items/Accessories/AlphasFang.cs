using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Pre-Hardmode: the root of the PACK family (PackFamily, D-053, step 7) -- the BLOOD. Ferocity
    // fills 30% faster for a Beast Tamer, +5% summon damage for any Summoner. The Beastlord's Collar
    // and the Primal Totem are both forged from it.
    public class AlphasFang : SummonerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/AlphasFang";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Green, 60);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var tamer = player.GetModPlayer<BeastTamerPlayer>();

            // The fang's own
            tamer.AccFerocityGainMult *= 1.30f;
            player.GetDamage(DamageClass.Summon) += 0.05f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            PackFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Leather, 10)
                .AddIngredient(ItemID.Stinger, 6)
                .AddIngredient(ItemID.Vine, 3)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
