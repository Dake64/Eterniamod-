using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Energy
{
    // The Celestial Beam's starfall (D-065): the star its every eighth shot calls down
    // (EnergyBoltSignatures.CallStar). A gold star turning as it falls, on a trail that runs gold to
    // rose, shedding twinkles; it lands in a glint, gold sparks, motes and a ring, with a star's chime.
    // It carries the Star signature (ai[1]), which lets it fall through the ground to its mark and not
    // linger after it. Flight and signature: EnergyBolt.
    public class CelestialStar : EnergyBolt
    {
        private static readonly Color Gold = new(255, 200, 48);
        private static readonly Color Rose = new(255, 140, 200);

        protected override int TicksPerFrame => 4;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileFx.KeepTrail(Type, 14);
        }

        protected override void FlightFx()
        {
            int age = ShotFx.Tick(Projectile);

            // it turns as it falls (EnergyBolt turned it along its flight first)
            Projectile.rotation = age * 0.12f;

            if (age % 3 == 0)
            {
                ShotFx.Twinkle(Projectile.Center + Main.rand.NextVector2Circular(8f, 8f), Color.White, 2, 16);
            }

            Lighting.AddLight(Projectile.Center, 1f, 0.8f, 0.3f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override bool PreDraw(ref Color lightColor)
        {
            ShotFx.Ribbon(Projectile, Gold, Rose, 4, 0.45f, 200f);
            ShotFx.Ribbon(Projectile, Color.White, Gold, 2, 0.8f, 140f);
            ShotFx.Halo(Projectile.Center, Gold, 2, 0.3f);
            ProjectileFx.Draw(Projectile, Color.White, 0f);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            ShotFx.Twinkle(Projectile.Center, Color.White, 7, 18);
            ParticleBursts.Sparks(Projectile.Center, Gold, 10, 5f, 18);
            ParticleBursts.Motes(Projectile.Center, Gold, 5, 8f, 36);
            ParticleBursts.Ring(Projectile.Center, Gold, 4f, 26f, 16, 1);

            if (!Main.dedServ)
            {
                SoundEngine.PlaySound(SoundID.Item9 with { Volume = 0.5f }, Projectile.Center);
            }
        }
    }
}
