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
    // The barbs that hit no foe take root where they fall and wait for one, up to Caltrops of them (D-077,
    // 2026-12-25; WhipMoves.ThornCaltrop).
    public class ThornLash : SummonerWhip
    {
        public const int Caltrops = 12;

        protected override int WhipProjectile =>
            ModContent.ProjectileType<ThornWhipProjectile>();

        public override void SetStaticDefaults()
        {
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
        }

        public override void SetDefaults()
        {
            SetWhipDefaults(23, 26, ItemRarityID.Orange);
            Item.width = 52;
            Item.height = 52;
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
