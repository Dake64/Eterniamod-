using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Ranger.GunMoves
{
    // THE NULLSTEEL REPEATER'S CABLE (D-077, 2026-12-24): a bolt with a line on it. In a wall, it takes you there; in a
    // light foe, it brings the foe; in a heavy one, it takes you to it, boots first.
    //
    // ai[0] the foe it is in (index plus one), ai[1] 0 flying, 1 a wall, 2 a light foe, 3 a heavy one, 4 coming back.
    public class CableBolt : GunSpell
    {
        private static readonly Color Pale = new Color(214, 210, 236);
        private static readonly Color Steel = new Color(130, 124, 168);
        private static readonly Color Deep = new Color(66, 58, 104);
        private static readonly Color Burn = new Color(182, 92, 255);
        private static readonly Color Dark = new Color(22, 18, 40);

        private int held;
        private bool kicks;

        protected override int Lasts => 120;

        protected override int Size => 14;

        protected override int MostFoes => 1;

        private NPC Foe => FoeOf(Projectile.ai[0]);

        protected override void Begins() => SoundEngine.PlaySound(SoundID.Item102 with { Volume = 0.7f, Pitch = 0.1f }, Projectile.Center);

        public override bool ShouldUpdatePosition() => State == 0f || State == 4f;

        // The bolt strikes as it flies; at the end of a pull, the boots do.
        public override bool? CanDamage() => State == 0f || kicks ? null : false;

        public override bool? CanHitNPC(NPC target) => kicks && target.whoAmI + 1 != (int)Projectile.ai[0] ? false : base.CanHitNPC(target);

        protected override void Lives()
        {
            if (Mine && (Owner.dead || Owner.CCed || Owner.HeldItem.ModItem is not NullsteelRepeater))
            {
                Projectile.Kill();
                return;
            }

            // (the repeater stays in the hands that hold the line)
            Owner.itemAnimation = Math.Max(Owner.itemAnimation, 2);
            Owner.itemTime = Math.Max(Owner.itemTime, 2);
            Vector2 to = Projectile.Center - Owner.Center;

            switch ((int)State)
            {
                case 0:
                    Projectile.rotation = Projectile.velocity.ToRotation();

                    if (Mine && Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height))
                    {
                        Hold(1f, 0f);
                    }
                    else if (Mine && to.Length() > NullsteelRepeater.CableReach)
                    {
                        State = 4f;
                        Projectile.netUpdate = true;
                    }

                    break;

                case 1:
                    held++;

                    if (Mine)
                    {
                        Pull(to, 34f);
                    }

                    break;

                case 2:
                    Draws(to);
                    break;

                case 3:
                    held++;

                    if (Foe is not NPC foe)
                    {
                        Projectile.Kill();
                        return;
                    }

                    Projectile.Center = foe.Center;

                    if (Mine && !kicks)
                    {
                        Vector2 edge = Vector2.Clamp(Owner.Center, foe.TopLeft, foe.BottomRight);

                        if (Vector2.Distance(edge, Owner.Center) < 30f)
                        {
                            Kick(to);
                        }
                        else
                        {
                            Pull(to, 0f);
                        }
                    }

                    break;

                default:
                    Projectile.velocity = -to.SafeNormalize(Vector2.UnitY) * 26f;

                    if (Mine && to.Length() < 30f)
                    {
                        Projectile.Kill();
                    }

                    break;
            }
        }

        private void Hold(float how, float foe)
        {
            State = how;
            Projectile.ai[0] = foe;
            Projectile.velocity = Vector2.Zero;
            Projectile.timeLeft = NullsteelRepeater.PullTicks;
            Projectile.netUpdate = true;
            SoundEngine.PlaySound(SoundID.Item37 with { Volume = 0.5f, Pitch = 0.4f }, Projectile.Center);
            ParticleBursts.Sparks(Projectile.Center, Burn, 8, 4f, 18);
        }

        // Along the line. On its shooter's client: their body is theirs.
        private void Pull(Vector2 to, float near)
        {
            if (to.Length() < near + 4f || held > 6 && Owner.velocity.LengthSquared() < 1f)
            {
                // there: a little hop, to land where one wanted
                Owner.velocity = new Vector2(Owner.velocity.X * 0.5f, -5.5f);
                Projectile.Kill();
                return;
            }

            Owner.velocity = Vector2.Lerp(Owner.velocity, to.SafeNormalize(Vector2.UnitY) * NullsteelRepeater.PullSpeed, 0.4f);
            Owner.fallStart = (int)(Owner.position.Y / 16f);
        }

        // Boots first: it takes the blow, and you spring off it.
        private void Kick(Vector2 to)
        {
            kicks = true;
            Projectile.damage = (int)(Projectile.damage * NullsteelRepeater.KickShare / NullsteelRepeater.CableShare);
            Projectile.timeLeft = 4;
            Anew();
            Owner.velocity = new Vector2(-Math.Sign(to.X) * 8f, -7f);
            Owner.SetImmuneTimeForAllTypes(NullsteelRepeater.KickSafe);
            ShotFx.Punch(Owner.Center, 3f, 8);
            ParticleBursts.Ring(Projectile.Center, Pale, 8f, 40f, 14, 2);
            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Volume = 0.8f }, Owner.Center);
        }

        // A light one comes along (the server moves it).
        private void Draws(Vector2 to)
        {
            if (Foe is not NPC foe || to.Length() < 62f)
            {
                if (Mine)
                {
                    Projectile.Kill();
                }

                return;
            }

            Projectile.Center = foe.Center;

            if (Light(foe))
            {
                foe.velocity = -to.SafeNormalize(Vector2.UnitY) * NullsteelRepeater.PullSpeed;
                foe.netUpdate |= Age % 5 == 0;
            }
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ParticleBursts.Sparks(target.Center, Pale, 6, 4f, 16);

            if (!Mine || kicks || State != 0f)
            {
                return;
            }

            bool light = !target.boss && target.knockBackResist > 0f && target.realLife < 0;
            Hold(light ? 2f : 3f, target.whoAmI + 1f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // the line: links that hang while it flies and go tight when it holds
            Vector2 from = Shoulder + (Projectile.Center - Shoulder).SafeNormalize(Vector2.UnitX) * 30f, to = Projectile.Center;
            Vector2 span = to - from;
            float length = span.Length();
            Color light = LitAt(to, 0.3f);
            ArtCells.Begin();

            if (length > 8f)
            {
                Vector2 along = span / length, side = along.RotatedBy(MathHelper.PiOver2);
                bool tight = State is 1f or 2f or 3f;

                for (float s = 0f; s < length - 8f; s += 2f)
                {
                    float t = s / length;
                    float slack = tight ? 1.2f * (float)Math.Sin(t * 24f + Age * 1.7f) * (float)Math.Sin(t * MathHelper.Pi) : 6f * (float)Math.Sin(t * 9f - Age * 0.6f) * (float)Math.Sin(t * MathHelper.Pi);
                    int link = (int)(s / 2f) % 5;
                    ArtCells.Dot(from + along * s + side * slack, link == 4 ? Glow(Burn, 1f) : link < 2 ? Pale : Steel, link is 1 or 2 ? 2 : 1);
                }
            }

            float turn = State == 0f ? Projectile.rotation : length > 1f ? span.ToRotation() : 0f;
            Vector2 way = turn.ToRotationVector2();
            ArtCells.Strip(to - way * 12f, way, 24f, 9f, (s, b) =>
            {
                float a = Math.Abs(b);
                return s > 13f ? (a < (24f - s) * 0.6f ? (b < 0f ? Pale : Steel) : Color.Transparent)
                    : s > 7f && s < 13f && Math.Abs(a - (13f - s) * 1.1f) < 1.8f ? Steel
                    : a < 1.8f ? (s < 4f ? Burn : Deep) : Color.Transparent;
            });
            ArtCells.End(light, Dark);
            return false;
        }
    }
}
