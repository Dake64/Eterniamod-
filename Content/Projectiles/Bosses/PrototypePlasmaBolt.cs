using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Bosses
{
    // The plasma shot. Fast, glowing, ignores tiles so an arena's terrain never eats it. Both
    // Prototypes fire it, each in its own colour (PrototypeShotColors, from ai[2]); damage is set
    // by the boss at spawn.
    public class PrototypePlasmaBolt : ModProjectile
    {
        // Four frames of a flickering tail (tools/gen_bolts.ps1) and a trail of fading copies
        // (ProjectileFx, 2026-12-05).
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileFx.KeepTrail(Type, 6);
        }

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.aiStyle = -1;
        }

        public override void AI()
        {
            if (Projectile.velocity != Vector2.Zero)
            {
                Projectile.rotation =
                    Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            }

            Lighting.AddLight(Projectile.Center, PrototypeShotColors.Light(Projectile));

            ProjectileFx.Animate(Projectile, 4);

            if (Main.rand.NextBool(2))
            {
                Dust d = Dust.NewDustPerfect(
                    Projectile.Center,
                    PrototypeShotColors.Dust(Projectile),
                    Projectile.velocity * -0.15f,
                    120,
                    default,
                    1.1f);

                d.noGravity = true;
            }
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return PrototypeShotColors.Glow(Projectile, 150);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(lightColor), 0.4f, headFirst: true);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Sparks(Projectile.Center, PrototypeShotColors.Spark(Projectile), 5, 3f, 14);

            for (int i = 0; i < 10; i++)
            {
                Dust d = Dust.NewDustDirect(
                    Projectile.position, Projectile.width, Projectile.height,
                    PrototypeShotColors.Dust(Projectile), 0f, 0f, 120, default, 1.2f);

                d.noGravity = true;
                d.velocity *= 1.8f;
            }
        }
    }
}
