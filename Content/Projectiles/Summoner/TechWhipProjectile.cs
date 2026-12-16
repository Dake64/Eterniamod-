using Microsoft.Xna.Framework;

using Terraria;

namespace Eternia.Content.Projectiles.Summoner
{
    public class TechWhipProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 22;

        protected override float RangeMultiplier => 1.15f;

        protected override Color WhipColor => Color.Cyan;

        protected override int TagDamage => 12;

        protected override string RequiredSubclass => "Tech Summoner";

        // Its own crack (D-065, 2026-12-13): a banded cable: no trail, and the crack arcs cyan.
        // No trail: only the crack.
        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
        }

        protected override void Crack(Vector2 tip)
        {
            ShotFx.Crackle(tip, new Color(64, 224, 255), 3, 20f, 8);
        }
    }
}
