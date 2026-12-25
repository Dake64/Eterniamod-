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
    // WHAT WAS KEPT IN THE PHOTON BLASTER (D-077, 2026-12-25): a drop, a comet, a sun with rings. ai[0] its step, 1 to 3.
    public class BusterShot : EnergyMove
    {
        private int Level => Math.Clamp((int)Projectile.ai[0], 1, 3);

        private Color Tone => BusterCharge.Steps[Level];

        private float Radius => 5f + 4f * Level;

        protected override int Lasts => 80;

        protected override int Size => 14;

        protected override int MostFoes => Level == 1 ? 1 : Level == 2 ? 3 : 0;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = true;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            CircleHits(targetHitbox, Projectile.Center, Radius + 4f) || CircleHits(targetHitbox, Projectile.Center - Projectile.velocity * 0.5f, Radius + 4f);

        protected override void Lives()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            Lighting.AddLight(Projectile.Center, Tone.ToVector3() * (0.5f + 0.25f * Level));

            if (!Main.dedServ && Age % 2 == 0)
            {
                Vector2 back = -Projectile.velocity.SafeNormalize(Vector2.UnitX);
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + back * Radius + Main.rand.NextVector2Circular(Radius, Radius) * 0.7f, back * 1.6f, Tone, 14 + 4 * Level, Level > 1 ? 2 : 1));
            }
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ParticleBursts.Sparks(target.Center, Tone, 5 + 4 * Level, 4f + Level, 18);
            ParticleBursts.Ring(target.Center, Color.White, 5f, 16f + 10f * Level, 12, 2);

            if (MostFoes > 0 && StruckFoes >= MostFoes)
            {
                Projectile.Kill();
            }
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Flash(Projectile.Center, Tone, 1, 1 + Level, 10);
            ShotFx.Shards(Projectile.Center, Tone, 5 * Level, 3f + Level, 0.1f, 22);

            if (Level == 3)
            {
                SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.5f, Pitch = 0.4f }, Projectile.Center);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 along = Projectile.velocity.SafeNormalize(Vector2.UnitX), across = new Vector2(-along.Y, along.X);
            float r = Radius, reach = r * (2.4f + 0.5f * Level);
            Color tone = Tone, dark = Color.Lerp(tone, new Color(20, 24, 60), 0.62f);
            ShotFx.Halo(Projectile.Center, tone, Level, 0.45f);
            ArtCells.Begin();
            SpellArt.Cells(Projectile.Center - along * reach * 0.3f, reach, reach, (dx, dy) =>
            {
                Vector2 at = new Vector2(dx, dy) - along * reach * 0.3f;
                float s = Vector2.Dot(at, along), b = Vector2.Dot(at, across);
                float back = s < 0f ? -s / (reach - r) : 0f;
                float lick = 1f + 0.22f * back * (float)Math.Sin(b * 0.9f + Age * 1.1f) + 0.18f * back * (float)Math.Sin(s * 0.5f + Age * 1.7f);
                float d = s >= 0f ? (float)Math.Sqrt(s * s + b * b) / r : (float)Math.Sqrt(b * b / (r * r) / Math.Max(0.02f, (1f - back) * lick));

                if (d > 1f || back > 1f)
                {
                    return Color.Transparent;
                }

                return d < 0.46f && back < 0.45f ? Color.White : d < 0.8f ? tone : back > 0.55f ? dark : Color.Lerp(tone, Color.White, 0.35f);
            });

            // the last step wears rings
            if (Level == 3)
            {
                for (int i = 0; i < 2; i++)
                {
                    float at = Age * 0.3f + i * MathHelper.Pi, swing = (float)Math.Sin(at);
                    Vector2 middle = Projectile.Center - along * (4f + 9f * i);

                    for (float a = 0f; a < MathHelper.TwoPi; a += 0.12f)
                    {
                        Vector2 point = middle + across * (float)Math.Cos(a) * (r + 7f) + along * (float)Math.Sin(a) * (4f + 2f * swing);
                        ArtCells.Dot(point, (float)Math.Sin(a) > -0.3f ? Color.White : tone);
                    }
                }
            }

            ArtCells.End(Color.White, dark);
            return false;
        }
    }
}
