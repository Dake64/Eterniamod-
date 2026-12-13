using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Bows
{
    // The Crimson Hunter's own arrow (D-065): a crimstone arrow with a vein running down it, shedding
    // drops of blood -- the life its critical hits siphon back. It ends in a splash of blood.
    // Converts its ammo.
    public class BloodArrow : BowArrow
    {
        private static readonly Color Blood = new(220, 40, 50);

        protected override Color Hue => Blood;
        protected override Color Core => new(255, 150, 150);

        public override void Fly(Projectile p, int age, bool heavy, Color ammo)
        {
            base.Fly(p, age, heavy, ammo);

            if (!Main.dedServ && age % 9 == 6)
            {
                ShotFx.Shards(p.Center, Blood, 1, 0.3f, 0.16f, 24, glowing: false);
            }
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ShotFx.Shards(p.Center, Blood, heavy ? 6 : 4, 2.2f, 0.2f, 26, glowing: false);
            ParticleBursts.Flash(p.Center, Blood, 1, 2, 6);
        }
    }
}
