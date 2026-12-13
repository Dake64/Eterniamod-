using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Guns
{
    // The Scrap Pistol's own round (D-065): a bent rusty bolt, tumbling, shedding rust sparks. Its
    // heavy round (every fifth) is drawn bigger and sheds twice the sparks. It ends in scrap that
    // falls. Keeps the ammo's effect: the ammo's bullet wears it.
    public class ScrapShot : GunRound
    {
        private static readonly Color Rust = new(214, 120, 60);
        private static readonly Color Iron = new(130, 120, 112);

        protected override Color Hue => Rust;
        protected override float Length => 60f;
        protected override float HaloOpacity => 0.15f;
        protected override int TicksPerFrame => 3;

        public override void Fly(Projectile p, int age, bool heavy, Color ammo)
        {
            base.Fly(p, age, heavy, ammo);

            if (!Main.dedServ && age % (heavy ? 3 : 6) == 0)
            {
                ParticleSystem.Spawn(new SparkParticle(p.Center, -p.velocity * 0.15f + Main.rand.NextVector2Circular(1.5f, 1.5f), Rust, 10));
            }
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            base.Burst(p, heavy, ammo);
            ShotFx.Shards(p.Center, Iron, heavy ? 5 : 3, 2.5f, 0.2f, 28, glowing: false);
        }
    }
}
