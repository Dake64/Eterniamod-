using Microsoft.Xna.Framework;

using Terraria;

namespace Eternia.Content.Projectiles.Ranger.Bows
{
    // The Mythril Precision Bow's own arrow (D-065): a mythril arrow with a needle head, a glint
    // running down it. A Perfect Shot (the one that punches through armour) ends in a sharp cross of
    // light. Keeps the ammo's effect: the ammo's arrow wears it.
    public class MythrilArrow : BowArrow
    {
        private static readonly Color Mythril = new(80, 230, 190);

        protected override Color Hue => Mythril;
        protected override float Length => 90f;

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            base.Burst(p, heavy, ammo);

            if (heavy)
            {
                ShotFx.Twinkle(p.Center, Mythril, 5, 16);
            }
        }
    }
}
