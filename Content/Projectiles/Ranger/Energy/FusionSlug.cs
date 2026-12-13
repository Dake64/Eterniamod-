using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;
using Eternia.Content.Progression;

namespace Eternia.Content.Projectiles.Ranger.Energy
{
    // The Fusion Rifle's own shot (D-065): a white-hot slug in an orange corona that licks and
    // flickers, on a trail that shimmers like heat, shedding embers that rise. Its signature is that it
    // runs hot and hits harder past the red line: a slug fired at the red line burns red. It ends in a
    // white flash and a spray of embers. Flight and signature: EnergyBolt.
    public class FusionSlug : EnergyBolt
    {
        private static readonly Color Orange = new(255, 122, 24);
        private static readonly Color Yellow = new(255, 208, 64);
        private static readonly Color Red = new(255, 60, 40);

        private bool RedLine => EnergyBoltSignatures.HeatOf(Projectile) >= EnergyDischargeRules.RedLinePercent;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileFx.KeepTrail(Type, 12);
        }

        protected override void FlightFx()
        {
            int age = ShotFx.Tick(Projectile);

            if (age == 0)
            {
                ShotFx.Muzzle(Projectile, RedLine ? Red : Orange, 5);
            }

            if (!Main.dedServ && age % 3 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center, -Projectile.velocity * 0.05f + new Vector2(0f, -0.4f), RedLine ? Red : Orange, 26) { Gravity = -0.02f });
            }

            Lighting.AddLight(Projectile.Center, 0.9f, 0.5f, 0.15f);
        }

        public override Color? GetAlpha(Color lightColor) => RedLine ? new Color(255, 170, 150) : Color.White;

        public override bool PreDraw(ref Color lightColor)
        {
            Color corona = RedLine ? Red : Orange;
            ShotFx.Ribbon(Projectile, corona, Red * 0.5f, 4, 0.4f, 120f, wave: 1f, waveLength: 14f);
            ShotFx.Ribbon(Projectile, Yellow, corona, 2, 0.7f, 80f);
            ShotFx.Halo(Projectile.Center, corona, RedLine ? 2 : 1, 0.45f);
            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(lightColor), 0f, headFirst: true);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Flash(Projectile.Center, Yellow, 1, 3, 10);
            ShotFx.Shards(Projectile.Center, RedLine ? Red : Orange, 7, 3f, -0.03f, 30);
            ParticleBursts.Sparks(Projectile.Center, Orange, 5, 3f, 14);
        }
    }
}
