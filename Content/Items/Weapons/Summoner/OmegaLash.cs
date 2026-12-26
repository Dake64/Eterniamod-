using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Summoner;
using Eternia.Content.Projectiles.Summoner.WhipMoves;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // The Tech Summoner's endgame whip. Mark one target and the whole fleet erases it.
    // 
    // THE ROUTE (D-077, 2026-12-25; Code Geass): hold the right button and draw a route with the cursor, up to RouteLength long.
    // Let go, and your drones, up to MostDrones, fly it one behind another, firing on what is near: every VolleyEvery ticks,
    // VolleyShare of the lash between them all (WhipMoves.OmegaRoute). With none out, a drone of light flies it.
    public class OmegaLash : SummonerWhip
    {
        public const float RouteLength = 1100f;
        public const int MostDrones = 5;
        public const float RoutePace = 15f;
        public const int VolleyEvery = 12;
        public const float VolleyShare = 0.55f;
        public const float VolleyReach = 300f;

        public override void SetStaticDefaults() => ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;

        // One route at a time.
        public override bool AltFunctionUse(Player player) => StaffSpell.Find<OmegaRoute>(player) == null;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse != 2)
            {
                return true;
            }

            Projectile.NewProjectile(source, player.MountedCenter, Vector2.Zero, ModContent.ProjectileType<OmegaRoute>(), damage, knockback, player.whoAmI);
            return false;
        }

        protected override int WhipProjectile =>
            ModContent.ProjectileType<OmegaWhipProjectile>();

        public override void SetDefaults()
        {
            SetWhipDefaults(108, 20, ItemRarityID.Red, knockBack: 5f, shootSpeed: 5f);
            Item.width = 52;
            Item.height = 52;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<CircuitLash>(1)
                .AddIngredient(ItemID.LunarBar, 10)
                .AddIngredient<AncientBattery>(8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
