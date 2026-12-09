using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Buffs;

using Eternia.Content.Tech;

namespace Eternia.Content.Projectiles.Summoner
{
    // The engineer's masterpiece. Relentless fire, long reach, piercing bolts -- a full fleet of
    // these is the Tech Summoner's endgame.
    public class OmegaDrone : DroneMinion
    {
        public override SuitKind Suit => SuitKind.Omega;
        public override int ShotCooldown => 24;
        public override float ShotSpeed => 16f;
        public override float Range => 780f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 34;
            Projectile.height = 34;
        }

        protected override void ConfigureShot(Projectile shot)
        {
            shot.penetrate = 2;
            shot.scale = 1.2f;

            if (shot.ModProjectile is DroneLaser laser)
            {
                // The mod's Electrified (8 defense off): vanilla's is a PLAYER debuff and did
                // nothing to a foe until 2026-12-06.
                laser.DebuffType = ModContent.BuffType<Electrified>();
                laser.DebuffTime = 180;
            }
        }
    }
}
