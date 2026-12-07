using Terraria;
using Terraria.ID;

using Eternia.Content.NPCs;

namespace Eternia.Content.Projectiles.Summoner
{
    // An apex predator. Fast, savage bites that bleed foes and feed a little life back to the
    // Tamer.
    public class SabertoothMinion : BeastMinion
    {
        public override float MoveSpeed => 11.5f;
        public override float Inertia => 9f;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // A real wound (BleedGlobalNPC.OpenBeastWound, 6 a second): until 2026-12-06 this was
            // vanilla's Bleeding, a PLAYER debuff -- on a foe the icon showed and nothing bled.
            if (Projectile.owner == Main.myPlayer)
            {
                BleedGlobalNPC.OpenBeastWound(Mod, target, Projectile.owner, 240);
            }

            Player owner = Main.player[Projectile.owner];

            if (owner.whoAmI == Main.myPlayer &&
                owner.statLife < owner.statLifeMax2 &&
                Main.rand.NextBool(4))
            {
                owner.statLife += 2;
                owner.HealEffect(2);
            }
        }
    }
}
