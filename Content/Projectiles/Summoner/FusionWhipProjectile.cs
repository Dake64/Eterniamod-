using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Summoner
{
    public class FusionWhipProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 20;

        protected override float RangeMultiplier => 1.05f;

        protected override Color WhipColor => Color.LightSteelBlue;

        protected override int TagDamage => 12;

        protected override string RequiredSubclass => "Advanced Summoner";

        // Its own crack (D-065, 2026-12-13): beads of pale energy: its tip twinkles, and the crack
        // is a crystal glint.
        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
            ShotFx.Twinkle(tip, new Color(224, 240, 255), 1, 10);
        }

        protected override void Crack(Vector2 tip)
        {
            ShotFx.Twinkle(tip, new Color(224, 240, 255), 4, 16, diagonal: true);
            ParticleBursts.Sparks(tip, WhipColor, 4, 2.5f, 12);
        }
    }
}
