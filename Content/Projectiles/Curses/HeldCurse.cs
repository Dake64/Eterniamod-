using Terraria;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Curses
{
    // A CURSE YOU HOLD (D-077, 2026-12-24): a HeldSpell that lives on Cursed Energy -- each beat of the weapon's use
    // time costs a cast's, and out of it the curse is let go. ai[0] the Energy a foe struck hands back.
    public abstract class HeldCurse : HeldSpell
    {
        protected override bool HasElement => false;

        protected sealed override bool Pay(Player owner)
        {
            var cursed = owner.GetModPlayer<CursedMagePlayer>();
            return owner.HeldItem.ModItem is CurseWeapon weapon && cursed.ConsumeEnergy(cursed.EnergyCostOf(weapon.EnergyCost));
        }

        protected virtual int Refund => (int)Projectile.ai[0];

        protected sealed override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Mine)
            {
                CurseSpell.HandBack(Owner, Refund);
            }

            Curses(target, hit, damageDone);
        }

        protected virtual void Curses(NPC target, NPC.HitInfo hit, int damageDone) { }
    }
}
