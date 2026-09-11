using Terraria;

namespace Eternia.Content.Projectiles.Necromancer
{
    // The starter undead: a balanced melee skeleton. Unlocked by default in the
    // Grimoire. Its sprite sits beside this file (tools/gen_summons.ps1).
    public class SkeletonMinion : BaseNecroMinion
    {
        public override int ManaDrain => 5;
        public override int ReservePercent => 15;
        public override float MoveSpeed => 6f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 32;
            Projectile.height = 40;
        }
    }
}
