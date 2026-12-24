using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Fighter;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Fighter.Moves
{
    // THE THORNFISTS CLIMB (D-077): the right click leaps at the cursor, and the first foe in the way is
    // climbed -- the fighter hangs from it by the claws, going wherever it goes, tearing. Its body does
    // not hurt whoever is on it; everything else does. Jumping lets go with a KICK that throws the
    // fighter clear, and so does the time running out.
    //
    // Where the fighter is, is their own client's to say, like any player's place.
    //
    // own: 0 the leap, 1 the climb, 2 the kick.
    public class ThornClimb : FistMove
    {
        private const int Leap = 0, Climb = 1, Kick = 2;
        private const int LeapFor = 12;         // ticks the leap pushes

        private static readonly Color Leaf = new Color(176, 236, 88);
        private static readonly Color Thorn = new Color(236, 224, 178);
        private static readonly Color Sap = new Color(84, 132, 44);

        private float side;

        protected override bool Wields(Item item) => item.ModItem is ThornfistGauntlets;

        protected override bool Flips => Own == Kick;

        protected override float Worth => Own == Kick ? 1f : ThornfistGauntlets.TearShare;

        protected override void Start() => SoundEngine.PlaySound(SoundID.Item17 with { Pitch = -0.3f, Volume = 0.7f }, Owner.Center);

        protected override void Move()
        {
            bool mine = Projectile.owner == Main.myPlayer;
            Reach = 20f;

            switch (Own)
            {
                case Leap:
                {
                    // both claws out in front
                    Angle = Aim;
                    Hand = Shoulder + Aim.ToRotationVector2() * 15f;
                    OtherHand = Shoulder + (Aim - Facing * 0.5f).ToRotationVector2() * 13f;
                    OtherAngle = Aim - Facing * 0.4f;
                    Lean = 0.45f;
                    Legs = 5;

                    if (!mine)
                    {
                        return;
                    }

                    if (Age < LeapFor)
                    {
                        Owner.velocity = Aim.ToRotationVector2() * ThornfistGauntlets.LeapSpeed;
                        Owner.fallStart = (int)(Owner.position.Y / 16f);

                        if (FistEffects.Within(Owner, Aim.ToRotationVector2(), 30f, 1.5f) is NPC foe)
                        {
                            Foe = foe.whoAmI;
                            Owner.velocity = foe.velocity;
                            Turn(Climb, ThornfistGauntlets.ClimbTicks);
                            UseFor(ThornfistGauntlets.ClimbTicks);
                            Move();
                            return;
                        }
                    }
                    else if (ReachesTick(LeapFor))
                    {
                        Owner.velocity *= 0.45f;
                    }

                    return;
                }

                case Climb:
                {
                    if (Held is not NPC held)
                    {
                        if (mine)
                        {
                            Turn(Kick, ThornfistGauntlets.KickTicks);
                            UseFor(ThornfistGauntlets.KickTicks);
                            Move();
                        }

                        return;
                    }

                    Owner.GetModPlayer<FistMovePlayer>().Touch(Foe);

                    if (mine && !Cling(held))
                    {
                        Move();     // it let go
                        return;
                    }

                    // one claw digs as the other tears down
                    float beat = Age % ThornfistGauntlets.TearEvery / (float)ThornfistGauntlets.TearEvery;
                    bool odd = (Age / ThornfistGauntlets.TearEvery & 1) == 1;
                    float down = MathHelper.Lerp(-0.95f, 0.75f, EaseOut(beat * 1.8f));
                    float into = held.Center.X >= Owner.Center.X ? 0f : MathHelper.Pi;
                    float way = into == 0f ? 1f : -1f;
                    Angle = into + way * (odd ? down : -0.5f);
                    Hand = Shoulder + Angle.ToRotationVector2() * 15f;
                    OtherAngle = into + way * (odd ? -0.5f : down);
                    OtherHand = Shoulder + OtherAngle.ToRotationVector2() * 15f;
                    Lean = 0.15f + 0.12f * (float)Math.Sin(beat * MathHelper.Pi);
                    Legs = 5;
                    return;
                }

                default:
                {
                    if (mine && ReachesTick(1))
                    {
                        float away = side == 0f ? -Facing : side;
                        Owner.velocity = new Vector2(away * 6.5f, -7.5f * Owner.gravDir);
                        Owner.fallStart = (int)(Owner.position.Y / 16f);
                    }

                    if (Held != null)
                    {
                        Owner.GetModPlayer<FistMovePlayer>().Touch(Foe);
                    }

                    // a somersault away from it
                    Lean = -MathHelper.TwoPi * EaseOut(T);
                    float turn = Lean * Facing;
                    Angle = (Facing > 0 ? 0f : MathHelper.Pi) + turn;
                    Hand = Shoulder + new Vector2(Facing * 9f, 5f).RotatedBy(turn);
                    OtherHand = Shoulder + new Vector2(Facing * 5f, 8f).RotatedBy(turn);
                    OtherAngle = Angle;
                    Legs = 5;
                    return;
                }
            }
        }

        // The fighter goes where the foe goes: at its side, or on its back if there is a wall at its side.
        // False: it lets go.
        private bool Cling(NPC foe)
        {
            if (side == 0f)
            {
                side = Owner.Center.X < foe.Center.X ? -1f : 1f;
                Projectile.ai[2] = side < 0f ? 0f : MathHelper.Pi;
                Projectile.netUpdate = true;
            }

            Vector2 at = foe.Center + new Vector2(side * (foe.width / 2f + 6f), -Math.Min(foe.height * 0.12f, 16f));

            if (Collision.SolidCollision(at - Owner.Size / 2f, Owner.width, Owner.height))
            {
                at = new Vector2(foe.Center.X, foe.position.Y - Owner.height / 2f + 12f);
            }

            bool far = Vector2.DistanceSquared(at, Owner.Center) > 220f * 220f;      // it teleported
            bool jumps = Owner.controlJump && Owner.releaseJump && Age > 4;

            if (far || jumps || Age >= Duration - 1 || Collision.SolidCollision(at - Owner.Size / 2f, Owner.width, Owner.height))
            {
                Projectile.damage = (int)(Projectile.damage * ThornfistGauntlets.KickDamage + 0.5f);
                Turn(Kick, ThornfistGauntlets.KickTicks);
                UseFor(ThornfistGauntlets.KickTicks);
                return false;
            }

            Owner.Center = Vector2.Lerp(Owner.Center, at, 0.45f);
            Owner.velocity = foe.velocity;
            Owner.fallStart = (int)(Owner.position.Y / 16f);

            if (Age % ThornfistGauntlets.TearEvery == 0)
            {
                Again();
            }

            return true;
        }

        protected override bool Cuts => Own == Climb ? Age % ThornfistGauntlets.TearEvery is >= 2 and <= 5 : Own == Kick && Age <= 4;

        // Only the one it is on.
        public override bool? CanHitNPC(NPC target) => target.whoAmI == Foe ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => true;

        protected override int StopTicks(NPC.HitInfo hit) => 0;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);

            if (Own == Climb)
            {
                modifiers.SourceDamage *= ThornfistGauntlets.TearShare;
                modifiers.Knockback *= 0f;
            }
            else
            {
                modifiers.Knockback *= 2f;
            }
        }

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            if (Own == Kick)
            {
                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Volume = 0.5f, Pitch = 0.2f }, target.Center);
                ParticleBursts.Ring(Owner.Center, Leaf, 6f, 36f, 14, 2);
                ShotFx.Punch(target.Center, 2f, 7);
            }
        }

        protected override void Effects()
        {
            if (Own == Leap)
            {
                ShotFx.Shards(Owner.Center + Main.rand.NextVector2Circular(8f, 14f), Leaf, 1, 0.8f, 0.05f, 20, glowing: false);
            }
            else if (Own == Climb && Held is NPC held && Age % ThornfistGauntlets.TearEvery == 3)
            {
                SoundEngine.PlaySound(SoundID.Grass with { Pitch = 0.2f, Volume = 0.8f }, Owner.Center);
                Vector2 at = Vector2.Clamp(Owner.Center + new Vector2(0f, -4f), held.TopLeft, held.BottomRight);
                ShotFx.Shards(at, Sap, 5, 3f, 0.2f, 26, glowing: false);
                ShotFx.Shards(at, Thorn, 2, 3.4f, 0.2f, 22, glowing: false);
            }
        }

        protected override void DrawMove(Color light)
        {
            DrawOther(light);
            DrawGauntlet(Hand, Angle, light);

            if (Own == Climb && Held is NPC held)
            {
                // three furrows, torn down the side of it
                int into = Age % ThornfistGauntlets.TearEvery;
                bool odd = (Age / ThornfistGauntlets.TearEvery & 1) == 1;
                float open = Math.Min(1f, into / 3f), fade = 1f - into / (float)ThornfistGauntlets.TearEvery;
                float way = held.Center.X >= Owner.Center.X ? 1f : -1f;
                Vector2 at = Vector2.Clamp(Owner.Center + new Vector2(way * 16f, -4f), held.TopLeft, held.BottomRight) + new Vector2(way * 8f, 0f);
                ArtCells.Begin();

                for (int i = -1; i <= 1; i++)
                {
                    Vector2 from = at + new Vector2(i * 7f + (odd ? 7f : -7f), -17f + Math.Abs(i) * 3f), to = at + new Vector2(i * 7f - (odd ? 7f : -7f), 17f - Math.Abs(i) * 3f);
                    ArtCells.Line(from, Vector2.Lerp(from, to, open), new Color(Leaf.R, Leaf.G, Leaf.B, 0), 2);
                    ArtCells.Line(Vector2.Lerp(from, to, 0.15f), Vector2.Lerp(from, to, open * 0.85f), new Color(255, 255, 230, 0), 1);
                }

                ArtCells.End(Color.White, Color.Transparent, fade);
            }
            else if (Own == Leap)
            {
                ShotFx.Arc(Owner.Center - Aim.ToRotationVector2() * 34f, Owner.Center, Leaf, 0f, 0, 0.5f * (1f - T), 3);
            }
        }
    }
}
