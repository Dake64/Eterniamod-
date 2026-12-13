using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Guns
{
    // The Autoloader's own round (D-065): a buckshot slug in a spinning brass band, on a twin wake.
    // It ends in a fan of sparks and the band's brass flying off. Keeps the ammo's effect: the ammo's
    // bullet wears it.
    public class AutoloaderSlug : GunRound
    {
        private static readonly Color Brass = new(255, 176, 70);

        protected override Color Hue => Brass;
        protected override float Length => 56f;
        protected override int Width => 1;
        protected override int TicksPerFrame => 3;

        public override void Paint(Projectile p, int age, bool heavy, Color ammo)
        {
            ShotFx.Ribbon(p, Brass, Brass * 0.2f, 1, 0.6f, 50f, offset: 3f);
            ShotFx.Ribbon(p, Brass, Brass * 0.2f, 1, 0.6f, 50f, offset: -3f);
            base.Paint(p, age, heavy, ammo);
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ParticleBursts.Flash(p.Center, Brass, 1, 2, 6);
            ShotFx.Cone(p.Center, -p.velocity, Brass, 6, 4f, 1.3f, 12);
            ShotFx.Shards(p.Center, new Color(200, 150, 60), 2, 2f, 0.2f, 24, glowing: false);
        }
    }
}
