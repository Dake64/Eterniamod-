using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Bows
{
    // The Dragonbone Bow's own arrow (D-065): a bone arrow with a fin of a fletching, wrapped in the
    // sea-green spirit of the dragon it looses, which sways behind it. It ends in a breath of spirit.
    // Converts its ammo.
    public class DragonboneArrow : BowArrow
    {
        private static readonly Color Spirit = new(80, 230, 200);

        protected override Color Hue => Spirit;
        protected override float Length => 90f;

        public override void Paint(Projectile p, int age, bool heavy, Color ammo)
        {
            ShotFx.Ribbon(p, Spirit, Spirit * 0.1f, 3, 0.4f, 90f, wave: 3f, waveLength: 36f);
            base.Paint(p, age, heavy, ammo);
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ParticleBursts.Motes(p.Center, Spirit, heavy ? 8 : 5, 8f, 28);
        }
    }
}
