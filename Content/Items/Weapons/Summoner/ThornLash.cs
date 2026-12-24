using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // Jungle whip. Poisons what it tags -- great for wearing down a creature you mean to tame.
    //
    // RIGHT CLICK, BARB VOLLEY (D-069, 2026-12-16): a slower lash whose crack throws five poison
    // barbs in a fan (ThornWhipProjectile, ThornLashBarb) -- the same damage a second, further out.
    public class ThornLash : SummonerWhip
    {
        protected override int WhipProjectile =>
            ModContent.ProjectileType<ThornWhipProjectile>();

        public override void SetStaticDefaults()
        {
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
        }

        public override void SetDefaults()
        {
            SetWhipDefaults(23, 26, ItemRarityID.Orange);
            Item.width = 44;
            Item.height = 44;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override float UseSpeedMultiplier(Player player) =>
            player.altFunctionUse == 2 ? 1f / ThornWhipProjectile.VolleyTime : 1f;

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Stinger, 8)
                .AddIngredient(ItemID.Vine, 4)
                .AddIngredient(ItemID.JungleSpores, 6)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
