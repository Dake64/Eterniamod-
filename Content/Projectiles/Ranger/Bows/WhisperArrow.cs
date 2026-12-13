using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Bows
{
    // The Wind Whisper's own arrow (D-065): a pale arrow riding two threads of wind that curl round
    // it -- it keeps speeding up. It ends in a gust. Keeps the ammo's effect: the ammo's arrow wears it.
    public class WhisperArrow : BowArrow
    {
        private static readonly Color Wind = new(200, 245, 255);

        protected override Color Hue => Wind;
        protected override float Length => 90f;
        protected override float HaloOpacity => 0.1f;

        public override void Paint(Projectile p, int age, bool heavy, Color ammo)
        {
            ShotFx.Ribbon(p, Wind, Wind * 0.1f, 1, 0.5f, 80f, wave: 4f, waveLength: 30f);
            ShotFx.Ribbon(p, Wind, Wind * 0.1f, 1, 0.5f, 80f, wave: 4f, waveLength: 30f, phase: MathHelper.Pi);
            base.Paint(p, age, heavy, ammo);
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ParticleBursts.Puff(p.Center, new Color(220, 240, 255), 3, 24);
        }
    }
}
