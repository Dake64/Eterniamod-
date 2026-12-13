using Microsoft.Xna.Framework;

namespace Eternia.Content.Projectiles.Ranger.Bows
{
    // The Longbow's own arrow (D-065): the Archer's promotion arrow, a long shaft with gold fletching,
    // the plain look of an arrow. Keeps the ammo's effect: the ammo's arrow wears it.
    public class LongbowArrow : BowArrow
    {
        protected override Color Hue => new(255, 215, 120);
        protected override float Length => 80f;
    }
}
