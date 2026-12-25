using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Mage
{
    // IT COMES UP (D-077): a crown of rock out of the floor, wider and taller by the charge it was held for
    // (ai[1], 1 to 3); it stands a moment and falls to pieces.
    public class SeismicSpires : StaffSpell
    {
        private const int Rises = 6;
        private const int Falls = 14;

        private static readonly Color Lit = new Color(236, 204, 146);
        private static readonly Color Stone = new Color(178, 128, 82);
        private static readonly Color Mid = new Color(124, 82, 58);
        private static readonly Color Dark = new Color(74, 46, 44);
        private static readonly Color Rim = new Color(34, 20, 24);
        private static readonly Color Ember = new Color(255, 196, 96);

        protected override int Lasts => 44;

        protected override int Size => 24;

        protected override int MostFoes => 6;

        private float Half => 34f + 22f * State;

        private float Tall => 62f + 34f * State;

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.4f + 0.15f * State, Pitch = -0.2f - 0.12f * State }, Projectile.Center);
            SoundEngine.PlaySound(SoundID.Item69 with { Volume = 0.7f, Pitch = -0.3f }, Projectile.Center);
            ShotFx.Punch(Projectile.Center, 1.5f + 2f * State, 10);

            if (Main.dedServ)
            {
                return;
            }

            for (int i = 0; i < 12 + 8 * State; i++)
            {
                Vector2 at = Projectile.Center + new Vector2(Main.rand.NextFloat(-1f, 1f) * Half, -4f);
                ParticleSystem.Spawn(new PixelParticle(at, new Vector2(Main.rand.NextFloat(-3f, 3f), Main.rand.NextFloat(-9f, -3f)), Main.rand.NextBool(4) ? Ember : Stone, 40, Main.rand.NextBool() ? 2 : 1) { Gravity = 0.32f });
            }

            for (int i = 0; i < 6; i++)
            {
                ParticleBursts.Puff(Projectile.Center + new Vector2((i - 2.5f) * Half * 0.4f, -4f), new Color(168, 142, 112), 1, 34);
            }
        }

        protected override void Lives()
        {
            Lighting.AddLight(Projectile.Center - new Vector2(0f, Tall * 0.4f), 0.4f, 0.28f, 0.1f);

            // it crumbles
            if (!Main.dedServ && Projectile.timeLeft < Falls)
            {
                Vector2 at = Projectile.Center + new Vector2(Main.rand.NextFloat(-1f, 1f) * Half, -Main.rand.NextFloat() * Tall * 0.7f);
                ShotFx.Shards(at, Stone, 2, 1.6f, 0.3f, 26, false, 2);
            }
        }

        public override bool? CanDamage() => Age <= 7 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            targetHitbox.Intersects(new Rectangle((int)(Projectile.Center.X - Half), (int)(Projectile.Center.Y - Tall), (int)(Half * 2f), (int)Tall + 10));

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = target.Center.X < Projectile.Center.X ? -1 : 1;
        }

        // How far a side stands out at a height: straight from one break to the next.
        private static float Edge(int seed, float s, float t, float half)
        {
            float at = s / 15f;
            int k = (int)at;
            float bump = MathHelper.Lerp(Hash(seed + k), Hash(seed + k + 1), at - k) - 0.5f;
            return Math.Max(0.6f, half * (1f - (float)Math.Pow(t, 1.35f)) + bump * 6.5f * (1f - t * 0.6f));
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float rise = Math.Min(1f, Age / (float)Rises);
            rise = 1f - (1f - rise) * (1f - rise) + 0.06f * (float)Math.Sin(MathHelper.Pi * Math.Min(1f, Age / 10f));
            float sink = MathHelper.Clamp(Projectile.timeLeft / (float)Falls, 0f, 1f);
            Color light = LitAt(Projectile.Center, 0.45f);
            int spires = 5 + 2 * ((int)State / 2);
            int[] order = new int[spires];

            // the outer ones behind, the middle one in front
            for (int i = 0; i < spires; i++)
            {
                order[i] = i % 2 == 0 ? i / 2 : spires - 1 - i / 2;
            }

            foreach (int i in order)
            {
                int seed = i * 7 + Projectile.identity;
                float u = (i - (spires - 1) / 2f) / ((spires - 1) / 2f);
                float tall = Tall * (1f - 0.5f * Math.Abs(u) - 0.3f * Hash(seed) * (u == 0f ? 0f : 1f)) * rise * sink;
                float lean = u * 0.6f + 0.16f * (Hash(seed + 1) - 0.5f), half = (10f + 5f * State) * (1f - 0.35f * Math.Abs(u) + 0.2f * (Hash(seed + 2) - 0.5f));
                Vector2 foot = Projectile.Center + new Vector2(u * Half * 0.72f, 7f);
                Vector2 along = new Vector2((float)Math.Sin(lean), -(float)Math.Cos(lean));

                if (tall < 6f)
                {
                    continue;
                }

                ArtCells.Begin();
                ArtCells.Strip(foot, along, tall, half + 4f, (s, b) =>
                {
                    // a splinter of the bedrock: straight broken edges, each side its own, to a blunt point off its middle
                    float t = s / tall;
                    float left = Edge(seed + 11, s, t, half), right = Edge(seed + 47, s, t, half);

                    if (b < -left || b > right)
                    {
                        return Color.Transparent;
                    }

                    // two faces, and the ridge where they meet
                    float ridge = (0.1f + 0.3f * (Hash(seed + 5) - 0.5f)) * half * (1f - t) + 2.4f * (float)Math.Sin(s * 0.07f + seed);
                    float glow = Math.Abs(b - ridge - 3f * (float)Math.Sin(s * 0.21f + seed * 2f));

                    if (t < 0.4f && glow < 1.4f * (1f - t * 1.6f))
                    {
                        return Ember;
                    }

                    // a bed of the rock across it, now and then, aslant
                    float bed = (s * 0.9f - b * 0.55f + 31f * Hash(seed + 3)) / 27f;
                    bool seam = bed - (float)Math.Floor(bed) < 0.075f && Hash(seed + (int)bed) > 0.35f;

                    if (b < ridge)
                    {
                        return seam ? Mid : b < -left + 2.6f || t > 0.93f ? Lit : Stone;
                    }

                    return seam ? Dark : b > right - 3.4f ? Dark : Mid;
                });
                ArtCells.End(light, Rim, sink > 0.5f ? 1f : sink * 2f);
            }

            return false;
        }
    }
}
