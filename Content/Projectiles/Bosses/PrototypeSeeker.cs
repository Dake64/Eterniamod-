using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Bosses
{
    // What a Prototype throws out to hunt you in phase 2+. It winds up briefly -- the warning --
    // then homes on the nearest player like a guided missile and bursts on contact or when its
    // time runs out. Once an energy drone for both bosses; since 2026-12-11 each throws its own:
    // Prototype-01 wisps of its violet soul-fire (PrototypeSoulWisp, D-056), Prototype-02 the
    // blades of its wings (PrototypeDrone, D-057). Each draws its own sprite in its own colours;
    // its light, dust and burst come from the boss that threw it (ai[2], PrototypeShotColors).
    public abstract class PrototypeSeeker : ModProjectile
    {
        protected const int WindupTicks = 45;
        private const float HomingAccel = 0.35f;
        private const float MaxSpeed = 11f;

        // How it waits while it winds up (the blade spins, the wisp stands and burns), and how
        // its frames run: fast while it winds up, slower once it hunts.
        protected abstract void WindUp();
        protected abstract void Animate(bool windingUp);

        // How additive it draws: a wisp of fire glows through, a steel blade stays solid.
        protected abstract byte GlowAlpha { get; }

        public override void AI()
        {
            Projectile.ai[0]++;
            bool windingUp = Projectile.ai[0] < WindupTicks;

            Lighting.AddLight(Projectile.Center, PrototypeShotColors.Light(Projectile));
            Animate(windingUp);

            if (Main.rand.NextBool())
            {
                Dust d = Dust.NewDustPerfect(
                    Projectile.Center,
                    PrototypeShotColors.Dust(Projectile),
                    Main.rand.NextVector2Circular(1f, 1f),
                    120,
                    default,
                    1f);

                d.noGravity = true;
            }

            // Wind-up: hover before locking on, so it is a readable threat.
            if (windingUp)
            {
                Projectile.velocity *= 0.94f;
                WindUp();
                return;
            }

            Player target = FindTarget();

            if (target != null)
            {
                Vector2 toTarget =
                    (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX);

                Projectile.velocity =
                    (Projectile.velocity + toTarget * HomingAccel)
                        .SafeNormalize(Vector2.UnitX) *
                    System.Math.Min(MaxSpeed, Projectile.velocity.Length() + 0.3f);
            }

            // Head first along its flight: both sprites are drawn pointing up.
            Projectile.rotation =
                Projectile.velocity.ToRotation() + MathHelper.PiOver2;
        }

        private Player FindTarget()
        {
            Player best = null;
            float bestDist = float.MaxValue;

            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player p = Main.player[i];

                if (!p.active || p.dead)
                {
                    continue;
                }

                float dist = Vector2.DistanceSquared(p.Center, Projectile.Center);

                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = p;
                }
            }

            return best;
        }

        // The colours are in the sprite; this keeps it lit in the dark and sets how it glows.
        public override Color? GetAlpha(Color lightColor)
        {
            return new Color(255, 255, 255, GlowAlpha);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(lightColor), 0.4f);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            // It bursts: a flash and sparks (every client; nothing on a server).
            ParticleBursts.Flash(Projectile.Center, PrototypeShotColors.Spark(Projectile), 1, 3, 10);
            ParticleBursts.Sparks(Projectile.Center, PrototypeShotColors.Spark(Projectile), 8, 4f, 16);

            for (int i = 0; i < 16; i++)
            {
                Dust d = Dust.NewDustDirect(
                    Projectile.position, Projectile.width, Projectile.height,
                    PrototypeShotColors.Dust(Projectile), 0f, 0f, 100, default, 1.4f);

                d.noGravity = true;
                d.velocity *= 2.4f;
            }
        }
    }
}
