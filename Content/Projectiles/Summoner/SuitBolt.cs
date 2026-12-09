using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Buffs;
using Eternia.Content.Particles;
using Eternia.Content.Tech;

namespace Eternia.Content.Projectiles.Summoner
{
    // A shot of an ASSEMBLE suit's arm (D-054), by the suit in ai[0]: the Scout's blaster bolt bends a
    // little toward the nearest foe; the Repeater's minigun bullet is small and plain; the Omega's
    // shot pierces three foes and electrifies them. Its own sheet sits beside it (tools/gen_summons.ps1):
    // a round-headed dart, near-white, tinted with its suit's colour.
    public class SuitBolt : ModProjectile
    {
        private SuitKind Kind => (SuitKind)(int)Projectile.ai[0];

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileID.Sets.MinionShot[Type] = true;
            ProjectileFx.KeepTrail(Type, 5);
        }

        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 150;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.extraUpdates = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            // Shaped by its suit on its first tick, on every client (ai[0] travels with it).
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;

                if (Kind == SuitKind.Omega)
                {
                    Projectile.penetrate = 3;
                    Projectile.scale = 1.15f;
                }
                else if (Kind == SuitKind.Repeater)
                {
                    Projectile.scale = 0.8f;
                }
            }

            if (Kind == SuitKind.Scout)
            {
                Seek();
            }

            if (Projectile.velocity != Vector2.Zero)
            {
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            }

            Color color = AssembleRules.SuitColor(Kind);
            Lighting.AddLight(Projectile.Center, color.ToVector3() * 0.35f);
            ProjectileFx.Animate(Projectile, 6);
        }

        // The Scout's bolt bends gently toward the nearest foe ahead of it.
        private void Seek()
        {
            NPC best = null;
            float bestDistance = 360f * 360f;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.CanBeChasedBy())
                {
                    continue;
                }

                Vector2 toNpc = npc.Center - Projectile.Center;
                float distance = toNpc.LengthSquared();

                if (distance < bestDistance && Vector2.Dot(toNpc, Projectile.velocity) > 0f)
                {
                    bestDistance = distance;
                    best = npc;
                }
            }

            if (best != null)
            {
                float speed = Projectile.velocity.Length();
                Vector2 want = (best.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * speed;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, want, 0.06f).SafeNormalize(Vector2.UnitX) * speed;
            }
        }

        public override Color? GetAlpha(Color lightColor) => AssembleRules.SuitColor(Kind);

        public override bool PreDraw(ref Color lightColor)
        {
            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(lightColor), 0.4f, headFirst: true);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Kind == SuitKind.Omega)
            {
                target.AddBuff(ModContent.BuffType<Electrified>(), 120);
            }
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Sparks(Projectile.Center, AssembleRules.SuitColor(Kind), 3, 2.5f, 10);
        }
    }
}
