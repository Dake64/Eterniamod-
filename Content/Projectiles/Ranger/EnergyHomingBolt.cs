using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger
{
    // Guided bolt: curves toward the nearest enemy. For ion/neutron/quantum guided weapons.
    public class EnergyHomingBolt : ModProjectile
    {
        private const float SightRange = 480f;
        private const float TurnRate = 0.09f;

        // Four frames of fins flicking (tools/gen_bolts.ps1) and a longer trail that shows the
        // curve it flies (ProjectileFx, 2026-12-05).
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileFx.KeepTrail(Type, 8);
        }

        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;
        }

        public override void AI()
        {
            NPC target = FindTarget();

            if (target != null)
            {
                Vector2 desired =
                    Vector2.Normalize(target.Center - Projectile.Center)
                    * Projectile.velocity.Length();

                Projectile.velocity =
                    Vector2.Lerp(Projectile.velocity, desired, TurnRate);
            }

            if (Projectile.velocity != Vector2.Zero)
            {
                Projectile.rotation =
                    Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            }

            FlightFx();

            EnergyBoltSignatures.AI(Projectile);

            ProjectileFx.Animate(Projectile, TicksPerFrame);
        }

        // D-065: every energy weapon fires its own subclass of one of the four energy bolts. The bolt
        // keeps the mechanics (its flight, its signature, its leap, its blast) and the subclass is the
        // look: FlightFx (the light and the motes it leaves), PreDraw, GetAlpha and OnKill. These are
        // the plain bolt's.
        protected virtual int TicksPerFrame => 4;

        protected virtual void FlightFx()
        {
            if (Main.rand.NextBool(2))
            {
                Dust d = Dust.NewDustDirect(
                    Projectile.position, Projectile.width, Projectile.height,
                    DustID.Electric, 0f, 0f, 100, default, 0.9f);
                d.noGravity = true;
            }

            Lighting.AddLight(Projectile.Center, 0.2f, 0.5f, 0.5f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(lightColor), 0.4f, headFirst: true);
            return false;
        }

        // Its signature (EnergySignatureRules), on the owner's client.
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) =>
            EnergyBoltSignatures.ModifyHit(Projectile, target, ref modifiers);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) =>
            EnergyBoltSignatures.OnHit(Projectile, target, hit, damageDone);

        // A spit of sparks where it ends (every client; nothing on a server).
        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Sparks(Projectile.Center, new Color(150, 240, 215), 5, 3f, 14);
        }

        private NPC FindTarget()
        {
            NPC nearest = null;
            float best = SightRange;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || npc.friendly ||
                    npc.dontTakeDamage || !npc.CanBeChasedBy(Projectile))
                {
                    continue;
                }

                float dist = Vector2.Distance(Projectile.Center, npc.Center);

                if (dist < best)
                {
                    best = dist;
                    nearest = npc;
                }
            }

            return nearest;
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return EnergyBoltSignatures.Tint(Projectile) ?? new Color(140, 235, 210, 160);
        }
    }
}
