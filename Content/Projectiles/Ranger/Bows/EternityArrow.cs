using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Bows
{
    // The Eternal Horizon's own arrow (D-065): the Archer's last arrow, white and gold, its head the
    // Soul's crystal; motes of the four class colours fall from it as it flies. It ends in a burst of
    // the four colours. Converts its ammo.
    public class EternityArrow : BowArrow
    {
        private static readonly Color Gold = new(255, 230, 150);
        private static readonly Color[] Classes =
        {
            new(230, 60, 60), new(80, 220, 110), new(90, 150, 255), new(200, 110, 255),
        };

        protected override Color Hue => Gold;
        protected override int Width => 2;
        protected override float Length => 100f;
        protected override float HaloOpacity => 0.3f;

        public override void Fly(Projectile p, int age, bool heavy, Color ammo)
        {
            base.Fly(p, age, heavy, ammo);

            if (!Main.dedServ && age % 4 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(p.Center, Main.rand.NextVector2Circular(0.6f, 0.6f), Classes[age / 4 % 4], 26));
            }
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            for (int i = 0; i < Classes.Length; i++)
            {
                ParticleBursts.Sparks(p.Center, Classes[i], heavy ? 3 : 2, 2.5f, 16);
            }

            ParticleBursts.Flash(p.Center, Gold, 1, heavy ? 4 : 2, 8);
        }
    }
}
