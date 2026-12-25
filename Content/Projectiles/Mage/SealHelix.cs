using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Mage
{
    // BY TURNS: the two elements wind round each other in one long stream out of the book, for a second, and turn
    // with the cursor. ai[1]: the seals' code. Its velocity is where it points.
    public class SealHelix : StaffSpell
    {
        protected override int Lasts => GrimoireOfFiveElements.HelixTicks;

        protected override int Every => GrimoireOfFiveElements.HelixTicks / GrimoireOfFiveElements.HelixHits;

        private int Other => GrimoireSeals.At((int)State, 1);

        private float Reach => (Awakened ? 720f : 560f) * Math.Min(1f, Age / 9f);

        private Vector2 Way => Projectile.velocity.SafeNormalize(Vector2.UnitX);

        public override bool ShouldUpdatePosition() => false;

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item72 with { Volume = 0.8f }, Projectile.Center);
        }

        protected override void Lives()
        {
            if (Mine)
            {
                Vector2 to = (Main.MouseWorld - Owner.MountedCenter).SafeNormalize(Way);
                float turn = MathHelper.WrapAngle(to.ToRotation() - Way.ToRotation());
                Projectile.velocity = Way.RotatedBy(MathHelper.Clamp(turn, -0.07f, 0.07f)) * 10f;
                Projectile.netUpdate |= Age % 6 == 0;

                if (Owner.dead)
                {
                    Projectile.Kill();
                }
            }

            Projectile.Center = Owner.MountedCenter + Way * 24f;

            for (int i = 1; i < 5; i++)
            {
                Lighting.AddLight(Projectile.Center + Way * Reach * i / 5f, SpellArt.Tones(i % 2 == 0 ? Element : Other)[1].ToVector3() * 0.8f);
            }

            if (!Main.dedServ)
            {
                float s = Main.rand.NextFloat(Reach);
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + Way * s + Main.rand.NextVector2Circular(14f, 14f), Way * 5f, SpellArt.Tones(Main.rand.NextBool() ? Element : Other)[1], 20));
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float at = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + Way * Reach, 34f, ref at);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Color[] one = SpellArt.Tones(Element), other = SpellArt.Tones(Other);
            float reach = Reach, fade = Math.Min(1f, Projectile.timeLeft / 8f);
            ArtCells.Begin();
            ArtCells.Strip(Projectile.Center, Way, reach, 20f, (s, b) =>
            {
                float open = Math.Min(1f, s / 60f) * Math.Min(1f, (reach - s) / 40f + 0.15f);
                float turn = s * 0.052f - Age * 0.42f;
                float y = 13f * open * (float)Math.Sin(turn);
                bool first = Math.Cos(turn) > 0f;       // which of the two passes in front

                for (int k = 0; k < 2; k++)
                {
                    bool mine = k == 0 == first;
                    float off = Math.Abs(b - (mine ? y : -y)), half = 5.6f * (0.5f + 0.5f * open);

                    if (off < half)
                    {
                        Color[] tones = mine ? one : other;
                        return off < half * 0.3f ? tones[0] : off < half * 0.66f ? tones[1] : tones[2];
                    }
                }

                return Math.Abs(b) < 1.4f && (int)(s * 0.5f - Age * 5f) % 9 < 3 ? Color.White : Color.Transparent;
            });
            ArtCells.End(Color.White, Color.Lerp(one[3], other[3], 0.5f), fade);
            return false;
        }
    }
}
