using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Warrior.Finishers
{    // The Hallowed Bloodletter's finisher (D-069): PRISM STAR. The crystal blade breaks the light: a
    // six-pointed star of pastel rays bursts from where it lands. One hit.
    public class PrismStar : HeldFinisher
    {
        private const float Ray = 84f;

        private static readonly Color[] Pastels =
        {
            new Color(255, 180, 215), new Color(165, 225, 245), new Color(200, 175, 245),
            new Color(240, 230, 155), new Color(255, 255, 255), new Color(255, 150, 190),
        };

        protected override int Life => 22;

        private Vector2 RayEnd(int i) => Projectile.Center + (Aim + i * MathHelper.TwoPi / 6f).ToRotationVector2() * Ray * Span(0, 5);

        protected override void Start()
        {
            SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.4f, Volume = 0.6f }, Projectile.Center);
            SoundEngine.PlaySound(SoundID.Item27 with { Pitch = 0.2f, Volume = 0.4f }, Projectile.Center);
        }

        public override bool? CanDamage() => Age >= 2 && Age <= 8 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            for (int i = 0; i < 6; i++)
            {
                if (LineHits(targetHitbox, Projectile.Center, RayEnd(i), 12f))
                {
                    return true;
                }
            }

            return false;
        }

        protected override void Effects()
        {
            if (Age == 0)
            {
                ShotFx.Twinkle(Projectile.Center, Color.White, 6, 18);
            }

            if (Age == 5)
            {
                for (int i = 0; i < 6; i++)
                {
                    ShotFx.Shards(RayEnd(i), Pastels[i], 2, 2f, 0.05f, 22);
                }
            }

            Lighting.AddLight(Projectile.Center, new Vector3(0.6f, 0.55f, 0.7f) * (1f - Span(6, Life)));
        }

        protected override void DrawStrike()
        {
            float fade = 1f - Span(8, Life);

            for (int i = 0; i < 6; i++)
            {
                Line(Projectile.Center, RayEnd(i), Pastels[i], fade, 3);
                Line(Projectile.Center, Vector2.Lerp(Projectile.Center, RayEnd(i), 0.7f), Color.White, fade, 1);
            }

            ShotFx.Flare(Projectile.Center, Color.White, 4, fade);
        }
    }
}