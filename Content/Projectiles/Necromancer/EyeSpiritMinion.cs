using Terraria;

namespace Eternia.Content.Projectiles.Necromancer
{
    // A lesser echo of the Eye of Cthulhu: fast, flighty, moderate cost.
    // Its sprite sits beside this file (tools/gen_summons.ps1).
    public class EyeSpiritMinion : BaseNecroMinion
    {
        public override int ManaDrain => 6;
        public override int ReservePercent => 20;
        public override float MoveSpeed => 9f;
        public override bool IsBossEcho => true;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 36;
            Projectile.height = 36;
        }
    }
}
