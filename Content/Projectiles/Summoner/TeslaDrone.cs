using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Buffs;

using Eternia.Content.Tech;

namespace Eternia.Content.Projectiles.Summoner
{
    // The best pre-Hardmode build. Its bolts electrify what they hit.
    public class TeslaDrone : DroneMinion
    {
        public override SuitKind Suit => SuitKind.Tesla;
        public override int ShotCooldown => 38;
        public override float ShotSpeed => 12f;
        public override float Range => 640f;

        protected override void ConfigureShot(Projectile shot)
        {
            if (shot.ModProjectile is DroneLaser laser)
            {
                // The mod's Electrified (8 defense off): vanilla's is a PLAYER debuff and did
                // nothing to a foe until 2026-12-06.
                laser.DebuffType = ModContent.BuffType<Electrified>();
                laser.DebuffTime = 120;
            }
        }
    }
}
