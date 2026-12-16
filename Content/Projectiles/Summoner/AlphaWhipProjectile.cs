using Microsoft.Xna.Framework;

using Eternia.Content.Particles;

using Terraria;

using Eternia.Content.NPCs;
using Eternia.Content.Taming;

namespace Eternia.Content.Projectiles.Summoner
{
    // The Beast Tamer's endgame whip: long reach, a heavy summon tag, and the deepest beast wound.
    public class AlphaWhipProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 24;

        protected override float RangeMultiplier => 1.35f;

        protected override Color WhipColor => new Color(255, 140, 40);

        protected override int TagDamage => 26;

        protected override string RequiredSubclass => "Beast Tamer";

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);

            // A combat whip opens the beast wound (D-053 rule 8: the Bloodfang, the Feral, the Savage and
            // the Alpha's) -- the blood that fills Ferocity. Until 2026-12-09 this one, the last of them,
            // opened none (found writing the guide, step 10): the wound's longest, 8 s.
            if (Projectile.owner == Main.myPlayer)
            {
                BleedGlobalNPC.OpenBeastWound(Mod, target, Projectile.owner, PrimalFormRules.WoundMaxTicks);
            }
        }

        // Its own crack (D-065, 2026-12-13): the alpha's lash: golden sparks off the claw, and the
        // crack is a roar -- a wide ring.
        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
            ParticleSystem.Spawn(new SparkParticle(tip, motion * 0.1f, new Color(255, 208, 96), 10));
        }

        protected override void Crack(Vector2 tip)
        {
            ParticleBursts.Ring(tip, new Color(255, 208, 96), 4f, 30f, 14, 2);
            ParticleBursts.Sparks(tip, new Color(255, 160, 60), 6, 3f, 14);
        }
    }
}
