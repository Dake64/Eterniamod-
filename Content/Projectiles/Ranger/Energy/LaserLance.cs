using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Energy
{
    // The Laser Rifle's own shot (D-065): a red lance of light, ruler-straight -- its signature is the
    // steady line -- with a long thin beam behind it and a white thread at its heart. It ends in a red
    // pin of light, a spit of sparks thrown back and a few molten drops. Flight and signature: EnergyBolt.
    public class LaserLance : EnergyBolt
    {
        private static readonly Color Red = new(255, 56, 56);
        private static readonly Color Deep = new(140, 10, 30);

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileFx.KeepTrail(Type, 14);
        }

        protected override void FlightFx()
        {
            if (ShotFx.Tick(Projectile) == 0)
            {
                ShotFx.Muzzle(Projectile, Red);
            }

            Lighting.AddLight(Projectile.Center, 0.7f, 0.12f, 0.12f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override bool PreDraw(ref Color lightColor)
        {
            ShotFx.Ribbon(Projectile, Red, Deep, 3, 0.5f, 170f);
            ShotFx.Ribbon(Projectile, Color.White, Red, 1, 0.95f, 120f);
            ShotFx.Halo(Projectile.Center, Red, 1, 0.35f);
            ProjectileFx.Draw(Projectile, Color.White, 0f, headFirst: true);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Flash(Projectile.Center, Red, 1, 2, 8);
            ShotFx.Cone(Projectile.Center, -Projectile.velocity, Red, 5, 3.5f, 0.8f);
            ShotFx.Shards(Projectile.Center, new Color(255, 130, 80), 3, 1.5f, 0.12f, 20);
        }
    }
}
