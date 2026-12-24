using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Warrior.Finishers
{    // The Thornrender's finisher (D-069): BRIAR LINE. Thorns burst from the ground one after another
    // in a line ahead of the blow, like a briar growing in an instant. Each foe is caught once.
    public class BriarLine : HeldFinisher
    {
        public const int Thorns = 5;
        private const int Every = 4;
        private const float Spacing = 32f, Height = 48f;

        private readonly float[] groundY = new float[Thorns];

        protected override int Life => Thorns * Every + 14;

        private float ThornX(int i) => Projectile.Center.X + Facing * (16f + i * Spacing);
        private float Rise(int i) => Span(i * Every, i * Every + 5);
        private bool Active(int i) => Age >= i * Every + 1 && Age <= i * Every + 8;

        protected override void Start()
        {
            for (int i = 0; i < Thorns; i++)
            {
                groundY[i] = Ground(new Vector2(ThornX(i), Projectile.Center.Y - 32f), 12).Y;
            }
        }

        public override bool? CanDamage() => Age >= 1 && Age <= Thorns * Every + 8 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            for (int i = 0; i < Thorns; i++)
            {
                if (Active(i) && targetHitbox.Intersects(new Rectangle((int)ThornX(i) - 9, (int)(groundY[i] - Height), 18, (int)Height)))
                {
                    return true;
                }
            }

            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
            target.AddBuff(BuffID.Poisoned, 120);
        }

        protected override void Effects()
        {
            for (int i = 0; i < Thorns; i++)
            {
                if (Age == i * Every)
                {
                    Vector2 foot = new Vector2(ThornX(i), groundY[i]);
                    SoundEngine.PlaySound(SoundID.Grass with { Pitch = -0.2f + 0.08f * i, Volume = 0.8f }, foot);
                    ParticleBursts.Puff(foot, new Color(110, 85, 55), 3, 24);
                    ShotFx.Shards(foot, new Color(90, 140, 60), 3, 2.5f);
                }
            }
        }

        protected override void DrawStrike()
        {
            float fade = 1f - Span(Life - 8, Life);
            Color bark = new Color(120, 90, 55), green = new Color(110, 170, 70);

            for (int i = 0; i < Thorns; i++)
            {
                float h = Height * Rise(i) * (i % 2 == 0 ? 1f : 0.8f);

                if (h < 2f)
                {
                    continue;
                }

                Vector2 foot = new Vector2(ThornX(i), groundY[i]);
                Vector2 tip = foot - new Vector2(-Facing * 4f, h);
                Line(foot + new Vector2(-4f, 0f), tip, bark, fade, 2);
                Line(foot + new Vector2(4f, 0f), tip, green, fade, 2);
                Line(Vector2.Lerp(foot, tip, 0.5f), Vector2.Lerp(foot, tip, 0.5f) + new Vector2(Facing * 7f, -5f), green, fade);
                Line(tip, tip + new Vector2(0f, -3f), Color.White, fade);
            }
        }
    }
}