using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Particles;

using S = Eternia.Content.Progression.EnergySignatureRules;

namespace Eternia.Content.Projectiles.Ranger.Energy
{
    // The Railgun Mk II's own shot (D-065): a steel slug between two rails of blue light, shedding
    // sparks off both rails as it flies, on a thick straight wake. Its signature is dead weight: fired
    // at 60% heat and over it hits twice as hard back and pierces twice as far -- and then the slug is
    // drawn bigger and sheds twice the sparks. It ends in shrapnel that falls, sparks thrown back and a
    // small kick of the camera. Flight and signature: EnergyBolt.
    public class RailSlug : EnergyBolt
    {
        private static readonly Color Blue = new(74, 168, 255);
        private static readonly Color Steel = new(180, 190, 205);

        private bool Heavy => EnergyBoltSignatures.HeatOf(Projectile) >= S.RailgunHeavyFrom;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileFx.KeepTrail(Type, 16);
        }

        protected override void FlightFx()
        {
            int age = ShotFx.Tick(Projectile);

            if (age == 0)
            {
                ShotFx.Muzzle(Projectile, Blue, 7, 30f);
            }

            // sparks off both rails, sideways
            if (!Main.dedServ && age % (Heavy ? 2 : 3) == 0 && Projectile.velocity != Vector2.Zero)
            {
                Vector2 forward = Vector2.Normalize(Projectile.velocity);
                Vector2 side = forward.RotatedBy(MathHelper.PiOver2);

                for (int s = -1; s <= 1; s += 2)
                {
                    Vector2 velocity = side * s * Main.rand.NextFloat(1.5f, 3f) - forward * 0.8f;
                    ParticleSystem.Spawn(new SparkParticle(Projectile.Center + side * s * 6f, velocity, Blue, 10));
                }
            }

            Lighting.AddLight(Projectile.Center, 0.25f, 0.5f, 0.9f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override bool PreDraw(ref Color lightColor)
        {
            ShotFx.Ribbon(Projectile, Blue, Blue * 0.4f, Heavy ? 5 : 4, 0.4f, 220f);
            ShotFx.Ribbon(Projectile, Color.White, Blue, 2, 0.7f, 160f);
            ShotFx.Halo(Projectile.Center, Blue, Heavy ? 2 : 1, 0.35f);
            ProjectileFx.Draw(Projectile, Color.White, 0f, grow: Heavy ? 1.25f : 1f, headFirst: true);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Flash(Projectile.Center, Blue, 1, 3, 10);
            ShotFx.Cone(Projectile.Center, -Projectile.velocity, Blue, 8, 5f, 1f);
            ShotFx.Shards(Projectile.Center, Steel, 6, 3.5f, 0.2f, 34, glowing: false);
            ShotFx.Punch(Projectile.Center, Heavy ? 4f : 2.5f);

            if (!Main.dedServ)
            {
                SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.3f, Pitch = 0.6f }, Projectile.Center);
            }
        }
    }
}
