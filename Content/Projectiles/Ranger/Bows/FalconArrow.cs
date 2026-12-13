using Microsoft.Xna.Framework;

using Terraria;

namespace Eternia.Content.Projectiles.Ranger.Bows
{
    // The Falcon Bow's own arrow (D-065): an arrow fletched with a falcon's barred feathers, on a
    // swift white streak. It ends in a loose feather or two. Keeps the ammo's effect: the ammo's arrow
    // wears it.
    public class FalconArrow : BowArrow
    {
        protected override Color Hue => new(235, 220, 190);
        protected override float Length => 70f;
        protected override float HaloOpacity => 0.1f;

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ShotFx.Shards(p.Center, new Color(150, 110, 70), heavy ? 3 : 2, 1.2f, 0.05f, 44, glowing: false);
        }
    }
}
