using Terraria;

namespace Eternia.Content.Projectiles.Necromancer
{
    // A fast, flighty demon eye: cheap on life but flits around quickly.
    // Its sprite sits beside this file (tools/gen_summons.ps1).
    public class DemonEyeMinion : BaseNecroMinion
    {
        public override int ManaDrain => 3;
        public override int ReservePercent => 10;
        public override float MoveSpeed => 8f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 28;
            Projectile.height = 28;
        }
    }
}
