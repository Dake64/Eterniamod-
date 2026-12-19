using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Bosses
{
    // A star of the Mage's Starfall (D-070, 2026-12-18): Prototype-01 marks columns over your ground
    // (PrototypeWarningLine) and stars fall down them, timed to land as the warning ends. Straight
    // down, through the ground. ai[2] = its colour (PrototypeShotColors). The server spawns it.
    // Its sprite (tools/gen_bolts.ps1) is a four-pointed star with a tail, 4 frames twinkling, drawn
    // pale and tinted; it points UP and falls head first.
    public class PrototypeFallingStar : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileFx.KeepTrail(Type, 8);
        }

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 130;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.aiStyle = -1;
        }

        public override void AI()
        {
            if (Projectile.velocity != Vector2.Zero)
            {
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            }

            ProjectileFx.Animate(Projectile, 3);
            Lighting.AddLight(Projectile.Center, PrototypeShotColors.Light(Projectile));

            if (!Main.dedServ && Main.rand.NextBool(2))
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, PrototypeShotColors.Dust(Projectile), Projectile.velocity * -0.1f + Main.rand.NextVector2Circular(1f, 1f), 120, default, 1.1f);
                d.noGravity = true;
            }
        }

        public override Color? GetAlpha(Color lightColor) => PrototypeShotColors.Glow(Projectile, 150);

        // Over the violet, a white heart: the star must stand out from its own violet warning line.
        public override bool PreDraw(ref Color lightColor)
        {
            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(lightColor), 0.5f, headFirst: true);

            Color heart = Color.White * 0.5f;
            heart.A = 0;
            ProjectileFx.Draw(Projectile, heart, 0f, headFirst: true);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Sparks(Projectile.Center, PrototypeShotColors.Spark(Projectile), 5, 3f, 14);
        }
    }
}
