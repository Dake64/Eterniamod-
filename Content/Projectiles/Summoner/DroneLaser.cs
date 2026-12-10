using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Tech;

namespace Eternia.Content.Projectiles.Summoner
{
    // The bolt a drone fires. Summon damage, and a minion's shot (MinionShot, 2026-12-10): a vanilla
    // whip's tag counts on it, as on the suit's shots and the missiles. Its own slim dart sprite sits beside this file (tools/gen_summons.ps1),
    // drawn pointing up and near-white: the rotation below and GetAlpha do the rest. Four frames
    // of a flickering core and a short trail of fading copies (ProjectileFx, 2026-12-05).
    public class DroneLaser : ModProjectile
    {
        // Set by the firing drone (see DroneMinion.ConfigureShot): the debuff this bolt inflicts.
        public int DebuffType = -1;
        public int DebuffTime = 120;

        // Set by the firing drone too: the chance this bolt knocks a piece of scrap off what it hits
        // (AssembleRules.DronePieceChance). Only the owner's copy reads it (TechSummonerPlayer).
        public float PieceChance = AssembleRules.PieceChance;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileFx.KeepTrail(Type, 5);
            ProjectileID.Sets.MinionShot[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.extraUpdates = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            if (Projectile.velocity != Vector2.Zero)
            {
                Projectile.rotation =
                    Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            }

            if (Main.rand.NextBool(2))
            {
                Dust d = Dust.NewDustDirect(
                    Projectile.position, Projectile.width, Projectile.height,
                    DustID.Electric, 0f, 0f, 100, default, 0.9f);

                d.noGravity = true;
            }

            Lighting.AddLight(Projectile.Center, 0.2f, 0.5f, 0.6f);

            // extraUpdates = 1 runs this twice a tick: 6 updates is about 3 ticks a frame.
            ProjectileFx.Animate(Projectile, 6);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(lightColor), 0.4f, headFirst: true);
            return false;
        }

        // A few sparks where it hits or fizzles (every client; nothing on a server).
        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Sparks(Projectile.Center, new Color(140, 230, 255), 4, 2.5f, 12);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (DebuffType >= 0)
            {
                target.AddBuff(DebuffType, DebuffTime);
            }
        }

        public override Color? GetAlpha(Color lightColor) =>
            new Color(140, 230, 255, 160);
    }
}
