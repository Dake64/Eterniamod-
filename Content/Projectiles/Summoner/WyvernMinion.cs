using Terraria;
using Terraria.ID;

using Eternia.Content.NPCs;

namespace Eternia.Content.Projectiles.Summoner
{
    // The Beast Tamer's apex: a soaring wyvern. Blinding speed and deep, bleeding strikes.
    public class WyvernMinion : BeastMinion
    {
        public override float MoveSpeed => 13.5f;
        public override float Inertia => 7f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 40;
            Projectile.height = 38;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // A real wound (BleedGlobalNPC.OpenBeastWound, 6 a second): until 2026-12-06 this was
            // vanilla's Bleeding, a PLAYER debuff -- on a foe the icon showed and nothing bled.
            if (Projectile.owner == Main.myPlayer)
            {
                BleedGlobalNPC.OpenBeastWound(Mod, target, Projectile.owner, 300);
            }
        }
    }
}
