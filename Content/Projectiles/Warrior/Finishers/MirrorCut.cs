using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Warrior.Finishers
{    // The Quicksilver Fang's finisher (D-069): MIRROR CUT. The mercury remembers the swing: a mirror
    // of the blade sweeps back up the way it came, a breath later. One hit. ai[1] is the reach.
    public class MirrorCut : HeldFinisher
    {
        private const int From = 3, To = 13;

        protected override int Life => 22;

        private float Reach => Math.Max(24f, Projectile.ai[1]);

        private float AngleAt(float t)
        {
            float u = 1f - (float)Math.Pow(1f - t, 3);
            return Aim + Facing * MathHelper.Lerp(1.75f, -1.9f, u);
        }

        private Vector2 Shoulder => Owner.RotatedRelativePoint(Owner.MountedCenter);

        public override bool? CanDamage() => Age >= From && Age <= To ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            LineHits(targetHitbox, Shoulder, Shoulder + AngleAt(Span(From, To)).ToRotationVector2() * Reach, 20f);

        protected override void Effects()
        {
            if (Age == From)
            {
                SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 0.5f, Volume = 0.8f }, Owner.Center);
            }

            if (Age >= From && Age <= To)
            {
                Vector2 tip = Shoulder + AngleAt(Span(From, To)).ToRotationVector2() * Reach;
                ParticleBursts.Sparks(tip, new Color(220, 230, 240), 1, 2f, 14);
                Lighting.AddLight(tip, Tint.ToVector3() * 0.5f);
            }
        }

        protected override void DrawStrike()
        {
            if (Age < From)
            {
                return;
            }

            float fade = 1f - Span(To, Life);

            // the mirrored blade and its trail, silver fading to the fang's colour
            for (int k = 3; k >= 0; k--)
            {
                float t = Span(From, To) - k * 0.08f;

                if (t < 0f)
                {
                    continue;
                }

                Vector2 dir = AngleAt(t).ToRotationVector2();
                Color c = k == 0 ? new Color(235, 240, 250) : Tint;
                Line(Shoulder + dir * 12f, Shoulder + dir * Reach, c, fade * (1f - k * 0.22f), k == 0 ? 2 : 1);
            }
        }
    }
}