using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Warrior.Finishers
{    // The Serrated Iron Blade's finisher (D-069): SAW GRIND. Where the blade lands its teeth keep
    // biting: a spinning ring of iron teeth grinds four times in half a second.
    public class SawGrind : HeldFinisher
    {
        public const int Grinds = 4;
        private const int Every = 7;
        private const float Radius = 24f;

        protected override int Life => Grinds * Every + 2;
        protected override int HitCooldown => Every;

        protected override void Start()
        {
            SoundEngine.PlaySound(SoundID.Item23 with { Volume = 0.55f, Pitch = 0.15f }, Projectile.Center);
        }

        protected override void Behave() => Projectile.rotation += 0.45f * Facing;

        public override bool? CanDamage() => Age >= 2 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, Radius);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
            ShotFx.Shards(target.Center, new Color(200, 40, 40), 3, 2.5f);
        }

        protected override void Effects()
        {
            if (Age % 3 == 0)
            {
                Vector2 tooth = Projectile.Center + (Projectile.rotation + Age).ToRotationVector2() * Radius;
                ParticleBursts.Sparks(tooth, new Color(255, 215, 160), 2, 3f, 12);
            }

            Lighting.AddLight(Projectile.Center, Tint.ToVector3() * 0.3f);
        }

        protected override void DrawStrike()
        {
            float fade = 1f - Span(Life - 6, Life);

            for (int i = 0; i < 8; i++)
            {
                float a = Projectile.rotation + i * MathHelper.TwoPi / 8f;
                Vector2 root = Projectile.Center + a.ToRotationVector2() * (Radius - 9f);
                Vector2 tip = Projectile.Center + (a + 0.3f * Facing).ToRotationVector2() * Radius;
                Line(root, tip, new Color(210, 215, 225), fade, 2);
                Line(Projectile.Center + a.ToRotationVector2() * 10f, root, Tint, fade * 0.6f);
            }
        }
    }
}