using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories.Wings
{
    // The Warrior's first wings: blades of iron laid like feathers. Down held is a dive, and the ground breaks under it.
    [AutoloadEquip(EquipType.Wings)]
    public class IronfeatherWings : EterniaWings
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/Wings/IronfeatherWings";

        protected override int Step => 1;
        protected override WingStats Flight => new WingStats(100, 6.25f, 1f);

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Pink, 160);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            ClassWingPlayer wings = player.GetModPlayer<ClassWingPlayer>();
            wings.Slam = Step;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.SoulofFlight, 20)
                .AddIngredient(ItemID.Feather, 10)
                .AddIngredient<WraithiteBar>(10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
