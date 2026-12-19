using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Bosses
{
    // The Ranger form's MARKED SHOT (D-070, 2026-12-18): Prototype-01 draws fully, a line locks onto
    // where you stood (PrototypeWarningLine), and this crosses the screen down it -- very fast, through
    // everything and everyone, a long tail of light behind it. Two steps a tick (extraUpdates), so it
    // cannot skip over a player. ai[2] = its colour (PrototypeShotColors). The server spawns it. Its
    // sprite (tools/gen_bolts.ps1) is a heavy arrowhead of light with a spiral wound round its tail,
    // 4 frames (the spiral turns), drawn pale and tinted; it points UP and flies head first.
    public class PrototypePiercingShot : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileFx.KeepTrail(Type, 14);
        }

        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 120;
            Projectile.extraUpdates = 1;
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

            if (!Main.dedServ)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, PrototypeShotColors.Dust(Projectile), Projectile.velocity * -0.05f + Main.rand.NextVector2Circular(1.2f, 1.2f), 100, default, 1.2f);
                d.noGravity = true;
            }
        }

        public override Color? GetAlpha(Color lightColor) => PrototypeShotColors.Glow(Projectile, 120);

        public override bool PreDraw(ref Color lightColor)
        {
            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(lightColor), 0.7f, headFirst: true);

            Color heart = Color.White * 0.6f;
            heart.A = 0;
            ProjectileFx.Draw(Projectile, heart, 0f, headFirst: true);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Sparks(Projectile.Center, PrototypeShotColors.Spark(Projectile), 6, 4f, 16);
        }
    }
}
