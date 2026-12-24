using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Warrior.Finishers
{    // The Revenite Cleaver's finisher (D-069): HEARTBEAT. The revenant's heart beats where the blade
    // lands -- lub, dub, and once more -- and each beat is a pulse that strikes. Up to three hits.
    public class Heartbeat : HeldFinisher
    {
        public const int Beats = 3;
        private static readonly int[] At = { 0, 10, 32 };
        private const float Radius = 60f;

        protected override int Life => 44;
        protected override int HitCooldown => 9;

        private bool Beating(int window)
        {
            foreach (int beat in At)
            {
                if (Age >= beat && Age <= beat + window)
                {
                    return true;
                }
            }

            return false;
        }

        public override bool? CanDamage() => Beating(3) ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, Radius);

        protected override void Effects()
        {
            for (int i = 0; i < At.Length; i++)
            {
                if (Age == At[i])
                {
                    SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.35f, Pitch = i == 1 ? -0.7f : -0.9f }, Projectile.Center);
                    ParticleBursts.Ring(Projectile.Center, Tint, 8f, Radius, 16, 2);
                }
            }

            Lighting.AddLight(Projectile.Center, Tint.ToVector3() * (Beating(6) ? 0.7f : 0.25f));
        }

        protected override void DrawStrike()
        {
            float fade = 1f - Span(Life - 6, Life);
            float beat = Beating(4) ? 1f : 0.4f;
            ShotFx.Halo(Projectile.Center, Tint, Beating(4) ? 2 : 1, 0.45f * fade * beat);

            // the three nuggets of ore, set round the heart
            for (int i = 0; i < 3; i++)
            {
                Vector2 at = Projectile.Center + (MathHelper.TwoPi * i / 3f - MathHelper.PiOver2).ToRotationVector2() * 10f;
                ShotFx.Flare(at, Tint, Beating(4) ? 3 : 2, fade);
            }
        }
    }
}