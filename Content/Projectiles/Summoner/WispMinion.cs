using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;

using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Projectiles.Summoner
{
    // The seed of the legion. Tiny and darting -- and the raw material every fusion starts from.
    // SPARK: the quickest of the legion (a lunge every half second, light blows), and its strikes
    // set the foe alight for 2 s (On Fire!, which a foe does have).
    // A SWARM (D-077, 2026-12-25; the will-o'-the-wisp): on a right click of the lantern all of them gather in one ball
    // of fire (SummonMoves.WispBall) and go round in it until it breaks.
    public class WispMinion : LegionMinion
    {
        public const int AttackTicks = 30;
        public const int SparkTicks = 120;

        public static readonly Color Pale = new Color(232, 255, 232);
        public static readonly Color Green = new Color(120, 240, 176);
        public static readonly Color Deep = new Color(30, 120, 116);

        public override int AttackInterval => AttackTicks;
        protected override Vector2 Bulk => new Vector2(30f, 36f);
        protected override float Slots => SummonSize.Small;
        protected override float Floats => 34f;

        // Fireflies: from one place to another all the time, and a loop for the joy of it.
        protected override SummonHabit Habit => Manner;
        private static readonly SummonHabit Manner = new() { Far = 150f, Low = 14f, High = 165f, Pace = 3.1f, Loose = 15f, Least = 6, Most = 44, Floats = 0.9f };
        private const int LoopTicks = 34;

        protected override void Rest(Player player)
        {
            base.Rest(player);

            if (Antic >= 0 && Antic < LoopTicks)
            {
                Projectile.velocity = new Vector2(Errand.Look * 3.4f, 0f).RotatedBy(-Errand.Look * MathHelper.TwoPi * Antic / LoopTicks);
            }
        }
        public override float LungeSpeed => 18f;
        public override float MoveSpeed => 11.5f;
        public override float Inertia => 9f;

        protected override float OwnLight => 0.9f;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, SparkTicks);
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 18;
            Projectile.height = 18;
        }

        // Round and round in the ball, each on its own ring.
        protected override bool Called(Player player)
        {
            Projectile ball = Legion.Ball;

            if (ball == null)
            {
                return false;
            }

            float turn = Main.GameUpdateCount * 0.21f + MathHelper.TwoPi * Rank / Math.Max(1, Ranks);
            float wide = 16f + 7f * (Rank % 3);
            Vector2 ring = new Vector2((float)Math.Cos(turn) * wide, (float)Math.Sin(turn) * wide * 0.5f).RotatedBy(1.05f * (Rank % 3));
            Vector2 to = ball.Center + ball.velocity + ring;
            float far = Vector2.Distance(Projectile.Center, to);
            Projectile.velocity = (to - Projectile.Center) * (far < 60f ? 0.8f : 0.16f);

            if (Projectile.velocity.Length() > 34f)
            {
                Projectile.velocity = Vector2.Normalize(Projectile.velocity) * 34f;
            }

            return true;
        }

        protected override float Lean => Projectile.velocity.X * 0.03f;

        protected override void LegionAI(NPC target)
        {
            Lighting.AddLight(Projectile.Center, Green.ToVector3() * 0.35f);

            if (!Main.dedServ && Main.rand.NextBool(Lunging ? 2 : 6))
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + Main.rand.NextVector2Circular(6f, 6f), new Vector2(0f, -0.5f) + Projectile.velocity * 0.05f,
                    Main.rand.NextBool() ? Green : Pale, 18));
            }
        }
    }
}
