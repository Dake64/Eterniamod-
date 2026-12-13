using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Energy
{
    // The Eternia Reactor Cannon's own shot (D-065): the Soul crystal itself, as on the mod's icon
    // (D-064) -- four quarters, one a class, a white heart that beats, two gold sparks going round. Two
    // to a shot, each on a violet trail that twists the other way to its twin's, shedding motes in the
    // four class colours. It ends in a soul flare: a flash, a violet ring, motes of every class, gold
    // sparks. Flight, blast and signature: EnergyPlasmaBolt.
    public class ReactorCore : EnergyPlasmaBolt
    {
        private static readonly Color Soul = new(216, 176, 255);
        private static readonly Color Violet = new(150, 90, 230);
        private static readonly Color Gold = new(255, 242, 200);
        private static readonly Color[] Classes = { new(240, 112, 104), new(138, 170, 255), new(118, 210, 126), new(255, 214, 112) };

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
                ShotFx.Muzzle(Projectile, Soul, 4);
            }

            if (!Main.dedServ && age % 4 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center, Main.rand.NextVector2Circular(0.9f, 0.9f), Classes[(age / 4) % 4], 24));
            }

            Lighting.AddLight(Projectile.Center, 0.6f, 0.45f, 0.9f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override bool PreDraw(ref Color lightColor)
        {
            float twist = Projectile.identity % 2 == 0 ? 0f : MathHelper.Pi;
            ShotFx.Ribbon(Projectile, Soul, Violet, 3, 0.45f, 100f, wave: 3f, waveLength: 30f, phase: twist);
            ShotFx.Ribbon(Projectile, Color.White, Soul, 1, 0.7f, 70f, wave: 3f, waveLength: 30f, phase: twist);
            ShotFx.Halo(Projectile.Center, Violet, 1, 0.4f);
            ProjectileFx.Draw(Projectile, Color.White, 0f);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Flash(Projectile.Center, Soul, 1, 3, 12);
            ParticleBursts.Ring(Projectile.Center, Violet, 4f, 40f, 18, 1);

            foreach (Color c in Classes)
            {
                ParticleBursts.Motes(Projectile.Center, c, 2, 8f, 34);
            }

            ParticleBursts.Sparks(Projectile.Center, Gold, 6, 4f, 16);
        }
    }
}
