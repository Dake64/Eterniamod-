using Microsoft.Xna.Framework;

using Terraria;

namespace Eternia.Content.Projectiles.Ranger.Bows
{
    // The Chlorophyte Sniper Bow's own arrow (D-065): a chlorophyte arrow on a long, hair-fine green
    // sight line -- it nudges its aim. It ends in a green glint. Keeps the ammo's effect (a Chlorophyte
    // arrow still seeks): the ammo's arrow wears it.
    public class SniperArrow : BowArrow
    {
        private static readonly Color Leaf = new(120, 230, 90);

        protected override Color Hue => Leaf;
        protected override float Length => 140f;
        protected override int Trail => 14;

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            base.Burst(p, heavy, ammo);
            ShotFx.Twinkle(p.Center, Leaf, heavy ? 4 : 3, 12);
        }
    }
}
