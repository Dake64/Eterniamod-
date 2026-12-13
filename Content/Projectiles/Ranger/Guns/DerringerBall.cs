using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Guns
{
    // The Twin Derringer's own round (D-065): a little brass ball with a glint going round it, on a
    // thread of black-powder smoke. It ends in a puff of smoke and a brass glint. Keeps the ammo's
    // effect: the ammo's bullet wears it.
    public class DerringerBall : GunRound
    {
        private static readonly Color Brass = new(236, 196, 90);
        private static readonly Color Smoke = new(70, 66, 64);

        protected override Color Hue => Brass;
        protected override float Length => 50f;
        protected override int Width => 1;

        public override void Paint(Projectile p, int age, bool heavy, Color ammo)
        {
            ShotFx.Ribbon(p, Smoke, Smoke * 0.2f, 3, 0.5f, 70f, wave: 1.5f, waveLength: 30f, light: false);
            base.Paint(p, age, heavy, ammo);
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ParticleBursts.Puff(p.Center, new Color(110, 104, 100), 4, 30);
            ShotFx.Twinkle(p.Center, Brass, 3, 12);
        }
    }
}
