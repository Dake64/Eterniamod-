using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Energy
{
    // The Energy Sidearm's own shot (D-065): the promotion's plain cyan dart -- the first energy shot a
    // player fires, and the simplest -- on a short cyan trail, ending in a spit of sparks. Flight:
    // EnergyBolt (the sidearm fires it with no signature).
    public class SidearmBolt : EnergyBolt
    {
        private static readonly Color Cyan = new(96, 216, 255);

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileFx.KeepTrail(Type, 10);
        }

        protected override void FlightFx()
        {
            if (ShotFx.Tick(Projectile) == 0)
            {
                ShotFx.Muzzle(Projectile, Cyan, 3, 20f);
            }

            Lighting.AddLight(Projectile.Center, 0.2f, 0.5f, 0.65f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override bool PreDraw(ref Color lightColor)
        {
            ShotFx.Ribbon(Projectile, Cyan, Cyan * 0.4f, 2, 0.5f, 90f);
            ShotFx.Ribbon(Projectile, Color.White, Cyan, 1, 0.8f, 50f);
            ShotFx.Halo(Projectile.Center, Cyan, 1, 0.25f);
            ProjectileFx.Draw(Projectile, Color.White, 0f, headFirst: true);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Sparks(Projectile.Center, Cyan, 5, 3f, 14);
        }
    }
}
