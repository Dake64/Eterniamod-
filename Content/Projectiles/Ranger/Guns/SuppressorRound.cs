using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Guns
{
    // The Suppressor's own round (D-065): a matte black round that gives almost no light -- the
    // patient gun's. No flash at the barrel, only a breath of smoke; a faint grey wake; it ends in a
    // dull puff. Keeps the ammo's effect: the ammo's bullet wears it.
    public class SuppressorRound : GunRound
    {
        private static readonly Color Steel = new(120, 138, 168);

        protected override Color Hue => Steel;
        protected override int Width => 1;
        protected override float Length => 70f;
        protected override float HaloOpacity => 0f;
        protected override float Glow => 0.08f;

        public override void Fly(Projectile p, int age, bool heavy, Color ammo)
        {
            if (age == 0)
            {
                ParticleBursts.Puff(p.Center, new Color(90, 90, 96), 2, 24);
            }

            Lighting.AddLight(p.Center, 0.03f, 0.04f, 0.05f);
        }

        public override void Paint(Projectile p, int age, bool heavy, Color ammo)
        {
            Accent(p, ammo);
            ShotFx.Ribbon(p, new Color(60, 64, 72), Color.Transparent, 2, 0.6f, 70f, light: false);
            Body(p, age, Color.White);
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ParticleBursts.Puff(p.Center, new Color(96, 96, 104), 3, 26);
        }
    }
}
