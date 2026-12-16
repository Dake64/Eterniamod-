using Microsoft.Xna.Framework;

using Eternia.Content.Particles;

using Terraria;
using Terraria.ID;

namespace Eternia.Content.Projectiles.Summoner
{
    // The Advanced Summoner's endgame whip. Mark one foe and the entire legion erases it.
    public class LegionWhipProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 24;

        protected override float RangeMultiplier => 1.3f;

        protected override Color WhipColor => new Color(190, 140, 255);

        protected override int TagDamage => 24;

        protected override string RequiredSubclass => "Advanced Summoner";

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);

            target.AddBuff(BuffID.ShadowFlame, 240);
        }

        // Its own crack (D-065, 2026-12-13): the legion's lilac blade: sparks off it, and the crack
        // is a cross of light.
        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
            ParticleSystem.Spawn(new SparkParticle(tip, motion * 0.1f, new Color(240, 224, 255), 10));
        }

        protected override void Crack(Vector2 tip)
        {
            ShotFx.Twinkle(tip, new Color(240, 224, 255), 5, 16);
            ParticleBursts.Ring(tip, WhipColor, 2f, 18f, 12, 1);
        }
    }
}
