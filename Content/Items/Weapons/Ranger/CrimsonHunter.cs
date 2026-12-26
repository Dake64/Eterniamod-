using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.BowMoves;
using Eternia.Content.Projectiles.Ranger.Bows;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // The Crimson half of the evil-biome pair. Its critical hits siphon a little life back. THE THREADS (D-077,
    // 2026-12-24): its arrows stay in, tied to the bow by threads of blood; the right click tears them all out
    // at once, and you drink what comes down them (Projectiles.Ranger.BowMoves.BloodThread).
    public class CrimsonHunter : ArcherBow
    {
        public override Vector2 HeldGrip => new Vector2(26f, 32f);
        public override Vector2 HeldMuzzle => new Vector2(34f, 32f);

        // Its own arrow (D-065); it converts its ammo: its signature is its arrow.
        public override int Round => ModContent.ProjectileType<BloodArrow>();

        public override bool ConvertsAmmo => true;

        public const int Barbs = 5;
        public const float BarbShare = 0.7f;
        public const int ThreadTicks = 480;
        public const int DrinkPerBarb = 2;
        public const int DrinkMost = 12;

        protected override bool SecondUse(Player player) => StaffSpell.Count<BloodThread>(player) > 0;

        public override void SetDefaults()
        {
            SetBowDefaults(15, 18, ItemRarityID.LightRed, shootSpeed: 12f);
            Item.width = 54;
            Item.height = 64;
        }

        protected override bool Gesture(in StaffCast cast, int arrow)
        {
            if (!cast.Right)
            {
                return false;
            }

            Player player = cast.Player;
            int drink = 0;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                if (Main.projectile[i].active && Main.projectile[i].owner == player.whoAmI && Main.projectile[i].ModProjectile is BloodThread { Taut: true } thread)
                {
                    drink += thread.Pull();
                }
            }

            Drink(player, System.Math.Min(drink, DrinkMost));
            return true;
        }

        public override void OnArrowHit(
            Projectile arrow, NPC target, Player player,
            bool perfect, NPC.HitInfo hit, int damageDone)
        {
            if (hit.Crit)
            {
                Drink(player, 3);
            }

            if (player.whoAmI != Main.myPlayer)
            {
                return;
            }

            if (StuckSpell.In<BloodThread>(player, target) is BloodThread { Taut: true } thread)
            {
                thread.Projectile.damage = arrow.damage;
                thread.Feed(Barbs);
            }
            else
            {
                StuckSpell.Stick<BloodThread>(arrow, target);
            }
        }

        private static void Drink(Player player, int life)
        {
            life = System.Math.Min(life, player.statLifeMax2 - player.statLife);

            if (life > 0)
            {
                player.statLife += life;
                player.HealEffect(life);
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<TrainingBow>(1)
                .AddIngredient(ItemID.CrimtaneBar, 10)
                .AddIngredient(ItemID.TissueSample, 8)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
