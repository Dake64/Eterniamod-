using Microsoft.Xna.Framework;

using Terraria;

namespace Eternia.Content.Projectiles.Ranger.Bows
{
    // The Celestial Horizon's own arrow (D-065): an arrow of night sky, a star for a head, leaving
    // little stars that wink out behind it -- the rain it calls. It ends in a star. Converts its ammo.
    public class HorizonArrow : BowArrow
    {
        private static readonly Color Star = new(150, 170, 255);
        private static readonly Color Rose = new(255, 170, 220);

        protected override Color Hue => Star;
        protected override Color Tail => Rose * 0.3f;
        protected override float Length => 90f;

        public override void Fly(Projectile p, int age, bool heavy, Color ammo)
        {
            base.Fly(p, age, heavy, ammo);

            if (age > 4 && age % 9 == 0)
            {
                ShotFx.Twinkle(p.Center - p.velocity * 3f, age % 18 == 0 ? Rose : Star, 2, 16);
            }
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ShotFx.Twinkle(p.Center, Rose, heavy ? 5 : 3, 18);
            ShotFx.Twinkle(p.Center, Star, heavy ? 4 : 2, 14, diagonal: true);
        }
    }
}
