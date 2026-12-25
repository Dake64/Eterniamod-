using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Guardian;
using Eternia.Content.Projectiles.Ranger.BowMoves;
using Eternia.Content.Projectiles.Ranger.Bows;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Dropped by Golem, guardian of the Jungle Temple. Perfect Shots pierce every enemy and
    // release an energy shockwave on impact. THE COURT (D-077, 2026-12-24): an arrow in the ground stands up as a
    // pillar, and the right click sends one to stand in the air at the cursor; a beam of the sun runs between
    // every two (Projectiles.Ranger.BowMoves.SunPillar).
    public class TempleJudgement : ArcherBow
    {
        public override Vector2 HeldGrip => new Vector2(26f, 40f);
        public override Vector2 HeldMuzzle => new Vector2(34f, 40f);

        // Its own arrow (D-065); it converts its ammo: its signature is its arrow.
        public override int Round => ModContent.ProjectileType<JudgementArrow>();

        public override bool ConvertsAmmo => true;

        public const int Pillars = 3;
        public const int PillarTicks = 720;
        public const float BeamShare = 0.4f;
        public const int BeamEvery = 20;
        public const float BeamReach = 760f;
        public const float PillarSpeed = 24f;
        public const float WaveReach = 180f;

        public override bool SecondShoots => true;

        protected override bool SecondUse(Player player) => true;

        public override void SetDefaults()
        {
            SetBowDefaults(174, 15, ItemRarityID.Lime, shootSpeed: 14f);
            Item.width = 60;
            Item.height = 80;
        }

        protected override bool Gesture(in StaffCast cast, int arrow)
        {
            if (!cast.Right)
            {
                return false;
            }

            Vector2 at = cast.Cursor(900f);

            // (one there already: it stands on)
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == cast.Player.whoAmI && p.ModProjectile is SunPillar && Vector2.Distance(new Vector2(p.ai[0], p.ai[1]), at) < 70f)
                {
                    p.timeLeft = PillarTicks;
                    p.netUpdate = true;
                    return true;
                }
            }

            cast.Cast<SunPillar>(cast.From, cast.Aim * PillarSpeed, BeamShare, at.X, at.Y, 1f);
            return true;
        }

        public override void OnArrowGround(Projectile arrow, Player player, Vector2 velocity)
        {
            Vector2 at = arrow.Center - velocity.SafeNormalize(Vector2.UnitY) * 4f;

            if (ShieldGround.Floor(at.X, at.Y, 2, 6) is not float floor)
            {
                return;
            }

            // (not two on one spot)
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                if (Main.projectile[i].active && Main.projectile[i].owner == player.whoAmI && Main.projectile[i].ModProjectile is SunPillar && Vector2.Distance(Main.projectile[i].Center, new Vector2(at.X, floor)) < 90f)
                {
                    return;
                }
            }

            Projectile.NewProjectile(arrow.GetSource_FromThis(), new Vector2(at.X, floor), Vector2.Zero, ModContent.ProjectileType<SunPillar>(),
                (int)(arrow.damage * BeamShare + 0.5f), 0f, arrow.owner, at.X, floor);
        }

        public override void OnArrowSpawn(Projectile arrow, Player player, bool perfect)
        {
            if (perfect)
            {
                arrow.penetrate = -1; // pierces all
            }
        }

        public override void OnArrowHit(
            Projectile arrow, NPC target, Player player,
            bool perfect, NPC.HitInfo hit, int damageDone)
        {
            if (!perfect || player.whoAmI != Main.myPlayer)
            {
                return;
            }

            // Energy shockwave on impact.
            int wave = System.Math.Max(1, damageDone / 2);
            ParticleBursts.Ring(target.Center, new Color(255, 200, 80), 10f, WaveReach * 0.6f, 18, 3);

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (npc.CanBeChasedBy() && npc.whoAmI != target.whoAmI && Vector2.Distance(target.Center, npc.Center) <= WaveReach)
                {
                    npc.SimpleStrikeNPC(wave, 0, false, 0f, DamageClass.Ranged);
                }
            }
        }
    }
}
