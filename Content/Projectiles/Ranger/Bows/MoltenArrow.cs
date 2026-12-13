using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Bows
{
    // The Molten Longbow's own arrow (D-065): a hellstone arrow, its head glowing, a licking ribbon of
    // fire behind and embers that rise. It ends in a puff of fire. Converts its ammo.
    public class MoltenArrow : BowArrow
    {
        private static readonly Color Fire = new(255, 120, 30);
        private static readonly Color Ember = new(255, 200, 90);

        protected override Color Hue => Fire;
        protected override Color Core => Ember;
        protected override int Width => 2;
        protected override float Glow => 0.45f;

        public override void Fly(Projectile p, int age, bool heavy, Color ammo)
        {
            base.Fly(p, age, heavy, ammo);

            if (!Main.dedServ && age % (heavy ? 3 : 5) == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(p.Center + Main.rand.NextVector2Circular(3f, 3f),
                    new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), -Main.rand.NextFloat(0.5f, 1.2f)), Ember, 24));
            }
        }

        public override void Paint(Projectile p, int age, bool heavy, Color ammo)
        {
            ShotFx.Ribbon(p, Fire, Fire * 0.2f, 2, 0.45f, 60f, wave: 2f, waveLength: 18f);
            base.Paint(p, age, heavy, ammo);
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ParticleBursts.Flash(p.Center, Fire, 1, heavy ? 4 : 2, 8);
            ShotFx.Shards(p.Center, Ember, heavy ? 6 : 3, 2f, -0.04f, 26);
        }
    }
}
