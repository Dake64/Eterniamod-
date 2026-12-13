using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Guns
{
    // The Vortex Ripper's own round (D-065): a long lance of vortex light on the longest, straightest
    // wake of the guns -- the far point is never out of reach -- with motes spun off its sides. It
    // ends in a ring and a spray thrown back. Converts its ammo.
    public class VortexLance : GunRound
    {
        private static readonly Color Vortex = new(80, 255, 200);

        protected override Color Hue => Vortex;
        protected override Color Tail => new Color(20, 120, 110) * 0.4f;
        protected override int Width => 3;
        protected override float Length => 160f;
        protected override int Trail => 16;

        public override void Fly(Projectile p, int age, bool heavy, Color ammo)
        {
            base.Fly(p, age, heavy, ammo);

            if (!Main.dedServ && age % 4 == 0)
            {
                Vector2 side = Forward(p).RotatedBy(MathHelper.PiOver2) * (age % 8 == 0 ? 1f : -1f);
                ParticleSystem.Spawn(new PixelParticle(p.Center, side * 1.2f, Vortex, 16));
            }
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ParticleBursts.Ring(p.Center, Vortex, 4f, 24f, 14, 1);
            ShotFx.Cone(p.Center, -p.velocity, Vortex, 5, 4f, 0.8f);
        }
    }
}
