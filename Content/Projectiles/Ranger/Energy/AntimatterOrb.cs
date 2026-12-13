using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Energy
{
    // The Antimatter Cannon's own shot (D-065): a ball of nothing, black, its edge burning pink-white
    // where it meets the world, on a trail with a black thread down its middle, shedding black motes.
    // Its signature is annihilation (its blast grows with the heat): it ends in a white flash, a pink
    // ring thrown out exactly as far as the blast reaches, black bits, sparks, a deep boom and a small
    // kick of the camera. Flight, blast and signature: EnergyPlasmaBolt.
    public class AntimatterOrb : EnergyPlasmaBolt
    {
        private static readonly Color Pink = new(255, 138, 224);
        private static readonly Color Void = new(14, 6, 18);

        protected override int TicksPerFrame => 5;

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
                ShotFx.Muzzle(Projectile, Pink, 5);
            }

            if (!Main.dedServ && age % 3 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + Main.rand.NextVector2Circular(5f, 5f), Main.rand.NextVector2Circular(0.6f, 0.6f), Void, 24) { Glowing = false });
            }

            Lighting.AddLight(Projectile.Center, 0.7f, 0.3f, 0.6f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override bool PreDraw(ref Color lightColor)
        {
            ShotFx.Ribbon(Projectile, Pink, Pink * 0.4f, 4, 0.4f, 90f);
            ShotFx.Ribbon(Projectile, Void, Void, 2, 0.85f, 70f, light: false);
            ShotFx.Halo(Projectile.Center, Pink, 1, 0.4f);
            ProjectileFx.Draw(Projectile, Color.White, 0f);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Flash(Projectile.Center, Color.White, 1, 3, 10);
            ParticleBursts.Ring(Projectile.Center, Pink, 6f, Radius, 22, 2);
            ShotFx.Shards(Projectile.Center, Void, 10, 4f, 0f, 26, glowing: false, size: 2);
            ParticleBursts.Sparks(Projectile.Center, Pink, 10, 5f, 18);
            ShotFx.Punch(Projectile.Center, 3f);

            if (!Main.dedServ)
            {
                SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.4f, Pitch = -0.4f }, Projectile.Center);
            }
        }
    }
}
