using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Tech;

namespace Eternia.Content.Projectiles.Summoner
{
    // The Rail suit's beam (D-054): fired when the arm's charge is full, it crosses the screen in a
    // blink and pierces every foe in its line, once each, until a wall stops it. Its sheet
    // (tools/gen_summons.ps1) is a long needle pointing UP; a long trail and sparks draw the line.
    public class RailBeam : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileID.Sets.MinionShot[Type] = true;
            ProjectileFx.KeepTrail(Type, 14);
        }

        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.extraUpdates = 9;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            Dust core = Dust.NewDustPerfect(Projectile.Center, DustID.Electric, Vector2.Zero, 100, default, 0.9f);
            core.noGravity = true;

            if (Main.rand.NextBool(2))
            {
                Dust glow = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(4f, 4f), DustID.BlueTorch,
                    Vector2.Zero, 100, default, 1.2f);
                glow.noGravity = true;
            }

            Lighting.AddLight(Projectile.Center, 0.4f, 0.5f, 0.9f);

            if (Projectile.velocity != Vector2.Zero)
            {
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            }

            ProjectileFx.Animate(Projectile, 12);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            ProjectileFx.Draw(Projectile, AssembleRules.SuitColor(SuitKind.Rail), 0.7f, headFirst: true);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ParticleBursts.Sparks(target.Center, AssembleRules.SuitColor(SuitKind.Rail), 6, 3.5f, 12);
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Flash(Projectile.Center, AssembleRules.SuitColor(SuitKind.Rail), 1, 3, 10);
        }
    }
}
