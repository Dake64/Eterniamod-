using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.GunMoves;

namespace Eternia.Content.Projectiles.Ranger.EnergyMoves
{
    // THE NOVA CANNON'S SMALL SUN (D-077, 2026-12-25): thrown, it stays in the air, burning whoever comes near and growing. One of the
    // cannon's own shots sets it off, all the harder the bigger it has grown. Left alone, it goes out.
    public class SmallSun : EnergyMove
    {
        private static readonly Color White = new Color(255, 252, 226);
        private static readonly Color Gold = new Color(255, 214, 96);
        private static readonly Color Orange = new Color(246, 130, 34);
        private static readonly Color Red = new Color(158, 44, 30);

        private bool shot;

        protected override int Lasts => NovaCannon.SunTicks;

        protected override int Size => 22;

        protected override int Every => NovaCannon.BurnEvery;

        private float Grown => MathHelper.Clamp((Age - 12f) / (NovaCannon.SunTicks * 0.8f), 0f, 1f);

        private float Radius => MathHelper.Lerp(11f, 30f, Grown);

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, Radius + 34f);

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = true;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.velocity = Vector2.Zero;
            return false;
        }

        protected override void Begins() => SoundEngine.PlaySound(SoundID.Item20 with { Volume = 0.8f, Pitch = -0.4f }, Projectile.Center);

        protected override void Lives()
        {
            Projectile.velocity *= Age > 22 ? 0.8f : 0.97f;
            Lighting.AddLight(Projectile.Center, 1.2f + 0.6f * Grown, 0.8f + 0.3f * Grown, 0.3f);

            if (Mine && Age > 14)
            {
                int core = ModContent.ProjectileType<Energy.NovaCore>();

                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    Projectile p = Main.projectile[i];

                    if (p.active && p.owner == Projectile.owner && p.type == core && Vector2.Distance(p.Center, Projectile.Center) < Radius + 16f)
                    {
                        p.Kill();
                        shot = true;
                        Projectile.Kill();
                        return;
                    }
                }
            }

            if (!Main.dedServ && Main.rand.NextBool(3))
            {
                Vector2 out1 = Main.rand.NextVector2CircularEdge(1f, 1f);
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + out1 * Radius, out1 * 1.8f, Main.rand.NextBool() ? Gold : Orange, 24, 2));
            }

            if (Age % 40 == 1)
            {
                SoundEngine.PlaySound(SoundID.Item34 with { Volume = 0.25f + 0.25f * Grown, Pitch = -0.4f }, Projectile.Center);
            }
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire3, 90);
            ParticleBursts.Sparks(target.Center, Gold, 4, 4f, 16);
        }

        public override void OnKill(int timeLeft)
        {
            if (Mine && shot)
            {
                Send<EnergyBlast>(Projectile.Center, Vector2.Zero, MathHelper.Lerp(NovaCannon.LeastShare, NovaCannon.MostShare, Grown) / NovaCannon.BurnShare,
                    MathHelper.Lerp(NovaCannon.LeastReach, NovaCannon.MostReach, Grown), EnergyBlast.Sun);
            }
            else
            {
                ParticleBursts.Puff(Projectile.Center, Red, 8, 34);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float r = Radius * Math.Min(1f, Age / 8f) * Math.Min(1f, Projectile.timeLeft / 12f), time = Age * 0.05f;
            Vector2 at = Projectile.Center;
            ShotFx.Halo(at, Orange, 3 + (int)(4f * Grown), 0.4f);

            if (r < 2f)
            {
                return false;
            }

            ArtCells.Begin();
            SpellArt.Cells(at, r * 1.6f + 4f, r * 1.6f + 4f, (dx, dy) =>
            {
                float d = (float)Math.Sqrt(dx * dx + dy * dy) / r, a = (float)Math.Atan2(dy, dx);

                // the crown: tongues that lean the way it turns
                float tongue = 1.08f + 0.2f * (float)Math.Sin(a * 6f + d * 2.4f - time * 5f) + 0.14f * (float)Math.Sin(a * 11f - time * 8f + d * 3f);

                if (d > Math.Max(1f, tongue))
                {
                    return Color.Transparent;
                }

                if (d > 1f)
                {
                    return d > tongue - 0.1f ? Red : Orange;
                }

                // the face: grains that crawl, and a white heart
                float grain = (float)Math.Sin(dx * 0.55f + time * 7f) * (float)Math.Sin(dy * 0.6f - time * 5f) + 0.5f * (float)Math.Sin((dx + dy) * 0.32f + time * 9f);
                return d < 0.45f ? White : d > 0.88f ? Orange : grain > 0.55f ? White : grain < -0.6f ? Orange : Gold;
            });
            ArtCells.End(Color.White, Color.Transparent);

            // a prominence, once it has grown
            if (Grown > 0.45f)
            {
                ArtCells.Begin();
                float where = time * 1.3f;

                for (float t = 0f; t <= 1f; t += 0.06f)
                {
                    float a = where + t * 0.9f, high = r + (float)Math.Sin(t * MathHelper.Pi) * 15f * Grown;
                    ArtCells.Dot(at + a.ToRotationVector2() * high, t > 0.3f && t < 0.7f ? Gold : Orange, 2);
                }

                ArtCells.End(Color.White, Red);
            }

            return false;
        }
    }
}
