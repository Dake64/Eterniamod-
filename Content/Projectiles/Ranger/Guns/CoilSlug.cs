using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Guns
{
    // The Coil Pistol's own round (D-065): a copper slug thrown by a magnet, a blue field ring
    // left behind it every little while. It ends in blue sparks. Converts its ammo.
    public class CoilSlug : GunRound
    {
        private static readonly Color Field = new(90, 170, 255);

        protected override Color Hue => Field;
        protected override float Length => 60f;

        public override void Fly(Projectile p, int age, bool heavy, Color ammo)
        {
            base.Fly(p, age, heavy, ammo);

            if (!Main.dedServ && age > 0 && age % 12 == 0)
            {
                ParticleSystem.Spawn(new RingParticle(p.Center, Field, 2f, 8f, 12, 1));
            }
        }
    }
}
