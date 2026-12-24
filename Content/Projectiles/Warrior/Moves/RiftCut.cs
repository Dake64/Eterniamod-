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
    // THE NULLSTEEL REAVER CUTS WHERE IT IS NOT (D-077): with the cursor near it is a sword; with the cursor
    // far, the hand drives it into a tear in the air and the blade comes out of another, over there, and
    // cuts. Every third cut leaves the tear open to drink in what is near (Finishers.VoidRift).
    //
    // ai[0]: 0 down, 1 up, 2 the third; +10 through the rift. velocity: where the far tear is, from the
    // swordsman.
    public class RiftCut : HeldMove
    {
        private static readonly Color Void = new Color(165, 105, 250);
        private static readonly Color Rim = new Color(226, 200, 255);
        private static readonly Color Black = new Color(18, 8, 34);

        private int Stroke => (int)Projectile.ai[0] % 10;
        private bool Far => Projectile.ai[0] >= 10f;
        private Vector2 Tear => Owner.MountedCenter + Projectile.velocity;

        protected override bool Wields(Item item) => item.ModItem is NullsteelReaver;

        protected override void Start()
        {
            SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.2f + 0.1f * Stroke, PitchVariance = 0.06f }, Owner.Center);

            if (!Far)
            {
                return;
            }

            // it goes through the hole, not through the wall between: the item looked first
            Projectile.ownerHitCheck = false;
            SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.4f, Volume = 0.6f }, Tear);
        }

        protected override void Move()
        {
            bool up = Stroke == 1;
            Cut(up ? 1.5f : -1.9f, up ? -1.8f : 1.5f, Far ? 0.24f : 0.16f, Far ? 0.85f : 1f);

            if (Far)
            {
                Hand = Tear + (Hand - Shoulder);
            }
        }

        protected override bool Cuts => T >= (Far ? 0.24f : 0.16f) && T <= 0.85f;

        protected override float Width => 24f;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);

            if (Far)
            {
                modifiers.HitDirectionOverride = target.Center.X < Tear.X ? -1 : 1;
            }
        }

        protected override void Effects()
        {
            Lighting.AddLight(Point, Void.ToVector3() * 0.4f);

            if (Far && Main.rand.NextBool(2))
            {
                Vector2 from = Main.rand.NextVector2CircularEdge(30f, 30f);
                ParticleSystem.Spawn(new PixelParticle(Tear + from, from / -14f, Void, 13) { Drag = 1f });
            }

            if (Stroke == 2 && Reaches(0.5f) && Projectile.owner == Main.myPlayer)
            {
                HeldFinisher.Spawn<VoidRift>(Owner, Projectile, Far ? Tear : Point, (int)(Projectile.damage * NullsteelReaver.RiftShare + 0.5f));
            }
        }

        // A tear: a thin black almond, violet at the lips, standing across the blade.
        private static void DrawTear(Vector2 at, float angle, float open, float tall)
        {
            Vector2 way = angle.ToRotationVector2();
            ArtCells.Begin();
            ArtCells.Strip(at - way * tall, way, tall * 2f, 12f, (s, b) =>
            {
                float f = s / (tall * 2f);
                float half = 10f * open * (float)Math.Sin(MathHelper.Clamp(f, 0f, 1f) * MathHelper.Pi);
                float off = Math.Abs(b);
                return half < 1f || off > half ? Color.Transparent : off > half - 2.2f ? Rim : off > half - 4.4f ? Void : Black;
            });
            ArtCells.End(Color.White, new Color(60, 24, 110));
        }

        protected override void DrawMove(Color light)
        {
            if (!Far)
            {
                if (Cuts)
                {
                    DrawGhosts(Void, 2, 0.16f, 0.25f);
                }

                DrawSword(light);
                return;
            }

            float open = EaseOut(Span(0f, 0.2f)) * (1f - Span(0.85f, 1f));

            // over there: the blade out of the hole, only the steel
            DrawTear(Tear, Aim + MathHelper.PiOver2, open, 26f);

            if (T > 0.12f && T < 0.92f)
            {
                DrawGhosts(Void, 3, 0.17f, 0.35f);
                DrawSword(Color.Lerp(light, Color.White, 0.4f));
            }

            // here: the arm in the hole up to the guard
            Vector2 there = Hand;
            float a = Angle;
            Angle = Aim;
            Hand = Shoulder + Aim.ToRotationVector2() * 14f;
            DrawTear(Hand + Aim.ToRotationVector2() * 18f, Aim + MathHelper.PiOver2, open, 18f);
            DrawSword(light, hilt: true);
            Hand = there;
            Angle = a;
        }
    }
}
