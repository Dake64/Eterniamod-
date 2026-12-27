using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories.Wings
{
    // The Ranger's second: they lean before the wind does.
    [AutoloadEquip(EquipType.Wings)]
    public class WindreaderWings : EterniaWings
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/Wings/WindreaderWings";

        protected override int Step => 2;
        protected override WingStats Flight => new WingStats(170, 7.5f, 1f, true, 7.5f, 1f);

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Yellow, 320);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            ClassWingPlayer wings = player.GetModPlayer<ClassWingPlayer>();
            wings.Aim = Step;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<KestrelWings>(1)
                .AddIngredient(ItemID.ShroomiteBar, 8)
                .AddIngredient(ItemID.Ectoplasm, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
