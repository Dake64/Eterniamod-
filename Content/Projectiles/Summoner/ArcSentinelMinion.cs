using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Buffs;
using Eternia.Content.Particles;
using Eternia.Content.Players;

namespace Eternia.Content.Projectiles.Summoner
{
    // Golem fused with construct, refined into arc energy. Blistering speed.
    // DISCHARGE: its strike electrifies -- the foe loses 8 defense for 4 s, against every hit of
    // anyone's, which a swarm of many blows feels most.
    // THE NET (D-077, 2026-12-25; the towers that join their beams, and the ritual circle): they take their places round
    // the foe, as far apart as they can be, joined one to the next by a thread of light. Each in its turn looses its
    // current, along its thread and into the foe: whatever else stands in the net is struck too.
    public class ArcSentinelMinion : LegionMinion
    {
        public const int AttackTicks = 36;
        public const int DischargeTicks = 240;

        private const int ArcTicks = 8;
        private const float MostRadius = 210f;

        public static readonly Color Pale = new Color(240, 250, 255);
        public static readonly Color Azure = new Color(120, 196, 255);
        public static readonly Color Violet = new Color(150, 120, 246);

        private Vector2 foe;
        private bool posted;

        public override int AttackInterval => AttackTicks;
        protected override Vector2 Bulk => new Vector2(44f, 52f);
        public override float MoveSpeed => 13f;
        public override float Inertia => 8f;

        protected override float OwnLight => 0.7f;

        // An eye that watches: it drifts from one height to another, stops, looks. Near another, a spark runs between them.
        protected override SummonHabit Habit => Manner;
        private static readonly SummonHabit Manner = new() { Far = 180f, Low = 8f, High = 165f, Pace = 1.7f, Loose = 30f, Least = 30, Most = 120, Floats = 0.7f };
        private const int GreetTicks = 12;
        private const float GreetReach = 190f;

        // The next one round the ring (null: it stands alone, or that one is not in its place yet).
        private ArcSentinelMinion Next
        {
            get
            {
                Projectile next = Ranks > 1 ? Legion.Member(Type, (Rank + 1) % Ranks) : null;
                return next != null && next.whoAmI != Projectile.whoAmI && next.ModProjectile is ArcSentinelMinion sentinel && sentinel.posted ? sentinel : null;
            }
        }

        protected override void Fight(Player player, NPC target)
        {
            float round = Main.GameUpdateCount * 0.014f + MathHelper.TwoPi * Rank / Ranks;
            float radius = Math.Min(MostRadius, 62f + Math.Max(target.width, target.height) / 2f + 3f * Ranks);
            Vector2 place = target.Center + round.ToRotationVector2() * radius;
            Glide(place + target.velocity, MoveSpeed * 1.8f, 0.3f);
            Face = target.Center.X < Projectile.Center.X ? -1 : 1;
            foe = target.Center;
            posted = Vector2.DistanceSquared(Projectile.Center, place) < 70f * 70f;

            // the current goes round the ring
            if (posted && Ready && Beat(Rank * AttackTicks / Ranks))
            {
                Strike(ArcTicks);

                if (!Main.dedServ)
                {
                    SoundEngine.PlaySound(SoundID.Item93 with { Pitch = 0.3f, Volume = 0.22f }, Projectile.Center);
                    ParticleBursts.Sparks(target.Center, Azure, 3, 3f, 14);
                }
            }
        }

        protected override void Rest(Player player)
        {
            posted = false;
            base.Rest(player);
        }

        protected override void Spent()
        {
        }

        protected override float Lean => MathHelper.Clamp(Projectile.velocity.X * 0.05f, -0.2f, 0.2f) * (posted ? 0f : 1f);

        // The nearest of its kind, when it is near.
        private Projectile Neighbour()
        {
            Projectile near = null;
            float best = GreetReach * GreetReach;

            for (int i = 0; i < Ranks; i++)
            {
                Projectile other = Legion.Member(Type, i);
                float far = other == null || other.whoAmI == Projectile.whoAmI ? best : Vector2.DistanceSquared(other.Center, Projectile.Center);

                if (far < best)
                {
                    best = far;
                    near = other;
                }
            }

            return near;
        }

        // Its thread and its current harm.
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float at = 0f;

            if (projHitbox.Intersects(targetHitbox) || Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, foe, 12f, ref at))
            {
                return true;
            }

            ArcSentinelMinion next = Next;
            return next != null && (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, next.Projectile.Center, 10f, ref at) ||
                Within(targetHitbox.Center.ToVector2(), Projectile.Center, next.Projectile.Center, foe));
        }

        // Its share of the net: the triangle from it to the next and to the foe.
        private static bool Within(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
        {
            float ab = Side(p, a, b), bc = Side(p, b, c), ca = Side(p, c, a);
            return ab >= 0f && bc >= 0f && ca >= 0f || ab <= 0f && bc <= 0f && ca <= 0f;
        }

        private static float Side(Vector2 p, Vector2 a, Vector2 b) => (b.X - a.X) * (p.Y - a.Y) - (b.Y - a.Y) * (p.X - a.X);

        protected override void LegionAI(NPC target) => Lighting.AddLight(Projectile.Center, Azure.ToVector3() * 0.45f);

        protected override void Behind(Color light)
        {
            if (!posted)
            {
                return;
            }

            float loose = Lunging ? 1f - SinceStrike / (float)ArcTicks : 0f;
            ArcSentinelMinion next = Next;

            // (with two there is one thread, not two)
            if (next != null && (Ranks > 2 || Rank == 0 || loose > 0f))
            {
                Vector2 to = next.Projectile.Center;
                ArtCells.Begin();
                int beads = Math.Max(1, (int)(Vector2.Distance(Projectile.Center, to) / 8f));

                for (int i = 1; i < beads; i++)
                {
                    float k = i / (float)beads, run = (k * 2f - Main.GameUpdateCount * 0.03f) % 1f;
                    ArtCells.Dot(Vector2.Lerp(Projectile.Center, to, k), (run + 1f) % 1f < 0.22f ? Pale with { A = 0 } : Azure with { A = 0 } * 0.55f);
                }

                ArtCells.End(Color.White, Color.Transparent);

                if (loose > 0f)
                {
                    ShotFx.Arc(Projectile.Center, to, Violet, 7f, Projectile.identity + SinceStrike / 2 * 31, loose, 2);
                    ShotFx.Arc(Projectile.Center, to, Pale, 4f, Projectile.identity + SinceStrike / 2 * 31, loose, 1);
                }
            }

            if (loose > 0f)
            {
                int seed = Projectile.identity * 7 + SinceStrike / 2 * 13;
                ShotFx.Arc(Projectile.Center, foe, Azure, 12f, seed, loose, 3);
                ShotFx.Arc(Projectile.Center, foe, Pale, 12f, seed, loose, 1);
                ShotFx.Halo(foe, Azure, 3, loose * 0.7f);
            }
        }

        protected override void Before(Color light)
        {
            if (Antic is >= 0 and < GreetTicks && Neighbour() is Projectile other)
            {
                float k = (float)Math.Sin(MathHelper.Pi * (Antic + 1f) / (GreetTicks + 1f));
                ShotFx.Arc(Projectile.Center, other.Center, Azure, 9f, Projectile.identity * 7 + Errand.Count * 31, k * 0.7f, 2);
                ShotFx.Halo(other.Center, Azure, 1, k * 0.5f);
            }

            if (Lunging)
            {
                ShotFx.Flare(Projectile.Center - new Vector2(0f, 4f), Pale, 6, 1f - SinceStrike / (float)ArcTicks);
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // The mod's Electrified: 8 defense off, against every hit (EnergySignatureGlobalNPC). Until
            // 2026-12-06 it was vanilla's, a PLAYER debuff that did nothing to a foe.
            target.AddBuff(ModContent.BuffType<Electrified>(), DischargeTicks);
        }
    }
}
