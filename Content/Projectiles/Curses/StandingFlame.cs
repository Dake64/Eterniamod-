using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Curses
{
    // THE FLAME THAT STANDS (D-077, 2026-12-24): the Cursed Staff's. It flies to where you pointed, through whoever is in
    // its way, and there it stays, burning, joined to the one before it by a wall of low fire. Close the
    // circle -- with one more by the first of them, or with the right button -- and it shuts on what is inside
    // (FlameRing).
    //
    // ai[1] the ticks it still has to fly (0: it stands). ai[2] its number in the line.
    public class StandingFlame : CurseSpell
    {
        // (a foe burns from one of the flames at a time, however many it stands in: on the caster's client)
        private static readonly uint[] burnt = new uint[Main.maxNPCs + 1];

        protected override int Lasts => CursedStaff.StandTicks;

        protected override int Size => 22;

        protected override int Every => -1;

        public bool Stands => State <= 0f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = true;
        }

        public static int Number(Projectile p) => (int)p.ai[2];

        // A player's flames, in the order they were lit.
        public static void Gather(Player player, System.Collections.Generic.List<Projectile> into)
        {
            into.Clear();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == player.whoAmI && p.ModProjectile is StandingFlame)
                {
                    into.Add(p);
                }
            }

            into.Sort((a, b) => a.ai[2].CompareTo(b.ai[2]));
        }

        // The flame lit before this one, if it is near enough to be joined to.
        private Projectile Before()
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == Projectile.owner && p.type == Projectile.type && (int)p.ai[2] == (int)Third - 1 && ((StandingFlame)p.ModProjectile).Stands)
                {
                    return Vector2.Distance(p.Center, Projectile.Center) < CursedStaff.JoinReach ? p : null;
                }
            }

            return null;
        }

        protected override void Lives()
        {
            Lighting.AddLight(Projectile.Center, 0.35f, 0.75f, 0.2f);

            if (!Stands)
            {
                if (--State <= 0f)
                {
                    Settle();
                }

                return;
            }

            Projectile.velocity *= 0f;
            Projectile.tileCollide = false;

            if (!Main.dedServ && Age % 7 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + Main.rand.NextVector2Circular(6f, 6f), new Vector2(0f, -Main.rand.NextFloat(0.6f, 1.4f)), CurseArt.Green[1], 22));
            }
        }

        private void Settle()
        {
            State = 0f;
            Projectile.velocity = Vector2.Zero;
            Projectile.localNPCHitCooldown = CursedStaff.BurnEvery;
            Projectile.netUpdate = true;
            SoundEngine.PlaySound(SoundID.Item20 with { Volume = 0.4f, Pitch = -0.3f, MaxInstances = 3 }, Projectile.Center);

            if (Mine)
            {
                CursedStaff.Settled(Owner, Projectile);
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (!Stands)
            {
                Settle();
            }

            return false;
        }

        public override bool? CanHitNPC(NPC target) => Stands && Main.GameUpdateCount - burnt[target.whoAmI] < CursedStaff.BurnEvery ? false : null;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (projHitbox.Intersects(targetHitbox))
            {
                return true;
            }

            float at = 0f;
            return Stands && Before() is Projectile last && Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), last.Center, Projectile.Center, 10f, ref at);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Stands)
            {
                modifiers.SourceDamage *= CursedStaff.BurnShare;
                modifiers.Knockback *= 0f;
            }
        }

        protected override void Curses(NPC target, NPC.HitInfo hit, int damageDone)
        {
            burnt[target.whoAmI] = Main.GameUpdateCount;
            target.AddBuff(BuffID.CursedInferno, CursedStaff.InfernoTicks);
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Motes(Projectile.Center, CurseArt.Green[1], 5, 10f, 26);
        }

        // A tongue of cursed fire: green, with a black heart.
        private static void Tongue(Vector2 foot, float tall, float wide, int seed, float time)
        {
            Color[] g = CurseArt.Green;
            SpellArt.Fill(foot - new Vector2(0f, tall * 0.5f), wide * 1.4f, tall * 0.62f, (dx, dy) =>
            {
                float up = 0.5f - dy / tall;                    // 0 at its foot, 1 at its tip
                float lean = (float)Math.Sin(up * 4f - time * 0.22f + seed) * wide * 0.34f * up;
                float half = wide * (up < 0.25f ? 0.62f + up * 1.5f : 1f - (up - 0.25f) * 1.22f) + (float)Math.Sin(up * 11f - time * 0.4f + seed * 1.7f) * 1.6f;
                float a = Math.Abs(dx - lean) / Math.Max(0.5f, half);

                if (up < -0.06f || a > 1f)
                {
                    return Color.Transparent;
                }

                return a < 0.42f && up < 0.5f ? CurseArt.Black : a < 0.55f ? g[0] : a < 0.8f ? g[1] : a < 0.94f ? g[2] : g[3];
            });
        }

        public override bool PreDraw(ref Color lightColor)
        {
            int seed = Projectile.identity;

            if (!Stands)
            {
                Vector2 back = -Projectile.velocity.SafeNormalize(Vector2.UnitX);
                Color[] g = CurseArt.Green;
                ArtCells.Begin();
                ArtCells.Strip(Projectile.Center - back * 9f, back, 40f, 10f, (s, b) =>
                {
                    float half = s < 9f ? (float)Math.Sqrt(81f - (9f - s) * (9f - s)) : 9f * (1f - (s - 9f) / 31f) + (float)Math.Sin(s * 0.4f - Age) * 2f;
                    float a = Math.Abs(b);
                    return a > half ? Color.Transparent : a < half * 0.45f && s < 20f ? CurseArt.Black : a < half * 0.62f ? g[0] : a < half * 0.85f ? g[1] : g[2];
                });
                ArtCells.End(Color.White, g[3]);
                return false;
            }

            float seen = MathHelper.Clamp(Projectile.timeLeft / 30f, 0.2f, 1f);

            // the low wall to the one before it
            if (Before() is Projectile last)
            {
                Vector2 way = last.Center - Projectile.Center;
                int steps = Math.Max(1, (int)(way.Length() / 13f));

                for (int i = 1; i < steps; i++)
                {
                    float beat = 0.6f + 0.4f * (float)Math.Sin(Age * 0.2f + i * 1.9f);
                    Tongue(Projectile.Center + way * (i / (float)steps) + new Vector2(0f, 12f), (13f + 8f * beat) * seen, 5f, seed + i * 5, Age);
                }
            }

            Tongue(Projectile.Center + new Vector2(0f, 14f), (40f + 5f * (float)Math.Sin(Age * 0.17f + seed)) * seen, 11f, seed, Age);
            return false;
        }
    }
}
