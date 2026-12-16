using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Summoner
{
    public class BeastWhipProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 18;

        protected override float RangeMultiplier => 0.95f;

        protected override Color WhipColor => Color.SandyBrown;

        protected override int TagDamage => 12;

        protected override string RequiredSubclass => "Beast Tamer";

        // Its own crack (D-065, 2026-12-13): a hide lash with a claw: the crack rakes three claw
        // marks along the swing.
        private Vector2 lastMotion;

        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
            lastMotion = motion;
        }

        protected override void Crack(Vector2 tip)
        {
            ShotFx.Cone(tip, lastMotion, new Color(240, 224, 192), 3, 5f, 0.25f, 10);
            ParticleBursts.Puff(tip, new Color(200, 170, 120), 2, 20);
        }
    }
}
