using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Buffs;

namespace Eternia.Content.Projectiles.Summoner
{
    // Golem fused with construct, refined into arc energy. Blistering speed; strikes electrify.
    public class ArcSentinelMinion : LegionMinion
    {
        public override float MoveSpeed => 13f;
        public override float Inertia => 8f;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // The mod's Electrified: 8 defense off, against every hit (EnergySignatureGlobalNPC). Until
            // 2026-12-06 it was vanilla's, a PLAYER debuff that did nothing to a foe.
            target.AddBuff(ModContent.BuffType<Electrified>(), 120);
        }
    }
}
