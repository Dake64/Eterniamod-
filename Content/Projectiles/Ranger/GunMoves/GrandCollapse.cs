using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Ranger.GunMoves
{
    // THE GRAND COLLAPSE (D-077, 2026-12-24): the holes of the Singularity Barrage's wall, met in one. It draws in
    // whatever is light; then there is nothing left to draw, and it gives it all back.
    //
    // ai[1] how many fell into it.
    public class GrandCollapse : GunSpell
    {
        private const int Falls = SingularityBarrage.CallTicks;
        private const int Draws = 18;

        private static readonly Color[] Tones = { new Color(255, 244, 226), new Color(255, 178, 96), new Color(176, 96, 250), new Color(58, 26, 120) };
        private static readonly Color Void = new Color(8, 4, 18);

        protected override int Lasts => Falls + Draws + 26;

        protected override int Size => 20;

        protected override int MostFoes => 8;

        public override bool ShouldUpdatePosition() => false;

        private int Since => Age - Falls;

        private float Strong => State / SingularityBarrage.Cannons;

        private float Reach => SingularityBarrage.CollapseRadius * (0.6f + 0.4f * Strong);

        public override bool? CanDamage() => Since >= Draws && Since <= Draws + 3 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, Reach);

        protected override void Lives()
        {
            Lighting.AddLight(Projectile.Center, 0.5f, 0.3f, 0.7f);

            if (Since == 0)
            {
                SoundEngine.PlaySound(SoundID.Item117 with { Volume = 0.8f, Pitch = -0.5f }, Projectile.Center);
            }

            if (Since >= 0 && Since < Draws)
            {
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC npc = Main.npc[i];

                    if (npc.active && Light(npc) && Vector2.Distance(npc.Center, Projectile.Center) < Reach * 1.5f)
                    {
                        npc.velocity = Vector2.Lerp(npc.velocity, (Projectile.Center - npc.Center).SafeNormalize(Vector2.Zero) * 9f, 0.25f);
                        npc.netUpdate |= Since % 6 == 0;
                    }
                }

                if (!Main.dedServ)
                {
                    Vector2 from = Main.rand.NextVector2CircularEdge(Reach, Reach);
                    ParticleSystem.Spawn(new PixelParticle(Projectile.Center + from, -from / 14f, Main.rand.NextBool() ? Tones[1] : Tones[2], 14, 2));
                }
            }

            if (Since == Draws)
            {
                SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.9f, Pitch = -0.4f }, Projectile.Center);
                SoundEngine.PlaySound(SoundID.Item62 with { Volume = 0.5f, Pitch = -0.2f }, Projectile.Center);
                ParticleBursts.Ring(Projectile.Center, Tones[1], 12f, Reach * 1.25f, 24, 3);
                ParticleBursts.Sparks(Projectile.Center, Tones[1], 14 + (int)(14f * Strong), 10f, 28);
                ShotFx.Punch(Projectile.Center, 4f + 4f * Strong, 14);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Since < 0)
            {
                return false;
            }

            if (Since >= Draws)
            {
                SpellArt.Blast(Projectile.Center, Reach * 1.1f, (Since - Draws) / 26f, Projectile.identity * 5, Tones);
                return false;
            }

            // a black heart, and its disc turning faster and faster
            float t = Since / (float)Draws, radius = 16f + 20f * Strong * t;
            SpellArt.Fill(Projectile.Center, radius * 2.6f, radius * 1.5f, (dx, dy) =>
            {
                float r = (float)Math.Sqrt(dx * dx + dy * dy);

                if (r < radius * 0.8f)
                {
                    return r > radius * 0.68f ? Tones[0] : Void;
                }

                float y = dy * 3.4f + dx * 0.4f, d = (float)Math.Sqrt(dx * dx + y * y) / (radius * 2.4f);

                if (d > 1f || d < 0.36f)
                {
                    return Color.Transparent;
                }

                float run = (float)Math.Sin((float)Math.Atan2(y, dx) * 3f - d * 9f - Since * 0.7f);
                return Glow(run > 0.4f ? Tones[0] : run > -0.2f ? Tones[1] : Tones[2], (1f - d) * 1.5f);
            });
            return false;
        }
    }
}
