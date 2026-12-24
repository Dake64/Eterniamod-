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
    // THE HALLOWED BLOODLETTER HAS THREE SOULS (D-077), those of the machines it was forged from, and
    // fights with one at a time; the right click passes to the next with a burst of its light
    // (Finishers.PrismStar):
    //
    //   MIGHT (blue)   wide, heavy cuts with a great blade of light over the steel
    //   SIGHT (green)  long thrusts along a beam, further than any other cut of this sword
    //   FRIGHT (red)   a second blade behind the first, both spinning round the swordsman
    //
    // ai[0]: the soul (0 to 2), +10 on every other stroke, +20 when it passes to that soul.
    public class SoulStance : HeldMove
    {
        public const int Might = 0, Sight = 1, Fright = 2;

        private static readonly Color[] Souls = { new Color(90, 150, 255), new Color(110, 245, 120), new Color(255, 96, 60) };

        private int Soul => (int)Projectile.ai[0] % 10;
        private bool Other => (int)Projectile.ai[0] / 10 == 1;
        private bool Passing => Projectile.ai[0] >= 20f;
        private Color Light => Souls[Math.Clamp(Soul, 0, 2)];
        private Color Glow => new Color(Light.R, Light.G, Light.B, 0);

        private float deep;         // how far out a thrust is
        private int turns;

        protected override bool Wields(Item item) => item.ModItem is HallowedBloodletter;

        protected override void Start()
        {
            SoundEngine.PlaySound(Passing
                ? SoundID.Item29 with { Pitch = 0.2f * Soul, Volume = 0.6f }
                : Soul == Might ? SoundID.Item1 with { Pitch = -0.4f }
                : Soul == Sight ? SoundID.Item1 with { Pitch = 0.6f, Volume = 0.7f }
                : SoundID.Item71 with { Pitch = 0f, Volume = 0.6f }, Owner.Center);
        }

        protected override void Move()
        {
            if (Passing)
            {
                // held up before the face, the light changing along it, then a short cut
                float up = EaseOut(Span(0f, 0.3f)), down = EaseOut(Span(0.5f, 0.75f));
                float swung = -MathHelper.PiOver2 + Facing * 0.05f;
                Angle = swung + MathHelper.WrapAngle(Aim + Facing * 0.7f - swung) * down;
                Hand = Shoulder + new Vector2(Facing * 9f, MathHelper.Lerp(4f, -6f, up) + 6f * down);
                Reach = SwordReach;
                return;
            }

            switch (Soul)
            {
                case Might:
                    Cut(Other ? 1.7f : -2.3f, Other ? -2.2f : 1.7f, 0.26f, 0.95f, 10f);
                    Reach = SwordReach + HallowedBloodletter.MightReach * Projectile.scale;
                    break;

                case Sight:
                    deep = Thrust(0.2f, 0.4f, 0.6f, 14f, Other ? 0.06f : -0.06f);
                    Reach = SwordReach + HallowedBloodletter.SightReach * Projectile.scale * Math.Max(0f, deep);
                    break;

                default:
                {
                    // twice round, the second blade opposite the first
                    float spun = T < 0.1f ? 0f : (float)Math.Pow(Span(0.1f, 0.95f), 0.8);
                    Angle = Aim + Facing * (-1.4f + spun * MathHelper.TwoPi);
                    Hand = Shoulder + Angle.ToRotationVector2() * 12f;
                    Reach = SwordReach;

                    if (Reaches(0.52f))
                    {
                        Again();
                        turns++;
                    }

                    break;
                }
            }
        }

        protected override bool Cuts => Passing ? T >= 0.5f && T <= 0.85f
            : Soul == Sight ? T >= 0.22f && T <= 0.66f
            : T >= (Soul == Might ? 0.26f : 0.1f) && T <= 0.92f;

        protected override float Width => Soul == Might ? 34f : Soul == Sight ? 18f : 26f;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (BladeHits(targetHitbox))
            {
                return true;
            }

            // Fright's second blade
            Vector2 back = -Angle.ToRotationVector2();
            return Soul == Fright && !Passing && LineHits(targetHitbox, Shoulder, Shoulder + back * (12f + Reach), Width * Projectile.scale);
        }

        // Two turns, and one bite for the two of them.
        protected override bool Bites(NPC target) => Soul != Fright || turns == 0;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);
            modifiers.Knockback *= Soul == Might ? 1.6f : Soul == Sight ? 0.5f : 0.7f;
        }

        protected override void Struck(NPC target, NPC.HitInfo hit) => ShotFx.Twinkle(target.Center, Light, Soul == Might ? 6 : 4, 14, diagonal: Soul == Fright);

        protected override void Effects()
        {
            Lighting.AddLight(Point, Light.ToVector3() * 0.5f);

            if (Passing && Reaches(0.64f))
            {
                ParticleBursts.Ring(Owner.Center, Light, 10f, 64f, 18, 2);

                if (Projectile.owner == Main.myPlayer)
                {
                    HeldFinisher.Spawn<PrismStar>(Owner, Projectile, Point, (int)(Projectile.damage / HallowedBloodletter.PassDamage * HallowedBloodletter.StarShare + 0.5f));
                }
            }
        }

        protected override void DrawMove(Color light)
        {
            Vector2 way = Angle.ToRotationVector2();

            if (Passing)
            {
                DrawSword(light);
                // the new soul runs up the steel
                float run = Span(0.15f, 0.5f);
                DrawSword(Glow, opacity: 0.7f * run);
                ShotFx.Flare(Hand + way * MathHelper.Lerp(14f, Reach, run), Light, 5, 1f - Span(0.5f, 0.8f));
                return;
            }

            switch (Soul)
            {
                case Might:
                {
                    // a great blade of light: broad, plain, twice the steel's width
                    float seen = Span(0.1f, 0.3f) * (1f - Span(0.85f, 1f));
                    float length = Reach - 6f;
                    ArtCells.Begin();
                    ArtCells.Strip(Hand + way * 12f, way, length, 18f, (s, b) =>
                    {
                        float f = s / length;
                        float half = 13f * (f > 0.72f ? (1f - f) / 0.28f : 1f);
                        float off = Math.Abs(b);
                        return off > half ? Color.Transparent : off > half - 2.5f ? new Color(200, 224, 255, 0) : new Color(50, 92, 190, 0) * (0.35f + 0.4f * f);
                    });
                    ArtCells.End(Color.White, Color.Transparent, seen);

                    if (Cuts)
                    {
                        DrawGhosts(Light, 3, 0.18f, 0.3f);
                    }

                    DrawSword(light);
                    break;
                }

                case Sight:
                {
                    // the beam it looks along, and the lens at its end
                    float seen = Span(0.02f, 0.2f) * (1f - Span(0.6f, 0.95f));
                    Vector2 end = Hand + way * Reach;
                    ShotFx.Arc(Hand + way * 20f, end, Light, 0f, 0, seen * 0.8f, deep > 0.5f ? 3 : 1);

                    if (deep > 0.5f)
                    {
                        ShotFx.Arc(Hand + way * 40f, end, Color.White, 0f, 0, seen, 1);
                        ShotFx.Flare(end, Light, 6, seen);
                    }

                    DrawSword(light);
                    DrawSword(Glow, opacity: 0.35f * seen);
                    break;
                }

                default:
                {
                    // the second blade, all light, opposite the first
                    float seen = 1f - Span(0.88f, 1f);
                    float a = Angle, h = MathHelper.Pi;
                    Vector2 hand = Hand;
                    DrawGhosts(Light, 4, 0.22f, 0.35f * seen);
                    Hand = Shoulder - way * 12f;
                    DrawGhosts2(h, seen);
                    Hand = hand;
                    Angle = a;
                    DrawSword(light);
                    break;
                }
            }
        }

        private void DrawGhosts2(float turned, float seen)
        {
            for (int i = 4; i >= 0; i--)
            {
                DrawSword(i == 0 ? new Color(Light.R, Light.G, Light.B, 90) : Glow, opacity: seen * (i == 0 ? 0.95f : 0.3f * (1f - i / 5f)), turned: turned - Facing * 0.22f * i);
            }
        }
    }
}
