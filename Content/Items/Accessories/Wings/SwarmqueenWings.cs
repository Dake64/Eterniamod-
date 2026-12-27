using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories.Wings
{
    // The Summoner's second: a whole swarm under the arms.
    [AutoloadEquip(EquipType.Wings)]
    public class SwarmqueenWings : EterniaWings
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/Wings/SwarmqueenWings";

        protected override int Step => 2;
        protected override WingStats Flight => new WingStats(170, 7.5f, 1f);

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Yellow, 320);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            ClassWingPlayer wings = player.GetModPlayer<ClassWingPlayer>();
            wings.Flock = Step;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<BroodmothWings>(1)
                .AddIngredient(ItemID.BeeWax, 12)
                .AddIngredient(ItemID.Ectoplasm, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
