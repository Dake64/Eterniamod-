using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Guardian;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Guardian.Moves
{
    // PLANT (the Holy Shield, D-077): lifted, driven into the ground by its foot, and let go. The dome
    // (HolyDome) stands where it does; from then on the shield is not on the arm.
    public class ShieldPlant : ShieldMove
    {
        private const float Drives = 0.45f, Stands = 0.6f;

        private static readonly Color Gold = new Color(255, 226, 130);

        private Vector2 ground;

        protected override bool LeavesArm => T >= Drives;

        protected override void Start() => SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.5f, Pitch = 0.3f }, Owner.Center);

        protected override void Move()
        {
            if (T < Drives)
            {
                float x = Owner.Center.X + Facing * 26f;
                ground = new Vector2(x, ShieldGround.Floor(x, Owner.Bottom.Y - 4f) ?? Owner.Bottom.Y);
            }

            float up = EaseOut(Span(0f, Drives)), down = Span(Drives, Stands);
            Vector2 high = Shoulder + new Vector2(Facing * 14f, -16f * up);
            Angle = Facing > 0 ? 0f : MathHelper.Pi;
            Hand = Vector2.Lerp(high, ground - new Vector2(0f, Half - 5f), down * down);
            Reach = 0f;
            Lean = 0.14f * down * (1f - Span(0.75f, 1f));

            if (Projectile.owner == Main.myPlayer && Reaches(Stands))
            {
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), ground, Vector2.Zero, ModContent.ProjectileType<HolyDome>(), Projectile.damage,
                    2f, Projectile.owner, HolyShield.DomeRadius, 0f, Owner.HeldItem.type);
            }
        }

        protected override bool Cuts => false;

        protected override void Effects()
        {
            Lighting.AddLight(Hand, Gold.ToVector3() * 0.5f);

            if (T < Drives)
            {
                ParticleBursts.Motes(Hand + Main.rand.NextVector2Circular(18f, 18f), Gold, 1, 2f, 20);
            }
        }

        // (once it stands, the dome draws it)
        protected override void DrawMove(Color light)
        {
            if (T < Stands)
            {
                DrawShield(Hand, 0f, light, 3);
            }
        }
    }
}
