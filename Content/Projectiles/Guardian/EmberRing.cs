using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Guardian;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Guardian
{
    // THE RING OF FIRE (the Ember Shield's slam, D-077): out of the ground and outward, tongues of flame
    // standing on its edge. ai[0] is how wide it gets, ai[1] how many blows fed it: each makes it wider,
    // taller and whiter. Each foe once, when the fire reaches them.
    public class EmberRing : ShieldEcho
    {
        private const int Spreads = 18;

        private static readonly Color White = new Color(255, 246, 204);
        private static readonly Color Yellow = new Color(255, 206, 80);
        private static readonly Color Orange = new Color(255, 126, 32);
        private static readonly Color Red = new Color(196, 48, 22);
        private static readonly Color Soot = new Color(66, 18, 22);

        protected override int Lasts => 34;

        private int Blows => (int)Projectile.ai[1];

        private float Out => 1f - (float)Math.Pow(1f - MathHelper.Clamp(Age / (float)Spreads, 0f, 1f), 2);

        private float Radius => 18f + (Projectile.ai[0] - 18f) * Out;

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.55f + 0.12f * Blows, Pitch = 0.1f - 0.15f * Blows }, Projectile.Center);
            SoundEngine.PlaySound(SoundID.DD2_BetsyFireballImpact with { Volume = 0.6f }, Projectile.Center);
            ShotFx.Punch(Projectile.Center, 3f + 2f * Blows, 12);

            if (!Main.dedServ)
            {
                ParticleBursts.Flash(Projectile.Center, Yellow, 2, 5 + Blows, 10);
                ShotFx.Shards(Projectile.Center, Orange, 16 + 6 * Blows, 6f + Blows, 0.25f, 40);
            }
        }

        protected override void Lives()
        {
            Lighting.AddLight(Projectile.Center, Orange.ToVector3());

            if (!Main.dedServ && Age < Spreads)
            {
                for (int i = 0; i < 3; i++)
                {
                    float a = -Main.rand.NextFloat(0.05f, MathHelper.Pi - 0.05f);
                    ParticleSystem.Spawn(new PixelParticle(Projectile.Center + a.ToRotationVector2() * Radius, a.ToRotationVector2() * 2f - new Vector2(0f, 1.4f), Main.rand.NextBool() ? Yellow : Orange, 22));
                }
            }
        }

        public override bool? CanDamage() => Age <= Spreads + 2;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, Radius);

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.HitDirectionOverride = target.Center.X < Projectile.Center.X ? -1 : 1;

        public override bool PreDraw(ref Color lightColor)
        {
            float fade = MathHelper.Clamp(Projectile.timeLeft / 14f, 0f, 1f);
            float r = Radius, tall = (20f + 7f * Blows) * (0.45f + 0.55f * fade), thick = 9f * fade + 3f;
            int age = Age, blows = Blows;
            ArtCells.Begin();

            // over the ground only: half a ring, its flames standing outward
            ArtCells.Band(Projectile.Center, Math.Max(2f, r - thick), r + tall, -MathHelper.Pi, 0f, (t, a) =>
            {
                float d = a * (thick + tall) - thick;             // from the ring's line: - inside, + in the flames
                float arc = t * MathHelper.Pi * r;                // along it, in pixels: a tongue is as wide at any size
                float tongue = 0.5f + 0.5f * (float)Math.Sin(arc * 0.21f + age * 0.35f);
                float lick = tongue * (0.65f + 0.35f * (float)Math.Sin(arc * 0.083f - age * 0.27f + 1.7f)) * tall * MathHelper.Clamp(4f * (float)Math.Sin(t * MathHelper.Pi), 0.25f, 1f);

                if (d > lick)
                {
                    return Color.Transparent;
                }

                float hot = d <= 0f ? 1f + d / thick : 1f - d / Math.Max(1f, lick);
                hot += 0.08f * blows;
                return hot > 0.86f ? White : hot > 0.6f ? Yellow : hot > 0.32f ? Orange : Red;
            });

            ArtCells.End(Color.White, Soot, fade);
            return false;
        }
    }
}
