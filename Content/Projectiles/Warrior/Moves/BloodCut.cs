using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Promotion;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Finishers;

namespace Eternia.Content.Projectiles.Warrior.Moves
{
    // THE BLOODLETTER DRINKS FROM ITS OWNER (D-077): the right click opens the swordsman's own hand along
    // the edge -- a little of their life -- and for a while the blade is twice its length, in blood.
    // While it lasts it throws no slash: it IS the slash. Without it, two cuts and the Iaido dash
    // (Finishers.IaidoDash).
    //
    // ai[0]: 0 down, 1 up, 2 the drawing cut before the dash, 3 the offering; +10 while the blade is blood.
    public class BloodCut : HeldMove
    {
        public const int Dash = 2, Offer = 3;

        private static readonly Color Bright = new Color(255, 70, 84);
        private static readonly Color Deep = new Color(150, 12, 30);
        private static readonly Color Dark = new Color(70, 4, 18);

        private int Kind => (int)Projectile.ai[0] % 10;
        private bool Bloody => Projectile.ai[0] >= 10f;

        private float grown;        // how much of the blood is out, 0 to 1

        protected override bool Wields(Item item) => item.ModItem is BloodletterBlade;

        protected override void Start()
        {
            SoundEngine.PlaySound(Kind == Offer
                ? SoundID.NPCDeath21 with { Pitch = 0.1f, Volume = 0.6f }
                : SoundID.Item71 with { Pitch = Bloody ? -0.3f : 0.2f, Volume = Bloody ? 0.8f : 0.5f, PitchVariance = 0.08f }, Owner.Center);
        }

        protected override void Move()
        {
            switch (Kind)
            {
                case Offer:
                {
                    // the free hand runs along the edge, held across the body, then the blade is flung up
                    float set = EaseOut(Span(0f, 0.25f)), flung = EaseOut(Span(0.6f, 0.85f));
                    Angle = -MathHelper.PiOver2 + Facing * MathHelper.Lerp(1.3f * set, -0.5f, flung);
                    Hand = Shoulder + new Vector2(Facing * MathHelper.Lerp(10f, 6f, flung), MathHelper.Lerp(6f, -10f, flung));
                    grown = EaseOut(Span(0.3f, 0.7f));
                    Reach = SwordReach * (1f + (BloodletterBlade.BloodReach - 1f) * grown);
                    return;
                }

                case Dash:
                    Cut(-2.1f, 0.35f, 0.1f, 0.45f);
                    break;

                default:
                    Cut(Kind == 0 ? -2f : 1.6f, Kind == 0 ? 1.6f : -2f, Bloody ? 0.22f : 0.14f, Bloody ? 0.95f : 1f);
                    break;
            }

            grown = Bloody ? 1f : 0f;
            Reach = SwordReach * (Bloody ? BloodletterBlade.BloodReach : 1f);
        }

        protected override bool Cuts => Kind != Offer && T >= (Bloody ? 0.22f : 0.14f) && T <= 0.85f;

        protected override float Width => Bloody ? 30f : 20f;

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            if (Bloody)
            {
                ShotFx.Shards(Vector2.Clamp(Point, target.TopLeft, target.BottomRight), Bright, 8, 4.5f, 0.25f, 30, glowing: false);
            }
        }

        protected override void Effects()
        {
            Lighting.AddLight(Point, Bright.ToVector3() * 0.3f * grown);

            if (Kind == Offer)
            {
                float along = Span(0.25f, 0.6f);

                if (along > 0f && along < 1f)
                {
                    ShotFx.Shards(Hand + Angle.ToRotationVector2() * (20f + along * (SwordReach - 24f)), Bright, 2, 1.8f, 0.3f, 26, glowing: false);
                }
            }
            else if (Bloody && Main.rand.NextBool(2))
            {
                // it drips
                ShotFx.Shards(Hand + Angle.ToRotationVector2() * Main.rand.NextFloat(SwordReach, Reach), Deep, 1, 1.2f, 0.3f, 24, glowing: false);
            }

            if (Kind == Dash && Reaches(0.45f) && Projectile.owner == Main.myPlayer)
            {
                HeldFinisher.Spawn<IaidoDash>(Owner, Projectile, Owner.MountedCenter, (int)(Projectile.damage / BloodletterBlade.DrawDamage * BloodletterBlade.DashShare + 0.5f));
            }
        }

        // The blood over the steel: a long, single-edged blade that never quite holds still.
        private void DrawBlood()
        {
            Vector2 way = Angle.ToRotationVector2();
            float length = MathHelper.Lerp(SwordReach * 0.8f, Reach, grown) - 12f;
            float swell = Cuts ? 1.25f : 1f;
            int seed = Age;
            int edgeSide = Facing;
            ArtCells.Begin();
            ArtCells.Strip(Hand + way * 14f, way, length, 16f, (s, b) =>
            {
                float f = s / length;
                float half = (4f + 6f * (float)Math.Sin(MathHelper.Clamp(f * 1.15f, 0f, 1f) * MathHelper.Pi)) * swell * (f > 0.8f ? (1f - f) / 0.2f : 1f);
                half += 1.5f * (float)Math.Sin(s * 0.22f - seed * 0.7f);
                float across = b * edgeSide - 7f * f * f;        // it curves toward its edge

                if (Math.Abs(across) > half)
                {
                    return Color.Transparent;
                }

                // one vein runs down it, winding
                float vein = 0.35f * half * (float)Math.Sin(s * 0.09f + seed * 0.35f);
                return across > half - 2.5f ? Bright : across < -half + 3f ? Dark : Math.Abs(across - vein) < 1.1f && f < 0.75f ? Bright : Deep;
            });
            ArtCells.End(Color.White, new Color(34, 2, 10), 0.95f);
        }

        protected override void DrawMove(Color light)
        {
            if (Bloody && Cuts)
            {
                // the red it leaves across the air
                float to = Angle, from = Angle - Facing * (Kind == 0 ? 1f : -1f) * 0.9f;
                ArtCells.Begin();
                ArtCells.Band(Shoulder, Reach * 0.55f, Reach + 6f, from, to, (f, b) => b < 1f - f ? Color.Transparent
                    : new Color(200, 24, 44, 0) * (f * f * (0.25f + 0.6f * b)));
                ArtCells.End(Color.White, Color.Transparent, 0.8f);
            }

            DrawSword(light);

            if (grown > 0f)
            {
                DrawBlood();
                DrawSword(light, hilt: true);
            }
        }
    }
}
