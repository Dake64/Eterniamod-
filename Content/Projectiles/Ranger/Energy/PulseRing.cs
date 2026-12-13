using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Energy
{
    // The Pulse SMG's own shot (D-065): a ring of cold light that breathes as it flies and leaves an
    // echo of itself every few steps -- a pulse, then another -- with fading copies behind it. It ends
    // in a ring of frost thrown out and a few motes of cold. Flight and signature: EnergyBolt.
    public class PulseRing : EnergyBolt
    {
        private static readonly Color Ice = new(140, 216, 255);

        protected override int TicksPerFrame => 4;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileFx.KeepTrail(Type, 5);
        }

        protected override void FlightFx()
        {
            int age = ShotFx.Tick(Projectile);

            if (age == 0)
            {
                ShotFx.Muzzle(Projectile, Ice, 3);
            }

            // an echo every eight updates (four ticks), a pulse left behind on the path
            if (age % 8 == 4)
            {
                ParticleBursts.Ring(Projectile.Center, Ice * 0.6f, 2f, 10f, 14, 1);
            }

            Lighting.AddLight(Projectile.Center, 0.3f, 0.6f, 0.8f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override bool PreDraw(ref Color lightColor)
        {
            ShotFx.Ribbon(Projectile, Ice, Ice, 1, 0.5f, 80f);
            ShotFx.Halo(Projectile.Center, Ice, 1, 0.3f);
            ProjectileFx.Draw(Projectile, Color.White, 0.35f, ShotFx.Light(Ice));
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Ring(Projectile.Center, Ice, 2f, 16f, 16, 1);
            ShotFx.Shards(Projectile.Center, Color.White, 4, 2f, 0.04f, 18);
        }
    }
}
