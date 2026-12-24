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
    // FOUR PETALS (the Eternal Aegis, D-077): the shield held out, and its four quarters leave it for the wall
    // that will stand before its bearer (AegisWall).
    public class AegisRise : ShieldMove
    {
        private const float Opens = 0.38f;

        private static readonly Color Gold = new Color(255, 214, 130);

        protected override void Start() => SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.8f, Pitch = 0f }, Owner.Center);

        protected override void Move()
        {
            float out1 = EaseOut(Span(0f, Opens));
            Angle = Ahead(0.4f);
            Hand = Shoulder + Angle.ToRotationVector2() * (8f + 13f * out1) - new Vector2(0f, 6f * out1);
            Reach = 8f;
            Lean = -0.1f * out1;

            if (Projectile.owner == Main.myPlayer && Reaches(Opens))
            {
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Owner.Center, Vector2.Zero, ModContent.ProjectileType<AegisWall>(), Projectile.damage,
                    9f, Projectile.owner, 0f, 0f, Aim);
            }
        }

        protected override bool Cuts => false;

        protected override void Effects()
        {
            Lighting.AddLight(Hand, Gold.ToVector3() * 0.8f);

            if (Reaches(Opens))
            {
                ParticleBursts.Ring(Hand, Gold, 10f, 70f, 20, 3);
                ParticleBursts.Flash(Hand, Color.White, 2, 5, 10);
            }
        }

        protected override void DrawMove(Color light) => DrawShield(Hand, Upright(Angle), light, T < Opens ? EternalAegis.Quarters : 0);
    }
}
