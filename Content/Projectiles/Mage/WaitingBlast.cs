using System;

using Microsoft.Xna.Framework;

using Terraria;

namespace Eternia.Content.Projectiles.Mage
{
    // SOMETHING LEFT IN THE WORLD THAT GOES OFF WHEN IT IS SET OFF (D-077): the Ember Spark's dust, the Spark
    // Rod's crackers. Until then it hurts nobody. Its place in the chain -- first, second... -- decides
    // how hard it strikes and how long after the first it goes. The caster's client sets it off.
    public abstract class WaitingBlast : StaffSpell
    {
        protected const int BlastTicks = 18;

        protected bool Blown => State > 0f;

        protected int Link => Math.Max(0, (int)State - 1);

        // Ticks since it burst: below zero while the fire is on its way.
        protected int Burst => (int)Projectile.localAI[1] - 1 - Delay(Link);

        protected float Radius => Reach * Projectile.scale;

        protected override int MostFoes => 5;

        protected abstract float Reach { get; }

        protected abstract float ShareOf(int link);

        protected virtual int Delay(int link) => 0;

        // Until it is set off; and the tick it bursts, on every client.
        protected abstract void Waits();
        protected abstract void Bursts();
        protected virtual void Burning(float t) { }

        public static void Blow(Projectile p, int link)
        {
            if (p.ai[1] > 0f)
            {
                return;
            }

            p.ai[1] = 1f + link;
            p.netUpdate = true;
        }

        protected sealed override void Lives()
        {
            if (!Blown)
            {
                Waits();
                return;
            }

            if (Projectile.localAI[1]++ == 0f)
            {
                Projectile.timeLeft = Delay(Link) + BlastTicks;
                Projectile.tileCollide = false;
            }

            Projectile.velocity *= 0f;

            if (Burst == 0)
            {
                Bursts();
            }
            else if (Burst > 0 && !Main.dedServ)
            {
                Burning(Burst / (float)BlastTicks);
            }
        }

        public override bool? CanDamage() => Blown && Burst is >= 0 and < 4 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            CircleHits(targetHitbox, Projectile.Center, Radius);

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= ShareOf(Link);
            modifiers.HitDirectionOverride = target.Center.X < Projectile.Center.X ? -1 : 1;
        }
    }
}
