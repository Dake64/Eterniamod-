using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Warrior.Finishers
{    // The Chlorophyte Hemoblade's finisher (D-069): BLOOM. Where the leaf-blade lands it opens like a
    // flower, and five blood-veined petals fly off and hunt the nearest foes. ai[1] is the petal's
    // place in the flower (0-4). Each petal strikes once.
    public class LeafPetal : HeldFinisher
    {
        public const int Petals = 5;

        protected override int Life => 80;

        private static readonly Color Leaf = new Color(110, 210, 90), Vein = new Color(170, 25, 35);

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.penetrate = 1;
        }

        protected override void Start()
        {
            Projectile.velocity = (Aim + (Projectile.ai[1] - 2f) * 0.6f).ToRotationVector2() * 7f;

            if (Projectile.ai[1] == 0f)
            {
                SoundEngine.PlaySound(SoundID.Grass with { Pitch = 0.2f }, Projectile.Center);
                SoundEngine.PlaySound(SoundID.Item8 with { Pitch = 0.3f, Volume = 0.5f }, Projectile.Center);
            }
        }

        protected override void Behave()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();

            if (Age < 10)
            {
                Projectile.velocity *= 0.93f;
                return;
            }

            NPC target = null;
            float best = 480f * 480f;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                float d = Vector2.DistanceSquared(npc.Center, Projectile.Center);

                if (npc.CanBeChasedBy(Projectile) && d < best)
                {
                    best = d;
                    target = npc;
                }
            }

            if (target != null)
            {
                Vector2 want = Projectile.DirectionTo(target.Center) * 11f;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, want, 0.12f);
            }
        }

        public override bool? CanDamage() => Age >= 6 ? null : false;

        protected override void Effects()
        {
            if (Age % 3 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center, -Projectile.velocity * 0.1f, Leaf, 14));
            }

            Lighting.AddLight(Projectile.Center, Leaf.ToVector3() * 0.25f);
        }

        protected override void DrawStrike()
        {
            Vector2 dir = Projectile.rotation.ToRotationVector2() * 8f;
            Line(Projectile.Center - dir, Projectile.Center + dir, Leaf, 1f, 3);
            Line(Projectile.Center - dir, Projectile.Center + dir * 0.7f, Vein, 1f, 1);
        }
    }
}