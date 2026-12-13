using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Guns
{
    // The Frost Sweeper's own round (D-065): a sliver of ice that glints, trailing a cold mist. It
    // shatters into ice that falls, and a glint. Converts its ammo.
    public class FrostShard : GunRound
    {
        private static readonly Color Ice = new(150, 220, 255);
        private static readonly Color Mist = new(200, 240, 255);

        protected override Color Hue => Ice;
        protected override Color Tail => new Color(80, 140, 255) * 0.3f;
        protected override float Length => 60f;

        public override void Fly(Projectile p, int age, bool heavy, Color ammo)
        {
            base.Fly(p, age, heavy, ammo);

            if (!Main.dedServ && age % 6 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(p.Center, Main.rand.NextVector2Circular(0.5f, 0.5f), Mist, 22));
            }
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ShotFx.Shards(p.Center, Ice, 4, 2.5f, 0.2f, 28);
            ShotFx.Twinkle(p.Center, Mist, 3, 12, diagonal: true);
        }
    }
}
