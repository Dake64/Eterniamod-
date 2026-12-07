using Terraria;
using Terraria.ID;

using Eternia.Content.Globals;

namespace Eternia.Content.Projectiles.Summoner
{
    // A hulking bruiser. Hits like a truck and shrugs off the front line.
    public class BearMinion : BeastMinion
    {
        public override float MoveSpeed => 8.5f;
        public override float Inertia => 13f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 46;
            Projectile.height = 42;
            Projectile.knockBack = 5f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // The mod's own chill (40% less movement, bosses 15%): until 2026-12-06 this was
            // vanilla's Slow, a PLAYER debuff that did nothing to a foe.
            ElementalStatusGlobalNPC.Chill(target, deep: false, 120);
        }
    }
}
