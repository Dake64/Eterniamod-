using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Summoner.SummonMoves
{
    // THE CURRENT OF A FENCE (Tesla drones; D-077, 2026-12-25): one post sends it to the other, and all on the wire takes
    // it, once. ai[1], ai[2]: the other end.
    public class FencePulse : DroneLaser
    {
        private const int Lasts = 9;

        public override string Texture => "ETERNIA/Content/Projectiles/Held/RuneCircle";

        protected override bool Bends => false;

        private Vector2 End => new Vector2(Projectile.ai[1], Projectile.ai[2]);

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.penetrate = -1;
            Projectile.timeLeft = Lasts;
            Projectile.extraUpdates = 0;
            Projectile.tileCollide = false;
            Projectile.localNPCHitCooldown = -1;
        }

        public override bool ShouldUpdatePosition() => false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float at = 0f;
            return End != Vector2.Zero && Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, End, 16f, ref at);
        }

        public override void AI()
        {
            for (float k = 0f; k <= 1f; k += 0.25f)
            {
                Lighting.AddLight(Vector2.Lerp(Projectile.Center, End, k), Tone.ToVector3() * 0.6f);
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
            ParticleBursts.Sparks(target.Center, Tone, 5, 4f, 16);
        }

        public override void OnKill(int timeLeft)
        {
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (End == Vector2.Zero)
            {
                return false;
            }

            float strong = Projectile.timeLeft / (float)Lasts;
            int seed = Projectile.identity * 7 + Projectile.timeLeft / 2 * 13;
            ShotFx.Arc(Projectile.Center, End, Tone, 13f, seed, strong, 3);
            ShotFx.Arc(Projectile.Center, End, Color.White, 13f, seed, strong, 1);
            ShotFx.Arc(Projectile.Center, End, Tone, 20f, seed + 5, strong * 0.7f, 1);

            // the head of the current, running from post to post
            Vector2 head = Vector2.Lerp(Projectile.Center, End, 1f - strong * strong);
            ShotFx.Halo(head, Tone, 2, strong);
            ShotFx.Flare(head, Color.White, 7, strong);
            return false;
        }
    }
}
