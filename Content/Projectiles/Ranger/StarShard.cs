using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger
{
    // Celestial Horizon: a falling star from the Perfect-Shot star rain. Drops onto the target
    // and bursts. Ranged so the Archer's damage bonuses apply. Its own star (tools/gen_bolts.ps1):
    // four frames of a twinkle while it spins, and a trail of fading copies (ProjectileFx, 2026-12-05).
    public class StarShard : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileFx.KeepTrail(Type, 7);
        }

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
        }

        public override void AI()
        {
            Projectile.rotation += 0.3f;

            int d = Dust.NewDust(
                Projectile.position, Projectile.width, Projectile.height,
                DustID.GoldFlame, 0f, 0f, 100, default, 1.2f);

            Main.dust[d].noGravity = true;

            Lighting.AddLight(Projectile.Center, 0.6f, 0.5f, 0.2f);

            ProjectileFx.Animate(Projectile, 4);
        }

        public override Color? GetAlpha(Color lightColor) =>
            new Color(255, 220, 120, 120);

        public override bool PreDraw(ref Color lightColor)
        {
            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(lightColor), 0.45f);
            return false;
        }

        // It bursts where it lands (every client; nothing on a server).
        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Sparks(Projectile.Center, new Color(255, 220, 120), 7, 3.5f, 18);
            ParticleBursts.Flash(Projectile.Center, new Color(255, 230, 150), 1, 2, 8);
        }
    }
}
