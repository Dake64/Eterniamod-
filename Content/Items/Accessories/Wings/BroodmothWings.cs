using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories.Wings
{
    // The Summoner's first wings: its army lifts it. Every minion slot in use is more time in the air.
    [AutoloadEquip(EquipType.Wings)]
    public class BroodmothWings : EterniaWings
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/Wings/BroodmothWings";

        protected override int Step => 1;
        protected override WingStats Flight => new WingStats(100, 6.25f, 1f);

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Pink, 160);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            ClassWingPlayer wings = player.GetModPlayer<ClassWingPlayer>();
            wings.Flock = Step;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.SoulofFlight, 20)
                .AddIngredient(ItemID.SpiderFang, 12)
                .AddIngredient(ItemID.SoulofNight, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
