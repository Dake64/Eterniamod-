using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Projectiles.Ranger.BowMoves;
using Eternia.Content.Projectiles.Ranger.Bows;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Crafted from jungle materials. THE HIVE (D-077, 2026-12-24): the arrow that strikes stays in as a hive, and
    // every arrow after it shakes a wasp out and grows it a comb. Its foe dead, it falls and goes on
    // stinging whoever comes near (Projectiles.Ranger.BowMoves.StingerHive).
    public class JungleStinger : ArcherBow
    {
        public override Vector2 HeldGrip => new Vector2(24f, 30f);
        public override Vector2 HeldMuzzle => new Vector2(32f, 30f);

        // Its own arrow (D-065); it converts its ammo: its signature is its arrow.
        public override int Round => ModContent.ProjectileType<StingerArrow>();

        public override bool ConvertsAmmo => true;

        public const int HiveTicks = 420;
        public const int Combs = 5;
        public const float WaspShare = 0.30f;
        public const int StingArmorPen = 10;
        public const int FallenTicks = 300;
        public const int FallenEvery = 30;

        public override void SetDefaults()
        {
            SetBowDefaults(7, 22, ItemRarityID.Orange, shootSpeed: 12f);
            Item.width = 52;
            Item.height = 62;
        }

        public override void OnArrowHit(
            Projectile arrow, NPC target, Player player,
            bool perfect, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Poisoned, 300);

            if (player.whoAmI != Main.myPlayer)
            {
                return;
            }

            if (StuckSpell.In<StingerHive>(player, target) is StingerHive hive)
            {
                hive.Shake(arrow.damage);
            }
            else
            {
                StuckSpell.Stick<StingerHive>(arrow, target);
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Stinger, 8)
                .AddIngredient(ItemID.JungleSpores, 6)
                .AddIngredient(ItemID.Vine, 3)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
