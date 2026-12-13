using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Bows
{
    // The Nullsteel Repeater's own arrow (D-065): a short repeater bolt of void steel, its violet edge
    // flickering, on a violet thread. It ends in a puff of void. Keeps the ammo's effect: the ammo's
    // arrow wears it.
    public class NullsteelBolt : BowArrow
    {
        private static readonly Color Void = new(176, 96, 255);

        protected override Color Hue => Void;
        protected override float Length => 60f;
        protected override int TicksPerFrame => 3;

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            base.Burst(p, heavy, ammo);
            ParticleBursts.Puff(p.Center, new Color(58, 42, 88), 3, 26);
        }
    }
}
