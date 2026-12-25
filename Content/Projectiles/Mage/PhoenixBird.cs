using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Mage
{
    // THE PHOENIX (D-077, 2026-12-24): one bird, that flies where the cursor leads for as long as the staff is
    // held, wheeling through the foes. Let go and it dies in a burst of fire, and leaves an egg. The next
    // bird that flies over the egg is born of it, bigger and hotter -- twice at most.
    //
    // ai[1]: how many times it has been reborn.
    public class PhoenixBird : HeldSpell
    {
        private const int BurstTicks = 20;

        private static readonly Color Rim = new Color(96, 20, 30);

        private float beat;

        protected override int Lasts => 60;

        protected override int Every => Beat;

        protected override int Size => 34;

        protected override int AtLeast => 12;

        protected override bool Holds(Item item) => item.ModItem is PhoenixStaff;

        protected override int MostFoes => Held ? 0 : PhoenixStaff.BurstFoes;

        private float Big => (1f + 0.22f * State) * (Awakened ? 1.2f : 1f);

        private float Radius => PhoenixStaff.BurstRadius * (Awakened ? 1.5f : 1f) * (1f + 0.12f * State);

        private int Burst => (int)Projectile.localAI[1];

        protected override void Begins()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            SoundEngine.PlaySound(SoundID.Item74 with { Volume = 0.5f, Pitch = 0.5f }, Projectile.Center);
            SoundEngine.PlaySound(SoundID.Item32 with { Volume = 0.6f }, Projectile.Center);
        }

        protected override void Goes()
        {
            if (!Held)
            {
                Projectile.localAI[1]++;
                Projectile.velocity *= 0f;

                if (Burst > BurstTicks)
                {
                    Projectile.Kill();
                }

                return;
            }

            // to the cursor, on a bird's turn: it overshoots, wheels and comes round again
            if (Mine)
            {
                Vector2 to = Main.MouseWorld - Projectile.Center;
                float speed = 13f + 3f * State;
                float off = MathHelper.WrapAngle(to.ToRotation() - Projectile.velocity.ToRotation());
                float turn = to.Length() < 46f ? 0.04f : MathHelper.Lerp(0.3f, 0.15f, MathHelper.Clamp((to.Length() - 90f) / 200f, 0f, 1f));
                float heading = Projectile.velocity.ToRotation() + MathHelper.Clamp(off, -turn, turn);
                Projectile.velocity = heading.ToRotationVector2() * MathHelper.Lerp(Projectile.velocity.Length(), speed, 0.12f);
                Projectile.netUpdate |= Age % 6 == 0;

                Projectile egg = State < PhoenixStaff.MostRebirths ? Find<PhoenixEgg>(Owner) : null;

                if (egg != null && Vector2.Distance(egg.Center, Projectile.Center) < 44f)
                {
                    State = Math.Min(PhoenixStaff.MostRebirths, egg.ai[1] + 1f);
                    Projectile.netUpdate = true;
                    egg.Kill();
                }
            }

            Projectile.rotation = Projectile.velocity.ToRotation();
            beat += 0.24f;
            Lighting.AddLight(Projectile.Center, 0.95f, 0.5f, 0.15f);

            if (Projectile.localAI[2] != State)
            {
                Projectile.localAI[2] = State;
                SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.7f, Pitch = 0.2f * State }, Projectile.Center);
                ParticleBursts.Ring(Projectile.Center, SpellArt.Fire[1], 8f, 56f, 18, 2);
                ParticleBursts.Flash(Projectile.Center, SpellArt.Fire[1], 1, 3, 10);
            }

            if (!Main.dedServ)
            {
                Vector2 side = Projectile.velocity.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2) * Main.rand.NextFloat(-34f, 34f) * Big;
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + side - Projectile.velocity, -Projectile.velocity * 0.06f, SpellArt.Fire[Main.rand.Next(1, 3)], 24, Main.rand.NextBool(3) ? 2 : 1) { Gravity = -0.03f });
            }
        }

        // It dies in fire, and leaves the egg.
        protected override void LetGo()
        {
            Anew();
            Projectile.timeLeft = BurstTicks + 4;
            Projectile.localNPCHitCooldown = -1;
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.6f, Pitch = 0.25f }, Projectile.Center);
            SoundEngine.PlaySound(SoundID.DD2_BetsyFireballImpact with { Volume = 0.6f }, Projectile.Center);
            ShotFx.Shards(Projectile.Center, SpellArt.Fire[1], 18, 6f, 0.06f, 36);
            ShotFx.Punch(Projectile.Center, 2.5f, 8);

            if (Mine)
            {
                Projectile old = Find<PhoenixEgg>(Owner);
                old?.Kill();
                Spawn<PhoenixEgg>(Projectile.Center, new Vector2(0f, -2f), 0f, State);
            }
        }

        public override bool? CanDamage() => Held || Burst < 4 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            CircleHits(targetHitbox, Projectile.Center, Held ? 26f * Big : Radius);

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= (1f + PhoenixStaff.RebirthBonus * State) * (Held ? 1f : PhoenixStaff.BurstShare);
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ShotFx.Shards(target.Center, SpellArt.Fire[1], 6, 3f, -0.02f, 24);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (!Held)
            {
                SpellArt.Blast(Projectile.Center, Radius, Burst / (float)BurstTicks, Projectile.identity, SpellArt.Fire);
                return false;
            }

            Draw(Projectile.Center, Projectile.rotation, Big, beat, Age, 1f);
            return false;
        }

        // The bird from above, wings beating: every cell asks where it is on it.
        private static void Draw(Vector2 centre, float rotation, float big, float beat, int age, float opacity)
        {
            float cos = (float)Math.Cos(rotation), sin = (float)Math.Sin(rotation);
            float flap = 0.78f + 0.22f * (float)Math.Sin(beat);
            float sweep = 7f * (float)Math.Cos(beat);
            float span = 42f * flap;
            Color[] fire = SpellArt.Fire;
            ArtCells.Begin();
            SpellArt.Cells(centre, 58f * big, 58f * big, (dx, dy) =>
            {
                float x = (dx * cos + dy * sin) / big, y = (dy * cos - dx * sin) / big;
                float a = Math.Abs(y);

                // the head, its beak and its crest
                if (x > 20f && x < 27f && a < (27f - x) * 0.45f)
                {
                    return fire[1];
                }

                float hx = x - 16f;

                if (hx * hx + y * y < 26f)
                {
                    return a > 1.4f && a < 3.4f && hx > 0f && hx < 2.4f ? fire[3] : fire[0];
                }

                // the body
                if (x * x / 210f + y * y / 34f < 1f)
                {
                    return a < 2.4f ? fire[0] : fire[1];
                }

                // the wings: a leading edge that arches, feathers behind it
                if (a > 3f && a < span)
                {
                    float u = a / span;
                    float front = 5f + 9f * (float)Math.Sin(u * 2.4f) - 20f * u * u * u + sweep * u;
                    float feather = Math.Abs((float)Math.Sin(u * Math.PI * 4.5));
                    float back = front - (17f - 9f * u) - 7f * feather;

                    if (x < front && x > back)
                    {
                        float t = (front - x) / Math.Max(1f, front - back);
                        bool seam = feather < 0.2f && t > 0.4f;
                        return seam ? fire[3] : t < 0.2f ? fire[0] : t < 0.52f ? fire[1] : t < 0.95f ? fire[2] : fire[3];
                    }
                }

                // three tail feathers, streaming
                if (x < -10f && x > -54f)
                {
                    float t = (-x - 10f) / 44f;
                    float wave = 5f * t * (float)Math.Sin(t * 5f - age * 0.28f);

                    for (int k = -1; k <= 1; k++)
                    {
                        float off = Math.Abs(y - wave - k * 11f * t);
                        float half = (k == 0 ? 3.4f : 2.6f) * (1f - t) + (t > 0.72f ? 2.2f * (float)Math.Sin((t - 0.72f) * 11.2f) : 0f) + 0.4f;

                        if (off < half && (k == 0 || t < 0.82f))
                        {
                            return off < half * 0.36f && t < 0.6f ? fire[0] : t < 0.35f ? fire[1] : t < 0.7f || off < 1f ? fire[2] : fire[1];
                        }
                    }
                }

                return Color.Transparent;
            });
            ArtCells.End(Color.White, Rim, opacity);
        }
    }
}
