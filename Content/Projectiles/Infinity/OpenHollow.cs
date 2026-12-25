using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Guardian;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Infinity
{
    // THE BOUNDLESS ORB, OPEN (D-077, 2026-12-24): the hole leaves the staff and opens where the cursor was. It
    // is heavy: it hardly follows. While it is held it grows, drags the lesser foes in, grinds what touches it
    // and swallows small shots, each of which feeds it; let go, it falls in on itself, and what it held
    // comes out at once.
    public class OpenHollow : HeldSpell
    {
        private const int FallTicks = 9;            // it shuts...
        private const int BurstTicks = 20;          // ...and bursts

        private float eaten;

        protected override bool HasElement => false;

        protected override int Lasts => 60;

        protected override int Every => Beat;

        protected override int Size => 24;

        protected override int AtLeast => 8;

        protected override bool Holds(Item item) => item.ModItem is BoundlessOrb;

        private int Shut => (int)Projectile.localAI[1];

        private int Burst => Shut - FallTicks;

        // How long it has fed, in uses: twice as fast in the Arcane Overload.
        private float Fed => Math.Min(BoundlessOrb.FullUses, 1f + Uses * (PureMana.Overloaded(Owner) ? 2f : 1f));

        private float Grown => (Fed - 1f) / (BoundlessOrb.FullUses - 1f);

        // The black of it.
        private float Radius => MathHelper.Lerp(16f, 40f, Grown) * MathHelper.Clamp(Age / 12f, 0.1f, 1f) * (Held ? 1f : Math.Max(0f, 1f - Shut / (float)FallTicks));

        private float BurstRadius => MathHelper.Lerp(84f, 168f, Grown);

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item117 with { Volume = 0.5f, Pitch = -0.6f }, Projectile.Center);
            ParticleBursts.Ring(Projectile.Center, PureMana.Blue[1], 60f, 8f, 16, 2);
        }

        protected override void Goes()
        {
            float grown = Grown;
            Lighting.AddLight(Projectile.Center, new Vector3(0.42f, 0.5f, 1f) * (0.6f + 0.6f * grown));

            if (!Held)
            {
                Shuts();
                return;
            }

            if (Mine)
            {
                Vector2 to = Main.MouseWorld - Projectile.Center;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, to.SafeNormalize(Vector2.Zero) * Math.Min(BoundlessOrb.Drift, to.Length() * 0.1f), 0.08f);
                Projectile.netUpdate |= Age % 8 == 0;
            }

            float pull = BoundlessOrb.Pull * (0.6f + 0.4f * grown);

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!Light(npc))
                {
                    continue;
                }

                Vector2 to = Projectile.Center - npc.Center;
                float far = to.Length();

                if (far > pull || far < 6f)
                {
                    continue;
                }

                // round and in, faster the nearer
                Vector2 way = to / far;
                npc.velocity = Vector2.Lerp(npc.velocity, (way + way.RotatedBy(MathHelper.PiOver2) * 0.35f) * MathHelper.Lerp(8f, 4f, far / pull), 0.11f);
                npc.netUpdate |= Age % 10 == 0;
            }

            // a small shot that comes near goes in, and feeds it
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile shot = Main.projectile[i];

                if (shot.active && shot.hostile && Vector2.Distance(shot.Center, Projectile.Center) < Radius + 14f && ShotWard.Stops(shot))
                {
                    ShotWard.Break(shot, PureMana.Violet[1]);
                    eaten = Math.Min(BoundlessOrb.MostEaten, eaten + 1f);
                }
            }

            if (Main.dedServ)
            {
                return;
            }

            if (Age % 40 == 0)
            {
                SoundEngine.PlaySound(SoundID.Item15 with { Volume = 0.35f + 0.25f * grown, Pitch = -0.8f, MaxInstances = 2 }, Projectile.Center);
            }

            for (int i = 0; i < 2; i++)
            {
                Vector2 off = Main.rand.NextVector2CircularEdge(1f, 1f) * pull * Main.rand.NextFloat(0.3f, 0.6f);
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + off, -off * 0.055f + off.RotatedBy(MathHelper.PiOver2) * 0.03f, Main.rand.NextBool(3) ? PureMana.Violet[1] : PureMana.Blue[1], 17));
            }
        }

        private void Shuts()
        {
            Projectile.velocity *= 0.8f;
            Projectile.localAI[1]++;

            if (Burst == 0)
            {
                Anew();
                SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.8f, Pitch = -0.35f }, Projectile.Center);
                ParticleBursts.Ring(Projectile.Center, PureMana.Blue[0], 12f, BurstRadius, 18, 3);
                ParticleBursts.Sparks(Projectile.Center, PureMana.Blue[1], 14 + (int)(16f * Grown), 9f, 26);
                ShotFx.Punch(Projectile.Center, 2f + 3f * Grown, 11);
            }

            if (Burst > BurstTicks)
            {
                Projectile.Kill();
            }
        }

        protected override void LetGo()
        {
            Projectile.timeLeft = FallTicks + BurstTicks + 4;
            Projectile.localNPCHitCooldown = -1;
            SoundEngine.PlaySound(SoundID.Item8 with { Volume = 0.7f, Pitch = -0.5f }, Projectile.Center);
        }

        public override bool? CanDamage() => Held || Burst is >= 0 and < 4 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, Held ? Radius * 1.5f + 4f : BurstRadius);

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= Held ? BoundlessOrb.HoldShare : BoundlessOrb.FallShare(Fed) + BoundlessOrb.EatenShare * eaten;
            modifiers.Knockback *= Held ? 0f : 1.6f;
            modifiers.HitDirectionOverride = target.Center.X < Projectile.Center.X ? -1 : 1;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Burst >= 0)
            {
                float t = Burst / (float)BurstTicks;
                SpellArt.Blast(Projectile.Center, BurstRadius * 0.9f, t, Projectile.identity, PureMana.Blue, PureMana.Violet);
                return false;
            }

            float r = Radius, spin = Age * 0.16f;

            if (r < 2f)
            {
                return false;
            }

            // Black, with a thread of light round it; its disc of fire seen from just above -- the near side passes in
            // front, and the far side is bent up over the top, as light is.
            float wide = r * 2.5f, flat = r * 0.62f;
            Color[] hot = PureMana.Blue, cold = PureMana.Violet;
            SpellArt.Fill(Projectile.Center, wide, r * 1.9f, (dx, dy) =>
            {
                float away = (float)Math.Sqrt(dx * dx + dy * dy);
                float ex = dx / wide, ey = (dy - r * 0.1f) / flat, disc = (float)Math.Sqrt(ex * ex + ey * ey), angle = (float)Math.Atan2(ey, ex);
                bool front = dy > r * 0.1f;

                // the side that turns toward you is the brighter one
                float side = 0.5f - 0.5f * ex;

                if (disc is < 1f and > 0.42f && (front || away > r))
                {
                    float lane = (float)Math.Sin(disc * 34f + angle * 2f - spin * 3f) * 0.18f + side * 0.5f + (1f - disc) * 1.1f;
                    return lane > 0.92f ? hot[0] : lane > 0.62f ? hot[1] : lane > 0.34f ? hot[2] : disc > 0.9f ? Veil(cold[3], 0.6f) : cold[2];
                }

                if (away < r)
                {
                    return new Color(4, 2, 14);
                }

                if (away < r + 2.4f)
                {
                    return hot[0];
                }

                // the far side, bent over it
                float arch = (away - r) / (r * 0.72f);

                if (arch < 1f && dy < r * 0.2f)
                {
                    float lane = (float)Math.Sin(arch * 15f - (float)Math.Atan2(dy, dx) * 2f - spin * 3f) * 0.2f + side * 0.45f + (1f - arch) * 0.75f;
                    return lane > 0.95f ? hot[0] : lane > 0.66f ? hot[1] : lane > 0.36f ? hot[2] : arch > 0.82f ? Veil(cold[3], 0.55f) : cold[2];
                }

                return Color.Transparent;
            });

            return false;
        }
    }
}
