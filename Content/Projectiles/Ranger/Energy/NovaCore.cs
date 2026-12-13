using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Energy
{
    // The Nova Cannon's own shot (D-065): a small sun -- an eight-pointed corona turning round a white
    // heart -- on a trail of fire, shedding solar embers. Its signature is the nova (its blast strikes
    // the target too), and it ends in one: a flash, a ring of fire thrown out as far as the blast
    // reaches, sparks, a glint, a boom and a small kick of the camera. Flight, blast and signature:
    // EnergyPlasmaBolt.
    public class NovaCore : EnergyPlasmaBolt
    {
        private static readonly Color Sun = new(255, 192, 40);
        private static readonly Color Corona = new(255, 122, 26);

        protected override int TicksPerFrame => 3;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileFx.KeepTrail(Type, 10);
        }

        protected override void FlightFx()
        {
            int age = ShotFx.Tick(Projectile);

            if (age == 0)
            {
                ShotFx.Muzzle(Projectile, Corona, 6);
            }

            if (!Main.dedServ && age % 2 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + Main.rand.NextVector2Circular(6f, 6f), Main.rand.NextVector2Circular(0.8f, 0.8f), Corona, 20));
            }

            Lighting.AddLight(Projectile.Center, 1f, 0.7f, 0.25f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override bool PreDraw(ref Color lightColor)
        {
            ShotFx.Ribbon(Projectile, Corona, new Color(200, 40, 20), 5, 0.4f, 90f, wave: 1.2f, waveLength: 16f);
            ShotFx.Ribbon(Projectile, Sun, Corona, 3, 0.6f, 60f);
            ShotFx.Halo(Projectile.Center, Sun, 2, 0.35f);
            ProjectileFx.Draw(Projectile, Color.White, 0f);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Flash(Projectile.Center, Sun, 1, 4, 14);
            ParticleBursts.Ring(Projectile.Center, Corona, 6f, BlastRadius, 22, 2);
            ParticleBursts.Sparks(Projectile.Center, Corona, 14, 6f, 22);
            ShotFx.Twinkle(Projectile.Center, Color.White, 6, 12);
            ShotFx.Punch(Projectile.Center, 3f);

            if (!Main.dedServ)
            {
                SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.45f, Pitch = 0.1f }, Projectile.Center);
            }
        }
    }
}
