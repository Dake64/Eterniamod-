using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Guns
{
    // The Singularity Barrage's own round (D-065): a violet bead with a dark heart. Its COLLAPSE (every
    // twentieth) is a black orb with a violet rim that draws motes in as it flies, and ends in a ring
    // the size of its blast, falling inward. Converts its ammo.
    public class CollapseRound : GunRound
    {
        private static readonly Color Violet = new(170, 90, 255);

        protected override Color Hue => Violet;
        protected override float Length => 60f;
        protected override float Grow => 1.8f;

        public override void Fly(Projectile p, int age, bool heavy, Color ammo)
        {
            base.Fly(p, age, heavy, ammo);

            if (heavy && !Main.dedServ && age % 3 == 0)
            {
                Vector2 from = Main.rand.NextVector2CircularEdge(22f, 22f);
                ParticleSystem.Spawn(new PixelParticle(p.Center + from, -from / 10f + p.velocity, Violet, 10));
            }
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            if (heavy)
            {
                // the collapse reaches five tiles (SingularityBarrage)
                ParticleBursts.Ring(p.Center, Violet, 80f, 6f, 18, 2);
                ParticleBursts.Flash(p.Center, Violet, 1, 4, 12);
                ShotFx.Punch(p.Center, 2.5f, 8);
            }
            else
            {
                base.Burst(p, heavy, ammo);
            }
        }
    }
}
