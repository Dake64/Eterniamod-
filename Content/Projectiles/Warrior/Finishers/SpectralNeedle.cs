using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Warrior.Finishers
{    // The Exsanguinator's finisher (D-069): SPECTRAL NEEDLE. The needle's ghost is left in the foe it
    // reached (ai[1]: that NPC + 1, or 0 for none) and bursts there a moment later, drawing the blood
    // out at once. One hit, when it bursts.
    public class SpectralNeedle : HeldFinisher
    {
        private const int Burst = 44;
        private const float Radius = 52f;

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
                ShotFx.Shards(Projectile.Center, new Color(200, 30, 40), 8, 3.5f);
            }

            Lighting.AddLight(Projectile.Center, Tint.ToVector3() * 0.35f);
        }

        protected override void DrawStrike()
        {
            if (Age >= Burst)
            {
                return;
            }

            // the needle, stuck in, beating faster as the burst nears
            float beat = 0.5f + 0.5f * (float)Math.Sin(Age * (0.3f + Age * 0.02f));
            Vector2 dir = Aim.ToRotationVector2();
            Line(Projectile.Center - dir * 26f, Projectile.Center + dir * 4f, Tint, 0.6f + 0.4f * beat, 2);
            Line(Projectile.Center - dir * 26f, Projectile.Center - dir * 18f, Color.White, 1f, 3);
            ShotFx.Halo(Projectile.Center, Tint, 1, 0.3f + 0.3f * beat);
        }
    }
}