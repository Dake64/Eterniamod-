using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Warrior.Finishers
{
    // What the Exsanguinator INJECTS (D-069, D-077): SPECTRAL NEEDLE. The needle's ghost is left in the
    // foe it reached (ai[1]: that NPC + 1, or 0 for none) with the blood it was given (ai[2]: thirds of
    // a barrel). The foe swells with it and bursts a moment later. One hit, when it
    // bursts; the more blood, the wider.
    public class SpectralNeedle : HeldFinisher
    {
        private const int Burst = 44;

        private static readonly Color Red = new Color(224, 38, 58);

        private int Blood => (int)MathHelper.Clamp(Projectile.ai[2], 1f, 3f);
        private float Radius => 34f + 14f * Blood;

        protected override int Life => Burst + 10;

        private NPC Target
        {
            get
            {
                int i = (int)Projectile.ai[1] - 1;
                return i >= 0 && i < Main.maxNPCs && Main.npc[i].active && !Main.npc[i].dontTakeDamage ? Main.npc[i] : null;
            }
        }

        protected override void Start()
        {
            SoundEngine.PlaySound(SoundID.Item17 with { Pitch = 0.3f, Volume = 0.6f }, Projectile.Center);
        }

        protected override void Behave()
        {
            NPC target = Target;

            if (target != null && Age < Burst)
            {
                Projectile.Center = target.Center;
            }
        }

        public override bool? CanDamage() => Age >= Burst && Age <= Burst + 3 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, Radius);

        protected override void Effects()
        {
            if (Age == Burst)
            {
                SoundEngine.PlaySound(SoundID.Item74 with { Pitch = 0.3f, Volume = 0.45f }, Projectile.Center);
                ParticleBursts.Flash(Projectile.Center, Tint, 1, 3, 12);
                ParticleBursts.Ring(Projectile.Center, Tint, 8f, Radius, 16, 2);
                ParticleBursts.Ring(Projectile.Center, Red, 4f, Radius * 0.7f, 12, 2);
                ShotFx.Shards(Projectile.Center, Red, 10 + 12 * Blood, 3f + 0.8f * Blood, 0.16f, 34, glowing: false, size: 1);
                ParticleBursts.Sparks(Projectile.Center, Red, 6 * Blood, 4.5f, 20);
                ShotFx.Punch(Projectile.Center, 1.5f + Blood, 10);
            }

            // it swells: the blood climbs its body, quicker and quicker
            if (Age < Burst && Main.rand.NextFloat() < 0.25f + 0.75f * Span(0, Burst))
            {
                NPC target = Target;
                Vector2 size = target?.Size ?? new Vector2(24f);
                Vector2 at = Projectile.Center + new Vector2(Main.rand.NextFloat(-0.5f, 0.5f) * size.X, Main.rand.NextFloat(0f, 0.5f) * size.Y);
                ParticleSystem.Spawn(new PixelParticle(at, new Vector2(0f, -1.2f - Span(0, Burst)), Red, 16));
            }

            Lighting.AddLight(Projectile.Center, Tint.ToVector3() * 0.35f);
        }

        protected override void DrawStrike()
        {
            if (Age >= Burst)
            {
                return;
            }

            // the needle, stuck in, beating as the foe swells
            float beat = 0.5f + 0.5f * (float)Math.Sin(Age * 0.3f);     // under three a second
            Vector2 dir = Aim.ToRotationVector2();
            Line(Projectile.Center - dir * 26f, Projectile.Center + dir * 4f, Tint, 0.6f + 0.4f * beat, 2);
            Line(Projectile.Center - dir * 26f, Projectile.Center - dir * 18f, Color.White, 1f, 3);
            ShotFx.Halo(Projectile.Center, Tint, 1, 0.3f + 0.3f * beat);
            ShotFx.Halo(Projectile.Center, Red, 1 + Blood, (0.15f + 0.45f * beat) * Span(0, Burst));
        }
    }
}