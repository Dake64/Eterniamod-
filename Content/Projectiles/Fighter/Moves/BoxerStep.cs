using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Fighter;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Fighter.Moves
{
    // THE TRAINING GAUNTLET BOXES (D-077): the one and the two are thrown punches, one with each hand;
    // the third is a HOOK, round the side, when a foe is in reach of it. The right click SLIPS: the body
    // leans out of the way, and for a moment nothing touches it. The punch after a slip is a COUNTER --
    // better, and much better if there was something to slip.
    //
    // own: 0 the hook, 1 the slip, 2 the counter, 3 the counter of something dodged.
    public class BoxerStep : FistMove
    {
        public const int Hook = 0, Slip = 1, Counter = 2, Answer = 3;

        private static readonly Color Red = new Color(255, 96, 84);
        private static readonly Color Gold = new Color(255, 216, 96);

        protected override bool Wields(Item item) => item.ModItem is TrainingGauntlet;

        protected override float Worth => Own == Hook ? TrainingGauntlet.HookDamage : Own == Counter ? 1f : 2f;

        protected override void Start()
        {
            switch (Own)
            {
                case Slip:
                    SoundEngine.PlaySound(SoundID.Item24 with { Pitch = 0.5f, Volume = 0.45f }, Owner.Center);

                    if (Projectile.owner == Main.myPlayer)
                    {
                        // out of the way: the way the feet are told to go, or back
                        int way = Owner.controlLeft == Owner.controlRight ? -Facing : Owner.controlRight ? 1 : -1;
                        Owner.velocity.X = way * Math.Max(Math.Abs(Owner.velocity.X), TrainingGauntlet.SlipSpeed);
                        Owner.GetModPlayer<FistMovePlayer>().Slip(TrainingGauntlet.SlipTicks, TrainingGauntlet.CounterTicks);
                    }

                    break;

                case Hook:
                    SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.25f, PitchVariance = 0.06f }, Owner.Center);
                    break;

                default:
                    SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.5f }, Owner.Center);

                    if (Projectile.owner == Main.myPlayer && Owner.velocity.Y == 0f)
                    {
                        Owner.velocity.X = Facing * Math.Max(Math.Abs(Owner.velocity.X), 4.5f);
                    }

                    break;
            }
        }

        protected override void Move()
        {
            Vector2 way = Aim.ToRotationVector2();
            Reach = 22f;

            switch (Own)
            {
                case Slip:
                {
                    // low, leaning away, the gloves by the chin
                    float out_ = (float)Math.Sin(MathHelper.Pi * Math.Min(1f, T * 1.15f));
                    Lean = -0.6f * out_;
                    Angle = Aim;
                    Hand = Shoulder + new Vector2(Facing * 9f, -7f);
                    OtherHand = Shoulder + new Vector2(Facing * 5f, -9f);
                    OtherAngle = Aim;
                    Legs = 5;
                    return;
                }

                case Hook:
                {
                    float swept = EaseOut(Span(0.18f, 0.62f));
                    Angle = Aim + Facing * MathHelper.Lerp(1.7f, -0.7f, swept);
                    Hand = Shoulder + Angle.ToRotationVector2() * (9f + 6f * swept);
                    Reach = TrainingGauntlet.HookReach - 20f;
                    Lean = MathHelper.Lerp(-0.12f, 0.22f, swept) * (1f - Span(0.8f, 1f));
                    break;
                }

                default:
                {
                    // from the back foot, all of it in one line
                    float deep = Thrust(0.18f, 0.34f, 0.62f, 7f);
                    Reach = MathHelper.Lerp(16f, TrainingGauntlet.CounterReach - 20f, Math.Max(0f, deep));
                    Lean = 0.3f * Math.Max(0f, deep);
                    break;
                }
            }

            OtherHand = Shoulder + new Vector2(Facing * 6f, -7f);
            OtherAngle = way.ToRotation() - Facing * 0.5f;
        }

        protected override bool Cuts => Own == Hook ? T >= 0.2f && T <= 0.66f : Own != Slip && T >= 0.2f && T <= 0.55f;

        protected override float Width => Own == Hook ? 30f : 28f;

        protected override int StopTicks(NPC.HitInfo hit) => Own == Answer ? 6 : base.StopTicks(hit);

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            if (Own == Hook)
            {
                return;
            }

            Vector2 at = Vector2.Clamp(Point, target.TopLeft, target.BottomRight);
            bool answer = Own == Answer;
            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Volume = answer ? 0.8f : 0.5f, Pitch = answer ? 0f : 0.3f }, at);
            ParticleBursts.Ring(at, Gold, 4f, answer ? 46f : 28f, 14, 2);
            ShotFx.Twinkle(at, Color.White, answer ? 9 : 5, 14);
            ShotFx.Shards(at, Gold, answer ? 12 : 6, 4.5f, 0.2f, 28);
            ShotFx.Punch(at, answer ? 4f : 2f, 8);
        }

        protected override void Effects()
        {
            if (Own == Slip && Age < TrainingGauntlet.SlipTicks)
            {
                Owner.armorEffectDrawShadow = true;     // what was there a moment ago
            }
        }

        protected override void DrawMove(Color light)
        {
            DrawOther(light);

            if (Own == Hook)
            {
                float fade = 1f - Span(0.6f, 1f);
                float from = Aim + Facing * 1.7f, to = Angle;
                ArtCells.Begin();
                ArtCells.Band(Shoulder, 24f, Vector2.Distance(Hand, Shoulder) + Reach, from, to, (f, b) =>
                {
                    // three lines of air, the outer one longest
                    int line = (int)(b * 9f);
                    bool drawn = line == 8 || (line == 5 && f > 0.3f) || (line == 2 && f > 0.55f);
                    return !drawn ? Color.Transparent : f > 0.7f ? new Color(255, 236, 226, 0) : new Color(Red.R, Red.G, Red.B, 0) * (0.3f + f);
                });
                ArtCells.End(Color.White, Color.Transparent, 0.9f * fade);
            }
            else if (Own != Slip && T >= 0.2f)
            {
                // the line of the counter: the glove, big for an instant, and what it leaves behind
                float fade = 1f - Span(0.45f, 1f);
                Vector2 way = Aim.ToRotationVector2();
                Vector2 tip = Hand + way * Reach;
                Color colour = Own == Answer ? Gold : Red;

                for (int i = -1; i <= 1; i++)
                {
                    Vector2 off = new Vector2(-way.Y, way.X) * (i * 9f);
                    ShotFx.Arc(Hand + off, tip + off * 0.4f, i == 0 ? Color.White : colour, 0f, 0, fade * 0.8f, i == 0 ? 2 : 1);
                }

                // (three gloves on the way there, the last one solid)
                for (int i = 0; i < 3; i++)
                {
                    DrawPunch(Vector2.Lerp(Hand, tip, (i + 1f) / 3f), Aim, light * (fade * (0.25f + 0.35f * i)), Own == Answer ? 1.25f : 1f);
                }
            }

            DrawGauntlet(Hand, Own == Hook ? Angle - Facing * 1.1f : Angle, light);
        }
    }
}
