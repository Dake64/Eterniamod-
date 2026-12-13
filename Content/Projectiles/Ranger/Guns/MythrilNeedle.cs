using Microsoft.Xna.Framework;

using Terraria;

namespace Eternia.Content.Projectiles.Ranger.Guns
{
    // The Mythril Ripper's own round (D-065): a thin needle of mythril on a long hair-fine line --
    // the sight that makes the weak points bigger. Glints wink along its line; it ends in a glint.
    // Keeps the ammo's effect: the ammo's bullet wears it.
    public class MythrilNeedle : GunRound
    {
        private static readonly Color Mythril = new(80, 230, 190);

        protected override Color Hue => Mythril;
        protected override int Width => 1;
        protected override float Length => 130f;
        protected override float HaloOpacity => 0.15f;

        public override void Fly(Projectile p, int age, bool heavy, Color ammo)
        {
            base.Fly(p, age, heavy, ammo);

            if (age > 4 && age % 10 == 0)
            {
                ShotFx.Twinkle(p.Center - p.velocity * 4f, Mythril, 2, 12);
            }
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ShotFx.Twinkle(p.Center, Mythril, 4, 16, diagonal: true);
        }
    }
}
