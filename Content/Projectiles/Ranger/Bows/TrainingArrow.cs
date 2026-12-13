using Microsoft.Xna.Framework;

namespace Eternia.Content.Projectiles.Ranger.Bows
{
    // The Training Bow's own arrow (D-065): a practice arrow with a blunt head and white fletching, the
    // plainest look. Keeps the ammo's effect: the ammo's arrow wears it.
    public class TrainingArrow : BowArrow
    {
        protected override Color Hue => new(230, 230, 220);
        protected override float Length => 50f;
        protected override float HaloOpacity => 0f;
        protected override float Glow => 0.05f;
    }
}
