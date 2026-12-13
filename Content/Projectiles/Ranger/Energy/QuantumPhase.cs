using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Energy
{
    // The Quantum Rifle's own shot (D-065): an indigo diamond that will not stay one thing. It glitches
    // (half of it a pixel aside), two ghosts of it -- one cyan, one magenta -- swing in and out beside
    // it, and it leaves stray pixels where it was. It ends in a scatter of cyan and magenta squares.
    // Flight, homing and signature (the quantum leap): EnergyHomingBolt.
    public class QuantumPhase : EnergyHomingBolt
    {
        private static readonly Color Indigo = new(122, 92, 255);
        private static readonly Color Cyan = new(80, 240, 255);
        private static readonly Color Magenta = new(255, 80, 216);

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
                ShotFx.Muzzle(Projectile, Indigo);
            }

            if (!Main.dedServ && age % 3 == 0)
            {
                Color stray = age % 2 == 0 ? Cyan : Magenta;
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + Main.rand.NextVector2Circular(7f, 7f), Vector2.Zero, stray, 14));
            }

            Lighting.AddLight(Projectile.Center, 0.4f, 0.3f, 0.9f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override bool PreDraw(ref Color lightColor)
        {
            ShotFx.Ribbon(Projectile, Indigo, Indigo * 0.5f, 2, 0.4f, 90f, jag: 3f);

            // the two ghosts, either side of its flight, swinging in and out
            Vector2 side = Projectile.velocity.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2);
            float swing = 4f + 3f * (float)System.Math.Sin(Projectile.localAI[0] * 0.3f);
            ShotFx.Sprite(Projectile, ShotFx.Light(Cyan, 0.6f), side * swing);
            ShotFx.Sprite(Projectile, ShotFx.Light(Magenta, 0.6f), -side * swing);

            ShotFx.Halo(Projectile.Center, Indigo, 1, 0.3f);
            ProjectileFx.Draw(Projectile, Color.White, 0f);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Flash(Projectile.Center, Indigo, 1, 2, 8);
            ShotFx.Shards(Projectile.Center, Cyan, 4, 2.5f, 0f, 16, size: 2);
            ShotFx.Shards(Projectile.Center, Magenta, 4, 2.5f, 0f, 16, size: 2);
        }
    }
}
