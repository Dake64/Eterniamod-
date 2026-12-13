using Microsoft.Xna.Framework;

using Terraria;

namespace Eternia.Content.Projectiles.Ranger.Guns
{
    // The Chatterbox's own round (D-065): a white-hot pellet that rattles as it flies, on a short
    // streak -- a scattergun's, fired up close. It ends in a spit of sparks. Keeps the ammo's effect:
    // the ammo's bullet wears it.
    public class ChatterPellet : GunRound
    {
        protected override Color Hue => new(255, 186, 110);
        protected override Color Core => new(255, 250, 230);
        protected override float Length => 34f;
        protected override float HaloOpacity => 0.18f;
        protected override int TicksPerFrame => 2;

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ShotFx.Cone(p.Center, -p.velocity, ammo.A > 0 ? ammo : Hue, 4, 3.5f, 1.2f, 10);
        }
    }
}
