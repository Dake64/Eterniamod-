using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories.Wings
{
    // The Warrior's second: the iron has caught fire. A wider, harder landing.
    [AutoloadEquip(EquipType.Wings)]
    public class MeteorfallWings : EterniaWings
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/Wings/MeteorfallWings";

        protected override int Step => 2;
        protected override WingStats Flight => new WingStats(170, 7.5f, 1f);

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Yellow, 320);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            ClassWingPlayer wings = player.GetModPlayer<ClassWingPlayer>();
            wings.Slam = Step;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<IronfeatherWings>(1)
                .AddIngredient<NullsteelBar>(8)
                .AddIngredient(ItemID.Ectoplasm, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
