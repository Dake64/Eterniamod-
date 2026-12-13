using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Bows
{
    // The Eclipse Recurve's own arrow (D-065): a black arrow with a burning corona round its head --
    // the sun behind the moon -- on a dark ribbon edged in orange. It ends in a dark ring. Converts its
    // ammo.
    public class EclipseArrow : BowArrow
    {
        private static readonly Color Corona = new(255, 150, 40);

        protected override Color Hue => Corona;
        protected override float HaloOpacity => 0.3f;

        public override void Paint(Projectile p, int age, bool heavy, Color ammo)
        {
            ShotFx.Ribbon(p, new Color(30, 16, 24), Color.Transparent, 3, 0.7f, 70f, light: false);
            base.Paint(p, age, heavy, ammo);
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ParticleBursts.Ring(p.Center, Corona, 3f, heavy ? 26f : 16f, 14, 1);
            ParticleBursts.Flash(p.Center, Corona, 1, 2, 6);
        }
    }
}
