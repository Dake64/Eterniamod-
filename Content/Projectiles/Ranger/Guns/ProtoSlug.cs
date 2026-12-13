using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Guns
{
    // The Railgun Prototype's own round (D-065): a crude slug glowing orange-hot from the rails, on a
    // thick straight wake, spitting sparks. It ends in shrapnel and a small kick of the camera -- the
    // strongest prototype's. Converts its ammo.
    public class ProtoSlug : GunRound
    {
        private static readonly Color Heat = new(255, 150, 60);

        protected override Color Hue => Heat;
        protected override Color Core => new(255, 240, 200);
        protected override int Width => 3;
        protected override float Length => 130f;
        protected override int Trail => 14;

        public override void Fly(Projectile p, int age, bool heavy, Color ammo)
        {
            base.Fly(p, age, heavy, ammo);

            if (!Main.dedServ && age % 3 == 0)
            {
                ParticleSystem.Spawn(new SparkParticle(p.Center, Main.rand.NextVector2Circular(2f, 2f) - p.velocity * 0.1f, Heat, 9));
            }
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ParticleBursts.Flash(p.Center, Heat, 1, 3, 8);
            ShotFx.Shards(p.Center, new Color(150, 140, 130), 4, 3f, 0.2f, 28, glowing: false);
            ShotFx.Punch(p.Center, 1.5f, 8);
        }
    }
}
