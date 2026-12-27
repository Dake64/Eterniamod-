using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories.Wings
{
    // The Mage's first wings: pages that will not stay shut. Out of flight, they drink mana for a second more.
    [AutoloadEquip(EquipType.Wings)]
    public class VellumWings : EterniaWings
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/Wings/VellumWings";

        protected override int Step => 1;
        protected override WingStats Flight => new WingStats(100, 6.25f, 1f);

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Pink, 160);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            ClassWingPlayer wings = player.GetModPlayer<ClassWingPlayer>();
            wings.Drink = Step;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.SoulofFlight, 20)
                .AddIngredient(ItemID.SpellTome, 1)
                .AddIngredient(ItemID.CrystalShard, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
