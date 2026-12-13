using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Energy
{
    // The Neutron Launcher's own shot (D-065): a white star so dense it bends the light -- a dark ring
    // round it, specks of light caught on the ring, motes falling into it from all sides. Its signature
    // is gravity (it pulls the foes near it), and it ends the way a star does: it falls in on itself
    // (a ring closing), then flashes out. Flight, homing and signature: EnergyHomingBolt.
    public class NeutronStar : EnergyHomingBolt
    {
        private static readonly Color Deep = new(42, 60, 154);
        private static readonly Color Star = new(168, 208, 255);

        protected override int TicksPerFrame => 5;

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
                ShotFx.Muzzle(Projectile, Star, 5);
            }

            // motes falling in from all sides
            if (!Main.dedServ && age % 3 == 0)
            {
                Vector2 from = Projectile.Center + Main.rand.NextVector2CircularEdge(28f, 28f);
                ParticleSystem.Spawn(new PixelParticle(from, (Projectile.Center - from) * 0.12f + Projectile.velocity, Star * 0.8f, 12) { Drag = 1f });
            }

            Lighting.AddLight(Projectile.Center, 0.3f, 0.4f, 0.9f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override bool PreDraw(ref Color lightColor)
        {
            ShotFx.Ribbon(Projectile, Star, Deep, 2, 0.5f, 100f);
            ShotFx.Halo(Projectile.Center, Star, 2, 0.2f);
            ShotFx.Halo(Projectile.Center, Deep, 1, 0.5f);
            ProjectileFx.Draw(Projectile, Color.White, 0f);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Ring(Projectile.Center, Star, 30f, 2f, 14, 1);
            ParticleBursts.Flash(Projectile.Center, Star, 1, 3, 12);
            ParticleBursts.Sparks(Projectile.Center, Star, 8, 3.5f, 16);
        }
    }
}
