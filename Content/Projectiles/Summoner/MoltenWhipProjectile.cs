using Microsoft.Xna.Framework;

using Eternia.Content.Particles;

using Terraria;
using Terraria.ID;

namespace Eternia.Content.Projectiles.Summoner
{
    // Hellstone whip. The best pre-Hardmode lash -- sets tagged foes ablaze.
    public class MoltenWhipProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 20;

        protected override float RangeMultiplier => 1.1f;

        protected override Color WhipColor => Color.OrangeRed;

        protected override int TagDamage => 9;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);

            target.AddBuff(BuffID.OnFire, 240);
        }

        // Its own crack (D-065, 2026-12-13): a hot chain: embers rise off it, and the crack throws
        // a spray of them.
        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
            ParticleSystem.Spawn(new PixelParticle(tip, new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), -Main.rand.NextFloat(0.5f, 1.1f)), new Color(255, 170, 60), 22));
        }

        protected override void Crack(Vector2 tip)
        {
            ParticleBursts.Flash(tip, new Color(255, 128, 32), 1, 3, 8);
            ShotFx.Shards(tip, new Color(255, 180, 70), 6, 2.5f, -0.04f, 24);
        }
    }
}
