using Terraria;
using Terraria.ID;

using Eternia.Content.Globals;

namespace Eternia.Content.Projectiles.Summoner
{
    // A soldier fused with a wisp and bound into matter. The last pre-Hardmode legionnaire.
    // BALLAST: slower, but its blows weigh the foe down -- 2 s of the mod's chill.
    public class ArcaneConstructMinion : LegionMinion
    {
        public const int AttackTicks = 36;
        public const int BallastTicks = 120;

        public override int AttackInterval => AttackTicks;
        public override float MoveSpeed => 8.5f;
        public override float Inertia => 13f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 30;
            Projectile.height = 30;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // The mod's own chill (40% less movement, bosses 15%): until 2026-12-06 this was
            // vanilla's Slow, a PLAYER debuff that did nothing to a foe.
            ElementalStatusGlobalNPC.Chill(target, deep: false, BallastTicks);
        }
    }
}
