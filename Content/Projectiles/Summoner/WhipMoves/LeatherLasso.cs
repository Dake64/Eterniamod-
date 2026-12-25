using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Summoner.WhipMoves
{
    // THE LASSO (Leather Lash, right click; D-077, 2026-12-25; cowboys): the end of the lash is a loop. It spins out to
    // the cursor, closes on the first foe it meets and comes home with it: a small one is dragged to your feet; a
    // heavy one, or a boss, only feels the rope tighten. Either way it is roped for a while, and the next lash on it
    // hits harder (WhipMovePlayer.Rope). ai[0]: the foe plus one. ai[1] = 1: coming home.
    public class LeatherLasso : WhipSpell
    {
        private const float Speed = 17f;
        private const int OutTicks = 18;
        private const int HaulTicks = 26;

        private static readonly Color Hide = new Color(176, 112, 58);
        private static readonly Color Bright = new Color(226, 170, 106);
        private static readonly Color Dark = new Color(46, 26, 14);

        private static readonly List<Vector2> Points = new List<Vector2>();
        private int since;

        protected override int Lasts => 120;
        protected override int Size => 26;
        protected override int MostFoes => 1;

        private bool Home => State == 1f;
        private NPC Caught => FoeOf(Projectile.ai[0]);

        public override bool? CanDamage() => Home ? false : base.CanDamage();

        protected override void Lives()
        {
            if (!Owner.active || Owner.dead)
            {
                Projectile.Kill();
                return;
            }

            Owner.itemAnimation = Owner.itemTime = Math.Max(Owner.itemAnimation, 2);
            Owner.ChangeDir(Projectile.Center.X < Owner.Center.X ? -1 : 1);
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, (Projectile.Center - Owner.MountedCenter).ToRotation() - MathHelper.PiOver2);

            if (!Home)
            {
                Projectile.velocity *= Age > OutTicks / 2 ? 0.9f : 1f;

                if (Age % 7 == 1)
                {
                    SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 0.4f, Volume = 0.35f, MaxInstances = 3 }, Projectile.Center);
                }

                if (Mine && Age >= OutTicks)
                {
                    State = 1f;
                    Projectile.netUpdate = true;
                }

                return;
            }

            since++;
            NPC foe = Caught;
            Vector2 hand = Shoulder + new Vector2(Owner.direction * 10f, 0f);

            if (foe == null)
            {
                Vector2 back = hand - Projectile.Center;

                if (back.Length() < 26f || since > 40)
                {
                    Projectile.Kill();
                    return;
                }

                Projectile.velocity = Vector2.Normalize(back) * Math.Min(back.Length(), 22f);
                return;
            }

            Projectile.velocity = Vector2.Zero;
            Projectile.Center = foe.Center;
            float left = Math.Abs(foe.Center.X - Owner.Center.X) - (foe.width + Owner.width) * 0.5f - 10f;

            if (Light(foe) && left > 0f && since <= HaulTicks)
            {
                float pull = MathHelper.Clamp(left / 6f, 3f, 13f) * MathHelper.Lerp(0.6f, 1f, foe.knockBackResist);
                foe.velocity = new Vector2(Math.Sign(Owner.Center.X - foe.Center.X) * pull, MathHelper.Clamp((Owner.Bottom.Y - foe.Bottom.Y) / 8f, -9f, 9f) - 0.6f);
                foe.netUpdate |= since % 4 == 1;
            }

            if (!Main.dedServ && since % 3 == 0)
            {
                ParticleBursts.Puff(foe.Bottom, new Color(170, 140, 100), 1, 18);
            }

            if (since > HaulTicks || left <= 0f && since > 10)
            {
                Projectile.Kill();
            }
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.Struck(target, hit, damageDone);
            Moves.Rope(target, LeatherLash.RopedTicks);
            Projectile.ai[0] = target.whoAmI + 1;
            State = 1f;
            Projectile.netUpdate = true;
            SoundEngine.PlaySound(SoundID.Item153 with { Pitch = -0.4f, Volume = 0.7f }, target.Center);
        }

        // The rope gives it no push: it pulls.
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.Knockback *= 0f;

        public static Vector2 Throw(Vector2 aim, float far) => aim * MathHelper.Clamp(far / OutTicks * 1.25f, 8f, Speed);

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 hand = Shoulder + new Vector2(Owner.direction * 12f, 2f);
            NPC foe = Home ? Caught : null;
            float wide = foe != null ? MathHelper.Clamp(foe.width * 0.62f, 12f, 60f) : Home ? 9f : MathHelper.Lerp(8f, 20f, MathHelper.Clamp(Age / 8f, 0f, 1f));
            float tall = foe != null ? MathHelper.Clamp(foe.height * 0.16f, 5f, 12f) : wide * (0.45f + 0.15f * (float)Math.Sin(Age * 0.8f));
            float tilt = foe != null ? 0.08f * Owner.direction : 0.35f * (float)Math.Sin(Age * 0.55f);
            Vector2 middle = Projectile.Center, towards = (hand - middle).SafeNormalize(Vector2.UnitX);
            Vector2 knot = middle + new Vector2(towards.X * wide, towards.Y * tall);

            // the rope: taut when it hauls, loose when it flies
            Hang(Points, hand, knot, foe != null ? 2f : 14f);
            ArtCells.Begin();

            for (int i = 1; i < Points.Count; i++)
            {
                Vector2 wave = foe != null ? Vector2.Zero : new Vector2(0f, (float)Math.Sin(i * 0.8f - Age * 0.7f) * 3f);
                Vector2 before = foe != null || i == 1 ? Vector2.Zero : new Vector2(0f, (float)Math.Sin((i - 1) * 0.8f - Age * 0.7f) * 3f);
                ArtCells.Line(Points[i - 1] + before, Points[i] + wave, i % 3 == 0 ? Bright : Hide, 2);
            }

            // the loop, its near half over its far one
            int steps = 26;
            Vector2 last = Vector2.Zero;

            for (int i = 0; i <= steps; i++)
            {
                float a = MathHelper.TwoPi * i / steps;
                Vector2 on = middle + new Vector2((float)Math.Cos(a) * wide, (float)Math.Sin(a) * tall).RotatedBy(tilt);

                if (i > 0)
                {
                    ArtCells.Line(last, on, (i + Age / 2) % 5 == 0 ? Bright : Hide, a > MathHelper.Pi ? 1 : 2);
                }

                last = on;
            }

            ArtCells.Dot(knot, Bright, 3);
            ArtCells.End(LitAt(middle, 0.25f), Dark);
            return false;
        }
    }
}
