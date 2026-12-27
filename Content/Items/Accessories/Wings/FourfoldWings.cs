using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories.Wings
{
    // The last pair: any class's second wings, joined with what Prototype-02 was mended with. Four wings, one of each Soul, and what
    // each of the four did.
    [AutoloadEquip(EquipType.Wings)]
    public class FourfoldWings : EterniaWings
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/Wings/FourfoldWings";

        protected override int Step => 3;
        protected override WingStats Flight => new WingStats(180, 9f, 2.5f, true, 9f, 2.5f);

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Red, 700);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            ClassWingPlayer wings = player.GetModPlayer<ClassWingPlayer>();
            wings.Slam = Step;
            wings.Drink = Step;
            wings.Aim = Step;
            wings.Flock = Step;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaSecondWings", 1)
                .AddIngredient<RefinedPrototypeCore>(8)
                .AddIngredient(ItemID.LunarBar, 10)
                .AddIngredient(ItemID.SoulofFlight, 20)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
