using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Bows
{
    // The Jungle Stinger's own arrow (D-065): a hornet's stinger on a striped shaft, dripping poison
    // as it flies. It ends in a splash of poison. Converts its ammo.
    public class StingerArrow : BowArrow
    {
        private static readonly Color Poison = new(160, 230, 50);

        protected override Color Hue => Poison;
        protected override Color Core => new(255, 230, 90);

        public override void Fly(Projectile p, int age, bool heavy, Color ammo)
        {
            base.Fly(p, age, heavy, ammo);

            if (!Main.dedServ && age % 10 == 5)
            {
                ShotFx.Shards(p.Center, Poison, 1, 0.3f, 0.12f, 26);
            }
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ShotFx.Shards(p.Center, Poison, heavy ? 6 : 4, 2f, 0.18f, 26);
            ParticleBursts.Flash(p.Center, Poison, 1, 2, 6);
        }
    }
}
