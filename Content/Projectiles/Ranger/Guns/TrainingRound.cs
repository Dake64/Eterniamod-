using Microsoft.Xna.Framework;

namespace Eternia.Content.Projectiles.Ranger.Guns
{
    // The Training Pistol's own round (D-065): a bright practice round, the plain look -- a gold
    // streak, a white core, sparks where it ends. Keeps the ammo's effect: the ammo's bullet wears it.
    public class TrainingRound : GunRound
    {
        protected override Color Hue => new(255, 226, 120);
        protected override float Length => 64f;
    }
}
