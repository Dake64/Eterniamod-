using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Warrior;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Finishers;

namespace Eternia.Content.Projectiles.Warrior.Moves
{
    // THE TRAINING BLADE TEACHES (D-077): a fencing drill, its strokes chalked in the air as in a
    // master's manual. Down, up, and a third stroke that goes where you point it: at a foe above, it
    // LIFTS; ahead, it SHOVES; below, it PINS to the ground.
    //
    // ai[0]: the stroke (Down, Up, Lift, Shove, Pin).
    public class DrillStroke : HeldMove
    {
        public const int Down = 0, Up = 1, Lift = 2, Shove = 3, Pin = 4;

        private static readonly Color Chalk = new Color(236, 232, 214);
        private static readonly Color Wood = new Color(176, 124, 74);

        private int Stroke => (int)Projectile.ai[0];
        private bool Third => Stroke >= Lift;

        protected override bool Wields(Item item) => item.ModItem is TrainingBlade;

        // A lift and a pin are strokes of the world, up and down, whatever the slant of the aim.
        private float Level => Facing > 0 ? 0f : MathHelper.Pi;

        protected override void Start()
        {
            SoundEngine.PlaySound(SoundID.Item1 with { Pitch = Third ? -0.25f : Stroke == Up ? 0.1f : 0f, PitchVariance = 0.08f }, Owner.Center);
        }

        private static void Arc(int stroke, out float from, out float to)
        {
            (from, to) = stroke switch
            {
                Down => (-1.9f, 1.2f),
                Up => (1.3f, -1.8f),
                Lift => (1.5f, -1.9f),
                _ => (-2.3f, 1.35f),
            };
        }

        protected override void Move()
        {
            if (Stroke == Shove)
            {
                Thrust(0.3f, 0.48f, 0.7f, 14f);
                return;
            }

            Arc(Stroke, out float from, out float to);
            Cut(from, to, Third ? 0.3f : 0.16f, Third ? 0.85f : 1f);

            if (Third)
            {
                Angle = Level + Angle - Aim;
                Hand = Shoulder + Angle.ToRotationVector2() * 9f;
            }
        }

        protected override bool Cuts => T >= (Third ? 0.3f : 0.16f) && T <= 0.8f;

        protected override float Width => 22f;

        protected override Vector2? Throws(NPC target) => Stroke switch
        {
            Lift => new Vector2(Facing * 1.2f, -9.5f),
            Shove => new Vector2(Facing * 11f, -2.5f),
            Pin => new Vector2(0f, 13f),
            _ => null,
        };

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);

            if (Third && !target.boss)
            {
                modifiers.Knockback *= 0f;      // it is thrown (Throws), not knocked back
            }
        }

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            ShotFx.Shards(Vector2.Clamp(Point, target.TopLeft, target.BottomRight), Wood, Third ? 7 : 3, 2.6f, 0.2f, 24, glowing: false);

            if (Third)
            {
                ShotFx.Punch(target.Center, 1.5f, 6);
                HeldFinisher.Spawn<CrossCut>(Owner, Projectile, target.Center, (int)(Projectile.damage / TrainingBlade.ThirdDamage * TrainingBlade.CrossShare + 0.5f));
            }
        }

        // The manual's chalk: the way the stroke goes, in dashes, with an arrow at its end.
        private void DrawChalk()
        {
            float seen = Math.Min(1f, T * 6f) * (1f - Span(0.75f, 1f));

            if (seen <= 0f)
            {
                return;
            }

            float r = Projectile.scale * (Owner.HeldItem.width + 14f);
            float drawn = Span(0f, Third ? 0.32f : 0.2f);
            Vector2 tip, way;
            ArtCells.Begin();

            if (Stroke == Shove)
            {
                way = Aim.ToRotationVector2();
                tip = Shoulder + way * (r + 26f) * drawn;

                for (float d = 24f; d < (r + 26f) * drawn; d += 2f)
                {
                    if ((int)(d / 6f) % 2 == 0)
                    {
                        ArtCells.Dot(Shoulder + way * d + way.RotatedBy(MathHelper.PiOver2) * 10f, Chalk);
                    }
                }

                tip += way.RotatedBy(MathHelper.PiOver2) * 10f;
            }
            else
            {
                Arc(Stroke, out float from, out float to);
                float middle = Third ? Level : Aim;
                float a = middle + Facing * from, b = middle + Facing * MathHelper.Lerp(from, to, drawn);
                int dots = (int)(Math.Abs(b - a) * r / 2f);

                for (int i = 0; i <= dots; i++)
                {
                    if (i / 3 % 2 == 0)
                    {
                        ArtCells.Dot(Shoulder + MathHelper.Lerp(a, b, i / (float)Math.Max(1, dots)).ToRotationVector2() * r, Chalk);
                    }
                }

                tip = Shoulder + b.ToRotationVector2() * r;
                way = (b + Facing * Math.Sign(to - from) * MathHelper.PiOver2).ToRotationVector2();
            }

            for (int side = -1; side <= 1; side += 2)
            {
                ArtCells.Line(tip, tip - way.RotatedBy(side * 0.6f) * 9f, Chalk);
            }

            ArtCells.End(Color.White, Color.Transparent, seen * 0.8f);
        }

        protected override void DrawMove(Color light)
        {
            DrawChalk();
            DrawSword(light);
        }
    }
}
