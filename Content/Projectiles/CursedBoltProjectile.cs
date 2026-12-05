using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Players;

namespace Eternia.Content.Projectiles
{
    public class CursedBoltProjectile : ModProjectile
    {
        // Four frames of a flickering cursed flame (tools/gen_bolts.ps1) and a trail of fading
        // copies (ProjectileFx, 2026-12-05).
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileFx.KeepTrail(Type, 6);
        }

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;

            Projectile.friendly = true;

            Projectile.DamageType =
                DamageClass.Magic;

            Projectile.penetrate = 1;

            Projectile.timeLeft = 300;

            Projectile.ignoreWater = true;
        }

        public override void AI()
        {
            // The sprite points up on its sheet (tools/gen_bolts.ps1); turn it along the flight.
            Projectile.rotation =
                Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            ProjectileFx.Animate(Projectile, 4);
            Lighting.AddLight(Projectile.Center, 0.4f, 0.15f, 0.55f);

            Dust.NewDust(
                Projectile.position,
                Projectile.width,
                Projectile.height,
                DustID.Shadowflame
            );
        }

        // A curse burns by itself, even in a cave.
        public override bool PreDraw(ref Color lightColor)
        {
            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(Color.White), 0.4f, headFirst: true);
            return false;
        }

        // Cursed embers where it ends (every client; nothing on a server).
        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Sparks(Projectile.Center, new Color(180, 255, 140), 6, 3f, 18);
        }

        public override void OnHitNPC(
            NPC target,
            NPC.HitInfo hit,
            int damageDone)
        {
            Player player =
                Main.player[Projectile.owner];

            var cursed =
                player.GetModPlayer<CursedMagePlayer>();

            if (!cursed.IsActiveCursedMage())
            {
                return;
            }

            cursed.GainEnergy(2);

            target.AddBuff(
                BuffID.ShadowFlame,
                120);
        }
    }
}
