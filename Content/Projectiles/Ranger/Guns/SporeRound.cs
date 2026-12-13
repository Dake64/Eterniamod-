using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Guns
{
    // The Chlorophyte Autogun's own round (D-065): a green seed-pod that sheds drifting spores -- the
    // spores its weak points burst into. It ends in a puff of spores. Keeps the ammo's effect (a
    // Chlorophyte bullet still seeks): the ammo's bullet wears it.
    public class SporeRound : GunRound
    {
        private static readonly Color Leaf = new(120, 220, 80);
        private static readonly Color Spore = new(200, 255, 140);

        protected override Color Hue => Leaf;
        protected override float Length => 70f;

        public override void Fly(Projectile p, int age, bool heavy, Color ammo)
        {
            base.Fly(p, age, heavy, ammo);

            if (!Main.dedServ && age % 5 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(p.Center + Main.rand.NextVector2Circular(3f, 3f),
                    Main.rand.NextVector2Circular(0.4f, 0.4f) - Vector2.UnitY * 0.2f, Spore, 34));
            }
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ParticleBursts.Motes(p.Center, Spore, 6, 10f, 36);
            ParticleBursts.Flash(p.Center, Leaf, 1, 2, 6);
        }
    }
}
