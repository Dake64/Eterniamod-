using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Energy
{
    // The Pulse Accelerator's own shot (D-065): two lime chevrons, one after the other, lighting in
    // turn -- faster, faster -- with a V-shaped wake of speed lines off their wings, for a gun whose
    // signature is that it accelerates. It ends in lime sparks thrown on. Flight and signature:
    // EnergyBolt.
    public class AcceleratorChevron : EnergyBolt
    {
        private static readonly Color Lime = new(140, 240, 64);
        private static readonly Color Pale = new(232, 255, 176);

        protected override int TicksPerFrame => 3;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileFx.KeepTrail(Type, 10);
        }

        protected override void FlightFx()
        {
            if (ShotFx.Tick(Projectile) == 0)
            {
                ShotFx.Muzzle(Projectile, Lime, 3);
            }

            Lighting.AddLight(Projectile.Center, 0.35f, 0.7f, 0.15f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override bool PreDraw(ref Color lightColor)
        {
            ShotFx.Ribbon(Projectile, Pale, Lime, 1, 0.7f, 90f, offset: 7f);
            ShotFx.Ribbon(Projectile, Pale, Lime, 1, 0.7f, 90f, offset: -7f);
            ShotFx.Ribbon(Projectile, Lime, Lime * 0.5f, 2, 0.4f, 70f);
            ShotFx.Halo(Projectile.Center, Lime, 1, 0.3f);
            ProjectileFx.Draw(Projectile, Color.White, 0f, headFirst: true);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Flash(Projectile.Center, Lime, 1, 2, 6);
            ShotFx.Cone(Projectile.Center, Projectile.velocity, Lime, 6, 4.5f, 0.5f);
        }
    }
}
