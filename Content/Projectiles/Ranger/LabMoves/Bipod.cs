using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.GunMoves;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Projectiles.Ranger.LabMoves
{
    // THE RAILGUN PROTOTYPE ON ITS LEGS (D-077, 2026-12-24): planted, you do not walk; two lines close on what you aim at,
    // and when they are one the shot is the one it was built for. It throws you back and folds the legs.
    // Walk, jump or fall and they fold by themselves.
    //
    // ai[0] where it points; ai[1] 0 planted, 1 it fired whole (its trace is seen), 2 folded.
    public class Bipod : GunSpell
    {
        private const int Trace = 26;

        private static readonly Color Rail = new Color(255, 176, 84);
        private static readonly Color Hot = new Color(255, 244, 214);
        private static readonly Color Leg = new Color(150, 160, 180);
        private static readonly Color Dark = new Color(24, 26, 36);
        private static readonly Color Far = new Color(92, 40, 30);

        private bool closed;
        private int since;
        private Vector2 muzzle;

        protected override int Lasts => 30;

        public override bool? CanDamage() => false;

        public override bool ShouldUpdatePosition() => false;

        public bool Planted => State == 0f;

        // 0 the legs just down, 1 the two lines are one.
        public float Focus => Planted ? MathHelper.Clamp((Age - 6) / (float)RailgunPrototype.FocusTicks, 0f, 1f) : 0f;

        private Vector2 Way => Projectile.ai[0].ToRotationVector2();

        private Vector2 At => Shoulder + new Vector2(0f, 7f * Owner.gravDir) + Way * 6f;

        // Where its barrel ends (the shot's start).
        public Vector2 Muzzle => At + Way * 61f + Way.RotatedBy(Way.X < 0f ? MathHelper.PiOver2 : -MathHelper.PiOver2) * 9f;

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item149 with { Volume = 0.8f, Pitch = -0.3f }, Projectile.Center);

            if (Mine)
            {
                Projectile.ai[0] = (Main.MouseWorld - Owner.MountedCenter).ToRotation();
            }
        }

        // It fired: whole, its trace stays a moment; else the legs only fold. On the shooter's client.
        public void Fired(bool whole)
        {
            Projectile.Center = Muzzle;
            State = whole ? 1f : 2f;
            Projectile.netUpdate = true;
        }

        protected override void Lives()
        {
            Player owner = Owner;

            if (!Planted)
            {
                if (since++ == 0)
                {
                    muzzle = Projectile.Center;
                    Projectile.timeLeft = State == 1f ? Trace : 10;
                }

                return;
            }

            if (Mine)
            {
                bool walks = owner.controlLeft || owner.controlRight || owner.controlJump || owner.velocity.Y != 0f;

                if (owner.dead || owner.HeldItem.ModItem is not RailgunPrototype || walks || owner.CCed)
                {
                    State = 2f;
                    Projectile.netUpdate = true;
                    SoundEngine.PlaySound(SoundID.Item149 with { Volume = 0.5f, Pitch = 0.2f }, Projectile.Center);
                    return;
                }

                float to = (Main.MouseWorld - owner.MountedCenter).ToRotation();

                if (Math.Abs(MathHelper.WrapAngle(to - Projectile.ai[0])) > 0.02f)
                {
                    Projectile.ai[0] = to;
                    Projectile.netUpdate |= Age % 6 == 0;
                }
            }

            Projectile.timeLeft = 30;
            Projectile.Center = owner.Center;
            owner.velocity.X = 0f;
            Moves.TakeGun();

            if (Math.Abs(Way.X) > 0.05f)
            {
                owner.ChangeDir(Way.X < 0f ? -1 : 1);
            }

            float arm = Projectile.ai[0] - MathHelper.PiOver2;
            owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, arm);
            owner.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.ThreeQuarters, arm);

            if (!closed && Focus >= 1f)
            {
                closed = true;
                SoundEngine.PlaySound(SoundID.MaxMana with { Volume = 0.6f, Pitch = 0.5f }, Muzzle);
                ShotFx.Twinkle(Muzzle, Hot, 7, 16);
            }

            Lighting.AddLight(Muzzle, 0.5f * Focus, 0.32f * Focus, 0.14f * Focus);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Planted)
            {
                Stands(lightColor);
            }
            else if (State == 1f && since > 0)
            {
                Trail();
            }

            return false;
        }

        private void Stands(Color light)
        {
            float down = Math.Min(1f, Age / 8f), focus = Focus;
            Vector2 at = At, way = Way, hinge = at + way * 40f;
            float floor = ShieldFloor(hinge);

            // the legs, from under the rails to the floor
            ArtCells.Begin();

            for (int i = -1; i <= 1; i += 2)
            {
                Vector2 foot = new Vector2(hinge.X + i * 11f * down, MathHelper.Lerp(hinge.Y + 8f, floor, down));
                ArtCells.Line(hinge, foot, i < 0 ? Leg : Color.Lerp(Leg, Dark, 0.4f), 2);
                ArtCells.Line(foot - new Vector2(4f, 0f), foot + new Vector2(4f, 0f), Leg, 1);
            }

            ArtCells.End(LitAt(hinge, 0.2f), Dark);
            Item gun = Owner.HeldItem;

            if (gun.ModItem is RailgunPrototype held)
            {
                DrawGun(gun, at, Projectile.ai[0], held.HeldGrip, light, held.HeldFrame(Owner));
            }

            // the two lines: they close as they are looked along
            if (!Mine)
            {
                return;
            }

            float open = (1f - focus) * (1f - focus) * 0.3f;
            ArtCells.Begin();

            for (int i = -1; i <= 1; i += 2)
            {
                Vector2 look = way.RotatedBy(open * i);

                for (float s = 8f; s < 760f; s += focus >= 1f ? 2f : 8f)
                {
                    Vector2 dot = Muzzle + look * s;

                    if (Collision.SolidCollision(dot - Vector2.One, 2, 2))
                    {
                        break;
                    }

                    ArtCells.Dot(dot, Glow(focus >= 1f ? Hot : Rail, (focus >= 1f ? 0.8f : 0.5f) * (1f - s / 780f)));
                }
            }

            ArtCells.End(Color.White, Color.Transparent);
        }

        private static float ShieldFloor(Vector2 at) => Guardian.ShieldGround.Floor(at.X, at.Y, 1, 4) ?? at.Y + 26f;

        // The hole it left in the air: a straight burn, and a thread turning round it.
        private void Trail()
        {
            float t = since / (float)Trace, fade = 1f - t;
            Vector2 way = Way, side = way.RotatedBy(MathHelper.PiOver2);
            ArtCells.Begin();

            for (float s = 0f; s < 900f; s += 2f)
            {
                Vector2 at = muzzle + way * s;

                if (s % 16f == 0f && Collision.SolidCollision(at - Vector2.One, 2, 2))
                {
                    break;
                }

                float r = 4f + 12f * t, a = s * 0.09f + since * 0.1f;
                ArtCells.Dot(at + side * r * (float)Math.Sin(a), Math.Cos(a) > 0.0 ? Rail : Far);
                ArtCells.Dot(at, t < 0.3f ? Color.White : Rail, t < 0.4f ? 2 : 1);
            }

            ArtCells.End(Color.White, Far, fade);
        }
    }
}
