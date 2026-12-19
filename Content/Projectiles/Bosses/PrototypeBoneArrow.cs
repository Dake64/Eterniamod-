using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Bosses
{
    // An arrow of the Ranger form (D-070, 2026-12-18): Prototype-01's volleys, its leaping fan, its
    // Hunter's Sweep and its rain. Straight, through the ground. ai[0] = 1 for the rain's arrows,
    // which fall from high above and so live longer; ai[2] = its colour (PrototypeShotColors). The
    // server spawns it. Its sprite (tools/gen_bolts.ps1) is an arrow of bone with a head of light and
    // three vanes, 4 frames (a glint runs down the head, the vanes flutter), drawn pale and tinted;
    // it points UP and flies head first.
    public class PrototypeBoneArrow : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileFx.KeepTrail(Type, 6);
        }

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 150;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.aiStyle = -1;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;

                if (Projectile.ai[0] == 1f)
                {
                    Projectile.timeLeft = 90;
                }
            }

            if (Projectile.velocity != Vector2.Zero)
            {
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            }

            ProjectileFx.Animate(Projectile, 4);
            Lighting.AddLight(Projectile.Center, PrototypeShotColors.Light(Projectile) * 0.6f);

            if (!Main.dedServ && Main.rand.NextBool(4))
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, PrototypeShotColors.Dust(Projectile), Projectile.velocity * -0.1f, 120, default, 0.9f);
                d.noGravity = true;
            }
        }

        public override Color? GetAlpha(Color lightColor) => PrototypeShotColors.Glow(Projectile, 160);

        // Over the violet, a white heart, so a stream of arrows reads against the sky.
        public override bool PreDraw(ref Color lightColor)
        {
            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(lightColor), 0.4f, headFirst: true);

            Color heart = Color.White * 0.4f;
            heart.A = 0;
            ProjectileFx.Draw(Projectile, heart, 0f, headFirst: true);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Sparks(Projectile.Center, PrototypeShotColors.Spark(Projectile), 3, 3f, 12);
        }
    }
}
