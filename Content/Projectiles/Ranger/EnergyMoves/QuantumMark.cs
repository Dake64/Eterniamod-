using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.GunMoves;

namespace Eternia.Content.Projectiles.Ranger.EnergyMoves
{
    // WHERE A SHOT OF THE QUANTUM RIFLE ENDED (D-077, 2026-12-25): a door that is only there while you do not look. The last three
    // stay open; the right button is on the other side of the one nearest the cursor (QuantumFlash).
    //
    // ai[0] the foe it is on (index plus one), its velocity where on it.
    public class QuantumMark : EnergyMove
    {
        private static readonly Color White = new Color(244, 255, 255);
        private static readonly Color Cyan = new Color(96, 236, 250);
        private static readonly Color Teal = new Color(34, 142, 168);
        private static readonly Color Deep = new Color(8, 44, 66);

        protected override int Lasts => QuantumRifle.MarkTicks;

        public override bool? CanDamage() => false;

        public override bool ShouldUpdatePosition() => false;

        protected override void Lives()
        {
            if (FoeOf(Projectile.ai[0]) is NPC foe)
            {
                Projectile.Center = foe.Center + Projectile.velocity;
            }

            Lighting.AddLight(Projectile.Center, 0.1f, 0.35f, 0.4f);
        }

        public override void OnKill(int timeLeft) => ParticleBursts.Motes(Projectile.Center, Cyan, 5, 8f, 20);

        public override bool PreDraw(ref Color lightColor)
        {
            // a seal that is and is not: two squares, one a moment behind the other
            float turn = Age * 0.05f, fade = Math.Min(1f, Projectile.timeLeft / 20f) * Math.Min(1f, Age / 6f);
            bool there = (Age + Projectile.identity * 5) % 26 > 3;
            ArtCells.Begin();

            for (int k = 0; k < 2; k++)
            {
                float r = k == 0 ? 19f : 11f, at = k == 0 ? turn : -turn * 1.6f;
                Vector2 last = Projectile.Center + (at + MathHelper.PiOver2 * 3f).ToRotationVector2() * r;

                for (int i = 0; i < 4; i++)
                {
                    Vector2 next = Projectile.Center + (at + MathHelper.PiOver2 * i).ToRotationVector2() * r;
                    ArtCells.Line(last, next, k == 0 ? there ? Cyan : Teal : White);
                    last = next;
                }
            }

            // four corners that stand still, and the heart
            for (int i = 0; i < 4; i++)
            {
                Vector2 corner = new Vector2(i % 2 == 0 ? -1f : 1f, i < 2 ? -1f : 1f);
                Vector2 on = Projectile.Center + corner * 22f;
                ArtCells.Line(on, on - new Vector2(corner.X * 8f, 0f), there ? White : Cyan);
                ArtCells.Line(on, on - new Vector2(0f, corner.Y * 8f), there ? White : Cyan);
            }

            ArtCells.Dot(Projectile.Center, White, 3);
            ArtCells.End(Color.White, Deep, fade * (there ? 1f : 0.45f));
            return false;
        }
    }
}
