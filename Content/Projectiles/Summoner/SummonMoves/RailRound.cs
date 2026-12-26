using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Summoner.SummonMoves
{
    // THE ROUND OF A RAIL (Rail drones; D-077, 2026-12-25): it is there almost as it leaves, through one foe after another,
    // and the line it burned in the air cools behind it.
    public class RailRound : DroneLaser
    {
        public override string Texture => "ETERNIA/Content/Projectiles/Held/RuneCircle";

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.extraUpdates = 11;
            Projectile.timeLeft = 110;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            base.AI();

            if (Main.dedServ)
            {
                return;
            }

            Vector2 way = Projectile.velocity.SafeNormalize(Vector2.UnitX), across = new Vector2(-way.Y, way.X);

            for (float s = 0f; s < Projectile.velocity.Length(); s += 3f)
            {
                Vector2 at = Projectile.Center + way * s;
                ParticleSystem.Spawn(new PixelParticle(at, Vector2.Zero, s % 6f < 3f ? Color.White : Tone, 11, 2));

                if (Main.rand.NextBool(7))
                {
                    ParticleSystem.Spawn(new PixelParticle(at, across * Main.rand.NextFloat(-1.2f, 1.2f) + way * 0.6f, Tone, 22));
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
            ParticleBursts.Ring(Projectile.Center, Tone, 3f, 20f, 10, 2);
            ShotFx.Cone(Projectile.Center, Projectile.velocity.SafeNormalize(Vector2.UnitX), Color.White, 6, 7f, 0.4f, 12);
        }

        public override bool PreDraw(ref Color lightColor) => false;
    }
}
