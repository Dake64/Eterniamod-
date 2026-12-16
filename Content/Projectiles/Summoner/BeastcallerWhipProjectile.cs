using Microsoft.Xna.Framework;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Summoner
{
    // The Beastcaller Whip's own whip (D-065, 2026-12-13): a leather lash with a bone grip and a
    // claw, green with the call; the crack rings out like a call to the pack. It swung the
    // BeastWhipProjectile until then; it keeps that whip's numbers exactly (its segments, its
    // reach, its tag, its subclass) and only looks its own. Sheet from tools/gen_whips.ps1.
    public class BeastcallerWhipProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 18;

        protected override float RangeMultiplier => 0.95f;

        protected override Color WhipColor => new Color(150, 200, 90);

        protected override int TagDamage => 12;

        protected override string RequiredSubclass => "Beast Tamer";

        // No trail: only the crack.
        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
        }

        protected override void Crack(Vector2 tip)
        {
            ParticleBursts.Ring(tip, WhipColor, 3f, 22f, 14, 1);
            ParticleBursts.Motes(tip, new Color(200, 240, 150), 4, 8f, 24);
        }
    }
}
