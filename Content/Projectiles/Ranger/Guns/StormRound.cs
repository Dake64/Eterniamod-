using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Guns
{
    // The Storm Minigun's own round (D-065): a yellow bolt on a jagged streak. Its THUNDER ROUND is a
    // ball of lightning, drawn bigger, crackling as it flies, and it ends in a thunderclap that
    // shakes the screen a little. Converts its ammo.
    public class StormRound : GunRound
    {
        private static readonly Color Bolt = new(255, 240, 120);

        protected override Color Hue => Bolt;
        protected override float Length => 70f;
        protected override float Grow => 1.6f;

        public override void Fly(Projectile p, int age, bool heavy, Color ammo)
        {
            base.Fly(p, age, heavy, ammo);

            if (heavy && age % 6 == 0)
            {
                ShotFx.Crackle(p.Center, Bolt, 2, 18f);
            }
        }

        public override void Paint(Projectile p, int age, bool heavy, Color ammo)
        {
            ShotFx.Ribbon(p, Bolt, Bolt * 0.3f, heavy ? 2 : 1, 0.9f, heavy ? 110f : 70f, jag: heavy ? 4f : 2.5f);
            ShotFx.Halo(p.Center, Bolt, heavy ? 2 : 1, heavy ? 0.4f : 0.2f);
            Body(p, age, Color.White, heavy ? Grow : 1f);
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ShotFx.Crackle(p.Center, Bolt, heavy ? 4 : 2, heavy ? 30f : 16f);

            if (heavy)
            {
                ParticleBursts.Flash(p.Center, Bolt, 1, 3, 10);
                ShotFx.Punch(p.Center, 2f, 8);
            }
        }
    }
}
