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
    // SLAM (the Ember Shield, D-077): over the head with both arms, and down. What the shield took comes out
    // of the ground as a ring of fire (EmberRing). own: how many blows it held.
    public class ShieldSlam : ShieldMove
    {
        private const float Falls = 0.42f, Lands = 0.56f;

        private static readonly Color Ember = new Color(255, 132, 40);

        private int Blows => (int)Projectile.ai[0];

        protected override void Start() => SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing with { Volume = 0.7f, Pitch = -0.6f }, Owner.Center);

        protected override void Move()
        {
            float up = EaseOut(Span(0f, Falls * 0.8f)), down = Span(Falls, Lands);
            down *= down;
            Angle = Facing > 0 ? 0f : MathHelper.Pi;
            Hand = Shoulder + new Vector2(Facing * MathHelper.Lerp(MathHelper.Lerp(12f, 3f, up), 17f, down), MathHelper.Lerp(-26f * up, 15f, down));
            Reach = 6f;
            Lean = down > 0f ? MathHelper.Lerp(-0.18f, 0.34f, down) * (1f - Span(0.8f, 1f)) : -0.18f * up;
            Owner.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, (Hand - Shoulder).ToRotation() - MathHelper.PiOver2 - Owner.fullRotation);

            if (Projectile.owner != Main.myPlayer)
            {
                return;
            }

            // in the air it goes down with the shield
            if (Reaches(Falls) && Owner.velocity.Y != 0f && !Planted)
            {
                Owner.velocity.Y = Math.Max(Owner.velocity.Y * Owner.gravDir, 9f) * Owner.gravDir;
            }

            if (Reaches(Lands))
            {
                float radius = EmberShield.SlamRadius + EmberShield.RadiusPerBlow * Blows;
                Vector2 at = Owner.Bottom + new Vector2(Facing * 18f, -4f * Owner.gravDir);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), at, Vector2.Zero, ModContent.ProjectileType<EmberRing>(), Projectile.damage,
                    Projectile.knockBack + 2f, Projectile.owner, radius, Blows);
            }
        }

        protected override bool Cuts => false;

        protected override void Effects()
        {
            Lighting.AddLight(Hand, Ember.ToVector3() * (0.35f + 0.15f * Blows));

            if (T < Falls)
            {
                // it draws the heat in
                Vector2 from = Hand + Main.rand.NextVector2CircularEdge(30f, 30f);
                ParticleSystem.Spawn(new PixelParticle(from, (Hand - from) * 0.1f, Ember, 10));
            }
        }

        protected override void DrawMove(Color light)
        {
            float down = Span(Falls, Lands);
            float turn = Facing * MathHelper.Lerp(-0.25f * EaseOut(Span(0f, 0.3f)), 1.15f, down * down);
            DrawShield(Hand, turn, light, T < Lands ? Blows : 0);

            // the streak of its fall
            if (T > Falls && T < Lands + 0.12f)
            {
                float gone = Span(Lands, Lands + 0.12f);
                Vector2 top = Shoulder + new Vector2(Facing * 4f, -28f);
                ArtCells.Begin();

                for (int i = -1; i <= 1; i++)
                {
                    Vector2 side = new Vector2(i * 9f, -i * 4f * Facing);
                    ArtCells.Line(Vector2.Lerp(top, Hand, 0.35f + 0.5f * gone) + side, Hand + side, Ember with { A = 0 } * (0.8f * (1f - gone)), i == 0 ? 2 : 1);
                }

                ArtCells.End(Color.White, Color.Transparent);
            }
        }
    }
}
