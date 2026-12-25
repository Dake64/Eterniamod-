using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Summoner.WhipMoves;

namespace Eternia.Content.Projectiles.Summoner
{
    // The Circuit Lash's own whip (D-065, 2026-12-13): a green circuit cable with a spike; the
    // crack arcs like a shorted board. It swung the TechWhipProjectile until then; it keeps that
    // whip's numbers exactly (its segments, its reach, its tag, its subclass) and only looks its
    // own. Sheet from tools/gen_whips.ps1.
    public class CircuitLashProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 22;

        protected override float RangeMultiplier => 1.15f;

        protected override Color WhipColor => new Color(90, 230, 140);

        protected override int TagDamage => 12;

        protected override string RequiredSubclass => "Tech Summoner";

        // PLUGGED IN (D-077, 2026-12-25; Livewire): the first foe it strikes keeps the end of a cable
        // (WhipMoves.PluggedCable); another lash winds it up again, or plugs it into another foe.
        private bool plugged;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);

            if (plugged || !Mine)
            {
                return;
            }

            plugged = true;

            if (StaffSpell.Find<PluggedCable>(Owner)?.ModProjectile is PluggedCable cable)
            {
                cable.Feed(target);
                return;
            }

            Send<PluggedCable>(target.Center, Vector2.Zero, CircuitLash.PulseShare, target.whoAmI + 1, CircuitLash.PlugTicks);
        }

        // No trail: only the crack.
        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
        }

        protected override void Crack(Vector2 tip)
        {
            ShotFx.Crackle(tip, WhipColor, 3, 22f, 8);
            ParticleBursts.Flash(tip, new Color(200, 255, 220), 1, 2, 6);
        }
    }
}
