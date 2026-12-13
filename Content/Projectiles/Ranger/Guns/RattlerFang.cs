using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Guns
{
    // The Rattler SMG's own round (D-065): a snake's fang, dripping venom as it flies. It ends in a
    // splash of venom. Converts its ammo.
    public class RattlerFang : GunRound
    {
        private static readonly Color Venom = new(150, 230, 60);

        protected override Color Hue => Venom;
        protected override Color Core => new(230, 255, 190);
        protected override int Width => 1;
        protected override float Length => 46f;
        protected override float HaloOpacity => 0.15f;

        public override void Fly(Projectile p, int age, bool heavy, Color ammo)
        {
            base.Fly(p, age, heavy, ammo);

            if (!Main.dedServ && age % 9 == 4)
            {
                ShotFx.Shards(p.Center, Venom, 1, 0.3f, 0.12f, 26);
            }
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ShotFx.Shards(p.Center, Venom, 4, 2f, 0.18f, 26);
            ParticleBursts.Flash(p.Center, Venom, 1, 2, 6);
        }
    }
}
