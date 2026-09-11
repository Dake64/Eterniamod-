using Terraria;

namespace Eternia.Content.Projectiles.Necromancer
{
    // A slow, heavy zombie: reserves more life but drains little mana.
    // Its sprite sits beside this file (tools/gen_summons.ps1).
    public class ZombieMinion : BaseNecroMinion
    {
        public override int ManaDrain => 4;
        public override int ReservePercent => 20;
        public override float MoveSpeed => 4.5f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 34;
            Projectile.height = 42;
        }
    }
}
