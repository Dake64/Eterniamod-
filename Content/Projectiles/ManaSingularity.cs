using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;

namespace Eternia.Content.Projectiles
{
    // THE BOUNDLESS ORB'S SINGULARITY: a slow knot of mana that drags what is near it inward for
    // a second and a half, then bursts for three times the spell's damage on everything in its
    // reach. It never strikes on contact -- the burst is the blow.
    //
    // The pull moves NPCs, which only the machine that simulates them may do: the server (or a
    // single-player world). The burst strikes from the owner's client, like the Guardian's
    // Retaliation (SimpleStrikeNPC travels to the server). Bosses are never dragged.
    public class ManaSingularity : ModProjectile
    {
        public const int LifeTicks = 90;
        public const float PullRadius = 192f;     // twelve tiles
        public const float BurstRadius = 144f;    // nine tiles
        public const float BurstMult = 3f;

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.timeLeft = LifeTicks;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
        }

        // Contact never strikes: the burst is the blow.
        public override bool? CanDamage() => false;

        // The warning (2026-12-05): it swells and breathes faster as it charges, and whitens over
        // its last third of a second -- smoothly, never a strobe (fast flashes are kept to big
        // moments, three a second at most). Visual only, the same on every screen.
        public override bool PreDraw(ref Color lightColor)
        {
            int age = LifeTicks - Projectile.timeLeft;
            float charge = age / (float)LifeTicks;
            float grow = 0.85f + 0.3f * charge + 0.06f * (float)System.Math.Sin(age * (0.2f + 0.4f * charge));
            float white = MathHelper.Clamp((20 - Projectile.timeLeft) / 20f, 0f, 1f) * 0.6f;

            ProjectileFx.Draw(Projectile, Color.Lerp(Projectile.GetAlpha(Color.White), Color.White, white), 0f, null, grow);
            return false;
        }

        public override void AI()
        {
            Projectile.velocity *= 0.97f;
            Projectile.rotation += 0.2f;

            Color color = InfinityOverflow.OverloadColor;
            Lighting.AddLight(Projectile.Center, color.ToVector3() * 0.6f);

            // The dust falls INWARD: the pull, seen.
            for (int i = 0; i < 2; i++)
            {
                Vector2 offset = Main.rand.NextVector2CircularEdge(PullRadius * 0.6f, PullRadius * 0.6f);
                Dust d = Dust.NewDustPerfect(Projectile.Center + offset, DustID.BlueTorch, -offset * 0.05f, 0, color, 1.1f);
                d.noGravity = true;
            }

            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || npc.friendly || npc.boss || npc.dontTakeDamage || npc.knockBackResist <= 0f)
                {
                    continue;
                }

                Vector2 toCore = Projectile.Center - npc.Center;
                float distance = toCore.Length();

                if (distance > PullRadius || distance < 8f)
                {
                    continue;
                }

                npc.velocity = Vector2.Lerp(npc.velocity, toCore.SafeNormalize(Vector2.Zero) * 6f, 0.08f * npc.knockBackResist);

                if (Projectile.timeLeft % 10 == 0)
                {
                    npc.netUpdate = true;
                }
            }
        }

        public override void OnKill(int timeLeft)
        {
            Color color = InfinityOverflow.OverloadColor;

            for (int i = 0; i < 40; i++)
            {
                Vector2 direction = (MathHelper.TwoPi * i / 40f).ToRotationVector2();
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.BlueTorch, direction * (BurstRadius / 16f), 0, color, 1.6f);
                d.noGravity = true;
            }

            Terraria.Audio.SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.7f, Pitch = -0.3f }, Projectile.Center);

            // Only the owner strikes (the strikes travel; two clients would strike twice).
            if (Projectile.owner != Main.myPlayer)
            {
                return;
            }

            int damage = System.Math.Max(1, (int)(Projectile.damage * BurstMult));

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || npc.friendly || npc.dontTakeDamage || npc.immortal || npc.life <= 0)
                {
                    continue;
                }

                if (Vector2.Distance(Projectile.Center, npc.Center) > BurstRadius + npc.width * 0.5f)
                {
                    continue;
                }

                int direction = System.Math.Sign(npc.Center.X - Projectile.Center.X);

                npc.SimpleStrikeNPC(damage, direction == 0 ? 1 : direction, false, Projectile.knockBack, DamageClass.Magic, true);
            }
        }
    }
}
