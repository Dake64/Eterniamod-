using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Bosses
{
    // An arrow the Ranger form drops as it vaults over you (D-079, 2026-12-25). It falls point first, sticks
    // in the ground and waits, harmless; then it trembles, lights up (the warning) and leaps out at the
    // nearest player, one arrow after another in the order they were planted.
    // ai[0] = the tick it leaps on, ai[1] = the ground it sticks in, ai[2] = its colour (PrototypeShotColors).
    // The server spawns it and sends the leap; every machine flies it the same way. Its sheet
    // (tools/prototype/ranger.js, "PrototypePlantedArrow") is a heavier arrow than its volley's, pointing up.
    public class PrototypePlantedArrow : ModProjectile
    {
        private const int Warn = 20;
        private const int Flight = 110;
        private const float LeapSpeed = 12.5f;
        private const float Stands = 4f;          // its hitbox's middle over the ground: the point goes just in

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileFx.KeepTrail(Type, 6);
        }

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.aiStyle = -1;
        }

        private int Timer => (int)Projectile.localAI[0];
        private int Leap => (int)Projectile.ai[0];
        private bool Stuck => Projectile.localAI[1] == 1f && Timer < Leap;

        public override bool? CanDamage() => Stuck ? false : null;

        public override void AI()
        {
            Projectile.localAI[0]++;
            ProjectileFx.Animate(Projectile, 4);
            Lighting.AddLight(Projectile.Center, PrototypeShotColors.Light(Projectile) * 0.6f);

            if (Timer > Leap + Flight)
            {
                Projectile.Kill();
                return;
            }

            if (Timer < Leap)
            {
                if (Projectile.localAI[1] == 0f && Projectile.Center.Y + Projectile.velocity.Y >= Projectile.ai[1] - Stands)
                {
                    Projectile.localAI[1] = 1f;
                    Projectile.Center = new Vector2(Projectile.Center.X, Projectile.ai[1] - Stands);
                    Projectile.velocity = Vector2.Zero;
                    SoundEngine.PlaySound(SoundID.Dig with { Pitch = 0.5f, Volume = 0.6f }, Projectile.Center);
                    ParticleBursts.Sparks(Projectile.Center, PrototypeShotColors.Spark(Projectile), 6, 4f, 16);
                }

                Projectile.rotation = MathHelper.Pi;

                if (Stuck && Timer > Leap - Warn)
                {
                    Projectile.rotation += 0.12f * (float)System.Math.Sin(Timer * 2.1f);

                    if (Timer == Leap - Warn + 1)
                    {
                        ShotFx.Twinkle(Projectile.Center - new Vector2(0f, 14f), Color.White, 3, 16);
                    }
                }

                return;
            }

            if (Timer == Leap)
            {
                Player target = Nearest();
                Vector2 way = target != null ? (target.Center - Projectile.Center).SafeNormalize(-Vector2.UnitY) : -Vector2.UnitY;
                Projectile.velocity = way * LeapSpeed;
                SoundEngine.PlaySound(SoundID.Item5 with { Pitch = 0.2f, Volume = 0.6f }, Projectile.Center);
                ParticleBursts.Sparks(Projectile.Center, PrototypeShotColors.Spark(Projectile), 6, 5f, 16);

                if (Projectile.owner == Main.myPlayer)
                {
                    Projectile.netUpdate = true;
                }
            }

            if (Projectile.velocity != Vector2.Zero)
            {
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            }
        }

        private Player Nearest()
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

        public override Color? GetAlpha(Color lightColor) => PrototypeShotColors.Glow(Projectile, 170);

        public override bool PreDraw(ref Color lightColor)
        {
            // Waiting it is dim; about to leap it burns.
            float lit = !Stuck ? 1f : Timer > Leap - Warn ? 1f : 0.6f;
            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(lightColor) * lit, Stuck ? 0f : 0.4f, headFirst: true);

            Color heart = Color.White * (Stuck && Timer > Leap - Warn ? 0.9f : 0.4f * lit);
            heart.A = 0;
            ProjectileFx.Draw(Projectile, heart, 0f, headFirst: true);

            if (Stuck)
            {
                ShotFx.Halo(Projectile.Center + new Vector2(0f, 6f), PrototypeShotColors.Spark(Projectile), 1, 0.35f * lit);
            }

            return false;
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Sparks(Projectile.Center, PrototypeShotColors.Spark(Projectile), 3, 3f, 12);
        }
    }
}
