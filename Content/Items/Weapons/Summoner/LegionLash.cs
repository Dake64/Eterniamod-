using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // The Advanced Summoner's endgame whip. Mark one foe and the entire legion erases it.
    // 
    // THE CHARGE (D-077, 2026-12-25; Rider and his army, Fate/Zero): where the lash cracks a rider of the legion comes out and
    // charges along it. Every RowEvery-th lash it is a whole row, Row of them. RiderShare of the lash each
    // (WhipMoves.LegionRider).
    public class LegionLash : SummonerWhip
    {
        public const int RowEvery = 4;
        public const int Row = 5;
        public const float RiderShare = 0.2f;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int lash = player.GetModPlayer<WhipMovePlayer>().Next(Type, RowEvery);
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 0f, lash);
            return false;
        }

        protected override int WhipProjectile =>
            ModContent.ProjectileType<LegionWhipProjectile>();

        public override void SetDefaults()
        {
            SetWhipDefaults(100, 20, ItemRarityID.Red, knockBack: 5f, shootSpeed: 5f);
            Item.width = 52;
            Item.height = 52;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<FusionLash>(1)
                .AddIngredient(ItemID.LunarBar, 10)
                .AddIngredient(ItemID.FragmentNebula, 6)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
