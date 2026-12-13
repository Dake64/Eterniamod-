using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Energy
{
    // The Hyper Beam's own shot (D-065): a violet ray with a diamond head, fast and long -- the longest
    // trail of the arsenal, so a burst of them reads as one beam -- with two currents rippling along
    // either side of it. It ends in violet sparks thrown on. Flight and signature: EnergyBolt.
    public class HyperRay : EnergyBolt
    {
        private static readonly Color Violet = new(176, 80, 255);
        private static readonly Color Pale = new(240, 200, 255);

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileFx.KeepTrail(Type, 16);
        }

        protected override void FlightFx()
        {
            if (ShotFx.Tick(Projectile) == 0)
            {
                ShotFx.Muzzle(Projectile, Violet, 3);
            }

            Lighting.AddLight(Projectile.Center, 0.5f, 0.2f, 0.8f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override bool PreDraw(ref Color lightColor)
        {
            ShotFx.Ribbon(Projectile, Violet, Violet * 0.4f, 3, 0.45f, 220f);
            ShotFx.Ribbon(Projectile, Pale, Violet, 1, 0.45f, 160f, wave: 3f, waveLength: 20f);
            ShotFx.Ribbon(Projectile, Pale, Violet, 1, 0.45f, 160f, wave: 3f, waveLength: 20f, phase: MathHelper.Pi);
            ShotFx.Ribbon(Projectile, Color.White, Pale, 1, 0.9f, 200f);
            ShotFx.Halo(Projectile.Center, Violet, 1, 0.3f);
            ProjectileFx.Draw(Projectile, Color.White, 0f, headFirst: true);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Flash(Projectile.Center, Violet, 1, 2, 8);
            ShotFx.Cone(Projectile.Center, Projectile.velocity, Violet, 6, 4f, 0.6f);
        }
    }
}
