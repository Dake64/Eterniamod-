using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Curses
{
    // A MOUTH OF THE VOID (D-077, 2026-12-24): the Void Rod's right click opens one where you point, two at most. What
    // goes in at one comes out at the other (VoidBolt). It hurts nobody.
    public class VoidMouth : CurseSpell
    {
        private const float Wide = 19f;
        private const float Tall = 30f;

        protected override int Lasts => VoidRod.MouthTicks;

        protected override int Size => 40;

        public override bool? CanDamage() => false;

        public override bool ShouldUpdatePosition() => false;

        // It bites down a little each time something goes through.
        public void Gulp() => Projectile.localAI[1] = 14f;

        // The other one of the pair, or null.
        public static Projectile Other(Projectile mouth)
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == mouth.owner && p.type == mouth.type && p.whoAmI != mouth.whoAmI)
                {
                    return p;
                }
            }

            return null;
        }

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item8 with { Volume = 0.7f, Pitch = -0.6f }, Projectile.Center);
            ParticleBursts.Ring(Projectile.Center, CurseArt.Violet[1], 44f, 8f, 16, 2);
        }

        protected override void Lives()
        {
            Projectile.localAI[1] = Math.Max(0f, Projectile.localAI[1] - 1f);
            Lighting.AddLight(Projectile.Center, 0.3f, 0.16f, 0.5f);

            if (!Main.dedServ && Age % 5 == 0)
            {
                Vector2 off = Main.rand.NextVector2CircularEdge(Wide, Tall) * Main.rand.NextFloat(1.5f, 2.1f);
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + off, -off * 0.05f + off.RotatedBy(MathHelper.PiOver2) * 0.03f, CurseArt.Violet[Main.rand.Next(1, 3)], 18));
            }
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item8 with { Volume = 0.5f, Pitch = -0.9f }, Projectile.Center);
            ParticleBursts.Ring(Projectile.Center, CurseArt.Violet[2], 26f, 2f, 14, 2);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float open = MathHelper.Clamp(Age / 12f, 0f, 1f) * MathHelper.Clamp(Projectile.timeLeft / 12f, 0f, 1f);
            float gulp = Projectile.localAI[1] / 14f;
            float w = Wide * open * (1f + 0.25f * gulp), h = Tall * open * (1f - 0.3f * gulp);
            bool alone = Other(Projectile) == null;
            Color[] v = CurseArt.Violet;

            if (w < 2f || h < 2f)
            {
                return false;
            }

            SpellArt.Fill(Projectile.Center, w * 1.5f, h * 1.4f, (dx, dy) =>
            {
                float x = dx / w, y = dy / h, away = (float)Math.Sqrt(x * x + y * y), angle = (float)Math.Atan2(y, x);

                if (away > 1.42f)
                {
                    return Color.Transparent;
                }

                if (away > 1f)
                {
                    // lips of torn shadow, turning
                    float torn = SpellArt.Lumps(angle, Projectile.identity, Age * 0.07f);
                    float o = (away - 1f) / 0.42f;
                    return o > 0.25f + torn * 0.75f ? Color.Transparent : o < 0.2f ? v[0] : o < 0.45f ? v[1] : v[2];
                }

                // teeth, up and down
                float tooth = Math.Abs((x * 3.4f + 20f) % 1f - 0.5f) * 2f;

                if (Math.Abs(x) < 0.9f && Math.Abs(y) > (float)Math.Sqrt(1f - x * x) - 0.34f * (1f - tooth) - 0.06f)
                {
                    return CurseArt.Bone[y < 0f ? 1 : 0];
                }

                // an empty mouth is black; a pair has a sky of its own behind it
                float star = Hash((int)((dx + 200f) / 4f) * 71 + (int)((dy + 200f) / 4f) * 13 + Age / 24);
                return !alone && star > 0.93f ? v[0] : (float)Math.Sin(away * 9f + angle * 2f - Age * 0.12f) > 0.72f ? v[3] : CurseArt.Black;
            });
            return false;
        }
    }
}
