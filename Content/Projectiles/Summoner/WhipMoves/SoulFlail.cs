using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Summoner.WhipMoves
{
    // THE BALL OF SOULS (Fusion Lash, right click; D-077, 2026-12-25; flails). The souls every lash gathered at its tip go
    // round over your head, the lash for a chain, and come down where the cursor was. ai[0]: how many. ai[1], ai[2]:
    // where.
    public class SoulFlail : WhipSpell
    {
        private const int SwingTicks = 20;
        private const int BlastTicks = 18;

        public static readonly Color Pale = new Color(226, 255, 248);
        public static readonly Color Teal = new Color(110, 222, 210);
        public static readonly Color Deep = new Color(34, 96, 116);

        private static readonly List<Vector2> Points = new List<Vector2>();

        protected override string Subclass => "Advanced Summoner";
        protected override int Lasts => SwingTicks + BlastTicks;
        protected override int MostFoes => 6;

        private int Souls => (int)Projectile.ai[0];
        private Vector2 Goal => new Vector2(Projectile.ai[1], Projectile.ai[2]);
        private float Blast => 46f + 10f * Souls;

        public static float RadiusOf(int souls) => souls <= 0 ? 0f : 5f + souls * 1.9f;

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanDamage() => Age >= SwingTicks && Age <= SwingTicks + 2 ? base.CanDamage() : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Goal, Blast);

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.HitDirectionOverride = target.Center.X < Owner.Center.X ? -1 : 1;

        // From behind you, over your head and down on it, quicker and quicker.
        private Vector2 At(float t)
        {
            Vector2 to = Goal - Shoulder;
            int way = to.X < 0f ? -1 : 1;
            float k = MathHelper.Clamp(t, 0f, 1f);
            k = k * k * (1.6f - 0.6f * k);
            float turn = to.ToRotation() - way * MathHelper.Lerp(MathHelper.Pi * 1.15f, 0f, k);
            return Shoulder + turn.ToRotationVector2() * MathHelper.Lerp(54f, to.Length(), k * k);
        }

        protected override void Lives()
        {
            float t = Age / (float)SwingTicks;
            Projectile.Center = At(t);

            if (Age <= SwingTicks)
            {
                Owner.itemAnimation = Owner.itemTime = Math.Max(Owner.itemAnimation, 2);
                Owner.ChangeDir(Goal.X < Owner.Center.X ? -1 : 1);
                Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, (Projectile.Center - Owner.MountedCenter).ToRotation() - MathHelper.PiOver2);
            }

            Lighting.AddLight(Projectile.Center, Teal.ToVector3() * 0.6f);

            if (Main.dedServ)
            {
                return;
            }

            if (Age == 2)
            {
                SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.6f, Volume = 0.9f }, Owner.Center);
            }

            if (Age < SwingTicks)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + Main.rand.NextVector2Circular(8f, 8f), Vector2.Zero, Main.rand.NextBool() ? Teal : Pale, 16));
            }
            else if (Age == SwingTicks)
            {
                SoundEngine.PlaySound(SoundID.Item14 with { Pitch = 0.1f - 0.05f * Souls, Volume = 0.6f }, Goal);
                SoundEngine.PlaySound(SoundID.NPCDeath6 with { Pitch = 0.3f, Volume = 0.5f }, Goal);
                ParticleBursts.Flash(Goal, Pale, 2, 5, 10);
                ParticleBursts.Ring(Goal, Teal, 10f, Blast, 16, 3);
                ShotFx.Punch(Goal, 2f + Souls, 10);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 hand = Shoulder + (Projectile.Center - Shoulder).SafeNormalize(Vector2.UnitX) * 12f;

            if (Age <= SwingTicks)
            {
                // the chain bends behind the ball, where it was a moment ago
                Points.Clear();
                Vector2 behind = At((Age - 5) / (float)SwingTicks);
                int n = Math.Clamp((int)(Vector2.Distance(hand, Projectile.Center) / 12f), 4, 30);

                for (int i = 0; i <= n; i++)
                {
                    float k = i / (float)n;
                    Points.Add(Vector2.Lerp(Vector2.Lerp(hand, behind, k), Vector2.Lerp(behind, Projectile.Center, k), k));
                }

                BaseEterniaWhipProjectile.DrawWhip<FusionLashProjectile>(Projectile, Points, 1f, Owner.direction);
                Ball(Projectile.Center, RadiusOf(Souls) + 2f, Age, Souls);
                return false;
            }

            // it breaks open: every soul leaves its own way, up and out
            float t = (Age - SwingTicks) / (float)BlastTicks;
            ArtCells.Begin();

            for (int i = 0; i < Souls * 2; i++)
            {
                float a = MathHelper.TwoPi * i / (Souls * 2f) - 0.3f;
                Vector2 at = Goal + a.ToRotationVector2() * Blast * (1f - (1f - t) * (1f - t)) - new Vector2(0f, 26f * t * t);
                Wisp(at, (a + 0.5f * t).ToRotationVector2(), 8f * (1f - t * 0.6f), i % 2 == 0 ? Pale : Teal);
            }

            ArtCells.End(Color.White, Color.Transparent, 1f - t * t);
            return false;
        }

        // The souls packed at the tip: a round body lit from above, and the wisps that go round it.
        public static void Ball(Vector2 at, float radius, float time, int souls)
        {
            ShotFx.Halo(at, Teal, Math.Max(1, (int)(radius / 6f)), 0.6f);
            ArtCells.Begin();

            for (int i = 0; i < souls; i++)
            {
                float a = time * 0.14f + MathHelper.TwoPi * i / Math.Max(1, souls);
                Vector2 round = new Vector2((float)Math.Cos(a) * (radius + 4f), (float)Math.Sin(a) * (radius * 0.55f + 2f)).RotatedBy(0.5f);

                if (Math.Sin(a) > -0.2)
                {
                    Wisp(at + round, new Vector2((float)-Math.Sin(a), (float)Math.Cos(a) * 0.5f), 4f, Pale);
                }
            }

            SpellArt.Cells(at, radius + 2f, radius + 2f, (x, y) =>
            {
                float d = (float)Math.Sqrt(x * x + y * y) / radius;

                if (d > 1f)
                {
                    return Color.Transparent;
                }

                float lit = -x * 0.5f / radius - y * 0.8f / radius + 0.22f * (float)Math.Sin((x + y) * 0.35f + time * 0.2f);
                return d > 0.82f ? Deep : lit > 0.42f ? Pale : lit > -0.25f ? Teal : Color.Lerp(Teal, Deep, 0.55f);
            });
            ArtCells.End(Color.White, Color.Transparent);
        }

        // One soul: a head and a tail that thins out.
        private static void Wisp(Vector2 at, Vector2 way, float size, Color tone)
        {
            ArtCells.Dot(at, tone, size > 5f ? 3 : 2);
            ArtCells.Line(at, at - way * size * 1.6f, Color.Lerp(tone, Teal, 0.6f), size > 5f ? 2 : 1);
            ArtCells.Line(at - way * size * 1.6f, at - way * size * 2.6f, Deep);
        }
    }
}
