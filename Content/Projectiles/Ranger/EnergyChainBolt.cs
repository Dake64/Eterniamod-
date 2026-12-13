using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger
{
    // Chain-lightning bolt: on hit it arcs to nearby enemies. For Tesla/Arc/Ion weapons.
    // ai[0] carries how many extra jumps are left; each jump strikes for reduced damage.
    public class EnergyChainBolt : ModProjectile
    {
        private const float JumpRange = 200f;

        // Four frames of arcs jumping off the dart (tools/gen_bolts.ps1) and a trail of fading
        // copies (ProjectileFx, 2026-12-05).
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileFx.KeepTrail(Type, 6);
        }

        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 240;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;
            Projectile.extraUpdates = 1;
        }

        public override void OnSpawn(Terraria.DataStructures.IEntitySource source)
        {
            // Default to two arcs if the weapon did not set a jump count.
            if (Projectile.ai[0] <= 0f)
            {
                Projectile.ai[0] = 2f;
            }
        }

        public override void AI()
        {
            if (Projectile.velocity != Vector2.Zero)
            {
                Projectile.rotation =
                    Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            }

            FlightFx();

            EnergyBoltSignatures.AI(Projectile);

            // Two updates a tick (extraUpdates): new arcs every three ticks.
            ProjectileFx.Animate(Projectile, TicksPerFrame);
        }

        // D-065: every energy weapon fires its own subclass of one of the four energy bolts. The bolt
        // keeps the mechanics (its flight, its signature, its leap, its blast) and the subclass is the
        // look: FlightFx (the light and the motes it leaves), PreDraw, GetAlpha and OnKill. These are
        // the plain bolt's.
        protected virtual int TicksPerFrame => 6;

        protected virtual void FlightFx()
        {
            if (Main.rand.NextBool())
            {
                Dust d = Dust.NewDustDirect(
                    Projectile.position, Projectile.width, Projectile.height,
                    DustID.Electric, 0f, 0f, 100, default, 1f);
                d.noGravity = true;
            }

            Lighting.AddLight(Projectile.Center, 0.2f, 0.4f, 0.6f);
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return EnergyBoltSignatures.Tint(Projectile) ?? new Color(150, 220, 255, 150);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(lightColor), 0.45f, headFirst: true);
            return false;
        }

        // Its signature (EnergySignatureRules), on the owner's client.
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) =>
            EnergyBoltSignatures.ModifyHit(Projectile, target, ref modifiers);

        // A spit of sparks where it ends (every client; nothing on a server).
        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Sparks(Projectile.Center, new Color(170, 230, 255), 6, 3.5f, 14);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            EnergyBoltSignatures.OnHit(Projectile, target, hit, damageDone);

            if (Projectile.owner != Main.myPlayer || Projectile.ai[0] <= 0f)
            {
                return;
            }

            NPC nearest = null;
            float best = JumpRange;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || npc.friendly ||
                    npc.dontTakeDamage || npc.whoAmI == target.whoAmI)
                {
                    continue;
                }

                float dist = Vector2.Distance(target.Center, npc.Center);

                if (dist < best)
                {
                    best = dist;
                    nearest = npc;
                }
            }

            if (nearest == null)
            {
                return;
            }

            Vector2 dir = Vector2.Normalize(nearest.Center - target.Center);

            int p = Projectile.NewProjectile(
                Projectile.GetSource_FromThis(),
                target.Center,
                dir * Projectile.velocity.Length(),
                Projectile.type,
                System.Math.Max(1, (int)(Projectile.damage * 0.75f)),
                Projectile.knockBack,
                Projectile.owner,
                0f,
                Projectile.ai[1],
                Projectile.ai[2]);

            Main.projectile[p].ai[0] = Projectile.ai[0] - 1f;
        }
    }
}
