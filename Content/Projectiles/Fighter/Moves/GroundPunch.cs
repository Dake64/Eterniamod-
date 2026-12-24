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
    // THE MYTHRIL BRAWLERS PUNCH THE GROUND (D-077): the right click drives a fist into the floor, and a
    // row of ice runs from it along the ground to the cursor (IceRow), the last spike as tall as the
    // cursor is high. Off the ground, the fighter drops to it first.
    //
    // carry (Projectile.velocity): where the cursor was, from the shoulder.
    public class GroundPunch : FistMove
    {
        private static readonly Color Ice = new Color(168, 232, 255);

        private bool struckGround;

        protected override bool Wields(Item item) => item.ModItem is MythrilBrawlers;

        // It does not go on until the ground is there (or it has fallen long enough).
        protected override bool Waits => !struckGround && T >= 0.3f && falling < 40 && Owner.velocity.Y * Owner.gravDir != 0f;

        private int falling;

        protected override void Start() => SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.5f }, Owner.Center);

        protected override void Move()
        {
            float up = EaseOut(Span(0f, 0.28f));
            float down = EaseOut(Span(0.3f, 0.42f));
            float forward = Facing > 0 ? 0f : MathHelper.Pi;
            Angle = forward + Facing * MathHelper.Lerp(-1.9f * up, 1.45f, down);
            Hand = Shoulder + Angle.ToRotationVector2() * (11f + 4f * down);
            Reach = 14f;
            OtherAngle = forward - Facing * 0.7f * down;
            OtherHand = Shoulder + new Vector2(-Facing * (4f + 6f * down), -3f - 6f * down);
            Lean = MathHelper.Lerp(-0.18f * up, 0.5f, down) * (1f - Span(0.75f, 1f));
            Legs = down > 0f && T < 0.8f ? 5 : -1;

            if (struckGround)
            {
                return;
            }

            if (Waits)
            {
                falling++;

                if (Projectile.owner == Main.myPlayer)
                {
                    Owner.velocity.Y = Math.Max(Owner.velocity.Y * Owner.gravDir, 11f) * Owner.gravDir;
                }

                return;
            }

            if (T < 0.36f)
            {
                return;
            }

            struckGround = true;
            Vector2 at = Owner.Bottom + new Vector2(Facing * 22f, 0f);
            Vector2 to = Shoulder + Projectile.velocity;

            if (Projectile.owner == Main.myPlayer)
            {
                float length = MathHelper.Clamp(Math.Abs(to.X - at.X), IceRow.Step * 3f, MythrilBrawlers.RowReach) * Facing;
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), at, Vector2.Zero, ModContent.ProjectileType<IceRow>(),
                    Projectile.damage, Projectile.knockBack, Projectile.owner, length, to.Y);
            }

            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Volume = 0.8f, Pitch = 0.1f }, at);
            ParticleBursts.Ring(at, Ice, 4f, 34f, 14, 2);
            ParticleBursts.Puff(at, new Color(200, 230, 240), 4, 26);
            ShotFx.Shards(at, Ice, 8, 4f, 0.22f, 28);
            ShotFx.Punch(at, 2.6f, 8);
        }

        protected override bool Cuts => false;      // the ice does the hitting

        protected override void DrawMove(Color light)
        {
            DrawOther(light);
            DrawGauntlet(Hand, Angle, light);
        }
    }
}
