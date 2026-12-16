using Microsoft.Xna.Framework;

using Eternia.Content.Particles;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Buffs;

namespace Eternia.Content.Projectiles.Summoner
{
    // The Tech Summoner's endgame whip. Paints a target for the whole fleet.
    public class OmegaWhipProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 24;

        protected override float RangeMultiplier => 1.3f;

        protected override Color WhipColor => new Color(120, 230, 255);

        protected override int TagDamage => 24;

        protected override string RequiredSubclass => "Tech Summoner";

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);

            // The mod's Electrified: 8 defense off, against every hit (EnergySignatureGlobalNPC). Until
            // 2026-12-06 it was vanilla's, a PLAYER debuff that did nothing to a foe.
            target.AddBuff(ModContent.BuffType<Electrified>(), 240);
        }

        // Its own crack (D-065, 2026-12-13): the last tech whip: arcs off the emitter, and the
        // crack is a ring of light and arcs.
        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
            ShotFx.Crackle(tip, new Color(120, 230, 255), 1, 12f, 6, 3f);
        }

        protected override void Crack(Vector2 tip)
        {
            ParticleBursts.Ring(tip, new Color(120, 230, 255), 3f, 26f, 14, 2);
            ShotFx.Crackle(tip, new Color(224, 176, 64), 3, 24f, 8);
            ParticleBursts.Flash(tip, new Color(200, 245, 255), 1, 3, 8);
        }
    }
}
