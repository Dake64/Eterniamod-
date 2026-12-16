using Microsoft.Xna.Framework;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Summoner
{
    // The Fusion Lash's own whip (D-065, 2026-12-13): a lash of teal energy with a spike; its tip
    // twinkles and the crack opens a ring for the legion. It swung the FusionWhipProjectile until
    // then; it keeps that whip's numbers exactly (its segments, its reach, its tag, its subclass)
    // and only looks its own. Sheet from tools/gen_whips.ps1.
    public class FusionLashProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 20;

        protected override float RangeMultiplier => 1.05f;

        protected override Color WhipColor => new Color(110, 210, 200);

        protected override int TagDamage => 12;

        protected override string RequiredSubclass => "Advanced Summoner";

        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
            ShotFx.Twinkle(tip, WhipColor, 1, 10);
        }

        protected override void Crack(Vector2 tip)
        {
            ShotFx.Twinkle(tip, new Color(224, 255, 248), 4, 16);
            ParticleBursts.Ring(tip, WhipColor, 2f, 18f, 12, 1);
        }
    }
}
