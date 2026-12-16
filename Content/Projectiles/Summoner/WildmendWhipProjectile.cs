using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Summoner
{
    // The Wildmend Lash (post-Plantera tamer whip, D-053 step 3): a living vine that heals the
    // creatures it passes over (BaseEterniaWhipProjectile reads the heal off the item that swung
    // it). A light tag: it is a shepherd's whip, not a weapon first.
    public class WildmendWhipProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 22;

        protected override float RangeMultiplier => 1.15f;

        protected override Color WhipColor => new Color(120, 210, 110);

        protected override int TagDamage => 8;

        protected override string RequiredSubclass => "Beast Tamer";

        // Its own crack (D-065, 2026-12-13): a living vine with a bloom: petals drift off it, and
        // the crack scatters them.
        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
            ParticleSystem.Spawn(new PixelParticle(tip, new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), 0.3f), new Color(244, 166, 192), 34));
        }

        protected override void Crack(Vector2 tip)
        {
            ParticleBursts.Motes(tip, new Color(244, 166, 192), 5, 8f, 30);
            ParticleBursts.Motes(tip, new Color(120, 210, 110), 3, 8f, 26);
        }
    }
}
