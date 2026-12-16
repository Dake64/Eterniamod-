using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;

namespace Eternia.Content.Projectiles.Summoner
{
    // Jungle whip. Its barbs poison whatever they tag.
    public class ThornWhipProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 18;

        protected override float RangeMultiplier => 1f;

        protected override Color WhipColor => Color.OliveDrab;

        protected override int TagDamage => 5;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);

            target.AddBuff(BuffID.Poisoned, 300);
        }

        // Its own crack (D-065, 2026-12-13): a thorny vine: it sheds leaves, and the crack throws
        // thorns.
        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
            ShotFx.Shards(tip, new Color(150, 200, 70), 1, 0.4f, 0.08f, 30, glowing: false);
        }

        protected override void Crack(Vector2 tip)
        {
            ShotFx.Shards(tip, new Color(120, 160, 50), 5, 2.5f, 0.15f, 24, glowing: false);
            ShotFx.Twinkle(tip, new Color(190, 230, 110), 2, 10);
        }
    }
}
