using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories.Wings
{
    // The Ranger's first wings: the bird that hangs in the wind. Down held in flight hovers, and a shot from the air is truer.
    [AutoloadEquip(EquipType.Wings)]
    public class KestrelWings : EterniaWings
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/Wings/KestrelWings";

        protected override int Step => 1;
        protected override WingStats Flight => new WingStats(100, 6.25f, 1f, true, 6.25f, 1f);

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Pink, 160);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            ClassWingPlayer wings = player.GetModPlayer<ClassWingPlayer>();
            wings.Aim = Step;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.SoulofFlight, 20)
                .AddIngredient(ItemID.Feather, 15)
                .AddIngredient(ItemID.SoulofLight, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
