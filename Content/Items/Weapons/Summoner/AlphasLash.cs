using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // The Beast Tamer's endgame whip: enormous reach and a crushing tag that turns the pack rabid.
    // 
    // THE ALPHA'S JAWS (D-077, 2026-12-25; Princess Mononoke): the end of the lash is the head of a ghost wolf. Every
    // HowlEvery-th lash it bites for BiteShare and howls, and up to MostPack of your creatures leap on the foe one after
    // another, PackShare of the lash each (WhipMoves.CreatureLeap).
    public class AlphasLash : SummonerWhip
    {
        public const int HowlEvery = 3;
        public const float BiteShare = 1.4f;
        public const float PackShare = 0.25f;
        public const int MostPack = 4;
        public const float PackReach = 1000f;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int lash = player.GetModPlayer<WhipMovePlayer>().Next(Type, HowlEvery);
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 0f, lash);
            return false;
        }

        protected override int WhipProjectile =>
            ModContent.ProjectileType<AlphaWhipProjectile>();

        public override void SetDefaults()
        {
            SetWhipDefaults(110, 20, ItemRarityID.Red, knockBack: 5f, shootSpeed: 5f);
            Item.width = 52;
            Item.height = 52;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<SavageLash>(1)
                .AddIngredient(ItemID.LunarBar, 10)
                .AddIngredient(ItemID.FragmentSolar, 6)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
