using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Warrior.Finishers
{    // The Hunter's Warblade's finisher (D-069): GUT HOOK. Three claw marks rake the prey and the
    // hook drags it back toward the hunter instead of throwing it away. One hit.
    public class GutHook : HeldFinisher
    {
        private const float Claw = 22f;

        protected override int Life => 16;

        protected override void Start()
        {
            SoundEngine.PlaySound(SoundID.Item71 with { Pitch = 0.4f, Volume = 0.6f }, Projectile.Center);
        }

        private void Mark(int i, out Vector2 from, out Vector2 to)
        {
            Vector2 along = Aim.ToRotationVector2() * (i - 1) * 10f;
            Vector2 across = (Aim + MathHelper.PiOver2).ToRotationVector2() * Claw;
            from = Projectile.Center + along - across;
            to = Projectile.Center + along + across * 0.8f + Aim.ToRotationVector2() * -8f;
        }

        public override bool? CanDamage() => Age >= 2 && Age <= 6 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            for (int i = 0; i < 3; i++)
            {
                Mark(i, out Vector2 from, out Vector2 to);

                if (LineHits(targetHitbox, from, to, 12f))
                {
                    return true;
                }
            }

            return false;
        }

        // the hook drags the prey toward the hunter
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = target.Center.X < Owner.Center.X ? 1 : -1;
            modifiers.Knockback *= 1.3f;
        }

        protected override void Effects()
        {
            if (Age == 3)
            {
                ShotFx.Shards(Projectile.Center, new Color(190, 30, 40), 5, 3f);
            }
        }

        protected override void DrawStrike()
        {
            float fade = 1f - Span(6, Life);

            for (int i = 0; i < 3; i++)
            {
                Mark(i, out Vector2 from, out Vector2 to);
                Line(from, Vector2.Lerp(from, to, Span(i, i + 3)), i == 1 ? Color.White : Tint, fade, 2);
            }
        }
    }
}