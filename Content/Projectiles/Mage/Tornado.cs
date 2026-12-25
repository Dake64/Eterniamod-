using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Guardian;

namespace Eternia.Content.Projectiles.Mage
{
    // THE HURRICANE STAFF'S TORNADO (D-077, 2026-12-24): it stands while the staff is held and walks the
    // ground after the cursor. It drags the lesser foes about it in and carries them round, it grows with
    // every breath, and when you let go it bursts and throws them all out.
    public class Tornado : HeldSpell
    {
        private const int BurstTicks = 18;

        private static readonly Color[] Air = { new Color(250, 255, 252), new Color(200, 238, 230), new Color(128, 196, 194), new Color(62, 116, 134) };
        private static readonly Color Dust1 = new Color(186, 160, 122);

        private float grown;

        protected override int Lasts => 60;

        protected override int Every => Beat;

        protected override int Size => 24;

        protected override int AtLeast => 10;

        protected override bool Holds(Item item) => item.ModItem is HurricaneStaff;

        private int Burst => (int)Projectile.localAI[1];

        private float Tall => HurricaneStaff.Tall * (0.55f + 0.45f * grown) * (Awakened ? 1.25f : 1f) * MathHelper.Clamp(Age / 12f, 0.1f, 1f);

        private float Wide => HurricaneStaff.Wide * (0.55f + 0.45f * grown) * (Awakened ? 1.3f : 1f);

        // Its foot is its centre.
        public static Vector2 Foot(Vector2 at) => new Vector2(at.X, ShieldGround.Floor(at.X, at.Y, 4, 22) ?? at.Y + 60f);

        // Half its width at a height (0 the foot, 1 the top).
        private float HalfAt(float h) => Wide * (0.12f + 0.38f * (float)Math.Pow(h, 1.25f));

        private float Sway(float h) => (float)Math.Sin(Age * 0.09f + h * 3.2f) * 12f * h - Projectile.velocity.X * 3.2f * h * h;

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item32 with { Volume = 0.7f, Pitch = -0.4f }, Projectile.Center);
        }

        protected override void Goes()
        {
            if (!Held)
            {
                Projectile.localAI[1]++;
                Projectile.velocity *= 0.9f;

                if (Burst > BurstTicks)
                {
                    Projectile.Kill();
                }

                return;
            }

            grown = MathHelper.Clamp(Uses / HurricaneStaff.GrownAt, 0f, 1f);

            if (Mine)
            {
                // after the cursor, along the ground, over what a tornado climbs
                float off = Main.MouseWorld.X - Projectile.Center.X;
                float reach = MathHelper.Clamp(Main.MouseWorld.X, Owner.Center.X - HurricaneStaff.Reach, Owner.Center.X + HurricaneStaff.Reach) - Projectile.Center.X;
                Projectile.velocity.X = MathHelper.Lerp(Projectile.velocity.X, MathHelper.Clamp(reach * 0.12f, -HurricaneStaff.Speed, HurricaneStaff.Speed), 0.12f);
                float foot = Foot(new Vector2(Projectile.Center.X + Projectile.velocity.X, Math.Abs(off) < 40f ? MathHelper.Lerp(Projectile.Center.Y, Main.MouseWorld.Y, 0.1f) : Projectile.Center.Y)).Y;
                Projectile.velocity.Y = MathHelper.Clamp((foot - Projectile.Center.Y) * 0.25f, -9f, 9f);
                Projectile.netUpdate |= Age % 6 == 0;
            }

            // the lesser foes go in, and round
            float tall = Tall;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!Light(npc) || Math.Abs(npc.Center.X - Projectile.Center.X) > Wide * 0.5f + HurricaneStaff.Drags || npc.Center.Y > Projectile.Center.Y + 40f || npc.Center.Y < Projectile.Center.Y - tall - 60f)
                {
                    continue;
                }

                float phase = Age * 0.11f + i * 2.4f;
                Vector2 seat = Projectile.Center + new Vector2((float)Math.Cos(phase) * Wide * 0.26f, -tall * (0.42f + 0.18f * (float)Math.Sin(i * 1.9f)));
                npc.velocity = Vector2.Lerp(npc.velocity, (seat - npc.Center) * 0.14f, 0.2f);

                if (npc.velocity.Length() > 11f)
                {
                    npc.velocity = Vector2.Normalize(npc.velocity) * 11f;
                }

                npc.netUpdate |= Age % 10 == 0;
            }

            if (Main.dedServ)
            {
                return;
            }

            if (Age % 26 == 0)
            {
                SoundEngine.PlaySound(SoundID.Item32 with { Volume = 0.4f + 0.2f * grown, Pitch = -0.6f + 0.3f * (float)Math.Sin(Age), MaxInstances = 2 }, Projectile.Center);
            }

            ParticleSystem.Spawn(new PixelParticle(Projectile.Center + new Vector2(Main.rand.NextFloat(-1f, 1f) * Wide * 0.4f, -2f), new Vector2(Main.rand.NextFloat(-3f, 3f), Main.rand.NextFloat(-2f, -0.5f)), Dust1, 22, Main.rand.NextBool(3) ? 2 : 1) { Gravity = 0.05f });

            // leaves and grit, going round
            if (Age % 3 == 0)
            {
                float h = Main.rand.NextFloat();
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + new Vector2(Sway(h) - HalfAt(h), -h * tall), new Vector2(HalfAt(h) * 0.16f, -0.9f), Main.rand.NextBool() ? Air[0] : Dust1, 14));
            }
        }

        protected override void LetGo()
        {
            Anew();
            Projectile.timeLeft = BurstTicks + 4;
            Projectile.localNPCHitCooldown = -1;
            Vector2 middle = Projectile.Center - new Vector2(0f, Tall * 0.5f);

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (Light(npc) && Math.Abs(npc.Center.X - middle.X) < Wide * 0.7f && Math.Abs(npc.Center.Y - middle.Y) < Tall * 0.7f)
                {
                    npc.velocity = new Vector2((npc.Center.X < middle.X ? -1f : 1f) * (6f + 6f * grown), -6f - 3f * grown);
                    npc.netUpdate = true;
                }
            }

            SoundEngine.PlaySound(SoundID.Item74 with { Volume = 0.5f, Pitch = -0.3f }, middle);
            ParticleBursts.Ring(middle, Air[1], 12f, Wide * 0.9f + 20f, 20, 2);
            ShotFx.Shards(middle, Air[0], 16, 7f, 0.04f, 28);
            ParticleBursts.Puff(Projectile.Center, new Color(206, 226, 224), 6, 32);
            ShotFx.Punch(middle, 1.5f + 2f * grown, 8);
        }

        public override bool? CanDamage() => Held || Burst < 4 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float extra = Held ? 0f : 26f, tall = Tall;
            float h = MathHelper.Clamp((Projectile.Center.Y - targetHitbox.Center.Y) / Math.Max(1f, tall), 0f, 1f);
            float half = HalfAt(h) + extra, x = Projectile.Center.X + Sway(h);
            return targetHitbox.Bottom > Projectile.Center.Y - tall - extra && targetHitbox.Top < Projectile.Center.Y + 8f && targetHitbox.Right > x - half && targetHitbox.Left < x + half;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Held)
            {
                modifiers.Knockback *= 0f;
            }
            else
            {
                modifiers.SourceDamage *= HurricaneStaff.BurstShare(grown);
                modifiers.HitDirectionOverride = target.Center.X < Projectile.Center.X ? -1 : 1;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // a funnel of air: its near side is bands that wind up and round, its far side shows between them
            float tall = Tall, burst = Held ? 0f : Burst / (float)BurstTicks, spin = Age * 0.34f;
            Color light = LitAt(Projectile.Center - new Vector2(0f, tall / 2f), 0.6f);
            Color white = Air[0].MultiplyRGB(light), pale = Air[1].MultiplyRGB(light), mid = Air[2].MultiplyRGB(light), deep = Air[3].MultiplyRGB(light);
            Vector2 middle = Projectile.Center - new Vector2(0f, tall / 2f);
            float half = HalfAt(1f) * (1f + burst) + 30f;
            SpellArt.Fill(middle, half, tall / 2f + 4f, (dx, dy) =>
            {
                float h = 0.5f - dy / tall;

                if (h < 0f || h > 1f)
                {
                    return Color.Transparent;
                }

                float r = HalfAt(h) * (1f + burst) + 1.5f * (float)Math.Sin(h * 26f - spin * 1.3f);
                float u = (dx - Sway(h)) / r;

                if (Math.Abs(u) > 1f)
                {
                    return Color.Transparent;
                }

                float round = (float)Math.Asin(u);
                float band = (float)Math.Sin(round * 1.5f + h * 30f - spin) + 0.55f * (float)Math.Sin(round * 2.4f - h * 52f + spin * 1.7f);
                band -= burst * 1.6f + 9f * Math.Max(0f, h - 0.86f - 0.05f * (float)Math.Sin(u * 5f + spin * 0.6f));     // (it frays out at the top)

                if (h > 0.9f && band < -0.1f)
                {
                    return Color.Transparent;
                }

                if (band > 1.08f)
                {
                    return white;
                }

                if (band > 0.42f)
                {
                    return pale;
                }

                if (band > -0.1f)
                {
                    return u > 0.72f ? deep : Veil(mid, 0.85f);
                }

                float far = (float)Math.Sin(-round * 1.5f + h * 30f - spin + 2f);
                return Math.Abs(u) > 0.93f ? Veil(deep, 0.8f) : far > 0.6f ? Veil(deep, 0.5f) : Veil(mid, 0.22f);
            }, 1f - burst * burst);
            return false;
        }
    }
}
