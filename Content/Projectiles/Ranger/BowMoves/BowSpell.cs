using Terraria;
using Terraria.ModLoader;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Ranger.BowMoves
{
    // WHAT A BOW DOES BESIDES ITS ARROW (D-077, 2026-12-24): a falcon, a wall of fire, two dragons coiled round a
    // shot... A StaffSpell with no element that strikes as an ARROW of the archer's: the distance, the prey and
    // the Concentration read it like any other (ArcherGlobalProjectile), and the bow's own arrow hooks leave
    // it alone (ArcherBowGlobalProjectile.OnSpawn). ai[0], ai[1] and ai[2] mean whatever each one says.
    public abstract class BowSpell : StaffSpell
    {
        protected override bool HasElement => false;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.arrow = true;
        }

        // A foe by its place in the list plus one, as a shot carries it (0: none); null when it is gone.
        protected static NPC FoeOf(float index)
        {
            int i = (int)index - 1;
            return i >= 0 && i < Main.maxNPCs && Main.npc[i].active && !Main.npc[i].dontTakeDamage ? Main.npc[i] : null;
        }
    }
}
