using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Buffs;

namespace Eternia.Content.Projectiles.Summoner
{
    // Golem fused with construct, refined into arc energy. Blistering speed.
    // DISCHARGE: its strike electrifies -- the foe loses 8 defense for 4 s, against every hit of
    // anyone's, which a swarm of many blows feels most.
    public class ArcSentinelMinion : LegionMinion
    {
        public const int AttackTicks = 36;
        public const int DischargeTicks = 240;

        public override int AttackInterval => AttackTicks;
        public override float LungeSpeed => 19f;
        public override float MoveSpeed => 13f;
        public override float Inertia => 8f;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // The mod's Electrified: 8 defense off, against every hit (EnergySignatureGlobalNPC). Until
            // 2026-12-06 it was vanilla's, a PLAYER debuff that did nothing to a foe.
            target.AddBuff(ModContent.BuffType<Electrified>(), DischargeTicks);
        }
    }
}
