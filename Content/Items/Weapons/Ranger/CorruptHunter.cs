using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.BowMoves;
using Eternia.Content.Projectiles.Ranger.Bows;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // The Corruption half of the evil-biome pair. Its arrows sap enemy defense (Ichor). THE BURROW (D-077,
    // 2026-12-24): one that strikes the ground goes on under it, to the foe nearest where it went in, and comes
    // out through them (Projectiles.Ranger.BowMoves.BurrowingDevourer): it is aimed at their feet.
    public class CorruptHunter : ArcherBow
    {
        public override Vector2 HeldGrip => new Vector2(26f, 36f);
        public override Vector2 HeldMuzzle => new Vector2(34f, 36f);

        // Its own arrow (D-065); it converts its ammo: its signature is its arrow.
        public override int Round => ModContent.ProjectileType<BlightArrow>();

        public override bool ConvertsAmmo => true;

        public const float LeapShare = 1.4f;
        public const float DigReach = 460f;
        public const float DigSpeed = 11f;

        public override void SetDefaults()
        {
            SetBowDefaults(15, 18, ItemRarityID.LightRed, shootSpeed: 12f);
            Item.width = 56;
            Item.height = 72;
        }

        public override void OnArrowHit(
            Projectile arrow, NPC target, Player player,
            bool perfect, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Ichor, 300);
        }

        public override void OnArrowGround(Projectile arrow, Player player, Vector2 velocity)
        {
            NPC prey = StaffSpell.NearestTo(arrow.Center, DigReach);

            if (prey == null)
            {
                return;
            }

            Projectile.NewProjectile(arrow.GetSource_FromThis(), arrow.Center + velocity.SafeNormalize(Vector2.UnitY) * 8f, Vector2.Zero, ModContent.ProjectileType<BurrowingDevourer>(),
                (int)(arrow.damage * LeapShare + 0.5f), arrow.knockBack, arrow.owner, prey.whoAmI + 1f);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<TrainingBow>(1)
                .AddIngredient(ItemID.DemoniteBar, 10)
                .AddIngredient(ItemID.ShadowScale, 8)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
