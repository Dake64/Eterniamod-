using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Bows
{
    // The Corrupt Hunter's own arrow (D-065): an ebonstone arrow of the Corruption, beading golden
    // ichor -- what saps a foe's defense -- that falls from it. It ends in a splash of ichor. Converts
    // its ammo.
    public class BlightArrow : BowArrow
    {
        private static readonly Color Vile = new(150, 90, 200);
        private static readonly Color Ichor = new(255, 210, 60);

        protected override Color Hue => Vile;
        protected override Color Core => Ichor;

        public override void Fly(Projectile p, int age, bool heavy, Color ammo)
        {
            base.Fly(p, age, heavy, ammo);

            if (!Main.dedServ && age % 9 == 3)
            {
                ShotFx.Shards(p.Center, Ichor, 1, 0.3f, 0.14f, 24);
            }
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ShotFx.Shards(p.Center, Ichor, heavy ? 6 : 4, 2f, 0.18f, 26);
            ParticleBursts.Flash(p.Center, Vile, 1, 2, 6);
        }
    }
}
