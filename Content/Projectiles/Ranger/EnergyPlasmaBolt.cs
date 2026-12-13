using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger
{
    // Plasma bolt: detonates on impact, damaging everything nearby. For plasma/nova/fusion
    // weapons. Ranged so the temperature bonuses and Plasma Conductors global apply.
    public class EnergyPlasmaBolt : ModProjectile
    {
        protected const float BlastRadius = 96f;

        // The Antimatter Cannon's annihilation: its blast grows with the heat it was fired at, to
        // twice as wide at full heat (EnergySignatureRules). Every other plasma bolt: six tiles.
        protected float Radius => EnergyBoltSignatures.Of(Projectile) == Progression.EnergySignatureRules.Annihilation
            ? Progression.EnergySignatureRules.GrowWithHeat(BlastRadius, EnergyBoltSignatures.HeatOf(Projectile))
            : BlastRadius;

        // Four frames of a pulsing white heart (tools/gen_bolts.ps1) and a short trail of fading
        // copies (ProjectileFx, 2026-12-05).
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileFx.KeepTrail(Type, 5);
        }

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 240;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;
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

            ProjectileFx.Animate(Projectile, TicksPerFrame);
        }

        // D-065: every energy weapon fires its own subclass of one of the four energy bolts. The bolt
        // keeps the mechanics (its flight, its signature, its leap, its blast) and the subclass is the
        // look: FlightFx (the light and the motes it leaves), PreDraw, GetAlpha and OnKill. These are
        // the plain bolt's.
        protected virtual int TicksPerFrame => 4;

        protected virtual void FlightFx()
        {
            Lighting.AddLight(Projectile.Center, 0.4f, 0.5f, 0.2f);
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return EnergyBoltSignatures.Tint(Projectile) ?? new Color(255, 170, 90, 160);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(lightColor), 0.4f);
            return false;
        }

        // Its signature (EnergySignatureRules), on the owner's client.
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) =>
            EnergyBoltSignatures.ModifyHit(Projectile, target, ref modifiers);

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            EnergyBoltSignatures.OnHit(Projectile, target, hit, damageDone);

            if (Projectile.owner != Main.myPlayer)
            {
                return;
            }

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || npc.friendly ||
                    npc.dontTakeDamage || npc.whoAmI == target.whoAmI)
                {
                    continue;
                }

                if (Vector2.Distance(target.Center, npc.Center) > Radius)
                {
                    continue;
                }

                npc.SimpleStrikeNPC(
                    System.Math.Max(1, damageDone / 2),
                    0, false, 0f, DamageClass.Ranged);
            }
        }

        public override void OnKill(int timeLeft)
        {
            // It bursts: a flash of plasma light (every client; nothing on a server).
            ParticleBursts.Flash(Projectile.Center, new Color(255, 180, 100), 1, 3, 10);

            // An annihilation shows how far it reached.
            if (Radius > BlastRadius)
            {
                ParticleBursts.Ring(Projectile.Center, new Color(255, 140, 220), 6f, Radius, 20, 2);
            }

            for (int i = 0; i < 18; i++)
            {
                Dust d = Dust.NewDustDirect(
                    Projectile.position, Projectile.width, Projectile.height,
                    DustID.Torch, 0f, 0f, 100, default, 1.3f);

                d.noGravity = true;
                d.velocity *= 2.2f;
            }
        }
    }
}
