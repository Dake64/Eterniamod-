using Microsoft.Xna.Framework;

using Terraria;

namespace Eternia.Content.Projectiles.Ranger.Guns
{
    // The Tesla Repeater's own round (D-065): a small blue-white ball of charge, arcs jumping off it
    // as it flies, on a lightning streak. It ends in a crackle. Converts its ammo.
    public class TeslaBead : GunRound
    {
        private static readonly Color Charge = new(140, 200, 255);

        protected override Color Hue => Charge;
        protected override float Length => 60f;

        public override void Fly(Projectile p, int age, bool heavy, Color ammo)
        {
            base.Fly(p, age, heavy, ammo);

            if (age > 0 && age % 8 == 0)
            {
                ShotFx.Crackle(p.Center, Charge, 1, 14f);
            }
        }

        public override void Paint(Projectile p, int age, bool heavy, Color ammo)
        {
            ShotFx.Ribbon(p, Charge, Charge * 0.25f, 1, 0.9f, Length, jag: 3f);
            ShotFx.Halo(p.Center, Charge, 1, 0.3f);
            Body(p, age, Color.White);
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ShotFx.Crackle(p.Center, Charge, 3, 18f);
        }
    }
}
