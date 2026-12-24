using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Warrior.Finishers
{    // The Soulforged Greatsaber's finisher (D-069): GILDED CRESCENT. The great swing leaves a crescent
    // of gold hanging where it passed; a breath later it shatters into shards that cut all along it.
    // ai[1] is the crescent's radius. One hit, when it shatters.
    public class GildedCrescent : HeldFinisher
    {
        private const int Shatter = 18;
        private const int Chords = 12;

        protected override int Life => Shatter + 10;

        private static readonly Color Gold = new Color(255, 205, 90);

        private float Radius => Math.Max(32f, Projectile.ai[1]);

        private Vector2 PointAt(int i)
        {
            float a = Aim + Facing * MathHelper.Lerp(-1.6f, 1.2f, i / (float)Chords);
            return Projectile.Center + a.ToRotationVector2() * Radius;
        }

        protected override void Start()
        {
            SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.2f, Volume = 0.5f }, Projectile.Center);
        }

        public override bool? CanDamage() => Age >= Shatter && Age <= Shatter + 3 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            for (int i = 0; i < Chords; i++)
            {
                if (LineHits(targetHitbox, PointAt(i), PointAt(i + 1), 20f))
                {
                    return true;
                }
            }

            return false;
        }

        protected override void Effects()
        {
            if (Age == Shatter)
            {
                SoundEngine.PlaySound(SoundID.Item27 with { Volume = 0.7f }, Projectile.Center);

                for (int i = 0; i <= Chords; i += 2)
                {
                    ShotFx.Shards(PointAt(i), Gold, 2, 3f, 0.2f, 26);
                }
            }

            Lighting.AddLight(PointAt(Chords / 2), Gold.ToVector3() * 0.5f * (1f - Span(Shatter, Life)));
        }

        protected override void DrawStrike()
        {
            if (Age >= Shatter + 2)
            {
                return;
            }

            float grow = Span(0, 4);
            int shown = (int)(Chords * grow);

            for (int i = 0; i < shown; i++)
            {
                float edge = i == 0 || i == Chords - 1 ? 0.5f : 1f;
                Line(PointAt(i), PointAt(i + 1), Gold, edge, 4);
                Line(PointAt(i), PointAt(i + 1), Color.White, edge * (0.5f + 0.5f * Span(Shatter - 6, Shatter)));
            }
        }
    }
}