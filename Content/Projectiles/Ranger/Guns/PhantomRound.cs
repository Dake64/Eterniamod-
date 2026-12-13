using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Guns
{
    // The Spectral Shredder's own round (D-065): a pale wisp that passes through cover, swaying on a
    // ghostly ribbon, two faded echoes of itself behind. It ends in a breath of spirit. Converts its
    // ammo.
    public class PhantomRound : GunRound
    {
        private static readonly Color Spirit = new(150, 240, 255);

        protected override Color Hue => Spirit;
        protected override float Length => 90f;
        protected override int TicksPerFrame => 5;

        public override void Paint(Projectile p, int age, bool heavy, Color ammo)
        {
            ShotFx.Ribbon(p, Spirit, Spirit * 0.1f, 3, 0.45f, Length, wave: 3f, waveLength: 40f);
            ShotFx.Halo(p.Center, Spirit, 1, 0.3f);

            Vector2 back = -Forward(p);

            for (int i = 2; i >= 1; i--)
            {
                Body(p, age + i * 3, ShotFx.Light(Spirit, 0.35f / i), 1f, back * 8f * i);
            }

            Body(p, age, Color.White);
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ParticleBursts.Motes(p.Center, Spirit, 5, 8f, 30);
            ParticleBursts.Flash(p.Center, Spirit, 1, 2, 8);
        }
    }
}
