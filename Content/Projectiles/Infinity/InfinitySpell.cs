using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Infinity
{
    // A SPELL OF PURE MANA (D-077, 2026-12-24): what the Infinity arsenal casts in place of a bolt. It is a
    // StaffSpell with no element. ai[0] its number among its kin, ai[1] its state, ai[2] whatever else it
    // must tell the other screens.
    public abstract class InfinitySpell : StaffSpell
    {
        protected override bool HasElement => false;
    }
}
