using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Warrior;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Warrior.Moves
{
    // THE QUICKSILVER FANG'S BLADE (D-077): liquid metal that takes the shape the distance asks for.
    // Near the cursor it is a DAGGER (quick stabs), further a SWORD (a wide cut, up and down in turn),
    // far a SPEAR that shoots out as far as the cursor and flows back. Between one shape and the next
    // the metal runs: it splashes, and it grows or shrinks into the new blade.
    //
    // ai[0] carries, packed whole so every client draws the same blade: its reach (pixels), the reach
    // it had before (x1000) and whether this cut goes up (x1000000).
    public class MercuryBlade : HeldMove
    {
        private const float Step = 1000f, Up = 1000000f;
        private const float Root = 10f;                 // where the metal leaves the ring guard

        private static readonly Color Bright = new Color(242, 246, 252);
        private static readonly Color Silver = new Color(200, 210, 224);
        private static readonly Color Grey = new Color(138, 148, 164);
        private static readonly Color Band = new Color(58, 66, 80);
        private static readonly Color Rim = new Color(20, 24, 34);

        private Func<float, float, Color> shade;
        private float length;
        private float thick;

        public static float Pack(float reach, float before, bool up) =>
            (float)Math.Round(reach) + (float)Math.Round(before) * Step + (up ? Up : 0f);

        private bool GoesUp => Projectile.ai[0] >= Up;
        private float Before => (float)Math.Floor(Projectile.ai[0] % Up / Step);
        private float Full => Projectile.ai[0] % Step;
        private int Shape => QuicksilverFang.ShapeOf(Full);

        protected override bool Wields(Item item) => item.ModItem is QuicksilverFang;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        protected override void Start()
        {
            SoundEngine.PlaySound(Shape switch
            {
                QuicksilverFang.Dagger => SoundID.Item1 with { Pitch = 0.55f, PitchVariance = 0.15f, Volume = 0.7f },
                QuicksilverFang.Sword => SoundID.Item1 with { Pitch = GoesUp ? 0.05f : -0.1f, PitchVariance = 0.08f },
                _ => SoundID.Item71 with { Pitch = 0.45f, Volume = 0.6f },
            }, Owner.Center);

            if (QuicksilverFang.ShapeOf(Before) != Shape)
            {
                // the metal runs into its new shape
                SoundEngine.PlaySound(SoundID.SplashWeak with { Pitch = 0.6f, Volume = 0.55f }, Owner.Center);
                Vector2 at = Hand + Angle.ToRotationVector2() * 22f;
                ShotFx.Shards(at, Silver, 9, 2.6f, 0.18f, 26, glowing: false);
                ShotFx.Twinkle(at, Color.White, 3, 12);
            }
        }

        // How far the metal has run from the old length to the new one.
        private float Run => EaseOut(Span(0f, 0.3f));

        protected override void Move()
        {
            float ready = Run;

            switch (Shape)
            {
                // a stab: drawn back, driven in, let go
                case QuicksilverFang.Dagger:
                {
                    float push = T < 0.2f ? -0.35f * Span(0f, 0.2f) : T < 0.45f ? MathHelper.Lerp(-0.35f, 1f, EaseOut(Span(0.2f, 0.45f))) : 1f - Span(0.55f, 1f);
                    Angle = Aim + Facing * (GoesUp ? -0.12f : 0.1f);
                    Hand = Shoulder + Angle.ToRotationVector2() * (8f + push * 13f);
                    length = MathHelper.Lerp(Math.Min(Before, 90f), Full, ready) * Projectile.scale;
                    thick = 4f;
                    break;
                }

                // a cut: a breath of wind-up, then across the aim, down or up
                case QuicksilverFang.Sword:
                {
                    float from = GoesUp ? 1.35f : -2f, to = GoesUp ? -1.9f : 1.35f;
                    float swept = T < 0.16f ? -0.07f * (float)Math.Sin(T / 0.16f * MathHelper.Pi) : EaseOut(Span(0.16f, 1f));
                    Angle = Aim + Facing * MathHelper.Lerp(from, to, swept);
                    Hand = Shoulder + Angle.ToRotationVector2() * 8f;
                    length = MathHelper.Lerp(Math.Min(Before, 120f), Full, ready) * Projectile.scale;
                    thick = 5f;
                    break;
                }

                // a spear: gathered short, shot out to the cursor, flowing back
                default:
                {
                    float shot = T < 0.24f ? 0f : T < 0.38f ? EaseOut(Span(0.24f, 0.38f)) : 1f - (float)Math.Pow(Span(0.55f, 1f), 1.6);
                    float back = T < 0.24f ? Span(0f, 0.24f) : 0f;
                    Angle = Aim;
                    Hand = Shoulder + Aim.ToRotationVector2() * (8f - 9f * back + 12f * shot);
                    length = MathHelper.Lerp(MathHelper.Lerp(Math.Min(Before, 90f), 44f, ready), Full, shot);
                    thick = 3f;
                    break;
                }
            }

            Reach = length;
        }

        protected override bool Cuts => Shape switch
        {
            QuicksilverFang.Dagger => T >= 0.22f && T <= 0.7f,
            QuicksilverFang.Sword => T >= 0.16f && T <= 0.9f,
            _ => T >= 0.26f && T <= 0.62f,
        };

        protected override float Width => Shape == QuicksilverFang.Sword ? 22f : 18f;

        // The spear drives a foe away from its point; the dagger keeps them close.
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);
            modifiers.Knockback *= Shape switch { QuicksilverFang.Dagger => 0.4f, QuicksilverFang.Sword => 1f, _ => 1.8f };
        }

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            // drops of metal thrown on past the foe
            Vector2 way = Angle.ToRotationVector2();
            Vector2 at = Vector2.Clamp(Point, target.TopLeft, target.BottomRight);

            for (int i = 0; i < 4; i++)
            {
                ParticleSystem.Spawn(new PixelParticle(at, way.RotatedBy(Main.rand.NextFloat(-0.6f, 0.6f)) * Main.rand.NextFloat(1.5f, 4f), Silver, 24) { Gravity = 0.2f, Glowing = false });
            }

            if (Shape == QuicksilverFang.Spear)
            {
                ShotFx.Twinkle(at, Color.White, 5, 12);
                ShotFx.Punch(at, 1.5f, 6);
            }
        }

        protected override void Effects()
        {
            Lighting.AddLight(Point, Tint.ToVector3() * 0.35f);

            // the spear's rush of air
            if (Shape == QuicksilverFang.Spear && T >= 0.24f && T <= 0.42f)
            {
                Vector2 way = Aim.ToRotationVector2();
                Vector2 side = way.RotatedBy(MathHelper.PiOver2) * Main.rand.NextFloat(-14f, 14f);
                ParticleSystem.Spawn(new SparkParticle(Hand + way * Main.rand.NextFloat(20f, Math.Max(24f, length)) + side, way * 5f, Grey, 10));
            }

            // a drop now and then
            if (Main.rand.NextBool(5))
            {
                ParticleSystem.Spawn(new PixelParticle(Point, Vector2.Zero, Silver, 26) { Gravity = 0.18f, Glowing = false });
            }
        }

        // The metal, asked cell by cell: a bright edge, a mirror's dark band down the middle where it is
        // wide enough, and light running along it all the time. It narrows to its point; while it is
        // still running into shape its sides bulge.
        private Color Shade(float s, float b)
        {
            float f = s / Math.Max(1f, length - Root);
            float restless = 1f - Run;
            float half = thick * (1f - f * f * f) + (float)Math.Sin(s * 0.16f + Age * 0.5f) * (0.5f + 2.4f * restless);

            if (Shape == QuicksilverFang.Dagger || Shape == QuicksilverFang.Sword)
            {
                b += Facing * f * f * 7f;       // the fang's hook, back from the cut
            }

            if (Math.Abs(b) > Math.Max(1f, half))
            {
                return Color.Transparent;
            }

            float spine = b * Facing;

            if (spine < -half + 2f)
            {
                return Bright;
            }

            if (Math.Abs(b) < 1f && half > 3.4f)
            {
                return Band;
            }

            return ((int)Math.Floor(s * 0.08f - Age * 0.35f) & 3) == 0 ? Bright : spine > half - 2f ? Grey : Silver;
        }

        protected override void DrawMove(Color light)
        {
            if (Shape == QuicksilverFang.Sword)
            {
                ShotFx.Ribbon(Projectile, Tint, Tint * 0.35f, 4, 0.6f, 130f);
            }

            shade ??= Shade;
            Vector2 way = Angle.ToRotationVector2();

            // it mirrors what light there is: never quite dark
            Color shine = new Color(Math.Max(light.R, (byte)70), Math.Max(light.G, (byte)74), Math.Max(light.B, (byte)84));
            ArtCells.Begin();
            ArtCells.Strip(Hand + way * Root, way, length - Root, thick + 10f, shade);
            ArtCells.End(shine, Rim);

            DrawSword(light, hilt: true);
        }
    }
}
