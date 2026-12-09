using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Taming;

namespace Eternia.Content.Items.Accessories
{
    // After Plantera: the Beastlord's Collar and the Primal Totem worn as one mantle (PackFamily,
    // D-053, step 7). What both gave -- Alpha's Fang once, the collar's slot and its creatures' life,
    // the totem's slot and its harder form -- and its own: after the PRIMAL FORM the key rests two
    // seconds less. Two slots become one. Refuses every piece it absorbs.
    public class WildheartMantle : SummonerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/WildheartMantle";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Lime, 500);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var tamer = player.GetModPlayer<BeastTamerPlayer>();

            // The fang's share, once
            tamer.AccFerocityGainMult *= 1.30f;
            player.GetDamage(DamageClass.Summon) += 0.05f;

            // The collar's share
            player.maxMinions += 1;
            tamer.AccCreatureLife += 0.10f;

            // The totem's share
            player.maxMinions += 1;
            tamer.AccFrenzyDamage += 0.10f;

            // The mantle's own
            tamer.AccRestCutTicks += PrimalFormRules.MantleRestCutTicks;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            PackFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<BeastlordsCollar>(1)
                .AddIngredient<PrimalTotem>(1)
                .AddIngredient(ItemID.Ectoplasm, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
