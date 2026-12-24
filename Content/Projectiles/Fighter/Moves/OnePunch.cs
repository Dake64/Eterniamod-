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
    // THE IRON KNUCKLES THROW ONE PUNCH (D-077): held, the fist is drawn back to the hip, and while the
    // feet are planted it gathers -- three breaths. Let go, and it is a single straight blow that goes
    // through everyone in the row, further for each breath. Moving does not lose what was gathered; it
    // only stops gathering. A quick click is a plain punch.
    //
    // own: 0 the chamber, 1 a plain punch, 2 to 4 the blow with one, two or three breaths.
    public class OnePunch : FistMove
    {
        private const int Chamber = 0, Plain = 1;

        private static readonly Color Steel = new Color(214, 226, 244);
        private static readonly Color Brass = new Color(255, 214, 120);

        private int gathered;
        private int breaths;

        private int Breaths => Own >= Plain ? Own - Plain : breaths;

        // The time of one punch: a breath.
        private int Beat => Math.Max(6, Owner.itemAnimationMax);

        protected override bool Wields(Item item) => item.ModItem is IronKnuckles;

        protected override Button Listens => Own == Chamber ? Button.Left : Button.None;

        // Held until the button is let go; its owner's client says when.
        protected override bool Waits => Own == Chamber;

        protected override float Worth => 1f + Breaths;

        protected override void Move()
        {
            Vector2 way = Aim.ToRotationVector2();

            if (Own == Chamber)
            {
                gathered++;

                FollowAim();

                if (Math.Abs(Owner.velocity.X) > IronKnuckles.Still || Math.Abs(Owner.velocity.Y) > IronKnuckles.Still)
                {
                    gathered = Math.Max(gathered - 1, 0);
                }

                int now = Math.Min(IronKnuckles.Breaths, gathered / Beat);

                if (now > breaths)
                {
                    breaths = now;
                    Breath();
                }

                float set = EaseOut(Math.Min(1f, gathered / 10f));
                float tremble = breaths >= IronKnuckles.Breaths ? 0.8f * (float)Math.Sin(gathered * 1.9f) : 0f;
                Angle = Aim;
                Hand = Shoulder + new Vector2(-Facing * (9f * set + tremble), 7f * set);       // the fist at the hip
                Reach = 10f;
                OtherHand = Shoulder + way * (4f + 10f * set);                                  // the open hand finds the distance
                OtherAngle = Aim;
                Lean = 0.12f * set;

                if (Projectile.owner == Main.myPlayer && !Pressed && listened)
                {
                    Release();
                    Move();
                    return;
                }

                listened = true;
                return;
            }

            float deep = Thrust(0.02f, 0.14f, 0.7f, 7f);
            float full = IronKnuckles.ReachOf(Breaths);
            Reach = Own == Plain ? 12f : MathHelper.Lerp(12f, full, Math.Max(0f, deep));
            Lean = 0.12f + 0.16f * Math.Max(0f, deep);
            OtherHand = Shoulder + new Vector2(-Facing * 7f, 6f);                               // the other hand goes back to the hip
            OtherAngle = Aim;
        }

        private bool listened;

        // Let go: a plain punch, or the one.
        private void Release()
        {
            int count = breaths;

            if (count == 0)
            {
                ThrowPunch(1f, Owner.MountedCenter);
                Turn(Plain, Beat);
            }
            else
            {
                Projectile.damage = (int)(Projectile.damage * IronKnuckles.DamageOf(count) + 0.5f);
                Turn(Plain + count, Beat);
            }

            UseFor(Beat);
        }

        private void Breath()
        {
            SoundEngine.PlaySound(SoundID.Item37 with { Pitch = -0.5f + 0.35f * breaths, Volume = 0.4f }, Owner.Center);
            ParticleBursts.Ring(Hand, breaths >= IronKnuckles.Breaths ? Brass : Steel, 26f, 4f, 12, 1);

            if (breaths >= IronKnuckles.Breaths)
            {
                ShotFx.Twinkle(Hand, Color.White, 6, 16);
            }
        }

        protected override bool Cuts => Own > Plain && T <= 0.45f;

        protected override float Width => 26f + 6f * Breaths;

        protected override int StopTicks(NPC.HitInfo hit) => 0;     // it stops for nobody

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            ShotFx.Cone(target.Center, Aim.ToRotationVector2(), Brass, 6, 7f, 0.35f, 14);
        }

        protected override void Effects()
        {
            Vector2 way = Aim.ToRotationVector2();

            if (Own == Chamber)
            {
                // the air drawn in, more with each breath
                if (gathered % Math.Max(2, 7 - 2 * breaths) == 0 && gathered > 8)
                {
                    Vector2 from = Main.rand.NextVector2CircularEdge(30f, 30f);
                    ParticleBursts.Sparks(Hand + from, Steel, 1, 0.4f, 10);
                }

                return;
            }

            if (Own > Plain && ReachesTick(1))
            {
                int n = Breaths;
                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Volume = 0.45f + 0.2f * n, Pitch = 0.35f - 0.3f * n }, Owner.Center);
                SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.12f * n, Pitch = 0.3f }, Owner.Center);
                ParticleBursts.Puff(Owner.Bottom + new Vector2(-Facing * 10f, -4f), new Color(150, 140, 130), 3 + 2 * n, 26);
                ShotFx.Punch(Owner.Center, 1.2f * n, 6 + 2 * n);

                for (float far = 40f; far < IronKnuckles.ReachOf(n); far += 26f)
                {
                    ShotFx.Cone(Shoulder + way * far, way, Steel, 2, 5f, 0.6f, 12);
                }
            }
        }

        protected override void DrawMove(Color light)
        {
            Vector2 way = Aim.ToRotationVector2();
            Vector2 side = new Vector2(-way.Y, way.X);
            DrawOther(light, 0);

            if (Own > Plain)
            {
                // the blow: a road of air, its walls bowed out, closing behind it; rings where it broke through
                float fade = 1f - Span(0.25f, 1f);
                float length = IronKnuckles.ReachOf(Breaths);
                float half = 9f + 4f * Breaths;
                float tail = length * Span(0.15f, 0.9f);
                Vector2 from = Shoulder + way * 18f;
                ArtCells.Begin();
                ArtCells.Strip(from, way, length, half + 8f, (s, b) =>
                {
                    if (s < tail)
                    {
                        return Color.Transparent;
                    }

                    float f = s / length, off = Math.Abs(b);
                    float wall = half * (0.5f + 0.5f * f) * (f > 0.92f ? (float)Math.Sqrt(Math.Max(0f, (1f - f) / 0.08f)) : 1f);

                    if (off > wall + 1f)
                    {
                        return Color.Transparent;
                    }

                    if (off > wall - 2.5f)
                    {
                        return new Color(255, 255, 255, 0) * (0.35f + 0.65f * f);
                    }

                    return ((int)(s * 0.5f) + (int)(off * 0.5f) * 3) % 11 < 2 + (int)(3f * f) ? new Color(Steel.R, Steel.G, Steel.B, 0) * (0.55f * f) : Color.Transparent;
                });

                for (int i = 1; i <= Breaths; i++)
                {
                    float at = length * i / (Breaths + 0.6f);

                    if (at < tail)
                    {
                        continue;
                    }

                    // a ring seen from its side: a tall thin oval across the road
                    float tall = (half + 10f) * (0.7f + 0.8f * T), wide = 5f + 4f * T;

                    for (float a = 0f; a < MathHelper.TwoPi; a += 0.09f)
                    {
                        ArtCells.Dot(from + way * (at + (float)Math.Cos(a) * wide) + side * ((float)Math.Sin(a) * tall), new Color(Brass.R, Brass.G, Brass.B, 0));
                    }
                }

                ArtCells.End(Color.White, Color.Transparent, fade);
                DrawPunch(from + way * (length * EaseOut(Span(0f, 0.3f)) - 10f), Aim, light * fade);
            }

            DrawGauntlet(Hand, Angle, light, Own == Plain ? 0 : Breaths);

            if (Own == Chamber && breaths >= IronKnuckles.Breaths)
            {
                ShotFx.Flare(Hand + way * 14f, Brass, 3 + (gathered / 3 & 1), 0.9f);
            }
        }
    }
}
