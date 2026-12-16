using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Summoner
{
    // Early pre-Hardmode whip. Open to any Summoner (the Beast Tamer does not exist yet).
    public class LeatherWhipProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 16;

        protected override float RangeMultiplier => 0.9f;

        protected override Color WhipColor => Color.SaddleBrown;

        protected override int TagDamage => 3;

        // Its own crack (D-065, 2026-12-13): a leather popper: no trail, and the crack is a sharp
        // pop of dust.
        // No trail: only the crack.
        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
        }

        protected override void Crack(Vector2 tip)
        {
            ParticleBursts.Flash(tip, new Color(255, 240, 220), 1, 2, 5);
            ParticleBursts.Puff(tip, new Color(170, 130, 90), 3, 20);
        }
    }
}
