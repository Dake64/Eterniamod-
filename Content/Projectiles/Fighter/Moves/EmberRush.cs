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
    // THE MOLTEN KNUCKLES NEVER STOP (D-077): held, both fists rain on whatever is in front, one blow
    // every few ticks, and every blow that lands heats them -- dark, red, orange, white. Let go, and all
    // that heat goes into one UPPERCUT and the pillar of fire it raises. With nobody in reach the rain is
    // thrown, a punch for every two blows; a quick click is a plain punch.
    //
    // own: 0 the rain, 1 the end of a plain punch, 2 + heat the uppercut.
    public class EmberRush : FistMove
    {
        private const int Rain = 0, Plain = 1, Upper = 2;

        private static readonly Color Ember = new Color(255, 110, 30);
        private static readonly Color Flame = new Color(255, 190, 70);
        private static readonly Color White = new Color(255, 240, 200);

        private int raining;
        private int blows;
        private int landed;
        private int freshness;
        private bool listened;

        private int Heat => Own >= Upper ? Own - Upper : Math.Min(MoltenKnuckles.MostHeat, Projectile.owner == Main.myPlayer ? landed : blows);

        // The frame of its sprite (tools/weapons/Fists.js): 0 cold to 3 white hot.
        private int Glows => Math.Min(3, (Heat * 3 + MoltenKnuckles.MostHeat - 1) / MoltenKnuckles.MostHeat);

        private int BlowTicks => Math.Max(3, (int)Math.Round(Owner.itemAnimationMax * MoltenKnuckles.BlowTime));

        protected override bool Wields(Item item) => item.ModItem is MoltenKnuckles;

        protected override Button Listens => Own == Rain ? Button.Left : Button.None;

        protected override bool Waits => Own == Rain;

        protected override float Worth => Own == Rain ? MoltenKnuckles.BlowTime : 1f;

        protected override void Move()
        {
            Vector2 way = Aim.ToRotationVector2();

            if (Own == Rain)
            {
                FollowAim();
                raining++;
                freshness = Math.Max(0, freshness - 1);

                if (raining >= 4 && (raining - 4) % BlowTicks == 0 && Pressed)
                {
                    Blow();
                }

                bool odd = (blows & 1) == 1;
                float deep = freshness / 3f;
                float sway = 0.16f * (float)Math.Sin(blows * 2.4f);
                Angle = Aim + sway;
                Hand = Shoulder + Angle.ToRotationVector2() * (odd ? 5f + 10f * deep : 5f);
                OtherAngle = Aim - sway;
                OtherHand = Shoulder + OtherAngle.ToRotationVector2() * (odd ? 5f : 5f + 10f * deep);
                Reach = MoltenKnuckles.RainReach;
                Lean = 0.16f;

                if (Projectile.owner == Main.myPlayer && listened && !Pressed)
                {
                    Release();
                    Move();
                    return;
                }

                listened = true;
                return;
            }

            if (Own == Plain)
            {
                float into = Thrust(0.05f, 0.25f, 0.5f, 7f);
                Reach = 12f;
                OtherHand = Shoulder + way * 5f;
                OtherAngle = Aim;
                Lean = 0.1f * Math.Max(0f, into);
                return;
            }

            // from below the knee to over the head, the whole body behind it
            float swept = EaseOut(Span(0.1f, 0.55f));
            float forward = Facing > 0 ? 0f : MathHelper.Pi;
            Angle = forward + Facing * MathHelper.Lerp(1.35f, -1.65f, swept);
            Hand = Shoulder + Angle.ToRotationVector2() * 15f;
            Reach = MoltenKnuckles.UpperReach * (0.6f + 0.4f * Heat / MoltenKnuckles.MostHeat);
            OtherHand = Shoulder + new Vector2(-Facing * 6f, 4f);
            OtherAngle = forward + Facing * 1.2f;
            Lean = MathHelper.Lerp(0.35f, -0.25f, swept) * (1f - Span(0.8f, 1f));
            Legs = 5;
        }

        private void Blow()
        {
            blows++;
            freshness = 3;
            Again();
            SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 0.1f + 0.04f * Heat, PitchVariance = 0.15f, Volume = 0.55f }, Owner.Center);

            // nobody in reach: every other blow is thrown, worth both
            if (Projectile.owner == Main.myPlayer && (blows & 1) == 0 && FistEffects.Within(Owner, Aim.ToRotationVector2(), MoltenKnuckles.RainReach) == null)
            {
                ThrowPunch(MoltenKnuckles.BlowDamage * 2f, Owner.MountedCenter);
            }
        }

        private void Release()
        {
            if (blows <= 1 && landed == 0)
            {
                ThrowPunch(1f, Owner.MountedCenter);
                Turn(Plain, Owner.itemAnimationMax);
                UseFor(Owner.itemAnimationMax);
                return;
            }

            if (landed < MoltenKnuckles.LeastHeat)
            {
                Turn(Plain, 5);
                UseFor(5);
                return;
            }

            int heat = Math.Min(MoltenKnuckles.MostHeat, landed);
            Projectile.damage = (int)(Projectile.damage * MoltenKnuckles.UpperDamage(heat) + 0.5f);
            Turn(Upper + heat, MoltenKnuckles.UpperTicks);
            UseFor(MoltenKnuckles.UpperTicks);

            if (Owner.velocity.Y == 0f)
            {
                Owner.velocity.Y = -5.5f * Owner.gravDir;
            }
        }

        protected override bool Cuts => Own == Rain ? freshness > 0 : Own >= Upper && T >= 0.1f && T <= 0.7f;

        protected override float Width => Own == Rain ? 58f : 40f;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => Own == Rain
            ? LineHits(targetHitbox, Shoulder, Shoulder + Aim.ToRotationVector2() * (Reach - 24f), Width)
            : BladeHits(targetHitbox);

        protected override int StopTicks(NPC.HitInfo hit) => Own == Rain ? 0 : 5;

        protected override Vector2? Throws(NPC target) => Own >= Upper ? new Vector2(Facing * 2f, -6f - 0.4f * Heat) : null;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);

            if (Own == Rain)
            {
                modifiers.SourceDamage *= MoltenKnuckles.BlowDamage;
                modifiers.Knockback *= 0.15f;       // it keeps them there
            }
        }

        private int heatedAt = -1;

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            if (Own != Rain)
            {
                return;
            }

            // a blow heats once, however many it reached
            if (heatedAt != blows)
            {
                heatedAt = blows;
                landed++;

                if (landed == MoltenKnuckles.MostHeat)
                {
                    SoundEngine.PlaySound(SoundID.Item74 with { Volume = 0.6f, Pitch = 0.3f }, Owner.Center);
                    ShotFx.Twinkle(Hand, White, 6, 16);
                }
            }
        }

        protected override void Effects()
        {
            float hot = Heat / (float)MoltenKnuckles.MostHeat;
            Lighting.AddLight(Hand, 0.5f * hot + 0.15f, 0.25f * hot + 0.05f, 0.05f);

            if (Own == Rain)
            {
                if (hot > 0f && Main.rand.NextFloat() < 0.25f + 0.5f * hot)
                {
                    ShotFx.Shards(Hand, hot > 0.8f ? Flame : Ember, 1, 1.2f, -0.06f, 22);
                }

                return;
            }

            if (Own >= Upper)
            {
                if (ReachesTick(2))
                {
                    SoundEngine.PlaySound(SoundID.Item73 with { Pitch = -0.3f, Volume = 0.9f }, Owner.Center);
                    SoundEngine.PlaySound(SoundID.Item14 with { Pitch = 0.2f, Volume = 0.25f + 0.35f * hot }, Owner.Center);
                    ShotFx.Punch(Owner.Center, 1f + 3f * hot, 9);
                }

                if (T < 0.6f)
                {
                    ShotFx.Shards(Point, Flame, 2, 2.4f, -0.08f, 30);
                    ParticleBursts.Puff(Point, new Color(80, 50, 44), 1, 30);
                }
            }
        }

        protected override void DrawMove(Color light)
        {
            DrawOther(light, Glows);

            if (Own == Rain)
            {
                // the rain: fists everywhere at once, redder and then whiter with the heat
                Vector2 way = Aim.ToRotationVector2(), side = new Vector2(-way.Y, way.X);
                float hot = Heat / (float)MoltenKnuckles.MostHeat;
                Color of = Color.Lerp(Ember, White, hot);

                for (int i = 0; i < 5 && blows > 0; i++)
                {
                    int seed = blows * 5 - i;
                    int born = (blows - i / 2) * BlowTicks;
                    float age = MathHelper.Clamp((raining - 4 - born + BlowTicks) / (float)(BlowTicks * 2) + i * 0.12f, 0f, 1f);
                    float across = (float)Math.Sin(seed * 12.9898f) * 25f;
                    float along = MathHelper.Lerp(22f, MoltenKnuckles.RainReach - 20f, EaseOut(age * 1.4f)) * (0.8f + 0.2f * (float)Math.Cos(seed * 78.233f));
                    Vector2 at = Shoulder + way * along + side * across * (0.35f + 0.65f * along / MoltenKnuckles.RainReach);
                    float shown = 1f - age * age;
                    ShotFx.Arc(Vector2.Lerp(Shoulder + side * across * 0.3f, at, 0.45f), at, of, 0f, 0, 0.5f * shown, 2);
                    DrawPunch(at, Aim + across * 0.006f, Color.White * Math.Min(1f, shown * 1.15f));
                    DrawPunch(at, Aim + across * 0.006f, new Color(of.R, of.G, of.B, 0) * (shown * (0.08f + 0.3f * hot)));
                }
            }
            else if (Own >= Upper)
            {
                // the pillar: a tongue of fire that follows the fist up
                float fade = 1f - Span(0.5f, 1f);
                float forward = Facing > 0 ? 0f : MathHelper.Pi;
                float from = forward + Facing * 1.35f;
                int flicker = Age;
                ArtCells.Begin();
                ArtCells.Band(Shoulder, 16f, Reach + 18f, from, Angle, (f, b) =>
                {
                    float tongue = 0.35f + 0.65f * f + 0.12f * (float)Math.Sin(f * 23f - flicker * 1.3f) + 0.08f * (float)Math.Sin(f * 41f + flicker * 2.1f);
                    float bare = 0.15f + 0.5f * (1f - f);

                    if (b > tongue || b < bare)
                    {
                        return Color.Transparent;
                    }

                    float deep = (b - bare) / Math.Max(0.05f, tongue - bare);
                    return deep < 0.3f && f > 0.4f ? White : deep < 0.66f ? Flame : Ember;
                });
                ArtCells.End(Color.White, Color.Transparent, fade);
            }

            DrawGauntlet(Hand, Angle, light, Glows);
        }
    }
}
