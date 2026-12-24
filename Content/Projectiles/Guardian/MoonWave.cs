using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Guardian;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Guardian
{
    // THE FULL MOON (the Luminite Barrier at high tide, D-077): the tide let go of, a moon that rolls away over
    // its own water, growing, and carries off whoever it meets.
    public class MoonWave : ShieldEcho
    {
        public const float Speed = 10f;

        private static readonly Color Light1 = new Color(244, 255, 246);
        private static readonly Color Face = new Color(196, 238, 226);
        private static readonly Color Shade = new Color(122, 196, 194);
        private static readonly Color Sea = new Color(52, 150, 162);
        private static readonly Color Rim = new Color(20, 62, 84);

        protected override int Lasts => 54;

        private float Radius => 14f + 26f * (1f - (float)Math.Pow(1f - MathHelper.Clamp(Age / 26f, 0f, 1f), 2));

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.5f, Pitch = 0.3f }, Projectile.Center);
            SoundEngine.PlaySound(SoundID.Splash with { Volume = 0.8f, Pitch = -0.3f }, Projectile.Center);
            ShotFx.Punch(Projectile.Center, 4f, 10);
        }

        protected override void Lives()
        {
            Projectile.velocity *= 0.992f;
            Projectile.rotation += Projectile.velocity.X * 0.012f;
            Lighting.AddLight(Projectile.Center, 0.6f, 0.8f, 0.8f);

            if (!Main.dedServ)
            {
                Vector2 under = Projectile.Center + new Vector2(Main.rand.NextFloat(-1f, 1f) * Radius, Radius * 0.8f);
                ParticleSystem.Spawn(new PixelParticle(under, -Projectile.velocity * 0.2f + new Vector2(0f, -1.5f), Main.rand.NextBool() ? Shade : Light1, 20));
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, Radius + 6f);

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            SoundEngine.PlaySound(SoundID.Item10 with { Volume = 0.6f, Pitch = -0.2f }, target.Center);
            ParticleBursts.Ring(target.Center, Face, 8f, 50f, 16, 3);
            ShotFx.Shards(target.Center, Shade, 10, 5f, 0.2f, 28);
        }

        public override void OnKill(int timeLeft)
        {
            if (!Main.dedServ)
            {
                ParticleBursts.Ring(Projectile.Center, Face, Radius, Radius + 40f, 18, 2);
                ShotFx.Shards(Projectile.Center, Shade, 16, 4f, 0.12f, 34);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float r = Radius, fade = MathHelper.Clamp(Projectile.timeLeft / 10f, 0f, 1f);
            Vector2 at = Projectile.Center;
            float way = Projectile.velocity.ToRotation(), roll = Projectile.rotation;
            int age = Age;

            // its halo, and the wave it rides: three crests streaming back from it
            ArtCells.Begin();
            ArtCells.Band(at, r, r + 12f, 0f, MathHelper.TwoPi, (t, a) => Veil(Face, 0.4f * (1f - a) * fade));

            for (int i = 0; i < 3; i++)
            {
                int n = i;
                float back = r * (0.55f + 0.5f * i);
                ArtCells.Strip(at - way.ToRotationVector2() * back, -way.ToRotationVector2(), Math.Min(44f + 10f * i, Age * 7f), r, (s, b) =>
                {
                    float crest = r * (0.92f - 0.2f * n) * (1f - s / (60f + 10f * n)) + 3f * (float)Math.Sin(s * 0.16f + age * 0.5f + n);
                    float off = Math.Abs(Math.Abs(b) - crest);
                    return off < 2.2f ? Veil(Light1, 0.8f * fade) : off < 5f ? Veil(Sea, 0.8f * fade) : Color.Transparent;
                });
            }

            ArtCells.End(Color.White, Color.Transparent);

            // the moon: lit from above, its seas turning with it
            ArtCells.Begin();
            Vector2 sun = new Vector2(-0.45f, -0.7f);

            for (float y = -r; y <= r; y += 2f)
            {
                for (float x = -r; x <= r; x += 2f)
                {
                    float d = (x * x + y * y) / (r * r);

                    if (d > 1f)
                    {
                        continue;
                    }

                    Vector2 on = new Vector2(x, y).RotatedBy(-roll) / r;
                    bool crater = Near(on, 0.32f, -0.2f, 0.26f) || Near(on, -0.4f, 0.28f, 0.2f) || Near(on, 0.1f, 0.5f, 0.17f) || Near(on, -0.24f, -0.5f, 0.13f);
                    float lit = (x * sun.X + y * sun.Y) / r + 0.35f * (float)Math.Sqrt(1f - d);
                    ArtCells.Dot(at + new Vector2(x, y), crater ? (lit > 0.25f ? Face : Shade) : lit > 0.28f ? Light1 : lit > -0.25f ? Face : Shade);
                }
            }

            ArtCells.End(Color.White, Rim, fade);
            return false;
        }

        private static bool Near(Vector2 on, float x, float y, float r) => (on.X - x) * (on.X - x) + (on.Y - y) * (on.Y - y) < r * r;
    }
}
