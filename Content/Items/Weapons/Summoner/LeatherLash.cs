using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Summoner;
using Eternia.Content.Projectiles.Summoner.WhipMoves;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // Early pre-Hardmode whip. Your first real tagging tool -- and your first taming tool.
    // 
    // THE LASSO (D-077, 2026-12-25; cowboys): right click throws a loop (WhipMoves.LeatherLasso) that closes on the first
    // foe it meets: a small one is dragged to your feet, a heavy one only roped. The next lash on it deals RopedShare.
    // Lasso and lash together deal what lashing does (tests/WhipMovesSourceSmokeTest.ps1): what it gives is the foe.
    public class LeatherLash : SummonerWhip
    {
        public const float LassoTime = 1.4f;
        public const float RopedShare = 1.5f;
        public const int RopedTicks = 150;

        public override void SetStaticDefaults() => ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;

        // One loop at a time.
        public override bool AltFunctionUse(Player player) => StaffSpell.Find<LeatherLasso>(player) == null;

        public override float UseSpeedMultiplier(Player player) => player.altFunctionUse == 2 ? 1f / LassoTime : 1f;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse != 2)
            {
                return true;
            }

            var cast = new StaffCast(player, source, player.MountedCenter, velocity, damage, knockback);
            cast.Cast<LeatherLasso>(cast.From, LeatherLasso.Throw(cast.Aim, Vector2.Distance(Main.MouseWorld, player.MountedCenter)));
            return false;
        }

        protected override int WhipProjectile =>
            ModContent.ProjectileType<LeatherWhipProjectile>();

        public override void SetDefaults()
        {
            SetWhipDefaults(15, 28, ItemRarityID.Blue);
            Item.width = 52;
            Item.height = 52;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<TrainingWhip>(1)
                .AddIngredient(ItemID.Leather, 6)
                .AddRecipeGroup("IronBar", 6)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
