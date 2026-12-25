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
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Projectiles.Ranger.LabMoves
{
    // THE COIN, GONE (D-077, 2026-12-24): what is seen of a coin the Coil Pistol shot out of the air. Gold where it starts
    // and blue where it ends, the rings of the field it left through still open on its way.
    //
    // ai[2] the coins it went through (0: on its way to the next one).
    public class CoinRay : LabRay
    {
        private static readonly Color Gold = new Color(255, 220, 120);
        private static readonly Color Field = new Color(96, 176, 255);
        private static readonly Color Deep = new Color(36, 72, 190);

        protected override float Wide => 12f + 4f * Carries;

        protected override void Begins()
        {
            if (Carries <= 0f)
            {
                return;
            }

            SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.3f + 0.12f * Carries, Pitch = 0.35f - 0.15f * Carries }, Projectile.Center);
            ShotFx.Punch(Projectile.Center, 1.2f * Carries, 7);
            ShotFx.Cone(End, Projectile.Center - End, Field, 6, 5f, 0.7f);
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ParticleBursts.Flash(target.Center, Field, 1, 3 + (int)Carries, 9);
            ParticleBursts.Sparks(target.Center, Gold, 6 + 4 * (int)Carries, 6f, 20);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 from = Projectile.Center, way = End - from;
            float length = way.Length(), fade = Fade, wide = (1.6f + 1.3f * Math.Max(1f, Carries)) * (0.3f + 0.7f * fade);
            way = way.SafeNormalize(Vector2.UnitX);
            Vector2 side = way.RotatedBy(MathHelper.PiOver2);
            ArtCells.Begin();
            ArtCells.Strip(from, way, length, wide + 2f, (s, b) => Math.Abs(b) < wide * 0.45f ? Color.White : Math.Abs(b) < wide ? Color.Lerp(Gold, Field, Math.Min(1f, s / 160f)) : Glow(Deep, 0.7f));

            // the rings, wider as they are left behind
            for (float s = 18f; s < length - 6f; s += 34f)
            {
                float r = 6f + 12f * (1f - fade) + 2f * Carries;

                for (int k = 0; k < 10; k++)
                {
                    float a = MathHelper.TwoPi * k / 10f;
                    ArtCells.Dot(from + way * (s + (float)Math.Cos(a) * r * 0.35f) + side * (float)Math.Sin(a) * r, k % 2 == 0 ? Field : Deep);
                }
            }

            ArtCells.End(Color.White, Deep, Math.Min(1f, fade * 1.6f));
            return false;
        }
    }
}
