using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Warrior.Finishers
{    // The Bonewarden Sabre's finisher (D-069): BONE JAWS. The warden's jaw closes on the foe: a row
    // of teeth drops from above, another rises from below, and they snap shut. One hit.
    public class BoneJaws : HeldFinisher
    {
        private const int Snap = 8;
        private const float Gape = 44f, Width = 64f;

        protected override int Life => 22;

        private static readonly Color Bone = new Color(235, 220, 190);

        public override bool? CanDamage() => Age >= Snap - 1 && Age <= Snap + 3 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, 40f);

        protected override void Effects()
        {
            if (Age == Snap)
            {
                SoundEngine.PlaySound(SoundID.NPCHit2 with { Pitch = -0.3f }, Projectile.Center);
                SoundEngine.PlaySound(SoundID.Item71 with { Pitch = 0.1f, Volume = 0.5f }, Projectile.Center);
                ShotFx.Shards(Projectile.Center, Bone, 6, 3f, 0.2f, 26, false);
                ShotFx.Punch(Projectile.Center, 2f, 8);
            }

            Lighting.AddLight(Projectile.Center, Tint.ToVector3() * 0.3f);
        }

        protected override void DrawStrike()
        {
            float close = (float)Math.Pow(Span(0, Snap), 2);
            float fade = 1f - Span(Snap + 4, Life);
            float gap = MathHelper.Lerp(Gape, 4f, close);

            for (int row = -1; row <= 1; row += 2)
            {
                float y = Projectile.Center.Y + row * gap;

                for (int i = 0; i < 5; i++)
                {
                    float x = Projectile.Center.X - Width / 2f + i * Width / 4f;
                    Vector2 root = new Vector2(x, y + row * 6f);
                    Vector2 tip = new Vector2(x + (i == 2 ? 0f : 0f), y - row * (i == 1 || i == 3 ? 12f : 8f));
                    Line(root - new Vector2(4f, 0f), tip, Bone, fade, 2);
                    Line(root + new Vector2(4f, 0f), tip, Tint, fade);
                }

                Line(new Vector2(Projectile.Center.X - Width / 2f - 6f, y + row * 6f), new Vector2(Projectile.Center.X + Width / 2f + 6f, y + row * 6f), Bone, fade, 2);
            }
        }
    }
}