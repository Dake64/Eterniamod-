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
    // THE CATACLYSM'S CIRCLE (D-077, 2026-12-24): it opens in the sky over the cursor while the staff is held, ring
    // by ring, and a mark on the ground says where the end will come and how wide. Let go and it lets
    // the comet through (CataclysmComet), as great as the circle grew; and the caster has to rest.
    //
    // Its centre is the mark; the circle stands over it.
    public class CataclysmCircle : HeldSpell
    {
        public static readonly Vector2 Sky = new Vector2(0f, -300f);

        protected override int Lasts => 60;

        protected override int Size => 20;

        protected override int AtLeast => 16;

        protected override bool Holds(Item item) => item.ModItem is CataclysmStaff;

        // Full, it waits: it costs no more.
        protected override bool Costs => Uses < CataclysmStaff.FullUses;

        private float Charge => MathHelper.Clamp(Uses * (Awakened ? CataclysmStaff.AwakenedHaste : 1f), 0f, CataclysmStaff.FullUses);

        public float Grown => Charge / CataclysmStaff.FullUses;

        public override bool? CanDamage() => false;

        protected override void Goes()
        {
            if (!Held)
            {
                Projectile.velocity *= 0f;
                return;
            }

            if (Mine)
            {
                // it is heavy: the greater it is, the slower it follows
                Vector2 to = Main.MouseWorld - Owner.MountedCenter;
                to = Owner.MountedCenter + (to.Length() > CataclysmStaff.Reach ? Vector2.Normalize(to) * CataclysmStaff.Reach : to);
                Vector2 step = (to - Projectile.Center) * 0.2f;
                float most = MathHelper.Lerp(26f, 9f, Grown);
                Projectile.velocity = step.Length() > most ? Vector2.Normalize(step) * most : step;
                Projectile.netUpdate |= Age % 6 == 0;
            }

            int ring = (int)(Grown * 3f + 0.001f);

            if (Projectile.localAI[1] < ring)
            {
                Projectile.localAI[1] = ring;
                SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.6f, Pitch = -0.4f + 0.25f * ring }, Projectile.Center);
                ParticleBursts.Ring(Projectile.Center + Sky, SpellArt.Tones(Element)[1], 40f, 90f + 30f * ring, 18, 2);
            }

            if (!Main.dedServ)
            {
                Color[] tones = SpellArt.Tones(Element);
                Lighting.AddLight(Projectile.Center + Sky, tones[1].ToVector3() * (0.5f + Grown));
                Vector2 from = Projectile.Center + Sky + Main.rand.NextVector2CircularEdge(170f, 60f);
                ParticleSystem.Spawn(new PixelParticle(from, (Projectile.Center + Sky - from) * 0.045f, tones[Main.rand.Next(0, 3)], 20, Main.rand.NextBool(3) ? 2 : 1));
            }
        }

        protected override void LetGo()
        {
            // the caster rests: as long as the cast was great
            int rest = Math.Max(2, (int)(CataclysmStaff.RestShare * Charge * Beat));
            Owner.itemTime = Owner.itemAnimation = rest;
            Projectile.timeLeft = 22;

            if (!Mine)
            {
                return;
            }

            float share = CataclysmStaff.ShareOf(Charge);
            Spawn<CataclysmComet>(Projectile.Center, new Vector2(Owner.direction, 0f), share, Grown);

            if (Awakened)
            {
                foreach (int side in new[] { -1, 1 })
                {
                    Spawn<CataclysmComet>(Projectile.Center + new Vector2(side * (70f + 90f * Grown), 0f), new Vector2(Owner.direction, 0f), share * CataclysmStaff.AwakenedShare, Grown * 0.5f);
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Color[] tones = SpellArt.Tones(Element);
            float grown = Grown, open = Held ? Math.Min(1f, Age / 12f) : Projectile.timeLeft / 22f;
            float wide = (54f + 108f * grown) * open, tall = wide * 0.34f, turn = Age * 0.02f;
            Vector2 sky = Projectile.Center + Sky;

            if (wide < 6f)
            {
                return false;
            }

            SpellArt.Fill(sky, wide + 4f, tall + 4f, (dx, dy) =>
            {
                float x = dx / wide, y = dy / tall;
                float away = (float)Math.Sqrt(x * x + y * y);

                if (away > 1f)
                {
                    return Color.Transparent;
                }

                float px = 1f / (wide * 0.5f), line = 1.5f * px + 0.012f;      // (a ring is a cell or two thick)
                float angle = (float)Math.Atan2(y, x);

                // the outer ring, and the runes that run between it and the next
                if (away > 1f - line * 1.6f)
                {
                    return tones[1];
                }

                if (away > 0.8f)
                {
                    float rune = (angle + turn) / MathHelper.TwoPi * 26f + 60f;
                    int k = (int)rune;
                    float u = rune - k, v = (away - 0.83f) / 0.14f;
                    bool ink = u > 0.18f && u < 0.82f && v > 0f && v < 1f && Hash(k * 17 + (int)(u * 4f) * 5 + (int)(v * 3f)) > 0.42f;
                    return away < 0.8f + line ? tones[1] : ink ? tones[0] : Veil(tones[3], 0.42f);
                }

                // the second: a star of so many points, that turns the other way
                float star = 0.74f * (float)Math.Cos(MathHelper.Pi / 5f * 2f) / (float)Math.Cos(((angle - turn * 1.6f + 20f * MathHelper.TwoPi) % (MathHelper.TwoPi / 5f)) - MathHelper.Pi / 5f);

                if (grown > 0.32f && (Math.Abs(away - 0.76f) < line * 0.7f || Math.Abs(away - star * 1.6f) < line))
                {
                    return tones[1];
                }

                // the third: the eye, opening
                float eye = 0.1f + 0.34f * grown;

                if (away < eye)
                {
                    float deep = away / eye;
                    return deep < 0.55f ? tones[0] : deep < 0.8f ? tones[1] : tones[2];
                }

                return grown > 0.65f && Math.Abs(away - 0.56f) < line * 0.7f ? tones[0] : Veil(tones[3], 0.3f);
            }, open);

            if (Held)
            {
                // the mark: how wide it will be
                float radius = CataclysmStaff.RadiusOf(grown);
                SpellArt.Fill(Projectile.Center, radius, radius, (dx, dy) =>
                {
                    float away = (float)Math.Sqrt(dx * dx + dy * dy);
                    float dash = ((float)Math.Atan2(dy, dx) / MathHelper.TwoPi + 1f) * (8f + radius * 0.1f) + Age * 0.02f;
                    return away <= radius && away > radius - 2.4f && dash - (float)Math.Floor(dash) < 0.55f || Math.Abs(dx) < 1.2f && Math.Abs(dy) < 8f || Math.Abs(dy) < 1.2f && Math.Abs(dx) < 8f ? tones[1] : Color.Transparent;
                }, 0.75f);
            }

            return false;
        }
    }
}
