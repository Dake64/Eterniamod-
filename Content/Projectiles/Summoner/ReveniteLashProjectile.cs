using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Summoner.WhipMoves;

namespace Eternia.Content.Projectiles.Summoner
{
    // The Revenite Lash's own whip (D-065, 2026-12-13): a revenite chain, green metal with a red
    // spike for a tip; its tip sheds red sparks and the crack throws green and red sparks. It
    // swung the TrainingWhipProjectile until then; it keeps that whip's numbers exactly (its
    // segments, its reach, its tag) and only looks its own. Sheet from tools/gen_whips.ps1.
    public class ReveniteLashProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 14;

        protected override float RangeMultiplier => 0.82f;

        protected override Color WhipColor => new Color(70, 160, 100);

        protected override int TagDamage => 1;

        // THE SOUL CORD (D-077, 2026-12-25; Kurapika's chain): the first foe it strikes is joined to the nearest of
        // your creatures by a chain of soul light, and the creature flies along it (WhipMoves.CreatureLeap).
        private static readonly List<Projectile> Pack = new List<Projectile>();
        private bool joined;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);

            if (joined || !Mine)
            {
                return;
            }

            joined = true;
            WhipPack.Near(Projectile.owner, target.Center, ReveniteLash.CordReach, 1, Pack);

            foreach (Projectile creature in Pack)
            {
                Send<CreatureLeap>(creature.Center, Vector2.Zero, ReveniteLash.CordShare, target.whoAmI + 1, creature.identity, CreatureLeap.Cord);
            }
        }

        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
            ParticleSystem.Spawn(new SparkParticle(tip, motion * 0.1f, new Color(230, 80, 80), 10));
        }

        protected override void Crack(Vector2 tip)
        {
            ParticleBursts.Flash(tip, new Color(230, 80, 80), 1, 2, 6);
            ParticleBursts.Sparks(tip, WhipColor, 3, 2.5f, 12);
            ParticleBursts.Sparks(tip, new Color(230, 80, 80), 3, 2.5f, 12);
        }
    }
}
