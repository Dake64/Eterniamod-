using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Warrior.Finishers
{    // The Titan's Gutcleaver's finisher (D-069): RUNE QUAKE. The slab stamps four runes into the
    // ground ahead; they glow for a breath, then all break open at once in a quake. One hit.
    public class RuneQuake : HeldFinisher
    {
        public const int Runes = 4;
        private const int Burst = 22;
        private const float Spacing = 40f;

        private readonly Vector2[] runes = new Vector2[Runes];

        protected override int Life => Burst + 12;

        private static readonly Color Earth = new Color(150, 110, 70);

        protected override void Start()
        {
            for (int i = 0; i < Runes; i++)
            {
                runes[i] = Ground(new Vector2(Projectile.Center.X + Facing * (8f + i * Spacing), Projectile.Center.Y - 32f), 12);
            }

            SoundEngine.PlaySound(SoundID.Item37 with { Pitch = -0.6f, Volume = 0.6f }, Projectile.Center);
        }

        public override bool? CanDamage() => Age >= Burst && Age <= Burst + 3 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            foreach (Vector2 rune in runes)
            {
                if (targetHitbox.Intersects(new Rectangle((int)rune.X - 20, (int)rune.Y - 56, 40, 56)))
                {
                    return true;
                }
            }

            return false;
        }

        protected override void Effects()
        {
            if (Age == Burst)
            {
                SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.5f, Volume = 0.7f }, Projectile.Center);
                ShotFx.Punch(Projectile.Center, 4f, 12);

                foreach (Vector2 rune in runes)
                {
                    ParticleBursts.Flash(rune - new Vector2(0f, 8f), Tint, 1, 2, 10);
                    ShotFx.Shards(rune, Earth, 5, 4f, 0.3f, 30, false, 2);
                    ParticleBursts.Puff(rune, Earth, 3, 30);
                }
            }

            foreach (Vector2 rune in runes)
            {
                Lighting.AddLight(rune - new Vector2(0f, 8f), Tint.ToVector3() * (Age < Burst ? 0.3f : 0.6f));
            }
        }

        protected override void DrawStrike()
        {
            float fade = 1f - Span(Burst + 4, Life);
            float glow = Age < Burst ? 0.4f + 0.6f * Span(0, Burst) : fade;

            foreach (Vector2 rune in runes)
            {
                Vector2 c = rune - new Vector2(0f, 6f);
                Line(c + new Vector2(-6f, 0f), c + new Vector2(6f, 0f), Tint, glow, 2);
                Line(c + new Vector2(0f, -6f), c + new Vector2(0f, 4f), Tint, glow, 2);
                Line(c + new Vector2(-4f, -4f), c + new Vector2(4f, 4f), Color.White, glow * 0.7f);

                if (Age >= Burst)
                {
                    Line(rune, rune - new Vector2(0f, 48f * Span(Burst, Burst + 4)), Earth, fade, 4, 4f, (int)rune.X);
                }
            }
        }
    }
}