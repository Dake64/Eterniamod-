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
    // THE SILVERLIGHT RAPIER NEVER CUTS (D-077): it stitches. Three straight thrusts -- high, low, true --
    // and a LUNGE that steps in and shoots a needle of light on (Finishers.Fleche); each leaves a thread
    // of silver in the air, and the lunge draws them tight. The right click PASSES: straight through the
    // foe, to stand behind it.
    //
    // ai[0]: the thrust (0 high, 1 low, 2 true, 3 the lunge, 4 the pass).
    public class SilverStitch : HeldMove
    {
        public const int Lunge = 3, Pass = 4;

        private const int Rush = 8;
        private const float RushSpeed = 17f;

        private static readonly Color Silver = new Color(226, 232, 246);
        private static readonly Color Rose = new Color(255, 170, 205);

        private Vector2 left;       // where the pass began

        private int Kind => (int)Projectile.ai[0];

        protected override bool Wields(Item item) => item.ModItem is SilverlightRapier;

        protected override void Start()
        {
            left = Owner.MountedCenter;
            SoundEngine.PlaySound(Kind >= Lunge
                ? SoundID.Item71 with { Pitch = 0.55f, Volume = 0.6f }
                : SoundID.Item1 with { Pitch = 0.65f + 0.08f * Kind, PitchVariance = 0.05f, Volume = 0.6f }, Owner.Center);

            // the lunge steps in, if there is ground to push off
            if (Kind == Lunge && Projectile.owner == Main.myPlayer && Owner.velocity.Y == 0f)
            {
                Owner.velocity.X = Facing * Math.Max(Math.Abs(Owner.velocity.X), 5f);
            }
        }

        protected override void Move()
        {
            switch (Kind)
            {
                case Pass:
                    Angle = Aim;
                    Hand = Shoulder + Aim.ToRotationVector2() * 20f;
                    Reach = SwordReach;

                    if (Projectile.owner == Main.myPlayer && Age < Rush)
                    {
                        Vector2 way = Aim.ToRotationVector2();
                        Owner.velocity = new Vector2(way.X, way.Y * 0.55f) * RushSpeed;
                        Owner.fallStart = (int)(Owner.position.Y / 16f);
                    }

                    if (Projectile.owner == Main.myPlayer && ReachesTick(Rush))
                    {
                        Owner.velocity *= 0.25f;
                    }

                    break;

                case Lunge:
                    Thrust(0.28f, 0.42f, 0.66f, 18f);
                    break;

                default:
                    Thrust(0.18f, 0.4f, 0.55f, 13f, Kind == 0 ? -0.13f : Kind == 1 ? 0.13f : 0f);
                    Hand += (Aim + MathHelper.PiOver2).ToRotationVector2() * Facing * (Kind == 0 ? -5f : Kind == 1 ? 5f : 0f);
                    break;
            }
        }

        protected override bool Cuts => Kind == Pass ? Age <= Rush + 2 : T >= 0.22f && T <= 0.66f;

        protected override float Width => Kind == Pass ? 34f : 16f;

        // The pass strikes all along the way it came.
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            LineHits(targetHitbox, Kind == Pass ? left : Hand, Point, Width * Projectile.scale);

        protected override int StopTicks(NPC.HitInfo hit) => Kind == Pass ? 0 : 1;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);
            modifiers.Knockback *= Kind == Pass ? 0f : Kind == Lunge ? 1.4f : 0.3f;
        }

        protected override void Struck(NPC target, NPC.HitInfo hit) => ShotFx.Twinkle(target.Center, Silver, Kind >= Lunge ? 6 : 3, 12);

        protected override void Effects()
        {
            Lighting.AddLight(Point, Silver.ToVector3() * 0.3f);

            if (Kind == Lunge && Reaches(0.42f))
            {
                ShotFx.Twinkle(Point, Color.White, 5, 14);

                if (Projectile.owner == Main.myPlayer)
                {
                    HeldFinisher.Spawn<Fleche>(Owner, Projectile, Point, (int)(Projectile.damage / SilverlightRapier.LungeDamage * SilverlightRapier.NeedleShare + 0.5f));
                }
            }

            if (Kind == Pass && Age < Rush)
            {
                ParticleBursts.Sparks(Owner.MountedCenter + Main.rand.NextVector2Circular(10f, 16f), Rose, 1, 1.4f, 14);
            }
        }

        protected override void DrawMove(Color light)
        {
            if (Kind == Pass)
            {
                // the thread it leaves behind, and its own afterimages along it
                Vector2 here = Owner.MountedCenter;
                float fade = 1f - Span(0.6f, 1f);
                ShotFx.Arc(left, here, Rose, 0f, 0, fade * 0.8f, 3);
                ShotFx.Arc(left, here, Color.White, 0f, 0, fade, 1);

                for (int i = 1; i <= 3; i++)
                {
                    float back = Vector2.Distance(left, here) * i / 4f;
                    DrawSword(new Color(Silver.R, Silver.G, Silver.B, 0), opacity: 0.35f * fade * (1f - i / 4f), slid: -back);
                }
            }
            else if (T >= 0.2f)
            {
                // the needle's thread: straight, thin, gone in a breath
                float fade = 1f - Span(0.4f, 1f);
                Vector2 way = Angle.ToRotationVector2();
                float further = Kind == Lunge ? 46f : 18f;
                ShotFx.Arc(Hand + way * 20f, Hand + way * (Reach + further), Kind == Lunge ? Rose : Silver, 0f, 0, fade * 0.7f, Kind == Lunge ? 3 : 1);
            }

            DrawSword(light);
        }
    }
}
