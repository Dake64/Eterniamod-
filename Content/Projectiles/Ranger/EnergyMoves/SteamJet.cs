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
    // THE PULSE SMG, VENTED (D-077, 2026-12-25): the pressure its rings leave in the chamber goes out at the mouth, a cone of
    // steam that scalds and throws back whoever is in it -- and its shooter, a little, the other way.
    //
    // Its velocity is the way it blows; ai[0] how full the chamber was, 0 to 1.
    public class SteamJet : EnergyMove
    {
        private const float Half = 0.46f;

        private static readonly Color White = new Color(250, 255, 252);
        private static readonly Color Pale = new Color(206, 236, 222);
        private static readonly Color Green = new Color(124, 196, 160);
        private static readonly Color Deep = new Color(62, 116, 104);

        protected override int Lasts => 30;

        protected override int MostFoes => 8;

        private float Full => Projectile.ai[0];

        private float Reach => (90f + 110f * Full) * (1f - (float)Math.Pow(1f - Math.Min(1f, Age / 10f), 2));

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanDamage() => Age <= 12 ? null : false;

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item34 with { Volume = 0.9f, Pitch = 0.45f - 0.3f * Full }, Projectile.Center);
            SoundEngine.PlaySound(SoundID.LiquidsHoneyWater with { Volume = 0.6f, Pitch = 0.6f }, Projectile.Center);
            ShotFx.Punch(Projectile.Center, 1f + 2f * Full, 8);
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 to = Vector2.Clamp(Projectile.Center + Projectile.velocity * 60f, targetHitbox.TopLeft(), targetHitbox.BottomRight()) - Projectile.Center;
            return to.Length() < Reach + 8f && (to.Length() < 26f || Math.Abs(MathHelper.WrapAngle(to.ToRotation() - Projectile.velocity.ToRotation())) < Half + 0.1f);
        }

        protected override void Lives()
        {
            Projectile.Center = Age < 14 ? Muzzle(Projectile.velocity) : Projectile.Center;

            if (!Main.dedServ && Age < 14 && Age % 2 == 0)
            {
                Vector2 way = Projectile.velocity.RotatedBy(Main.rand.NextFloat(-Half, Half));
                ParticleSystem.Spawn(new SmokeParticle(Projectile.Center + way * 40f, way * Main.rand.NextFloat(2f, 5f), Pale, 34));
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // puffs that roll out over one another, small by the mouth and fat at the far end; the near ones go first
            const int Puffs = 22;
            float t = Age / (float)Lasts, reach = Reach, turn = Projectile.velocity.ToRotation();
            Color lit = LitAt(Projectile.Center + Projectile.velocity * reach * 0.5f, 0.55f);
            Color[] tones = { White.MultiplyRGB(lit), Pale.MultiplyRGB(lit), Green.MultiplyRGB(lit), Deep.MultiplyRGB(lit) };
            ArtCells.Begin();

            for (int i = Puffs - 1; i >= 0; i--)
            {
                float far = (i + 0.6f) / Puffs, seed = Hash(i * 7 + 3), roll = Age * 0.1f * (i % 2 == 0 ? 1f : -1f) + i;
                float left = MathHelper.Clamp((1f - t) * 2.6f - 1.2f * (1f - far), 0f, 1f);
                float r = (6f + 25f * far * (0.7f + 0.5f * seed)) * Math.Min(1f, Age / 5f) * (float)Math.Sqrt(left);

                if (r < 2f)
                {
                    continue;
                }

                float side = (((i * 5 % 7) / 6f) * 2f - 1f) * Half * 0.86f;
                Vector2 at = Projectile.Center + (turn + side).ToRotationVector2() * (reach * far * 0.9f) + new Vector2(0f, -10f * t * far * Owner.gravDir);
                SpellArt.Cells(at, r * 1.15f, r * 1.15f, (dx, dy) =>
                {
                    float d = (float)Math.Sqrt(dx * dx + dy * dy) / r, a = (float)Math.Atan2(dy, dx);

                    if (d > 1f + 0.12f * (float)Math.Sin(a * 5f + roll * 2f))
                    {
                        return Color.Transparent;
                    }

                    // lit from above on the left, round
                    float lx = dx / r + 0.3f, ly = dy / r + 0.46f, away = (float)Math.Sqrt(lx * lx + ly * ly);
                    return away < 0.4f ? tones[0] : away < 0.98f ? tones[1] : away < 1.32f ? tones[2] : tones[3];
                });
            }

            ArtCells.End(Color.White, tones[3], 0.94f * Math.Min(1f, Projectile.timeLeft / 8f));
            return false;
        }
    }
}
