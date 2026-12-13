using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger
{
    // Shared bolt for the Energy Gunner's Hardmode energy arsenal. Ranged damage so the
    // temperature-zone bonuses and the Plasma Conductors global apply. Its tint (ai[0] as a
    // packed RGB hint isn't worth it here) stays a uniform energy cyan; weapons differ by
    // fire rate, damage and shoot speed. Its own pale dart (tools/gen_bolts.ps1), tinted by GetAlpha:
    // four frames of a flickering tail and a trail of fading copies (ProjectileFx, 2026-12-05).
    public class EnergyBolt : ModProjectile
    {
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
            Projectile.extraUpdates = 1; // snappy, laser-like travel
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

            // Two updates a tick (extraUpdates): a new frame every three ticks.
            ProjectileFx.Animate(Projectile, TicksPerFrame);
        }

        // D-065: every energy weapon fires its own subclass of one of the four energy bolts. The bolt
        // keeps the mechanics (its flight, its signature, its leap, its blast) and the subclass is the
        // look: FlightFx (the light and the motes it leaves), PreDraw, GetAlpha and OnKill. These are
        // the plain bolt's.
        protected virtual int TicksPerFrame => 6;

        protected virtual void FlightFx()
        {
            if (Main.rand.NextBool(2))
            {
                int d = Dust.NewDust(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Electric,
                    0f, 0f, 100, default, 0.9f);

                Main.dust[d].noGravity = true;
            }

            Lighting.AddLight(Projectile.Center, 0.2f, 0.5f, 0.6f);
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return EnergyBoltSignatures.Tint(Projectile) ?? new Color(120, 220, 255, 160);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(lightColor), 0.45f, headFirst: true);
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
            ParticleBursts.Sparks(Projectile.Center, new Color(120, 220, 255), 5, 3f, 14);
        }
    }
}
