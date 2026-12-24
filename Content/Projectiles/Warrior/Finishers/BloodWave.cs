using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Warrior.Finishers
{    // The Sanguine Cleaver's finisher (D-069): BLOOD WAVE. The chopper hits the ground and a wave of
    // blood rolls on from it along the floor, over the bumps, through everything in its way. Each
    // foe is struck once.
    public class BloodWave : HeldFinisher
    {
        private const float Speed = 9f;

        protected override int Life => 28;

        private static readonly Color Blood = new Color(200, 25, 40);

        protected override void Start()
        {
            Vector2 foot = Ground(Projectile.Center, 10);
            Projectile.width = 28;
            Projectile.height = 40;
            Projectile.Bottom = foot;
            SoundEngine.PlaySound(SoundID.Item21 with { Pitch = -0.5f, Volume = 0.8f }, foot);
            SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.4f, Volume = 0.35f }, foot);
        }

        protected override void Behave()
        {
            if (Age == 0)
            {
                return;
            }

            // it rolls along the floor: up a step, down a drop
            Vector2 next = new Vector2(Projectile.Center.X + Facing * Speed, Projectile.Bottom.Y - 40f);
            Projectile.Bottom = Ground(next, 6);
        }

        public override bool? CanDamage() => Age >= 1 ? null : false;

        protected override void Effects()
        {
            if (Age % 2 == 0)
            {
                ShotFx.Shards(Projectile.Bottom + new Vector2(Facing * 6f, -6f), Blood, 2, 3f, 0.25f, 24);
            }

            Lighting.AddLight(Projectile.Center, Blood.ToVector3() * 0.4f);
        }

        protected override void DrawStrike()
        {
            float fade = 1f - Span(Life - 6, Life);
            float height = 30f * (float)Math.Sin(MathHelper.Pi * Math.Min(1f, Age / 6f + 0.3f));
            Vector2 foot = Projectile.Bottom;

            // a rolling crest, leaning forward, white foam on top
            for (int i = 0; i < 4; i++)
            {
                float x = -Facing * i * 7f;
                float h = height * (1f - i * 0.22f);
                Line(foot + new Vector2(x, 0f), foot + new Vector2(x + Facing * 6f, -h), i == 0 ? Tint : Blood, fade * (1f - i * 0.2f), 3);
            }

            Line(foot + new Vector2(0f, -height), foot + new Vector2(Facing * 8f, -height + 2f), new Color(255, 200, 200), fade, 1);
        }
    }
}