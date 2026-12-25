using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Mage
{
    // THE STORM ORB'S CLOUD (D-077, 2026-12-24): it hangs over the cursor and goes where it goes. Every cast,
    // lightning falls from it onto the foe under it (StormBolt); every bolt that strikes charges it, and
    // it grows dark. The right button lets it all go in one great bolt.
    //
    // ai[1]: its charge.
    public class StormCloud : StaffSpell
    {
        private static readonly Color[] Fair = { new Color(244, 250, 252), new Color(206, 222, 232), new Color(150, 172, 194), new Color(92, 110, 142) };
        private static readonly Color[] Foul = { new Color(166, 178, 204), new Color(104, 114, 150), new Color(64, 70, 108), new Color(34, 34, 66) };

        protected override int Lasts => StormOrb.CloudTicks;

        protected override int Size => 40;

        public override bool? CanDamage() => false;

        private float Charge => MathHelper.Clamp(State / StormOrb.MostCharge, 0f, 1f);

        // Where the lightning leaves it.
        public Vector2 Belly => Projectile.Center + new Vector2(0f, 14f);

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item32 with { Volume = 0.5f, Pitch = -0.5f }, Projectile.Center);
            ParticleBursts.Puff(Projectile.Center, Fair[1], 7, 34);
        }

        // Every cast keeps it.
        public void Stay()
        {
            Projectile.timeLeft = Math.Max(Projectile.timeLeft, Lasts);
            Projectile.netUpdate = true;
        }

        public void Charged(float to)
        {
            State = MathHelper.Clamp(to, 0f, StormOrb.MostCharge);
            Projectile.netUpdate = true;
        }

        protected override void Lives()
        {
            if (Mine)
            {
                Vector2 to = Over(Owner) - Projectile.Center;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, to * 0.16f, 0.35f);

                if (Projectile.velocity.Length() > 18f)
                {
                    Projectile.velocity = Vector2.Normalize(Projectile.velocity) * 18f;
                }

                Projectile.netUpdate |= Age % 8 == 0;

                if (Owner.dead || Owner.HeldItem.ModItem is not StormOrb)
                {
                    Projectile.timeLeft = Math.Min(Projectile.timeLeft, 20);
                }
            }

            if (Main.dedServ)
            {
                return;
            }

            // it crackles within, more the more it holds
            if (State > 0f && Main.rand.NextFloat() < 0.02f + 0.1f * Charge)
            {
                Vector2 at = Projectile.Center + Main.rand.NextVector2Circular(30f, 9f);
                ParticleSystem.Spawn(new ArcParticle(at, at + Main.rand.NextVector2Circular(24f, 12f), Color.Lerp(new Color(150, 240, 255), Color.White, 0.4f), 8, 6f, 1));
            }

            if (Age % 3 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + new Vector2(Main.rand.NextFloat(-34f, 34f), 14f), new Vector2(Projectile.velocity.X * 0.3f, 5f), new Color(120, 176, 226), 16) { Gravity = 0.2f });
            }
        }

        // Over the cursor, under any roof there.
        public static Vector2 Over(Player player)
        {
            Vector2 to = Main.MouseWorld - player.MountedCenter;
            Vector2 at = player.MountedCenter + (to.Length() > StormOrb.CloudReach ? Vector2.Normalize(to) * StormOrb.CloudReach : to);
            float up = 0f;

            while (up < StormOrb.CloudHeight && !Collision.SolidCollision(at - new Vector2(16f, up + 24f), 32, 16))
            {
                up += 8f;
            }

            return at - new Vector2(0f, up);
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Puff(Projectile.Center, Fair[2], 8, 36);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float grown = MathHelper.Clamp(Age / 14f, 0f, 1f), fade = MathHelper.Clamp(Projectile.timeLeft / 20f, 0f, 1f);
            float big = (0.85f + 0.3f * Charge) * (0.3f + 0.7f * grown), time = Age * 0.045f;
            Color[] tones = new Color[4];

            for (int i = 0; i < 4; i++)
            {
                tones[i] = Color.Lerp(Fair[i], Foul[i], Charge).MultiplyRGB(LitAt(Projectile.Center, 0.6f));
            }

            // six puffs that breathe, on a flat belly; each cell takes the light of the puff it is on
            float[] xs = { -31f, -15f, 3f, 20f, 34f, -2f }, ys = { 3f, -7f, -13f, -6f, 4f, 3f }, rs = { 13f, 17f, 19f, 16f, 12f, 18f };
            Vector3[] puff = new Vector3[6];

            for (int i = 0; i < 6; i++)
            {
                puff[i] = new Vector3(xs[i], ys[i] + (float)Math.Sin(time * 1.3f + i * 1.7f), rs[i] + 1.2f * (float)Math.Sin(time + i * 2.1f)) * big;
            }

            bool lit = State > 0f && Hash(Age / 3 + Projectile.identity) < 0.05f + 0.16f * Charge;
            ArtCells.Begin();
            SpellArt.Cells(Projectile.Center, 52f * big, 36f * big, (dx, dy) =>
            {
                if (dy > 14f * big + (float)Math.Sin(dx * 0.22f + time * 2f) * 1.6f)
                {
                    return Color.Transparent;
                }

                float best = -9f;

                foreach (Vector3 p in puff)
                {
                    float x = (dx - p.X) / p.Z, y = (dy - p.Y) / p.Z, square = x * x + y * y;

                    if (square < 1f)
                    {
                        best = Math.Max(best, -x * 0.45f - y * 0.9f - 0.25f * square);
                    }
                }

                if (best < -8f)
                {
                    return Color.Transparent;
                }

                best -= Math.Max(0f, dy / (30f * big)) - (lit ? 0.5f : 0f);
                return best > 0.55f ? tones[0] : best > 0.12f ? tones[1] : best > -0.42f ? tones[2] : tones[3];
            });
            ArtCells.End(Color.White, Color.Lerp(tones[3], Color.Black, 0.35f), fade);

            // full: it shows
            if (Charge >= 1f)
            {
                ShotFx.Flare(Belly, new Color(170, 244, 255), 5 + Age / 4 % 3);
            }

            return false;
        }
    }
}
