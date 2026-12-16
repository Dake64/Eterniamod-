using Microsoft.Xna.Framework;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Summoner
{
    // The Nullsteel Lash's own whip (D-065, 2026-12-13): a cord of void-steel plates with a violet
    // blade; its tip leaves violet motes and the crack collapses into itself. It swung the
    // TrainingWhipProjectile until then; it keeps that whip's numbers exactly (its segments, its
    // reach, its tag) and only looks its own. Sheet from tools/gen_whips.ps1.
    public class NullsteelLashProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 14;

        protected override float RangeMultiplier => 0.82f;

        protected override Color WhipColor => new Color(150, 90, 230);

        protected override int TagDamage => 1;

        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
            ParticleSystem.Spawn(new PixelParticle(tip, motion * 0.05f, new Color(176, 96, 255), 16));
        }

        protected override void Crack(Vector2 tip)
        {
            ParticleBursts.Ring(tip, new Color(176, 96, 255), 20f, 2f, 12, 1);
            ParticleBursts.Puff(tip, new Color(58, 42, 88), 2, 22);
        }
    }
}
