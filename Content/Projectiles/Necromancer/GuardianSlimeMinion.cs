using Terraria;

namespace Eternia.Content.Projectiles.Necromancer
{
    // A lesser echo of King Slime: tanky, slow, reserves a lot of life.
    // Its sprite sits beside this file (tools/gen_summons.ps1).
    public class GuardianSlimeMinion : BaseNecroMinion
    {
        public override int ManaDrain => 8;
        public override int ReservePercent => 30;
        public override float MoveSpeed => 5f;
        public override bool IsBossEcho => true;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 44;
            Projectile.height = 44;
        }
    }
}
