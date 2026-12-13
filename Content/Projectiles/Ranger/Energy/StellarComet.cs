using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Energy
{
    // The Stellar Railgun's own shot (D-065): a comet -- a golden head and a long blue tail, sparkles
    // caught in it -- on the widest, longest trail of the arsenal, shedding stars. The gun kicks the
    // camera when it fires. Its signature is the stellar trail (every hit strikes again, for half), so
    // every foe it goes through flares white. It ends in a starburst: a glint, gold sparks, a ring, a
    // chime and a kick. Flight and signature: EnergyBolt.
    public class StellarComet : EnergyBolt
    {
        private static readonly Color Gold = new(255, 216, 96);
        private static readonly Color Blue = new(74, 200, 255);

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileFx.KeepTrail(Type, 18);
        }

        protected override void FlightFx()
        {
            int age = ShotFx.Tick(Projectile);

            if (age == 0)
            {
                ShotFx.Muzzle(Projectile, Gold, 8, 32f);

                if (Projectile.owner == Main.myPlayer)
                {
                    ShotFx.Punch(Main.player[Projectile.owner].MountedCenter, 2f, 8);
                }
            }

            if (age % 3 == 0)
            {
                ShotFx.Twinkle(Projectile.Center + Main.rand.NextVector2Circular(8f, 8f), age % 2 == 0 ? Color.White : Gold, 2, 16);
            }

            Lighting.AddLight(Projectile.Center, 0.9f, 0.8f, 0.5f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override bool PreDraw(ref Color lightColor)
        {
            ShotFx.Ribbon(Projectile, Blue, Blue * 0.3f, 5, 0.35f, 260f);
            ShotFx.Ribbon(Projectile, Gold, Blue, 3, 0.5f, 200f);
            ShotFx.Ribbon(Projectile, Color.White, Gold, 1, 0.9f, 140f);
            ShotFx.Halo(Projectile.Center, Gold, 2, 0.3f);
            ProjectileFx.Draw(Projectile, Color.White, 0f, headFirst: true);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
            ShotFx.Twinkle(target.Center, Color.White, 5, 14);
        }

        public override void OnKill(int timeLeft)
        {
            ShotFx.Twinkle(Projectile.Center, Color.White, 7, 18);
            ParticleBursts.Sparks(Projectile.Center, Gold, 12, 6f, 20);
            ParticleBursts.Ring(Projectile.Center, Gold, 4f, 30f, 16, 1);
            ShotFx.Punch(Projectile.Center, 2.5f);

            if (!Main.dedServ)
            {
                SoundEngine.PlaySound(SoundID.Item9 with { Volume = 0.5f, Pitch = -0.2f }, Projectile.Center);
            }
        }
    }
}
