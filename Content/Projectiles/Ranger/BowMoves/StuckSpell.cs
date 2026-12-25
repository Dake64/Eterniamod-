using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Eternia.Content.Projectiles.Ranger.BowMoves
{
    // WHAT STAYS IN THE FOE AN ARROW STRUCK (D-077, 2026-12-24): a hive, a thread of blood, a skin of ice. It
    // rides at the same place of it; the arrows after it feed it, and it strikes that foe when it is told to
    // (Blow). One of each kind a foe, each archer their own.
    //
    // ai[0] the foe (index plus one), ai[1] how much it has been fed. Its velocity is where on the foe it is:
    // it never moves by it.
    public abstract class StuckSpell : BowSpell
    {
        private int striking;

        protected NPC Foe => FoeOf(Projectile.ai[0]);

        // Ticks since an arrow last fed it (each client's own count).
        protected int Rested { get; private set; }

        public override bool ShouldUpdatePosition() => false;

        // The one of this kind a player has in a foe, or null.
        public static T In<T>(Player player, NPC foe) where T : StuckSpell
        {
            int type = ModContent.ProjectileType<T>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == player.whoAmI && p.type == type && (int)p.ai[0] == foe.whoAmI + 1)
                {
                    return p.ModProjectile as T;
                }
            }

            return null;
        }

        // Sticks one where the arrow struck. On the archer's client.
        public static T Stick<T>(Projectile arrow, NPC foe, float state = 1f, float third = 0f) where T : StuckSpell
        {
            Vector2 at = Vector2.Clamp(arrow.Center, foe.position + new Vector2(4f), foe.BottomRight - new Vector2(4f));
            int made = Projectile.NewProjectile(arrow.GetSource_FromThis(), at, at - foe.Center, ModContent.ProjectileType<T>(), Math.Max(1, arrow.damage), arrow.knockBack,
                arrow.owner, foe.whoAmI + 1f, state, third);
            return made >= 0 && made < Main.maxProjectiles ? Main.projectile[made].ModProjectile as T : null;
        }

        // Another arrow in it: its whole life again.
        public void Feed(float most)
        {
            State = Math.Min(State + 1f, most);
            Rested = 0;
            Projectile.timeLeft = Lasts;
            Projectile.netUpdate = true;
        }

        // It strikes its foe, once, this hard. On the archer's client.
        public void Blow(float damage)
        {
            Projectile.damage = Math.Max(1, (int)(damage + 0.5f));
            striking = 2;
            Anew();
        }

        protected bool Striking => striking > 0;

        public override bool? CanDamage() => striking > 0 ? null : false;

        public override bool? CanHitNPC(NPC target) => target.whoAmI + 1 == (int)Projectile.ai[0] ? null : false;

        protected sealed override void Lives()
        {
            striking = Math.Max(0, striking - 1);
            Rested++;
            NPC foe = Foe;

            if (foe == null)
            {
                Lost();
                return;
            }

            Projectile.Center = foe.Center + Projectile.velocity;
            Rides(foe);
        }

        // Every tick in the foe; and every tick once it is gone (it goes too, unless it says otherwise).
        protected abstract void Rides(NPC foe);

        protected virtual void Lost() => Projectile.Kill();
    }
}
