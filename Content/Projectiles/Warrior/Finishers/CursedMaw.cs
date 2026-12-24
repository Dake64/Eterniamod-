using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Warrior.Finishers
{    // The Corruptor's Ripper's finisher (D-069): CURSED MAW. The flesh blade opens and breathes
    // three jets of cursed fire in a fan from where it lands. One hit, and Cursed Inferno.
    public class CursedMaw : HeldFinisher
    {
        private const float Jet = 96f;
        private static readonly float[] Fan = { -0.35f, 0f, 0.35f };

        protected override int Life => 22;

        private Vector2 JetEnd(int i) => Projectile.Center + (Aim + Fan[i]).ToRotationVector2() * Jet * Span(0, 5);

        protected override void Start()
        {
            SoundEngine.PlaySound(SoundID.Item34 with { Pitch = -0.2f, Volume = 0.6f }, Projectile.Center);
            SoundEngine.PlaySound(SoundID.Item20 with { Pitch = -0.4f, Volume = 0.5f }, Projectile.Center);
        }

        public override bool? CanDamage() => Age >= 2 && Age <= 14 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            for (int i = 0; i < Fan.Length; i++)
            {
                if (LineHits(targetHitbox, Projectile.Center, JetEnd(i), 18f))
                {
                    return true;
                }
            }

            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
            target.AddBuff(BuffID.CursedInferno, 180);
        }

        protected override void Effects()
        {
            if (Age < 14 && Age % 2 == 0)
            {
                for (int i = 0; i < Fan.Length; i++)
                {
                    ShotFx.Cone(Projectile.Center, (Aim + Fan[i]).ToRotationVector2(), Tint, 2, 5f, 0.2f, 16);
                }
            }

            Lighting.AddLight(Projectile.Center, Tint.ToVector3() * 0.6f * (1f - Span(10, Life)));
        }

        protected override void DrawStrike()
        {
            float fade = 1f - Span(12, Life);

            for (int i = 0; i < Fan.Length; i++)
            {
                Line(Projectile.Center, JetEnd(i), Tint, fade, 3, 6f, Age / 2 + i * 7);
                Line(Projectile.Center, Vector2.Lerp(Projectile.Center, JetEnd(i), 0.6f), new Color(230, 255, 160), fade, 1, 4f, Age / 2 + i * 3);
            }
        }
    }
}