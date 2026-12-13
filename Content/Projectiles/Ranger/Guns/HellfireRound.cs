using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Guns
{
    // The Hellfire Repeater's own round (D-065): a slug wrapped in flame, on a licking ribbon of
    // fire, shedding embers that rise. It ends in a burst of fire and embers. Converts its ammo.
    public class HellfireRound : GunRound
    {
        private static readonly Color Fire = new(255, 126, 30);
        private static readonly Color Ember = new(255, 200, 90);

        protected override Color Hue => Fire;
        protected override Color Tail => new Color(170, 30, 10) * 0.4f;
        protected override Color Core => Ember;
        protected override int Width => 3;
        protected override float Length => 90f;
        protected override int TicksPerFrame => 3;
        protected override float Glow => 0.5f;

        public override void Fly(Projectile p, int age, bool heavy, Color ammo)
        {
            base.Fly(p, age, heavy, ammo);

            if (!Main.dedServ && age % 4 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(p.Center + Main.rand.NextVector2Circular(3f, 3f),
                    new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), -Main.rand.NextFloat(0.6f, 1.4f)), Ember, 26));
            }
        }

        public override void Paint(Projectile p, int age, bool heavy, Color ammo)
        {
            ShotFx.Ribbon(p, Fire, Fire * 0.2f, 2, 0.5f, 70f, wave: 2.5f, waveLength: 18f);
            base.Paint(p, age, heavy, ammo);
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ParticleBursts.Flash(p.Center, Fire, 1, 3, 9);
            ShotFx.Shards(p.Center, Ember, 5, 2.5f, -0.04f, 30);
        }
    }
}
