using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Energy
{
    // The Photon Blaster's own shot (D-065): a golden diamond with a lens flare turning between + and
    // x, twinkling as it flies. Its signature is the photon push -- its knockback grows with the heat --
    // so the hotter it was fired, the bigger its flare and the wider the push it ends in: a burst of
    // light, golden sparks and a ring thrown out. Flight and signature: EnergyBolt.
    public class PhotonFlare : EnergyBolt
    {
        private static readonly Color Gold = new(255, 200, 60);
        private static readonly Color Pale = new(255, 244, 192);

        // 0 cold .. 1 at full heat
        private float Heat => MathHelper.Clamp(EnergyBoltSignatures.HeatOf(Projectile) / 100f, 0f, 1f);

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
                ShotFx.Muzzle(Projectile, Gold);
            }

            if (age % 6 == 3)
            {
                ShotFx.Twinkle(Projectile.Center + Main.rand.NextVector2Circular(6f, 6f), Pale, 2, 10);
            }

            Lighting.AddLight(Projectile.Center, 0.8f, 0.7f, 0.3f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override bool PreDraw(ref Color lightColor)
        {
            ShotFx.Ribbon(Projectile, Gold, Gold * 0.5f, 3, 0.45f, 100f);
            ShotFx.Ribbon(Projectile, Color.White, Gold, 1, 0.8f, 60f);
            ShotFx.Halo(Projectile.Center, Gold, Heat > 0.5f ? 2 : 1, 0.35f);
            ShotFx.Flare(Projectile.Center, Pale, 3 + (int)(Heat * 3f), 0.8f, Projectile.frame % 2 == 1);
            ProjectileFx.Draw(Projectile, Color.White, 0f);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            ShotFx.Twinkle(Projectile.Center, Pale, 6 + (int)(Heat * 4f), 14);
            ParticleBursts.Flash(Projectile.Center, Gold, 1, 3, 10);
            ParticleBursts.Sparks(Projectile.Center, Gold, 8, 4f, 18);
            ParticleBursts.Ring(Projectile.Center, Gold * 0.7f, 4f, 20f + Heat * 20f, 14, 1);
        }
    }
}
