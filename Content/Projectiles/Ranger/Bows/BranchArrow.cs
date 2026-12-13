using Microsoft.Xna.Framework;

using Terraria;

namespace Eternia.Content.Projectiles.Ranger.Bows
{
    // The Hunter's Branch's own arrow (D-065): a whittled twig with a flint head and a leaf for a
    // fletching -- the starter bow's. It ends in chips of wood. Keeps the ammo's effect: the ammo's
    // arrow wears it.
    public class BranchArrow : BowArrow
    {
        protected override Color Hue => new(200, 170, 110);
        protected override float Length => 50f;
        protected override float HaloOpacity => 0f;
        protected override float Glow => 0.05f;

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ShotFx.Shards(p.Center, new Color(140, 100, 60), 3, 2f, 0.2f, 24, glowing: false);
        }
    }
}
