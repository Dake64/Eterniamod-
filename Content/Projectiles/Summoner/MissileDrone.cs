using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Tech;

namespace Eternia.Content.Projectiles.Summoner
{
    // The post-Plantera build (D-054, step 3): a launcher platform. Its missiles seek the nearest foe
    // and burst, throwing what the blast catches away (DroneMissile). Its suit is the shoulder
    // launcher (SuitWeapon).
    public class MissileDrone : DroneMinion
    {
        public override SuitKind Suit => SuitKind.Missile;
        public override int ShotCooldown => 52;
        public override float ShotSpeed => 7f;
        public override float Range => 720f;

        protected override int ShotType => ModContent.ProjectileType<DroneMissile>();

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 32;
            Projectile.height = 32;
        }
    }
}
