using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Fighter;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Fighter.Moves
{
    // THE PADDED FISTS HAVE EIGHT LIMBS (D-077): after the fist, the ELBOW, whipped across at arm's
    // length, and the KNEE, flying in to a foe a few steps away and lifting it. Each reaches its own
    // distance; when nobody is that near, the item throws a fist instead.
    //
    // own: 0 the elbow, 1 the knee.
    public class LimbStrike : FistMove
    {
        public const int Elbow = 0, Knee = 1;

        private static readonly Color Cloth = new Color(255, 244, 214);
        private static readonly Color Deep = new Color(196, 158, 104);

        protected override bool Wields(Item item) => item.ModItem is PaddedFists;

        protected override float Worth => Own == Knee ? PaddedFists.KneeDamage : PaddedFists.ElbowDamage;

        protected override Player.CompositeArmStretchAmount Stretch => Own == Elbow ? Player.CompositeArmStretchAmount.Quarter : Player.CompositeArmStretchAmount.ThreeQuarters;

        protected override void Start()
        {
            SoundEngine.PlaySound(SoundID.Item1 with { Pitch = Own == Knee ? -0.35f : 0.25f, PitchVariance = 0.08f }, Owner.Center);

            if (Projectile.owner != Main.myPlayer)
            {
                return;
            }

            // the elbow steps in; the knee leaves the ground
            bool standing = Owner.velocity.Y == 0f;

            if (Own == Knee)
            {
                Owner.velocity.X = Facing * Math.Max(Math.Abs(Owner.velocity.X), PaddedFists.KneeSpeed);

                if (standing)
                {
                    Owner.velocity.Y = -3.4f * Owner.gravDir;
                }
            }
            else if (standing)
            {
                Owner.velocity.X = Facing * Math.Max(Math.Abs(Owner.velocity.X), 2.6f);
            }
        }

        protected override void Move()
        {
            if (Own == Elbow)
            {
                // the forearm folded, the elbow leading: from over the shoulder down across the aim
                float swept = EaseOut(Span(0.12f, 0.7f));
                Angle = Aim + Facing * MathHelper.Lerp(-1.5f, 0.75f, swept);
                Hand = Shoulder + Angle.ToRotationVector2() * 7f + new Vector2(0f, -3f);
                Reach = PaddedFists.ElbowReach;
                Lean = 0.26f * (float)Math.Sin(MathHelper.Pi * Span(0f, 1f));
                OtherHand = Shoulder + new Vector2(Facing * 9f, -5f);
                OtherAngle = Facing > 0 ? -0.9f : MathHelper.Pi + 0.9f;
                return;
            }

            // both hands pull down as the knee comes up
            float up = EaseOut(Span(0f, 0.35f)) * (1f - Span(0.75f, 1f));
            float forward = Facing > 0 ? 0f : MathHelper.Pi;
            Angle = forward;
            Hand = Shoulder + new Vector2(Facing * 12f, MathHelper.Lerp(-10f, 7f, up));
            OtherHand = Shoulder + new Vector2(Facing * 8f, MathHelper.Lerp(-12f, 5f, up));
            OtherAngle = forward + Facing * 0.7f * up;
            Reach = 14f;
            Lean = -0.3f * up;
            Legs = 5;
        }

        protected override Vector2 Point => Own == Knee ? Owner.MountedCenter + new Vector2(Facing * 20f, 6f) : base.Point;

        protected override bool Cuts => Own == Knee ? T >= 0.12f && T <= 0.85f : T >= 0.14f && T <= 0.72f;

        protected override float Width => 22f;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => Own == Knee
            ? CircleHits(targetHitbox, Point, 24f * Projectile.scale)
            : BladeHits(targetHitbox);

        // The knee lifts whoever it meets.
        protected override Vector2? Throws(NPC target) => Own == Knee ? new Vector2(Facing * 2.5f, -7f) : null;

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            if (Own != Knee)
            {
                return;
            }

            // it lands and stops there
            Owner.velocity.X *= 0.2f;
            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Volume = 0.45f, Pitch = 0.3f }, target.Center);
            ParticleBursts.Ring(Point, Cloth, 4f, 30f, 12, 2);
            ShotFx.Punch(Point, 1.6f, 6);
        }

        protected override void Effects()
        {
            if (Own == Knee && T < 0.6f)
            {
                ParticleBursts.Puff(Owner.Bottom + new Vector2(-Facing * 6f, -4f), Deep, 1, 16);
            }
        }

        protected override void DrawMove(Color light)
        {
            DrawOther(light);

            if (Own == Elbow)
            {
                // the crescent the elbow cuts, short and thick
                float turned = EaseOut(Span(0.12f, 0.7f)), fade = 1f - Span(0.6f, 1f);
                float to = Angle, from = Aim - Facing * 1.5f;

                if (turned > 0.05f)
                {
                    ArtCells.Begin();
                    ArtCells.Band(Shoulder, 20f, Reach + 4f, from, to, (f, b) =>
                    {
                        float thin = Math.Abs(b - 0.62f) * 2.4f;
                        return thin > f * f ? Color.Transparent : b > 0.62f + 0.2f * f ? new Color(255, 255, 255, 0) : f > 0.55f ? new Color(Cloth.R, Cloth.G, Cloth.B, 0) : new Color(Deep.R, Deep.G, Deep.B, 0);
                    });
                    ArtCells.End(Color.White, Color.Transparent, 0.85f * fade);
                }

                // the fist stays by the ear: it is the elbow that arrives
                DrawGauntlet(Hand, Angle - Facing * 2.1f, light);
                return;
            }

            DrawGauntlet(Hand, Angle + Facing * 0.8f * Span(0f, 0.35f), light);

            // the knee: a wedge of air driven before it
            float rise = Span(0.08f, 0.4f), gone = 1f - Span(0.55f, 0.95f);

            if (rise > 0f && gone > 0f)
            {
                Vector2 way = new Vector2(Facing, -0.35f);
                way.Normalize();
                float reach = 10f + 16f * rise;
                ArtCells.Begin();
                ArtCells.Strip(Point - way * 12f, way, 16f + reach, 20f, (s, b) =>
                {
                    float f = s / (16f + reach);
                    float edge = 19f * (float)Math.Sqrt(Math.Max(0f, 1f - f));
                    float off = Math.Abs(b);
                    return off > edge || off < edge - 7f * (1f - f) - 3f ? Color.Transparent
                        : off > edge - 3f ? new Color(255, 255, 255, 0) : new Color(Cloth.R, Cloth.G, Cloth.B, 0) * 0.7f;
                });
                ArtCells.End(Color.White, Color.Transparent, 0.9f * gone);
            }
        }
    }
}
