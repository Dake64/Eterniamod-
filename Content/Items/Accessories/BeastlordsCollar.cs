using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Hardmode: Alpha's Fang on a beastlord's collar (PackFamily, D-053, step 7) -- the BOND. What the
    // Fang gave, a slot, and for a Beast Tamer its creatures have 10% more life. Refuses the Fang.
    //
    // Until 2026-12-08 it was Ferocity 55% faster and draining half as fast, for the old bar that
    // filled on any summon hit.
    public class BeastlordsCollar : SummonerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/BeastlordsCollar";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Pink, 200);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var tamer = player.GetModPlayer<BeastTamerPlayer>();

            // The fang's share
            tamer.AccFerocityGainMult *= 1.30f;
            player.GetDamage(DamageClass.Summon) += 0.05f;

            // The collar's own
            player.maxMinions += 1;
            tamer.AccCreatureLife += 0.10f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            PackFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<AlphasFang>(1)
                .AddIngredient(ItemID.SummonerEmblem, 1)
                .AddIngredient(ItemID.SoulofNight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
