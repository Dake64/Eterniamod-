using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Bows
{
    // The Frostpiercer's own arrow (D-065): an arrow of clear ice with a frosted head, trailing a
    // cold mist. It shatters into ice that falls; a Perfect Shot (the freeze) ends in a frost glint.
    // Converts its ammo.
    public class RimeArrow : BowArrow
    {
        private static readonly Color Ice = new(150, 220, 255);
        private static readonly Color Mist = new(210, 245, 255);

        protected override Color Hue => Ice;
        protected override Color Tail => new Color(80, 140, 255) * 0.3f;

        public override void Fly(Projectile p, int age, bool heavy, Color ammo)
        {
            base.Fly(p, age, heavy, ammo);

            if (!Main.dedServ && age % 6 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(p.Center, Main.rand.NextVector2Circular(0.4f, 0.4f), Mist, 24));
            }
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ShotFx.Shards(p.Center, Ice, heavy ? 6 : 4, 2.5f, 0.2f, 28);

            if (heavy)
            {
                ShotFx.Twinkle(p.Center, Mist, 5, 18, diagonal: true);
            }
        }
    }
}
