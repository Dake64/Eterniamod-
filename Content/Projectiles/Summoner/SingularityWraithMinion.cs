using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Guardian;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Summoner
{
    // The final fusion: lancer and sentinel collapsed into one. Tears through defenses -- and the
    // more of them you field, the more devastating the swarm becomes.
    // VOID: its strike ignores half the foe's defense and burns it with Shadowflame for 3 s.
    // OUT OF ITS OWN SHADOW (D-077, 2026-12-25; the shadow soldiers of Solo Leveling): they sink into the ground and wait
    // in the foe's shadow, a black pool that goes where it goes. One after another they rise out of it, claws first,
    // through the foe, and sink again.
    public class SingularityWraithMinion : LegionMinion
    {
        public const int AttackTicks = 30;
        public const float DefenseKept = 0.5f;
        public const int VoidBurnTicks = 180;

        private const int RiseTicks = 9;
        private const int SinkTicks = 9;
        private const float Body = 58f;

        public static readonly Color Pale = new Color(244, 214, 255);
        public static readonly Color Violet = new Color(190, 90, 255);
        public static readonly Color Dark = new Color(52, 20, 88);
        public static readonly Color Black = new Color(14, 8, 26);

        // Never where you left it: it hangs there, sinks into its own shadow and comes up out of it somewhere else.
        protected override SummonHabit Habit => Manner;
        private static readonly SummonHabit Manner = new() { Far = 180f, Low = 4f, High = 70f, Pace = 2.1f, Loose = 28f, Least = 40, Most = 130, Floats = 0.7f };
        private const float SinkStep = 0.045f;
        private float sunk;
        private float drop;

        private bool under;
        private Vector2 pool;
        private float open;
        private float reach;

        public override int AttackInterval => AttackTicks;
        protected override Vector2 Bulk => new Vector2(56f, 58f);
        public override float LungeSpeed => 18f;
        public override float MoveSpeed => 12f;
        public override float Inertia => 9f;

        protected override float OwnLight => 0.6f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 32;
            Projectile.height = 32;
        }

        protected override void Fight(Player player, NPC target)
        {
            float spread = (Rank - (Ranks - 1) / 2f) * Math.Min(24f, (target.width + 60f) / Math.Max(1, Ranks));
            float x = target.Center.X + spread;
            Vector2 shadow = new Vector2(x, ShieldGround.Floor(x, target.Bottom.Y, 1, 3) ?? target.Bottom.Y + 12f);
            bool rising = SinceStrike <= RiseTicks + SinkTicks;

            if (!under)
            {
                // it flies there, and goes in
                Glide(shadow - new Vector2(0f, 20f), MoveSpeed * 2f, 0.3f);
                under = Vector2.DistanceSquared(Projectile.Center, shadow) < 52f * 52f;
                pool = shadow;
                return;
            }

            if (Vector2.DistanceSquared(pool, shadow) > 460f * 460f)
            {
                under = false;
                return;
            }

            // the pool stays while one comes out of it, or it would be left hanging
            pool = Vector2.Lerp(pool, shadow + target.velocity, rising ? 0.12f : 0.5f);

            if (Ready && Beat(Rank * AttackTicks / Ranks) && Vector2.DistanceSquared(pool, shadow) < 90f * 90f)
            {
                Strike(RiseTicks);
                reach = MathHelper.Clamp(pool.Y - target.Center.Y, 34f, 150f);
                Face = Rank % 2 == 0 ? 1 : -1;

                if (!Main.dedServ)
                {
                    SoundEngine.PlaySound(SoundID.NPCDeath6 with { Pitch = -0.4f, Volume = 0.3f, MaxInstances = 3 }, pool);
                    ParticleBursts.Sparks(pool, Violet, 4, 4f, 20);
                }
            }

            Face = Rank % 2 == 0 ? 1 : -1;
            Projectile.velocity = pool + new Vector2(0f, Body * 0.55f - Up * (reach + Body * 0.2f)) - Projectile.Center;
        }

        // How far out it is: up in RiseTicks, down in SinkTicks, and under.
        private float Up
        {
            get
            {
                int t = SinceStrike;

                if (t < RiseTicks)
                {
                    float k = 1f - (t + 1) / (float)RiseTicks;
                    return 1f - k * k * k;
                }

                float down = (t - RiseTicks) / (float)SinkTicks;
                return down >= 1f ? 0f : 1f - down * down;
            }
        }

        protected override void Rest(Player player)
        {
            under = false;
            base.Rest(player);

            // every other errand it goes under the ground
            if (Errand.Count == 0 || Errand.Stays || Errand.Count % 2 == 0)
            {
                return;
            }

            if (sunk <= 0f)
            {
                float? floor = ShieldGround.Floor(Projectile.Center.X, Projectile.Center.Y + Body / 2f, 2, 9);

                if (floor == null)
                {
                    return;
                }

                pool = new Vector2(Projectile.Center.X, floor.Value);
                drop = floor.Value - Projectile.Center.Y + Body / 2f;
            }

            Projectile.velocity = Vector2.Zero;
            sunk += SinkStep * 2f;

            if (sunk < 1f)
            {
                return;
            }

            Projectile.Center = Errand.To;
            pool = new Vector2(Errand.To.X, ShieldGround.Floor(Errand.To.X, Errand.To.Y + Body / 2f, 2, 9) ?? Errand.To.Y + Body / 2f);
            drop = pool.Y - Errand.To.Y + Body / 2f;

            if (!Main.dedServ)
            {
                ParticleBursts.Sparks(pool, Violet, 3, 2.5f, 18);
            }
        }

        protected override Vector2 Shift => new Vector2(0f, drop * sunk * sunk);

        protected override void Spent()
        {
        }

        protected override float Lean => under ? 0f : Projectile.velocity.X * 0.03f;

        protected override float CutAt => under || sunk > 0f ? pool.Y : float.MaxValue;

        // Its claws tear all the way up.
        public override void ModifyDamageHitbox(ref Rectangle hitbox)
        {
            if (under)
            {
                hitbox = new Rectangle((int)pool.X - 22, (int)(pool.Y - reach - 26f), 44, (int)reach + 26);
            }
        }

        protected override void LegionAI(NPC target)
        {
            sunk = MathHelper.Clamp(sunk - SinkStep, 0f, target != null ? sunk * 0.8f : 1f);
            open = MathHelper.Clamp(open + (under || sunk > 0.1f ? 0.1f : -0.1f), 0f, 1f);
            Lighting.AddLight(Projectile.Center, Violet.ToVector3() * 0.35f);
        }

        // The pool it goes in and out of: black, its rim alight.
        protected override void Behind(Color light)
        {
            if (open <= 0f)
            {
                return;
            }

            float wide = 25f * open + 5f * Up, tall = wide * 0.27f, time = Main.GameUpdateCount * 0.07f + Rank;
            ArtCells.Begin();
            SpellArt.Cells(pool, wide + 4f, tall + 4f, (x, y) =>
            {
                float a = (float)Math.Atan2(y / tall, x / wide);
                float d = (float)Math.Sqrt(x * x / (wide * wide) + y * y / (tall * tall)) - 0.13f * (float)Math.Sin(a * 5f + time * 2f);
                return d > 1f ? Color.Transparent : d > 0.76f ? Violet : d > 0.5f ? Dark : Black;
            });
            ArtCells.End(Color.White, Color.Transparent, 0.9f);
        }

        // What it tears as it comes up: three claw marks, and threads of the shadow that still hold it.
        protected override void Before(Color light)
        {
            if (!under || Up <= 0f)
            {
                return;
            }

            ArtCells.Begin();

            for (int i = -1; i <= 1; i += 2)
            {
                float x = pool.X + i * (12f + 3f * (float)Math.Sin(Main.GameUpdateCount * 0.3f + i));
                ArtCells.Line(new Vector2(x, pool.Y - 2f), new Vector2(pool.X + i * 6f, pool.Y - 18f * Up), Dark, 2);
            }

            ArtCells.End(Color.White, Color.Transparent);

            if (!Lunging)
            {
                return;
            }

            float t = SinceStrike / (float)RiseTicks;
            Vector2 top = new Vector2(pool.X + Face * 8f, pool.Y - reach * Up - 20f);
            ArtCells.Begin();

            for (int claw = -1; claw <= 1; claw++)
            {
                for (float s = 0f; s < 52f; s += 2f)
                {
                    float wide = (float)Math.Sin(Math.PI * Math.Min(1f, s / 52f));
                    Vector2 at = top + new Vector2(claw * 9f - Face * s * s * 0.006f, s);

                    if (at.Y < pool.Y)
                    {
                        ArtCells.Dot(at, (wide > 0.7f ? Pale : Violet) with { A = 0 } * ((1f - t * 0.7f) * wide), wide > 0.6f ? 2 : 1);
                    }
                }
            }

            ArtCells.End(Color.White, Color.Transparent);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);

            modifiers.DefenseEffectiveness *= DefenseKept;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.ShadowFlame, VoidBurnTicks);
        }
    }
}
