using Microsoft.Xna.Framework;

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
    }
}
