using Microsoft.Xna.Framework;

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
    }
}
