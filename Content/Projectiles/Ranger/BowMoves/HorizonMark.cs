using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.BowMoves
{
    // THE CELESTIAL HORIZON'S CHART (D-077, 2026-12-24): the right click opens a ring of stars at the cursor. While it is
    // open your arrows go up instead of out and fall in it, three stars to each (StarfallArrow); it drifts
    // after your cursor, and the longer it rains the tighter the ring closes. Call it on yourself to put it away.
    //
    // ai[0] where the archer points it (X), ai[1] (Y); ai[2] arrows that have rained in it.
    public class HorizonMark : BowSpell
    {
        private static readonly Color Star = new Color(168, 188, 255);
        private static readonly Color Rose = new Color(255, 180, 224);

        protected override int Lasts => CelestialHorizon.ChartTicks;

        protected override int Size => 16;

        public override bool? CanDamage() => false;

        public override bool ShouldUpdatePosition() => false;

        // How wide it rains.
        public float Wide => MathHelper.Lerp(CelestialHorizon.ChartWide, CelestialHorizon.ChartTight, Math.Min(1f, Projectile.ai[2] / CelestialHorizon.TightAfter));

        // On the archer's client.
        public void Rained()
        {
            Projectile.ai[2]++;
            Projectile.timeLeft = Lasts;
            Projectile.netUpdate = true;
        }

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.45f, Pitch = 0.2f }, Projectile.Center);
            ParticleBursts.Ring(Projectile.Center, Star, 6f, CelestialHorizon.ChartWide, 18, 1);
        }

        protected override void Lives()
        {
            if (Mine)
            {
                if (Owner.dead || Owner.HeldItem.ModItem is not CelestialHorizon)
                {
                    Projectile.timeLeft = Math.Min(Projectile.timeLeft, 12);
                }

                if (Age % 6 == 0 && Vector2.Distance(Main.MouseWorld, new Vector2(Projectile.ai[0], Projectile.ai[1])) > 6f)
                {
                    (Projectile.ai[0], Projectile.ai[1]) = (Main.MouseWorld.X, Main.MouseWorld.Y);
                    Projectile.netUpdate = true;
                }
            }

            Vector2 to = new Vector2(Projectile.ai[0], Projectile.ai[1]) - Projectile.Center;
            Projectile.Center += to.SafeNormalize(Vector2.Zero) * Math.Min(CelestialHorizon.ChartSpeed, to.Length() * 0.15f);
            Lighting.AddLight(Projectile.Center, 0.2f, 0.22f, 0.4f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float fade = Math.Min(1f, Math.Min(Age / 10f, Projectile.timeLeft / 12f));
            float wide = Wide, flat = 0.34f;
            ArtCells.Begin();

            // a ring lying on the ground, seven stars joined round it
            for (int i = 0; i < 96; i++)
            {
                float a = MathHelper.TwoPi * i / 96f;

                if ((i + Age / 4) % 6 < 4)
                {
                    ArtCells.Dot(Projectile.Center + new Vector2((float)Math.Cos(a) * wide, (float)Math.Sin(a) * wide * flat), Glow(Star, 0.6f));
                }
            }

            Vector2 first = default, before = default;

            for (int i = 0; i <= 7; i++)
            {
                float a = MathHelper.TwoPi * (i * 3 % 7) / 7f + Age * 0.012f, reach = wide * (0.62f + 0.3f * Hash(i % 7 + 3));
                Vector2 at = i == 7 ? first : Projectile.Center + new Vector2((float)Math.Cos(a) * reach, (float)Math.Sin(a) * reach * flat);

                if (i == 0)
                {
                    first = at;
                }
                else
                {
                    ArtCells.Line(before, at, Glow(Rose, 0.3f));
                }

                before = at;
            }

            // a thread of light up to the sky, where they come from
            for (int y = 0; y < 90; y++)
            {
                float k = 1f - y / 90f;

                if ((y + Age) % 5 < 3)
                {
                    ArtCells.Dot(Projectile.Center - new Vector2(wide, y * 3f), Glow(Star, 0.34f * k));
                    ArtCells.Dot(Projectile.Center - new Vector2(-wide, y * 3f), Glow(Star, 0.34f * k));
                }
            }

            ArtCells.End(Color.White, Color.Transparent, fade);

            for (int i = 0; i < 7; i++)
            {
                float a = MathHelper.TwoPi * (i * 3 % 7) / 7f + Age * 0.012f, reach = wide * (0.62f + 0.3f * Hash(i % 7 + 3));
                ShotFx.Flare(Projectile.Center + new Vector2((float)Math.Cos(a) * reach, (float)Math.Sin(a) * reach * flat), i % 2 == 0 ? Star : Rose, 2 + (Age / 10 + i) % 3, 0.9f * fade);
            }

            return false;
        }
    }
}
