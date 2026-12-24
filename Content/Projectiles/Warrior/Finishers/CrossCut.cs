using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Warrior.Finishers
{    // The Training Blade's finisher (D-069): CROSS CUT. Two clean cuts cross where the blade lands,
    // one after the other -- the first thing a swordsman is taught. One hit.
    public class CrossCut : HeldFinisher
    {
        private const float Arm = 34f;

        protected override int Life => 18;

        private Vector2 CutA => new Vector2(Arm, Arm).RotatedBy(Aim);
        private Vector2 CutB => new Vector2(Arm, -Arm).RotatedBy(Aim);

        protected override void Start()
        {
            SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 0.5f, Volume = 0.8f }, Projectile.Center);
        }

        public override bool? CanDamage() => Age >= 3 && Age <= 8 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            LineHits(targetHitbox, Projectile.Center - CutA, Projectile.Center + CutA, 14f) ||
            LineHits(targetHitbox, Projectile.Center - CutB, Projectile.Center + CutB, 14f);

        protected override void Effects()
        {
            if (Age == 5)
            {
                ParticleBursts.Flash(Projectile.Center, Tint, 1, 2, 10);
                ShotFx.Twinkle(Projectile.Center, Color.White, 4, 12);
            }

            Lighting.AddLight(Projectile.Center, Tint.ToVector3() * 0.4f * (1f - Span(0, Life)));
        }

        protected override void DrawStrike()
        {
            float fade = 1f - Span(8, Life);
            Vector2 a = CutA, b = CutB;
            Line(Projectile.Center - a, Projectile.Center - a + 2f * a * Span(0, 4), Color.White, fade, 2);
            Line(Projectile.Center - b, Projectile.Center - b + 2f * b * Span(2, 6), Tint, fade, 2);
        }
    }
}