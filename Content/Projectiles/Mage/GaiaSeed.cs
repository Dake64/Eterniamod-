using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Progression;

namespace Eternia.Content.Projectiles.Mage
{
    // A SEED OF THE WORLD (D-077, 2026-12-24), out of the Heart of Gaia: it blooms on what it strikes. ai[1] = 1: a
    // leaf off the World Tree, that finds its own way to a foe.
    public class GaiaSeed : StaffSpell
    {
        protected override int Lasts => State > 0f ? 100 : 120;

        protected override int Size => 14;

        private bool Leaf => State > 0f;

        public override bool Steered => Leaf;

        protected override void Begins()
        {
            Projectile.penetrate = !Leaf && Element == ElementalAttunement.Wind ? 2 : 1;
            Projectile.tileCollide = !Leaf;
        }

        protected override void Lives()
        {
            Color[] tones = WorldTree.LeafTones(Element);
            Lighting.AddLight(Projectile.Center, tones[1].ToVector3() * 0.6f);

            if (Leaf && Age > 10 && Nearest(Projectile.Center, HeartOfGaia.LeafReach) is NPC foe)
            {
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, (foe.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 15f, 0.13f);
            }

            if (!Main.dedServ && Age % (Leaf ? 4 : 2) == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center - Projectile.velocity * 0.5f, Main.rand.NextVector2Circular(0.6f, 0.6f), tones[Main.rand.Next(0, 3)], 24));
            }
        }

        public override void OnKill(int timeLeft)
        {
            Color[] tones = WorldTree.LeafTones(Element);

            if (!Leaf)
            {
                SoundEngine.PlaySound(SoundID.Grass with { Volume = 0.7f }, Projectile.Center);
                ParticleBursts.Ring(Projectile.Center, tones[1], 6f, 34f, 16, 2);
            }

            // it blooms: petals, five round
            for (int i = 0; i < (Leaf ? 3 : 10) && !Main.dedServ; i++)
            {
                Vector2 out1 = (MathHelper.TwoPi * i / 5f + Projectile.rotation).ToRotationVector2() * (i < 5 ? 3.4f : 2f);
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center, out1, tones[i % 3], 30, 2) { Gravity = 0.05f });
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Color[] tones = WorldTree.LeafTones(Element);
            Vector2 way = Projectile.velocity.SafeNormalize(Vector2.UnitX);

            if (Leaf)
            {
                // a leaf that turns over as it flies
                float turn = Math.Abs((float)Math.Cos(Age * 0.22f + Projectile.identity)) * 0.8f + 0.2f;
                ArtCells.Begin();
                ArtCells.Strip(Projectile.Center - way * 9f, way, 18f, 7f, (s, b) =>
                {
                    float half = 6f * turn * (float)Math.Sin(MathHelper.Pi * Math.Pow(s / 18f, 0.8));
                    return Math.Abs(b) > half ? Color.Transparent : Math.Abs(b) < 0.9f && s > 2f ? tones[2] : b < 0f ? tones[0] : tones[1];
                });
                ArtCells.End(Color.White, tones[3]);
                return false;
            }

            // the seed: a bright kernel, two seed leaves open behind it, a root of light
            ArtCells.Begin();
            ArtCells.Strip(Projectile.Center - way * 30f, way, 42f, 13f, (s, b) =>
            {
                float x = s - 30f, a = Math.Abs(b);

                if (x * x / 100f + b * b / 42f < 1f && x > -8f)
                {
                    float light = -b * 0.12f + x * 0.03f;
                    return light > 0.35f ? Color.White : light > -0.1f ? tones[0] : light > -0.5f ? tones[1] : tones[2];
                }

                // the leaves
                float u = (-x - 4f) / 17f;

                if (u > 0f && u < 1f)
                {
                    float mid = 11f * (float)Math.Sin(u * 1.9f) * (0.8f + 0.2f * (float)Math.Sin(Age * 0.5f));
                    float half = 3.8f * (float)Math.Sin(MathHelper.Pi * u);

                    if (Math.Abs(a - mid) < half)
                    {
                        return Math.Abs(a - mid) < 0.9f ? tones[0] : a < mid ? tones[2] : tones[1];
                    }
                }

                return a < 1.2f && x < -6f && ((int)(s * 0.5f) + Age / 2) % 5 < 3 ? tones[1] : Color.Transparent;
            });
            ArtCells.End(Color.White, tones[3]);
            return false;
        }
    }
}
