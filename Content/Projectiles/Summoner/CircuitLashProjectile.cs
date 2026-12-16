using Microsoft.Xna.Framework;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Summoner
{
    // The Circuit Lash's own whip (D-065, 2026-12-13): a green circuit cable with a spike; the
    // crack arcs like a shorted board. It swung the TechWhipProjectile until then; it keeps that
    // whip's numbers exactly (its segments, its reach, its tag, its subclass) and only looks its
    // own. Sheet from tools/gen_whips.ps1.
    public class CircuitLashProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 22;

        protected override float RangeMultiplier => 1.15f;

        protected override Color WhipColor => new Color(90, 230, 140);

        protected override int TagDamage => 12;

        protected override string RequiredSubclass => "Tech Summoner";

        // No trail: only the crack.
        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
        }

        protected override void Crack(Vector2 tip)
        {
            ShotFx.Crackle(tip, WhipColor, 3, 22f, 8);
            ParticleBursts.Flash(tip, new Color(200, 255, 220), 1, 2, 6);
        }
    }
}
