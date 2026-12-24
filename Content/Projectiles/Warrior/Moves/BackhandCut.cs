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
    // THE CORRUPTOR'S RIPPER IS HELD BACKWARD (D-077): the fist goes first and the blade lies along the
    // forearm, so its cuts are low, close and fast -- up across the belly, then a stab straight down.
    // The right click sets its MAW in the ground (CorruptMaw), a trap that bites the first to step on it.
    //
    // ai[0]: 0 the rising cut, 1 the stab, 2 setting the maw.
    public class BackhandCut : HeldMove
    {
        public const int Plant = 2;

        private static readonly Color Fire = new Color(175, 255, 90);

        private int Kind => (int)Projectile.ai[0];

        protected override bool Wields(Item item) => item.ModItem is CorruptorsRipper;

        protected override void Start()
        {
            SoundEngine.PlaySound(SoundID.Item1 with { Pitch = Kind == 0 ? 0.35f : 0.05f, PitchVariance = 0.1f, Volume = 0.75f }, Owner.Center);
        }

        protected override void Move()
        {
            Reach = SwordReach;
            float level = Facing > 0 ? 0f : MathHelper.Pi;
            // no steeper than the belly and the knees: it is a low weapon
            float slant = MathHelper.Clamp(MathHelper.WrapAngle(Aim - level) * Facing, -0.7f, 0.7f);
            float middle = level + Facing * slant;

            if (Kind == 0)
            {
                // the fist crosses low to high; the blade trails behind it and whips round at the end
                float swept = T < 0.12f ? 0f : EaseOut(Span(0.12f, 0.9f));
                float fist = middle + Facing * MathHelper.Lerp(1.5f, -0.9f, swept);
                Hand = Shoulder + new Vector2(0f, 6f) + fist.ToRotationVector2() * 17f;
                Angle = middle + Facing * MathHelper.Lerp(2.7f, -0.35f, swept);
                return;
            }

            // raised by the ear, the point down, and driven in
            float raised = Span(0f, 0.28f), down = EaseOut(Span(0.28f, 0.5f));
            Hand = Shoulder + new Vector2(Facing * MathHelper.Lerp(8f, 20f, down), MathHelper.Lerp(-16f * raised, Kind == Plant ? 16f : 10f, down));
            Angle = MathHelper.PiOver2 - Facing * MathHelper.Lerp(-0.5f, Kind == Plant ? 0.25f : 0.75f, down);
        }

        protected override bool Cuts => Kind != Plant && T >= (Kind == 0 ? 0.14f : 0.3f) && T <= 0.8f;

        protected override float Width => 26f;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);
            modifiers.Knockback *= 0.35f;       // it keeps them close
        }

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            if (Kind == 1)
            {
                HeldFinisher.Spawn<CursedMaw>(Owner, Projectile, target.Center, (int)(Projectile.damage / CorruptorsRipper.StabDamage * CorruptorsRipper.FireShare + 0.5f));
            }
        }

        protected override void Effects()
        {
            Lighting.AddLight(Point, Fire.ToVector3() * 0.3f);

            if (Kind != Plant || !Reaches(0.5f))
            {
                return;
            }

            ParticleBursts.Sparks(Point, Fire, 8, 3f, 18);

            if (Projectile.owner == Main.myPlayer)
            {
                CorruptMaw.Set(Owner, Projectile);
            }
        }

        protected override void DrawMove(Color light)
        {
            if (Cuts)
            {
                // cursed fire licking along the edge it leaves behind
                Vector2 way = Angle.ToRotationVector2();
                Vector2 side = way.RotatedBy(-Facing * MathHelper.PiOver2);
                ArtCells.Begin();

                for (float d = 18f; d < Reach; d += 2f)
                {
                    float tall = 5f + 7f * (float)Math.Abs(Math.Sin(d * 0.31f + Age * 0.9f)) * (d / Reach);

                    for (float h = 6f; h < 6f + tall; h += 2f)
                    {
                        ArtCells.Dot(Hand + way * d - side * h * (Kind == 0 ? -1f : 1f), h > 4f + tall * 0.6f ? new Color(90, 170, 40, 0) : new Color(200, 255, 120, 0));
                    }
                }

                ArtCells.End(Color.White, Color.Transparent, 0.75f);
            }

            DrawSword(light);
        }
    }
}
