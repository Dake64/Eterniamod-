using Microsoft.Xna.Framework;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Summoner
{
    // The Revenite Lash's own whip (D-065, 2026-12-13): a revenite chain, green metal with a red
    // spike for a tip; its tip sheds red sparks and the crack throws green and red sparks. It
    // swung the TrainingWhipProjectile until then; it keeps that whip's numbers exactly (its
    // segments, its reach, its tag) and only looks its own. Sheet from tools/gen_whips.ps1.
    public class ReveniteLashProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 14;

        protected override float RangeMultiplier => 0.82f;

        protected override Color WhipColor => new Color(70, 160, 100);

        protected override int TagDamage => 1;

        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
            ParticleSystem.Spawn(new SparkParticle(tip, motion * 0.1f, new Color(230, 80, 80), 10));
        }

        protected override void Crack(Vector2 tip)
        {
            ParticleBursts.Flash(tip, new Color(230, 80, 80), 1, 2, 6);
            ParticleBursts.Sparks(tip, WhipColor, 3, 2.5f, 12);
            ParticleBursts.Sparks(tip, new Color(230, 80, 80), 3, 2.5f, 12);
        }
    }
}
