using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Summoner
{
    public class TrainingWhipProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 14;

        protected override float RangeMultiplier => 0.82f;

        protected override Color WhipColor => Color.MediumPurple;

        protected override int TagDamage => 1;

        // Its own crack (D-065, 2026-12-13): a plain cord: a mote off the knot, a small pop of
        // dust.

        protected override void Crack(Vector2 tip)
        {
            ParticleBursts.Puff(tip, new Color(200, 190, 220), 2, 18);
            ParticleBursts.Flash(tip, WhipColor, 1, 2, 5);
        }
    }
}
