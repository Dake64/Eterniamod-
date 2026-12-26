using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Summoner;
using Eternia.Content.Projectiles.Summoner.WhipMoves;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // The Advanced Summoner's first Hardmode whip. Tags a foe for the whole legion.
    // 
    // THE BALL OF SOULS (D-077, 2026-12-25; flails): every lash that strikes gathers a soul at its tip, up to MostSouls. Right
    // click swings them over your head and brings them down: BallShare of the lash and SoulShare more for each, in a blast
    // that grows with them (WhipMoves.SoulFlail).
    public class FusionLash : SummonerWhip
    {
        public const int MostSouls = 5;
        public const float BallTime = 1.6f;
        public const float BallShare = 1f;
        public const float SoulShare = 0.5f;
        public const float BallReach = 210f;

        public override void SetStaticDefaults() => ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;

        public override bool AltFunctionUse(Player player) => player.GetModPlayer<WhipMovePlayer>().Souls > 0 && StaffSpell.Find<SoulFlail>(player) == null;

        public override float UseSpeedMultiplier(Player player) => player.altFunctionUse == 2 ? 1f / BallTime : 1f;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            var memory = player.GetModPlayer<WhipMovePlayer>();

            if (player.altFunctionUse != 2)
            {
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 0f, memory.Souls);
                return false;
            }

            var cast = new StaffCast(player, source, player.MountedCenter, velocity, damage, knockback * 2f);
            Vector2 at = cast.Cursor(BallReach);
            cast.Cast<SoulFlail>(cast.From, Vector2.Zero, BallShare + SoulShare * memory.Souls, memory.Souls, at.X, at.Y);
            memory.Souls = 0;
            return false;
        }

        protected override int WhipProjectile =>
            ModContent.ProjectileType<FusionLashProjectile>();

        public override void SetDefaults()
        {
            SetWhipDefaults(38, 26, ItemRarityID.LightPurple);
            Item.width = 52;
            Item.height = 52;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<MoltenLash>(1)
                .AddRecipeGroup("EterniaMythril", 6)
                .AddIngredient(ItemID.SoulofLight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
