using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Energy
{
    // The Plasma Shotgun's own pellet (D-065): a fat pink pellet, five to a shot, each on a short
    // smeared trail, each popping in a pink burst where it ends. Flight, blast and signature:
    // EnergyPlasmaBolt.
    public class PlasmaPellet : EnergyPlasmaBolt
    {
        private static readonly Color Pink = new(255, 80, 200);

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileFx.KeepTrail(Type, 6);
        }

        protected override void FlightFx()
        {
            if (ShotFx.Tick(Projectile) == 0)
            {
                ShotFx.Muzzle(Projectile, Pink, 2);
            }

            Lighting.AddLight(Projectile.Center, 0.6f, 0.2f, 0.5f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override bool PreDraw(ref Color lightColor)
        {
            ShotFx.Ribbon(Projectile, Pink, Pink * 0.5f, 3, 0.5f, 50f);
            ShotFx.Halo(Projectile.Center, Pink, 1, 0.3f);
            ProjectileFx.Draw(Projectile, Color.White, 0f);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Flash(Projectile.Center, Pink, 1, 3, 10);
            ParticleBursts.Ring(Projectile.Center, Pink * 0.8f, 4f, 18f, 14, 1);
            ParticleBursts.Sparks(Projectile.Center, Pink, 4, 3f, 14);
        }
    }
}
