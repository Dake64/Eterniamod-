using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Ranger.LabMoves;

namespace Eternia.Content.Projectiles.Ranger.Guns
{
    // The Electromagnetic Rifle's own round (D-065): a long white dart in a blue field, on a long,
    // ruler-straight line, flicking sparks off both sides. It ends in sparks thrown back. Converts its
    // ammo.
    //
    // ai[0] its pole (D-077): above zero north and red, below it south and blue; 0 neither.
    public class FieldDart : GunRound
    {
        private static readonly Color Field = new(120, 190, 255);

        protected override Color Hue => Projectile == null || Projectile.ai[0] == 0f ? Field : PoleMark.Tone(Projectile.ai[0]);
        protected override float Length => 140f;
        protected override int Trail => 14;

        public override void Fly(Projectile p, int age, bool heavy, Color ammo)
        {
            base.Fly(p, age, heavy, ammo);

            if (!Main.dedServ && age % 5 == 0)
            {
                Vector2 side = Forward(p).RotatedBy(MathHelper.PiOver2) * (age % 10 == 0 ? 1f : -1f);
                ParticleSystem.Spawn(new SparkParticle(p.Center, side * 2f - p.velocity * 0.1f, Hue, 8));
            }
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ParticleBursts.Flash(p.Center, Hue, 1, 2, 6);
            ShotFx.Cone(p.Center, -p.velocity, Hue, 5, 4f, 0.6f);
        }
    }
}
