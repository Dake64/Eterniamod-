using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Energy
{
    // The Ion Rifle's own shot (D-065): an ion with two electrons going round it, on a twisting double
    // helix of teal light that shows the curve it seeks along. It ends in a ring of ions and drifting
    // motes. Flight, homing and signature (the ion charge): EnergyHomingBolt.
    public class IonSeeker : EnergyHomingBolt
    {
        private static readonly Color Teal = new(64, 224, 192);
        private static readonly Color Mint = new(168, 255, 240);

        protected override int TicksPerFrame => 5;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileFx.KeepTrail(Type, 14);
        }

        protected override void FlightFx()
        {
            if (ShotFx.Tick(Projectile) == 0)
            {
                ShotFx.Muzzle(Projectile, Teal);
            }

            Lighting.AddLight(Projectile.Center, 0.15f, 0.6f, 0.5f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override bool PreDraw(ref Color lightColor)
        {
            ShotFx.Ribbon(Projectile, Teal, Teal, 2, 0.2f, 120f);
            ShotFx.Ribbon(Projectile, Teal, Teal * 0.5f, 1, 0.85f, 120f, wave: 4f, waveLength: 26f);
            ShotFx.Ribbon(Projectile, Mint, Teal, 1, 0.85f, 120f, wave: 4f, waveLength: 26f, phase: MathHelper.Pi);
            ShotFx.Halo(Projectile.Center, Teal, 1, 0.35f);
            ProjectileFx.Draw(Projectile, Color.White, 0f);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Ring(Projectile.Center, Teal, 2f, 14f, 16, 1);
            ParticleBursts.Motes(Projectile.Center, Mint, 4, 6f, 30);
        }
    }
}
