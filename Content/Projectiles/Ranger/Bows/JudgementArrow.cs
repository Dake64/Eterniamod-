using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Bows
{
    // The Temple Judgement's own arrow (D-065): a Lihzahrd arrow, its head a little sun glyph that
    // flares as it flies. It ends in a flare; a Perfect Shot (the shockwave) in a ring of sunlight.
    // Converts its ammo.
    public class JudgementArrow : BowArrow
    {
        private static readonly Color Sun = new(255, 190, 60);

        protected override Color Hue => Sun;
        protected override Color Tail => new Color(200, 80, 20) * 0.3f;
        protected override int Width => 2;

        public override void Paint(Projectile p, int age, bool heavy, Color ammo)
        {
            base.Paint(p, age, heavy, ammo);
            ShotFx.Flare(p.Center, Sun, (heavy ? 4 : 2) + age / 8 % 2, 0.7f);
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ParticleBursts.Flash(p.Center, Sun, 1, heavy ? 4 : 2, 8);

            if (heavy)
            {
                ParticleBursts.Ring(p.Center, Sun, 4f, 40f, 16, 2);
            }
        }
    }
}
