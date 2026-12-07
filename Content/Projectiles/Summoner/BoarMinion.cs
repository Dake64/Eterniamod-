using Terraria;
using Terraria.ID;

using Eternia.Content.Globals;

namespace Eternia.Content.Projectiles.Summoner
{
    // A heavy tusker. Slower, bulkier, and its charges knock foes back hard.
    public class BoarMinion : BeastMinion
    {
        public override float MoveSpeed => 8f;
        public override float Inertia => 14f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 42;
            Projectile.height = 34;
            Projectile.knockBack = 6f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // The mod's own chill (40% less movement, bosses 15%): until 2026-12-06 this was
            // vanilla's Slow, a PLAYER debuff that did nothing to a foe.
            ElementalStatusGlobalNPC.Chill(target, deep: false, 120);
        }
    }
}
