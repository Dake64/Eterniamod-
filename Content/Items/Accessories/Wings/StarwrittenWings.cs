using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories.Wings
{
    // The Mage's second: what was written on them shines through. Two seconds of mana.
    [AutoloadEquip(EquipType.Wings)]
    public class StarwrittenWings : EterniaWings
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/Wings/StarwrittenWings";

        protected override int Step => 2;
        protected override WingStats Flight => new WingStats(170, 7.5f, 1f);

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Yellow, 320);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            ClassWingPlayer wings = player.GetModPlayer<ClassWingPlayer>();
            wings.Drink = Step;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<VellumWings>(1)
                .AddIngredient(ItemID.FallenStar, 15)
                .AddIngredient(ItemID.Ectoplasm, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
