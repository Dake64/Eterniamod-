using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Warrior.Finishers
{    // The Nullsteel Reaver's finisher (D-069): VOID RIFT. The blade tears the air open where it lands;
    // the rift drinks in what stands near it, then snaps shut on it. One hit, when it closes.
    // Bosses and foes that shrug off knockback are not pulled.
    public class VoidRift : HeldFinisher
    {
        private const int Close = 24;
        private const float Pull = 150f, Tall = 120f;

        protected override int Life => Close + 10;

        private static readonly Color Void = new Color(150, 90, 235);

        protected override void Start()
        {
            SoundEngine.PlaySound(SoundID.Item104 with { Pitch = -0.4f, Volume = 0.55f }, Projectile.Center);
        }

        protected override void Behave()
        {
            if (!MovesNpcs || Age < 4 || Age >= Close)
            {
                return;
            }

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || npc.friendly || npc.boss || npc.knockBackResist <= 0f || npc.dontTakeDamage)
                {
                    continue;
                }

                Vector2 to = Projectile.Center - npc.Center;
                float distance = to.Length();

                if (distance > Pull || distance < 8f)
                {
                    continue;
                }

                npc.velocity = Vector2.Lerp(npc.velocity, to / distance * 5f * npc.knockBackResist, 0.18f);

                if (Age % 8 == 0)
                {
                    npc.netUpdate = true;
                }
            }
        }

        public override bool? CanDamage() => Age >= Close && Age <= Close + 3 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            targetHitbox.Intersects(new Rectangle((int)Projectile.Center.X - 32, (int)(Projectile.Center.Y - Tall / 2f), 64, (int)Tall));

        protected override void Effects()
        {
            if (Age < Close && Age % 2 == 0)
            {
                Vector2 from = Projectile.Center + Main.rand.NextVector2CircularEdge(Pull * 0.6f, Pull * 0.6f);
                ParticleSystem.Spawn(new PixelParticle(from, (Projectile.Center - from) / 14f, Void, 14));
            }

            if (Age == Close)
            {
                SoundEngine.PlaySound(SoundID.Item14 with { Pitch = 0.4f, Volume = 0.4f }, Projectile.Center);
                ParticleBursts.Flash(Projectile.Center, Void, 1, 3, 10);
                ShotFx.Punch(Projectile.Center, 2.5f, 8);
            }

            Lighting.AddLight(Projectile.Center, Void.ToVector3() * 0.5f);
        }

        protected override void DrawStrike()
        {
            float open = Age < Close ? Span(0, 6) : 1f - Span(Close, Close + 4);
            float fade = 1f - Span(Close + 4, Life);
            Vector2 top = Projectile.Center - new Vector2(0f, Tall / 2f * open), bottom = Projectile.Center + new Vector2(0f, Tall / 2f * open);
            Line(top, bottom, Void, Math.Max(open, fade), 4, 5f, Age / 3);
            Line(top, bottom, Color.White, Math.Max(open, fade), 1, 3f, Age / 3 + 5);
        }
    }
}