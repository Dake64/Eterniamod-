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
    // THE BLACK SUN (D-077, 2026-12-24): it rises over the head of whoever holds the Eclipse Staff; every ray they cast
    // comes out of it and makes it larger. The right click lets it fall where you point.
    //
    // ai[1] the rays it has grown by; ai[2] 0 overhead, 1 falling, 2 come down.
    public class EclipseSun : CurseSpell
    {
        private const float Over = 1f;
        private const float Down = 2f;
        private const int BurstTicks = 24;

        private float shown;

        protected override int Lasts => 90;

        protected override int Size => 24;

        protected override int MostFoes => 8;

        public bool Overhead => Third == 0f;

        private float Grown => MathHelper.Clamp(shown / EclipseStaff.FullSun, 0f, 1f);

        public float Radius => MathHelper.Lerp(9f, 34f, Grown);

        private float BurstRadius => MathHelper.Lerp(50f, 150f, Grown);

        private int Burst => (int)Projectile.localAI[1];

        // A ray more. On its caster's client.
        public void Feed()
        {
            State = Math.Min(EclipseStaff.FullSun, State + 1f);
            Projectile.netUpdate = true;
        }

        public void Drop(Vector2 to, int damage)
        {
            Third = Over;
            Projectile.damage = damage;
            Projectile.velocity = (to - Projectile.Center) / Math.Max(10f, Vector2.Distance(to, Projectile.Center) / 17f);
            Projectile.timeLeft = Math.Max(10, (int)(Vector2.Distance(to, Projectile.Center) / 17f)) + BurstTicks;
            Projectile.netUpdate = true;
        }

        public override bool? CanDamage() => Third == Down && Burst < 4 ? null : false;

        protected override void Lives()
        {
            shown = MathHelper.Lerp(shown, State, 0.14f);
            Lighting.AddLight(Projectile.Center, new Vector3(0.9f, 0.5f, 0.5f) * (0.35f + 0.6f * Grown));

            if (Overhead)
            {
                Hangs();
                return;
            }

            if (Third == Over)
            {
                // gathers way as it comes down; it opens where it was sent, or on the first thing in its road
                if (Projectile.timeLeft <= BurstTicks || Mine && Age % 2 == 0 && Collision.SolidCollision(Projectile.Center - new Vector2(6f), 12, 12) && Projectile.velocity.Y > 0f)
                {
                    Third = Down;
                    Projectile.velocity = Vector2.Zero;
                    Projectile.timeLeft = BurstTicks;
                    Projectile.netUpdate = true;
                }

                return;
            }

            Projectile.velocity = Vector2.Zero;

            if (Projectile.localAI[1]++ == 0f)
            {
                SoundEngine.PlaySound(SoundID.Item62 with { Volume = 0.7f, Pitch = -0.35f }, Projectile.Center);
                SoundEngine.PlaySound(SoundID.Item119 with { Volume = 0.5f, Pitch = 0.2f }, Projectile.Center);
                ParticleBursts.Ring(Projectile.Center, CurseArt.Corona[1], 12f, BurstRadius * 1.15f, 20, 3);
                ParticleBursts.Sparks(Projectile.Center, CurseArt.Corona[0], 8 + (int)(18f * Grown), 8f, 26);
                ShotFx.Punch(Projectile.Center, 1.4f + 3f * Grown, 11);
            }
        }

        private void Hangs()
        {
            Player owner = Owner;

            if (!owner.active || owner.dead || owner.HeldItem.ModItem is not EclipseStaff)
            {
                if (Projectile.timeLeft > 20)
                {
                    Projectile.timeLeft = 20;
                }
            }
            else
            {
                Projectile.timeLeft = 90;
            }

            // over the head, as high as the ceiling lets it
            Vector2 head = owner.MountedCenter;
            float high = 74f + Radius * 0.6f;

            while (high > 30f && Collision.SolidCollision(head - new Vector2(6f, high + 6f), 12, 12))
            {
                high -= 8f;
            }

            Vector2 to = head + new Vector2(0f, -high + 2f * (float)Math.Sin(Age * 0.05f));
            Projectile.velocity = Vector2.Zero;
            Projectile.Center = Age <= 1 ? to : Vector2.Lerp(Projectile.Center, to, 0.35f);

            if (!Main.dedServ && Age % 4 == 0)
            {
                Vector2 off = Main.rand.NextVector2Unit() * Radius * 2.1f;
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + off, -off * 0.06f, CurseArt.Corona[Main.rand.Next(1, 3)], 15));
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, BurstRadius);

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= State * EclipseStaff.SunShare;
            modifiers.Knockback *= 2f;
            modifiers.HitDirectionOverride = target.Center.X < Projectile.Center.X ? -1 : 1;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Color[] c = CurseArt.Corona;

            if (Third == Down)
            {
                SpellArt.Blast(Projectile.Center, BurstRadius, Burst / (float)BurstTicks, Projectile.identity, new[] { CurseArt.Black, c[1], c[2], c[3] });
                return false;
            }

            float seen = Overhead ? MathHelper.Clamp(Projectile.timeLeft / 20f, 0f, 1f) : 1f;
            float r = Radius * MathHelper.Clamp(Age / 10f, 0.2f, 1f), time = Age * 0.05f;

            if (!Overhead)
            {
                ShotFx.Halo(Projectile.Center - Projectile.velocity * 1.5f, c[2], 3, 0.35f);
            }

            // a black disc, a ring of light, and the corona: long at some angles, turning
            SpellArt.Fill(Projectile.Center, r * 2.3f, r * 2.3f, (dx, dy) =>
            {
                float away = (float)Math.Sqrt(dx * dx + dy * dy) / r;

                if (away < 1f)
                {
                    return CurseArt.Black;
                }

                if (away < 1f + 2.2f / r)
                {
                    return c[0];
                }

                float angle = (float)Math.Atan2(dy, dx);
                float reach = 1.18f + 0.95f * (float)Math.Pow(SpellArt.Lumps(angle + time * 0.4f, 7, time * 2.2f), 2.2f);
                float o = (away - 1f) / (reach - 1f);
                return o > 1f ? Color.Transparent : o < 0.34f ? c[1] : o < 0.7f ? c[2] : Veil(c[3], 0.85f);
            }, seen);
            return false;
        }
    }
}
