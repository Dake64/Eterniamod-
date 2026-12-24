using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Warrior.Finishers
{    // The Dread Reaver's finisher (D-069): REAP. The falx comes all the way round: a crimson circle
    // sweeps around the reaper and cuts everything standing in it. One hit.
    public class Reap : HeldFinisher
    {
        private const float Inner = 24f, Outer = 112f;

        protected override int Life => 20;

        private float Sweep => Span(0, 10);

        protected override void Start()
        {
            SoundEngine.PlaySound(SoundID.Item71 with { Pitch = -0.6f }, Owner.Center);
        }

        protected override void Behave() => Projectile.Center = Owner.MountedCenter;

        public override bool? CanDamage() => Age >= 2 && Age <= 10 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            RingHits(targetHitbox, Projectile.Center, Inner, MathHelper.Lerp(60f, Outer, Sweep));

        protected override void Effects()
        {
            if (Age == 1)
            {
                ParticleBursts.Ring(Projectile.Center, Tint, 30f, Outer, 18, 3);
            }

            float a = Aim + Facing * Sweep * MathHelper.TwoPi;
            ParticleBursts.Sparks(Projectile.Center + a.ToRotationVector2() * Outer * 0.85f, Tint, 1, 2f, 14);
            Lighting.AddLight(Projectile.Center, Tint.ToVector3() * 0.5f * (1f - Span(10, Life)));
        }

        protected override void DrawStrike()
        {
            float fade = 1f - Span(10, Life);
            const int Segments = 28;
            int shown = (int)(Segments * Sweep);
            float r = Outer * 0.85f;

            for (int i = 0; i < shown; i++)
            {
                float a0 = Aim + Facing * i * MathHelper.TwoPi / Segments;
                float a1 = Aim + Facing * (i + 1) * MathHelper.TwoPi / Segments;
                float head = (i + 1f) / Math.Max(1, shown);
                Line(Projectile.Center + a0.ToRotationVector2() * r, Projectile.Center + a1.ToRotationVector2() * r, Tint, fade * head, 3);
                Line(Projectile.Center + a0.ToRotationVector2() * (r + 3f), Projectile.Center + a1.ToRotationVector2() * (r + 3f), Color.White, fade * head * head);
            }
        }
    }
}