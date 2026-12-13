using Microsoft.Xna.Framework;

namespace Eternia.Content.Projectiles.Ranger.Bows
{
    // The Revenite Longbow's own arrow (D-065): a revenite arrow, green metal with a red head, on a
    // green thread. Keeps the ammo's effect: the ammo's arrow wears it.
    public class ReveniteArrow : BowArrow
    {
        protected override Color Hue => new(90, 190, 120);
        protected override Color Core => new(255, 120, 110);
        protected override float Length => 70f;
    }
}
