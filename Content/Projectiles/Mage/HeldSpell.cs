using System;
using System.IO;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ModLoader;

namespace Eternia.Content.Projectiles.Mage
{
    // A SPELL YOU HOLD (D-077, 2026-12-24): it stays while its caster keeps the button down -- a line being
    // drawn, a tornado being steered, a circle opening in the sky -- and does what it was held for when they
    // let go. The staff stays up and turned to the cursor; every beat of its use time costs its mana, as if
    // it were cast again, and out of mana it is let go.
    //
    // The caster's client decides and tells the rest: whether it is still held, and where the staff points.
    public abstract class HeldSpell : StaffSpell
    {
        private bool letGo;
        private float aim;
        private int paid;

        // A held spell's item: another in the hand lets go of it.
        protected abstract bool Holds(Item item);

        // Can it be let go yet? (A tap is held at least this long.)
        protected virtual int AtLeast => 4;

        // Is its button still down? (On the caster's client.) The left one, unless it says otherwise.
        protected virtual bool Down(Player owner) => owner.channel;

        // Held this long, it goes by itself (0: never).
        protected virtual int AtMost => 0;

        protected bool Held => !letGo;

        // How long it has been held, at the caster's own pace: 1 for each use of the staff.
        protected float Uses { get; private set; }

        protected int HeldTicks { get; private set; }

        // The ticks a use takes, with the caster's speed.
        protected int Beat { get; private set; } = 20;

        protected Vector2 Aim => aim.ToRotationVector2();

        protected Vector2 Shoulder => Owner.RotatedRelativePoint(Owner.MountedCenter);

        protected Vector2 Head(float reach = 40f) => Shoulder + Aim * reach;

        protected sealed override void Lives()
        {
            if (Held)
            {
                Hold();
            }

            Goes();
        }

        // Every tick, held or not; and once, on every client, as it is let go.
        protected abstract void Goes();
        protected virtual void LetGo() { }

        private void Hold()
        {
            Player owner = Owner;

            if (!owner.active || owner.dead || !Holds(owner.HeldItem))
            {
                Release();
                return;
            }

            Beat = System.Math.Max(1, (int)CombinedHooks.TotalUseTime(owner.HeldItem.useTime, owner, owner.HeldItem));
            Projectile.localNPCHitCooldown = Every;

            if (Mine)
            {
                float to = (Main.MouseWorld - owner.MountedCenter).ToRotation();

                if (HeldTicks == 0 || System.Math.Abs(MathHelper.WrapAngle(to - aim)) > 0.06f && HeldTicks % 5 == 0)
                {
                    aim = to;
                    Projectile.netUpdate = true;
                }

                bool off = !Down(owner) || owner.noItems || owner.CCed;

                if (off && HeldTicks >= AtLeast || AtMost > 0 && HeldTicks >= AtMost || !Pays(owner))
                {
                    Release();
                    return;
                }
            }

            HeldTicks++;
            Uses += 1f / Beat;
            Projectile.timeLeft = System.Math.Max(Projectile.timeLeft, 60);
            owner.itemAnimation = owner.itemTime = 2;

            if (System.Math.Abs(Aim.X) > 0.05f)
            {
                owner.ChangeDir(Aim.X < 0f ? -1 : 1);
            }

            owner.itemRotation = MathHelper.WrapAngle(aim - (owner.direction < 0 ? MathHelper.Pi : 0f));
        }

        // The use that began it was paid; every one after is paid as it comes.
        private bool Pays(Player owner)
        {
            if ((int)Uses <= paid)
            {
                return true;
            }

            paid = (int)Uses;
            return !Costs || Pay(owner);
        }

        // What a use costs, paid as it comes: its mana (a curse pays in Cursed Energy: Curses.HeldCurse).
        protected virtual bool Pay(Player owner) => owner.CheckMana(owner.HeldItem, pay: true);

        // Does holding it on cost more?
        protected virtual bool Costs => true;

        protected void Release()
        {
            if (letGo)
            {
                return;
            }

            letGo = true;
            LetGo();

            if (Mine)
            {
                Projectile.netUpdate = true;
            }
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(letGo);
            writer.Write(aim);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            bool gone = reader.ReadBoolean();
            aim = reader.ReadSingle();

            if (gone && !letGo)
            {
                letGo = true;
                LetGo();
            }
        }
    }
}
