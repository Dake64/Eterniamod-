using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Curses
{
    // WHAT A CURSE WEAPON CASTS IN PLACE OF A BOLT (D-077, 2026-12-24): a nail, a word, a skull that waits to
    // bite... A StaffSpell with no element. ai[0] the Cursed Energy each foe struck hands back, ai[1] its
    // state, ai[2] whatever else it must tell the other screens. It comes from the weapon or from another curse,
    // so the hexes and the Ritualist's Shadowflame reach it (CurseSpellGlobalProjectile).
    public abstract class CurseSpell : StaffSpell
    {
        protected override bool HasElement => false;

        protected CursedMagePlayer Cursed => Owner.GetModPlayer<CursedMagePlayer>();

        protected ref float Third => ref Projectile.ai[2];

        protected virtual int Refund => (int)Projectile.ai[0];

        protected sealed override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Mine)
            {
                HandBack(Owner, Refund);
            }

            Curses(target, hit, damageDone);
        }

        protected virtual void Curses(NPC target, NPC.HitInfo hit, int damageDone) { }

        // The Cursed Energy a hit hands back, to a Mage and nobody else. On the caster's client.
        public static void HandBack(Player player, int energy)
        {
            var cursed = player.GetModPlayer<CursedMagePlayer>();

            if (energy > 0 && cursed.IsActiveMage())
            {
                cursed.GainEnergy(energy);
            }
        }

        // Another curse out of this one, a share of its blow; it hands no Energy back.
        protected Projectile Leave<T>(Vector2 at, Vector2 velocity, float share, float state = 0f, float third = 0f) where T : ModProjectile
        {
            int made = Projectile.NewProjectile(Projectile.GetSource_FromThis(), at, velocity, ModContent.ProjectileType<T>(),
                System.Math.Max(1, (int)(Projectile.damage * share + 0.5f)), Projectile.knockBack, Projectile.owner, 0f, state, third);

            return made >= 0 && made < Main.maxProjectiles ? Main.projectile[made] : null;
        }

        // A foe by its place in the list plus one, as a curse carries it (0: none); null when it is gone.
        protected static NPC FoeOf(float index)
        {
            int i = (int)index - 1;
            return i >= 0 && i < Main.maxNPCs && Main.npc[i].active && !Main.npc[i].dontTakeDamage ? Main.npc[i] : null;
        }
    }
}
