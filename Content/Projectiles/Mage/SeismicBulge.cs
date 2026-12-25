using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Guardian;

namespace Eternia.Content.Projectiles.Mage
{
    // SOMETHING UNDER THE GROUND (D-077, 2026-12-24): while the Seismic Scepter is held it burrows along the
    // floor to the cursor, and the ground heaves over it, higher the longer it is held. Let go and it
    // comes up: a crown of rock worth every cast it took, and a little more.
    public class SeismicBulge : HeldSpell
    {
        protected override int Lasts => 60;

        protected override int Size => 24;

        protected override int AtLeast => 8;

        protected override bool Holds(Item item) => item.ModItem is SeismicScepter;

        // Full, it waits: it costs no more.
        protected override bool Costs => Uses < SeismicScepter.MostCharge;

        private static readonly Color Loam = new Color(104, 68, 52);

        public float Charge => MathHelper.Clamp(Uses, 1f, SeismicScepter.MostCharge);

        public override bool? CanDamage() => false;

        public static Vector2 Foot(Vector2 at) => new Vector2(at.X, ShieldGround.Floor(at.X, at.Y, 5, 30) ?? at.Y);

        protected override void Goes()
        {
            if (Mine)
            {
                float reach = MathHelper.Clamp(Main.MouseWorld.X, Owner.Center.X - SeismicScepter.Reach, Owner.Center.X + SeismicScepter.Reach) - Projectile.Center.X;
                Projectile.velocity.X = MathHelper.Clamp(reach * 0.3f, -SeismicScepter.Speed, SeismicScepter.Speed);
                float next = Projectile.Center.X + Projectile.velocity.X;
                float near = Math.Abs(reach) < 48f ? Main.MouseWorld.Y : Projectile.Center.Y;
                float? floor = ShieldGround.Floor(next, near, 6, 24) ?? ShieldGround.Floor(next, Projectile.Center.Y, 6, 24);
                Projectile.velocity.Y = (floor ?? Projectile.Center.Y) - Projectile.Center.Y;
                Projectile.netUpdate |= Age % 5 == 0;
            }

            if (Main.dedServ)
            {
                return;
            }

            if (Age % 12 == 0)
            {
                SoundEngine.PlaySound(SoundID.WormDig with { Volume = 0.35f + 0.1f * Charge, Pitch = -0.2f - 0.15f * Charge, MaxInstances = 2 }, Projectile.Center);
                ShotFx.Punch(Projectile.Center, 0.6f * Charge, 6);
            }

            for (int i = 0; i < 2; i++)
            {
                Vector2 at = Projectile.Center + new Vector2(Main.rand.NextFloat(-1f, 1f) * (18f + 8f * Charge), -4f);
                ParticleSystem.Spawn(new PixelParticle(at, new Vector2(Main.rand.NextFloat(-1.4f, 1.4f) - Projectile.velocity.X * 0.1f, Main.rand.NextFloat(-2.4f - Charge, -0.8f)), SpellArt.Earth[Main.rand.Next(1, 3)], 26, Main.rand.NextBool(3) ? 2 : 1) { Gravity = 0.2f });
            }
        }

        protected override void LetGo()
        {
            if (Mine)
            {
                float share = Charge * SeismicScepter.ChargeBonus(Charge);
                Spawn<SeismicSpires>(Projectile.Center, Vector2.Zero, share, Charge);

                if (Awakened)
                {
                    foreach (int side in new[] { -1, 1 })
                    {
                        Spawn<SeismicSpires>(Foot(Projectile.Center + new Vector2(side * (90f + 30f * Charge), 0f)), Vector2.Zero, share * SeismicScepter.AwakenedShare, Math.Max(1f, Charge - 1f));
                    }
                }
            }

            Projectile.timeLeft = 2;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // the floor swells: broken plates of it stand up over what goes under, light in the cracks
            float high = (8f + 7f * Charge) * MathHelper.Clamp(Age / 8f, 0f, 1f), half = 26f + 9f * Charge;
            Color light = LitAt(Projectile.Center, 0.3f);
            Vector2 foot = Projectile.Center;
            ArtCells.Begin();
            SpellArt.Cells(foot - new Vector2(0f, high / 2f), half, high / 2f + 5f, (dx, dy) =>
            {
                float up = high / 2f - dy;
                float u = dx / half;
                float mound = high * (float)Math.Pow(Math.Max(0f, 1f - u * u), 1.4f);
                float lie = (dx + up * 0.5f * Math.Sign(dx) + foot.X * 0.5f) / 17f;
                int plate = (int)Math.Floor(lie);
                float tilt = (lie - plate - 0.5f) * (Hash(plate + 5) - 0.5f) * 14f;
                float top = mound + ((Hash(plate) - 0.35f) * 7f + tilt) * (1f - Math.Abs(u)) + (float)Math.Sin(Age * 0.9f + plate) * 1.3f;

                if (up > top || up < -4f)
                {
                    return Color.Transparent;
                }

                if (Math.Abs(lie - plate - 0.5f) > 0.43f && up < top - 3f)
                {
                    return up < mound * 0.45f && Charge > 1.5f ? new Color(255, 190, 90) : SpellArt.Earth[3];
                }

                return up > top - 2.6f ? SpellArt.Earth[1] : up > top - 6f + 3f * Hash(plate + 2) || ((int)(dx * 0.5f) * 7 + (int)(up * 0.5f) * 13) % 23 == 0 ? SpellArt.Earth[2] : Loam;
            });
            ArtCells.End(light, new Color(36, 22, 24));

            if (Uses >= SeismicScepter.MostCharge)
            {
                ShotFx.Flare(foot - new Vector2(0f, high + 6f), new Color(255, 214, 130), 3 + Age / 5 % 2);
            }

            return false;
        }
    }
}
