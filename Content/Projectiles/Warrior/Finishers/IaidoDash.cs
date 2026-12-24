using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Warrior.Finishers
{    // The Bloodletter Blade's finisher (D-069): IAIDO. The Swordsman's draw-cut: they dash through,
    // the blade already sheathed -- and a breath later the cut appears along the whole path. One hit
    // to everything on the line. Spawned at the swordsman, who moves on their own client.
    public class IaidoDash : HeldFinisher
    {
        private const int Dash = 6, Cut = 10;
        private const float Speed = 15f;

        private Vector2 start, end;

        protected override int Life => Cut + 12;

        protected override void Start()
        {
            start = Projectile.Center;
            end = start;
            SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 0.7f, Volume = 0.8f }, start);
        }

        protected override void Behave()
        {
            if (Age < Dash && Projectile.owner == Main.myPlayer)
            {
                Vector2 dir = Aim.ToRotationVector2();
                Owner.velocity = new Vector2(dir.X * Speed, dir.Y * Speed * 0.6f);
                Owner.fallStart = (int)(Owner.position.Y / 16f);
            }

            if (Age <= Cut - 2)
            {
                end = Owner.MountedCenter;
            }
        }

        public override bool? CanDamage() => Age >= Cut && Age <= Cut + 3 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => LineHits(targetHitbox, start, end, 30f);

        protected override void Effects()
        {
            if (Age < Dash)
            {
                ParticleBursts.Sparks(Owner.MountedCenter, Tint, 1, 1.5f, 12);
            }

            if (Age == Cut)
            {
                SoundEngine.PlaySound(SoundID.Item71 with { Pitch = 0.3f, Volume = 0.9f }, end);
                ShotFx.Twinkle(Vector2.Lerp(start, end, 0.5f), Color.White, 6, 16);

                for (int i = 0; i <= 6; i++)
                {
                    ParticleBursts.Sparks(Vector2.Lerp(start, end, i / 6f), Tint, 2, 3f, 16);
                }
            }
        }

        protected override void DrawStrike()
        {
            if (Age < Cut - 1)
            {
                // the path, a faint thread until the cut arrives
                Line(start, Owner.MountedCenter, Tint, 0.25f);
                return;
            }

            float fade = 1f - Span(Cut + 2, Life);
            Line(start, end, Tint, fade, 4);
            Line(start, end, Color.White, fade, 1);
        }
    }
}