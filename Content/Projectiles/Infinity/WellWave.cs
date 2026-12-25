using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Infinity
{
    // THE WELLSPRING TOME'S WAVE (D-077, 2026-12-24): all the cup had, poured at once: a breaker of mana that rolls
    // the way it was poured, over whoever is in it, and falls apart in spray. The fuller the cup, the taller,
    // the farther and the harder it goes.
    //
    // ai[0]: how full the cup was. ai[1]: 1 when it is breaking up.
    public class WellWave : InfinitySpell
    {
        private const int FallTicks = 16;

        protected override int Lasts => 90;

        protected override int Size => 20;

        protected override int MostFoes => 6;

        private float Cup => MathHelper.Clamp(Projectile.ai[0], 0.25f, 1f);

        private float Tall => MathHelper.Lerp(30f, 92f, Cup) * Swell;

        private float Long => MathHelper.Lerp(38f, 118f, Cup);

        private int Runs => (int)MathHelper.Lerp(26f, 46f, Cup);

        private float Fallen => State > 0f ? MathHelper.Clamp(Projectile.localAI[1] / FallTicks, 0f, 1f) : 0f;

        // It rises out of the book, runs, and sinks.
        private float Swell => MathHelper.Clamp(Age / 7f, 0.25f, 1f) * (1f - 0.75f * Fallen);

        // Along the way it goes, and up from it: the crest is always on the side of the sky.
        private Vector2 Way => Projectile.rotation.ToRotationVector2();

        private Vector2 Up
        {
            get
            {
                Vector2 up = new Vector2(Way.Y, -Way.X);
                return up.Y > 0f || up.Y == 0f && up.X < 0f ? -up : up;
            }
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = true;
        }

        protected override void Begins()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
        }

        protected override void Lives()
        {
            Lighting.AddLight(Projectile.Center, new Vector3(0.2f, 0.44f, 0.86f) * (0.6f + 0.6f * Cup));

            if (State > 0f)
            {
                Projectile.velocity *= 0.86f;

                if (Projectile.localAI[1]++ == 0f)
                {
                    Projectile.timeLeft = FallTicks;
                    SoundEngine.PlaySound(SoundID.Splash with { Volume = 0.5f + 0.5f * Cup, Pitch = -0.2f }, Projectile.Center);
                    Spray(8 + (int)(22f * Cup), 6.5f);
                }

                return;
            }

            if (Age >= Runs && Mine)
            {
                Breaks();
            }

            if (Main.dedServ)
            {
                return;
            }

            // spray off the lip
            for (int i = 0; i < (Cup > 0.6f ? 3 : 1); i++)
            {
                Vector2 lip = Projectile.Center + Way * Long * Main.rand.NextFloat(0.1f, 0.42f) + Up * Tall * Main.rand.NextFloat(0.3f, 0.5f);
                ParticleSystem.Spawn(new PixelParticle(lip, Projectile.velocity * Main.rand.NextFloat(0.4f, 0.9f) + Up * Main.rand.NextFloat(0.4f, 2.4f), Main.rand.NextBool() ? PureMana.Blue[0] : PureMana.Blue[1], 24, Main.rand.NextBool(3) ? 2 : 1) { Gravity = 0.16f });
            }
        }

        private void Breaks()
        {
            State = 1f;
            Projectile.netUpdate = true;
        }

        private void Spray(int drops, float speed)
        {
            for (int i = 0; i < drops && !Main.dedServ; i++)
            {
                Vector2 at = Projectile.Center + Way * Long * Main.rand.NextFloat(-0.4f, 0.5f) + Up * Tall * Main.rand.NextFloat(-0.4f, 0.4f);
                ParticleSystem.Spawn(new PixelParticle(at, (Way * Main.rand.NextFloat(0.1f, 1f) + Up * Main.rand.NextFloat(0.1f, 0.9f)) * speed, PureMana.Blue[Main.rand.Next(3)], 34, Main.rand.NextBool(3) ? 2 : 1) { Gravity = 0.24f });
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            // along the ground it runs on; against a wall it breaks
            if (State == 0f && Math.Abs(Projectile.velocity.X - oldVelocity.X) > 0.1f)
            {
                Breaks();
            }

            return false;
        }

        public override bool? CanDamage() => State == 0f ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float at = 0f;
            Vector2 half = Way * Long * 0.45f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center - half, Projectile.Center + half, Tall * 0.8f, ref at);
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ShotFx.Shards(target.Center, PureMana.Blue[1], 8, 4f, 0.2f, 26);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 way = Way, up = Up;
            float tall = Tall, half = Long / 2f, fallen = Fallen, reach = (float)Math.Sqrt(half * half + tall * tall / 4f) + 6f;
            Color[] tones = PureMana.Blue;
            ArtCells.Begin();
            Mage.SpellArt.Cells(Projectile.Center, reach, reach, (dx, dy) =>
            {
                // along it (-1 its tail, 1 its front) and up it (0 its foot, 1 its crest)
                float x = (dx * way.X + dy * way.Y) / half, y = (dx * up.X + dy * up.Y) / tall + 0.5f;

                if (y < 0f || x < -1f || x > 1f)
                {
                    return Color.Transparent;
                }

                // its back climbs to the crest, and the lip comes over and down
                float back = x < 0.36f ? (float)Math.Pow(Math.Max(0f, (x + 1f) / 1.36f), 1.35f) : 1f - (float)Math.Pow((x - 0.36f) / 0.62f, 2.6f) * 0.52f;
                back += 0.03f * (float)Math.Sin(x * 17f - Age * 0.5f);

                if (y > back)
                {
                    return Color.Transparent;
                }

                // the hollow under it
                float hx = (x - 0.78f) / 0.42f, hy = (y - 0.36f) / 0.42f, hollow = hx * hx + hy * hy;

                if (hollow < 1f || x > 0.8f && y < 0.4f)
                {
                    return Color.Transparent;
                }

                if (fallen > 0f && Hash((int)(dx / 4f) * 31 + (int)(dy / 4f) * 7) < fallen * 1.1f)
                {
                    return Color.Transparent;
                }

                float crest = (back - y) * tall, wall = ((float)Math.Sqrt(hollow) - 1f) * tall * 0.42f;
                float foam = 3.4f + 2.6f * (float)Math.Sin(x * 11f + Age * 0.35f) + (x > 0.3f ? 3f : 0f);

                if (crest < foam || x > 0.5f && wall < 2.4f)
                {
                    return tones[0];
                }

                // the water climbs its face in bands
                float band = (float)Math.Sin(wall * 0.42f - y * 3f - Age * 0.42f + 1.4f * (float)Math.Sin(x * 5f));
                return band > 0.55f ? tones[1] : band > -0.35f || y > 0.72f ? tones[2] : y < 0.16f ? tones[3] : Color.Lerp(tones[2], tones[3], 0.55f);
            });
            ArtCells.End(Color.White, PureMana.Rim, 1f - fallen * fallen * 0.7f);
            return false;
        }
    }
}
