using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Warrior.Finishers
{    // The Crimson Requiem's finisher (D-069): REQUIEM TOLL. A funeral bell tolls: a crimson ring
    // closes in on where the blade landed and bursts there. One hit, when it bursts.
    public class RequiemToll : HeldFinisher
    {
        private const int Burst = 18;
        private const float From = 130f, Radius = 72f;

        protected override int Life => Burst + 12;

        protected override void Start()
        {
            SoundEngine.PlaySound(SoundID.Item35 with { Pitch = -0.6f, Volume = 0.8f }, Projectile.Center);
        }

        public override bool? CanDamage() => Age >= Burst && Age <= Burst + 3 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, Radius);

        protected override void Effects()
        {
            if (Age == Burst)
            {
                SoundEngine.PlaySound(SoundID.Item74 with { Pitch = 0.1f, Volume = 0.5f }, Projectile.Center);
                ParticleBursts.Flash(Projectile.Center, Tint, 1, 4, 12);
                ParticleBursts.Ring(Projectile.Center, Tint, 10f, 80f, 18, 3);
                ShotFx.Shards(Projectile.Center, Tint, 8, 4f);
                ShotFx.Punch(Projectile.Center, 3f, 10);
            }

            Lighting.AddLight(Projectile.Center, Tint.ToVector3() * (Age < Burst ? 0.3f + 0.4f * Span(0, Burst) : 0.8f * (1f - Span(Burst, Life))));
        }

        protected override void DrawStrike()
        {
            if (Age >= Burst)
            {
                return;
            }

            float t = (float)Math.Pow(Span(0, Burst), 1.6);
            float r = MathHelper.Lerp(From, 16f, t);
            const int Segments = 24;

            for (int i = 0; i < Segments; i++)
            {
                float a0 = Aim + i * MathHelper.TwoPi / Segments, a1 = Aim + (i + 1) * MathHelper.TwoPi / Segments;
                Line(Projectile.Center + a0.ToRotationVector2() * r, Projectile.Center + a1.ToRotationVector2() * r, Tint, 0.4f + 0.6f * t, 3);
                Line(Projectile.Center + a0.ToRotationVector2() * (r - 3f), Projectile.Center + a1.ToRotationVector2() * (r - 3f), Color.White, t);
            }
        }
    }
}