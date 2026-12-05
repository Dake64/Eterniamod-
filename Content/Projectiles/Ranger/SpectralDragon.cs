using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger
{
    // Dragonbone Bow: a spectral dragon that flies straight ahead, tearing through anything in
    // a line. Ranged so the Archer's damage bonuses apply. Its own skull and spine
    // (tools/gen_bolts.ps1): four frames of the jaw working and the tail swaying, and a ghost's
    // trail of fading copies (ProjectileFx, 2026-12-05).
    //
    // It strikes every foe it meets ONCE (2026-10-02, the Archer pass): with a 10-tick cooldown
    // it struck anything wide again while crossing it -- twice on most bosses, the bow's 60%
    // counted twice.
    public class SpectralDragon : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileFx.KeepTrail(Type, 8);
        }

        public override void SetDefaults()
        {
            Projectile.width = 26;
            Projectile.height = 26;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 90;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            if (Projectile.velocity != Vector2.Zero)
            {
                Projectile.rotation =
                    Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            }

            int d = Dust.NewDust(
                Projectile.position, Projectile.width, Projectile.height,
                DustID.BlueTorch, 0f, 0f, 100, default, 1.3f);

            Main.dust[d].noGravity = true;

            Lighting.AddLight(Projectile.Center, 0.2f, 0.4f, 0.7f);

            ProjectileFx.Animate(Projectile, 5);
        }

        public override Color? GetAlpha(Color lightColor) =>
            new Color(120, 180, 255, 120);

        public override bool PreDraw(ref Color lightColor)
        {
            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(lightColor), 0.5f, headFirst: true);
            return false;
        }

        // The ghost comes apart into drifting motes (every client; nothing on a server).
        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Motes(Projectile.Center, new Color(150, 200, 255), 10, 14f, 36);
        }
    }
}
