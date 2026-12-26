using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Buffs;

namespace Eternia.Content.Items.Consumables
{
    public class BattleTonic : EterniaConsumable
    {
        protected override int BuffType => ModContent.BuffType<BattleTonicBuff>();

        public override void AddRecipes()
        {
            // The brew of each class poured into one bottle -- an edge for all four souls at once.
            // It costs the herbs it always did: a brew is half a herb, and this used to make two.
            CreateRecipe()
                .AddIngredient<WarriorsBrew>(1)
                .AddIngredient<ArcanistsBrew>(1)
                .AddIngredient<HuntersBrew>(1)
                .AddIngredient<PackleadersBrew>(1)
                .AddTile(TileID.Bottles)
                .Register();
        }
    }
}
