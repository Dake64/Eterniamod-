using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Mage
{
    // THE COMET (D-077, 2026-12-24): out of the circle in the sky and onto its mark. It breaks nothing of the
    // world. Its centre is the mark; ai[1]: how far the circle had grown, 0 to 1; its velocity, which way it leans.
    public class CataclysmComet : StaffSpell
    {
        private const int Fall = 16;
        private const int BlastTicks = 34;

        protected override int Lasts => Fall + BlastTicks;

        protected override int MostFoes => 10;

        private float Radius => CataclysmStaff.RadiusOf(State);

        private Vector2 From => CataclysmCircle.Sky + new Vector2(-70f * Math.Sign(Projectile.velocity.X), 0f);

        public override bool ShouldUpdatePosition() => false;

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item88 with { Volume = 0.8f, Pitch = -0.2f }, Projectile.Center);
        }

        protected override void Lives()
        {
            Color[] tones = SpellArt.Tones(Element);
            Lighting.AddLight(Projectile.Center, tones[1].ToVector3() * 1.2f);

            if (Age < Fall)
            {
                if (!Main.dedServ)
                {
                    Vector2 at = Projectile.Center + From * (1f - Age / (float)Fall);
                    ParticleSystem.Spawn(new PixelParticle(at + Main.rand.NextVector2Circular(16f, 16f), -From * 0.01f, tones[Main.rand.Next(0, 3)], 26, 2));
                }

                return;
            }

            if (Age == Fall)
            {
                SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.6f + 0.4f * State, Pitch = -0.4f * State }, Projectile.Center);
                SoundEngine.PlaySound(SoundID.Item62 with { Volume = 0.5f + 0.5f * State, Pitch = -0.2f }, Projectile.Center);
                ShotFx.Punch(Projectile.Center, 3f + 9f * State, 10 + (int)(12 * State));
                ParticleBursts.Ring(Projectile.Center, tones[0], 20f, Radius + 30f, 24, 2);
                ParticleBursts.Ring(Projectile.Center, tones[1], 10f, Radius * 1.4f + 30f, 34, 2);
                ShotFx.Shards(Projectile.Center, tones[1], 16 + (int)(24 * State), 6f + 6f * State, 0.14f, 46, true, 2);
            }
        }

        public override bool? CanDamage() => Age >= Fall && Age < Fall + 5 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, Radius);

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = target.Center.X < Projectile.Center.X ? -1 : 1;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Age < Fall)
            {
                float t = Age / (float)Fall;
                Comet(Projectile.Center + From * (1f - t * t), -From, 14f + 26f * State, 90f + 150f * State);
                return false;
            }

            SpellArt.Blast(Projectile.Center, Radius, (Age - Fall) / (float)BlastTicks, Projectile.identity, SpellArt.Tones(Element));
            return false;
        }

        // A burning head and the long torn tail of it.
        private void Comet(Vector2 head, Vector2 way, float radius, float tail)
        {
            Color[] tones = SpellArt.Tones(Element);
            Vector2 along = way.SafeNormalize(Vector2.UnitY);
            ArtCells.Begin();
            ArtCells.Strip(head - along * tail, along, tail + radius, radius * 1.15f, (s, b) =>
            {
                float x = s - tail;       // from the head's middle: behind it, less than nothing
                float side = Math.Abs(b) / radius;

                if (x > 0f)
                {
                    float away = (float)Math.Sqrt(x * x + b * b) / radius;
                    return away > 1f ? Color.Transparent : away < 0.45f ? tones[0] : away < 0.72f ? tones[1] : away < 0.92f ? tones[2] : tones[3];
                }

                float back = -x / tail;
                float tongue = 0.5f + 0.5f * (float)Math.Sin(b * 0.42f + 1.3f * (float)Math.Sin(x * 0.045f + Age * 0.9f));
                float edge = (float)Math.Sqrt(Math.Max(0f, 1f - back * (1.05f + 0.7f * tongue)));

                if (side > edge)
                {
                    return Color.Transparent;
                }

                float deep = side / Math.Max(0.05f, edge) * 0.75f + back * 0.7f;
                return deep < 0.4f ? tones[0] : deep < 0.7f ? tones[1] : deep < 1.02f ? tones[2] : tones[3];
            });
            ArtCells.End(Color.White, Color.Lerp(tones[3], Color.Black, 0.3f));
        }
    }
}
