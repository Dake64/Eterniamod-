using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Guardian;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Guardian.Moves
{
    // SHOVE (the Wooden Shield, D-077): a breath back, a step, and the boss in their chest. Whoever is in
    // front flies; while it goes in, nobody in front touches the one behind the shield.
    public class ShieldShove : ShieldMove
    {
        private static readonly Color Air = new Color(238, 226, 200);
        private static readonly Color Wood = new Color(196, 144, 88);

        private float deep;

        protected override void Start() => SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing with { Volume = 0.7f, Pitch = -0.2f }, Owner.Center);

        protected override void Move()
        {
            deep = T < 0.24f ? -0.6f * EaseOut(Span(0f, 0.24f)) : T < 0.5f ? MathHelper.Lerp(-0.6f, 1f, EaseOut(Span(0.24f, 0.5f))) : 1f - Span(0.68f, 1f);
            Angle = Ahead();
            Hand = Shoulder + Angle.ToRotationVector2() * (8f + 16f * deep) + new Vector2(0f, 2f);
            Reach = 14f;
            Lean = 0.2f * deep;

            if (Projectile.owner == Main.myPlayer && Reaches(0.24f))
            {
                Owner.GetModPlayer<ShieldMovePlayer>().Cover(Duration - Age);

                if (!Planted)
                {
                    Owner.velocity.X = Facing * Math.Max(Math.Abs(Owner.velocity.X), WoodenShield.ShoveStep);
                }
            }
        }

        protected override bool Cuts => T >= 0.24f && T <= 0.72f;

        // The whole front of the body, as far as the shield goes and a little of the air it pushes.
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float from = Owner.Center.X, to = Hand.X + Facing * 26f;
            return targetHitbox.Intersects(new Rectangle((int)Math.Min(from, to), (int)Hand.Y - 32, (int)Math.Abs(to - from), 62));
        }

        protected override Vector2? Throws(NPC target) => new Vector2(Facing * WoodenShield.ShovePush, -3.6f);

        protected override int StopTicks(NPC.HitInfo hit) => 5;

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            SoundEngine.PlaySound(SoundID.Dig with { Volume = 0.9f, Pitch = -0.5f }, target.Center);
            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Volume = 0.45f, Pitch = 0.4f }, target.Center);
            ShotFx.Shards(Point, Wood, 9, 4.2f, 0.2f, 28, false);
            ParticleBursts.Ring(Point, Air, 8f, 46f, 14, 2);
            ShotFx.Punch(target.Center, 3f, 8);
        }

        protected override void DrawMove(Color light)
        {
            Vector2 way = Angle.ToRotationVector2();

            // the air it drives before it: three bows, thinner the further they are
            if (Cuts)
            {
                float gone = Span(0.24f, 0.72f);
                ArtCells.Begin();

                for (int i = 0; i < 3; i++)
                {
                    float r = 34f + 10f * i + 14f * gone;
                    float wide = 0.85f - 0.16f * i;
                    ArtCells.Band(Hand - way * 14f, r, r + 5f - i, Angle - wide, Angle + wide, (t, a) => Air with { A = 0 } * ((0.75f - 0.2f * i) * (1f - gone) * (float)Math.Sin(t * MathHelper.Pi)));
                }

                ArtCells.End(Color.White, Color.Transparent);
            }

            DrawShield(Hand, Upright(Angle), light);
        }
    }
}
