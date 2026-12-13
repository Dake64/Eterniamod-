using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

using S = Eternia.Content.Progression.EnergySignatureRules;

namespace Eternia.Content.Projectiles.Ranger.Energy
{
    // The Celestial Beam's own shot (D-065): a pale gold ray with a star at its point, leaving
    // twinkles behind it. Its signature is the starfall: every eighth shot calls a star down on the
    // first foe it strikes (CelestialStar) -- that shot glows brighter, wears a flare and twinkles all
    // the way. It ends in a glint and gold sparks. Flight and signature: EnergyBolt.
    public class CelestialRay : EnergyBolt
    {
        private static readonly Color Gold = new(255, 232, 160);
        private static readonly Color Star = new(255, 250, 230);

        private bool Caller => EnergyBoltSignatures.Of(Projectile) == S.StarCaller;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileFx.KeepTrail(Type, 14);
        }

        protected override void FlightFx()
        {
            int age = ShotFx.Tick(Projectile);

            if (age == 0)
            {
                ShotFx.Muzzle(Projectile, Gold, 3);
            }

            if (age % (Caller ? 2 : 5) == 0)
            {
                ShotFx.Twinkle(Projectile.Center + Main.rand.NextVector2Circular(6f, 6f), Star, 2, 18);
            }

            Lighting.AddLight(Projectile.Center, 0.7f, 0.65f, 0.4f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override bool PreDraw(ref Color lightColor)
        {
            ShotFx.Ribbon(Projectile, Gold, Gold * 0.4f, 2, 0.45f, 200f);
            ShotFx.Ribbon(Projectile, Color.White, Gold, 1, 0.8f, 160f);
            ShotFx.Halo(Projectile.Center, Gold, Caller ? 2 : 1, 0.3f);

            if (Caller)
            {
                ShotFx.Flare(Projectile.Center, Star, 4, 0.9f, Projectile.frame % 2 == 1);
            }

            ProjectileFx.Draw(Projectile, Color.White, 0f, headFirst: true);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            ShotFx.Twinkle(Projectile.Center, Star, 5, 16, Main.rand.NextBool());
            ParticleBursts.Sparks(Projectile.Center, Gold, 6, 3.5f, 16);
        }
    }
}
