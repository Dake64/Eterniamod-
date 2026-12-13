using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

using S = Eternia.Content.Progression.EnergySignatureRules;

namespace Eternia.Content.Projectiles.Ranger.Energy
{
    // The Plasma Carbine's own shot (D-065): a wobbling glob of green plasma that drips as it flies,
    // on a wavering trail, and splats in falling droplets. A HOT ROUND (its signature: fired at 40%
    // heat and over, it sets foes on fire) burns orange and sheds embers instead. The sheet is pale
    // (tools/gen_energy_shots.ps1) so the colour is painted here. Flight and signature: EnergyBolt.
    public class PlasmaGlob : EnergyBolt
    {
        private static readonly Color Green = new(120, 255, 110);
        private static readonly Color Orange = new(255, 140, 60);

        private bool Hot => EnergyBoltSignatures.Of(Projectile) == S.HotRound;

        private Color Hue => Hot ? Orange : Green;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileFx.KeepTrail(Type, 8);
        }

        protected override void FlightFx()
        {
            int age = ShotFx.Tick(Projectile);

            if (age == 0)
            {
                ShotFx.Muzzle(Projectile, Hue);
            }

            if (!Main.dedServ && age % 6 == 3)
            {
                if (Hot)
                {
                    ParticleBursts.Motes(Projectile.Center, Orange, 1, 3f, 24);
                }
                else
                {
                    ParticleSystem.Spawn(new PixelParticle(Projectile.Center, Projectile.velocity * 0.1f + new Vector2(0f, 0.6f), Green, 28) { Gravity = 0.15f });
                }
            }

            Lighting.AddLight(Projectile.Center, Hot ? new Vector3(0.7f, 0.35f, 0.1f) : new Vector3(0.25f, 0.7f, 0.2f));
        }

        public override Color? GetAlpha(Color lightColor) => Hue;

        public override bool PreDraw(ref Color lightColor)
        {
            ShotFx.Ribbon(Projectile, Hue, Hue * 0.5f, 3, 0.45f, 70f, wave: 1.5f, waveLength: 18f);
            ShotFx.Halo(Projectile.Center, Hue, 1, 0.35f);
            ProjectileFx.Draw(Projectile, Hue, 0f, headFirst: true);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Flash(Projectile.Center, Hue, 1, 2, 8);
            ShotFx.Shards(Projectile.Center, Hue, 8, 3f, 0.2f, 34);

            if (Hot)
            {
                ParticleBursts.Puff(Projectile.Center, new Color(90, 80, 80), 2, 30);
            }
        }
    }
}
