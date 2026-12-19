using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Bosses
{
    // One cut of the Execution (D-070, 2026-12-18): Prototype-01 as a Warrior marks an X over you
    // (PrototypeWarningLine) and, when the warning ends, cuts it -- two of these, one per stroke,
    // a long violet rift with a white-hot heart that opens across the screen, hurts for a moment and
    // closes. The warning is long; standing off the lines is safe. Its sprite (tools/gen_bolts.ps1)
    // is a stretch of the tear, drawn pale and tinted, laid end to end along the cut.
    // ai[0] = the stroke's angle, ai[1] = half its length (it runs both ways from the mark),
    // ai[2] = its colour (PrototypeShotColors).
    public class PrototypeExecutionRift : ModProjectile
    {
        private const int Open = 3;
        private const int Hurts = 12;
        private const int Close = 12;
        private const int Lifetime = Open + Hurts + Close;
        private const float HitWidth = 40f;

        private float Angle => Projectile.ai[0];
        private float Half => Projectile.ai[1];
        private int Timer => (int)Projectile.localAI[0];

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Lifetime;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.aiStyle = -1;
        }

        private bool Live => Timer >= 1 && Timer < Open + Hurts;

        public override void AI()
        {
            Projectile.velocity = Vector2.Zero;
            Vector2 dir = Angle.ToRotationVector2();

            if (Timer == 0 && !Main.dedServ)
            {
                for (float d = -Half; d <= Half; d += 60f)
                {
                    ParticleBursts.Sparks(Projectile.Center + dir * d, PrototypeShotColors.Spark(Projectile), 3, 6f, 22);
                }

                ParticleBursts.Flash(Projectile.Center, Color.White, 2, 6, 14);
            }

            Projectile.localAI[0]++;

            if (Live)
            {
                for (float d = -Half; d <= Half; d += 120f)
                {
                    Lighting.AddLight(Projectile.Center + dir * d, PrototypeShotColors.Light(Projectile));
                }
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (!Live)
            {
                return false;
            }

            float point = 0f;
            Vector2 dir = Angle.ToRotationVector2();
            return Collision.CheckAABBvLineCollision(
                targetHitbox.TopLeft(), targetHitbox.Size(),
                Projectile.Center - dir * Half, Projectile.Center + dir * Half, HitWidth, ref point);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tear = TextureAssets.Projectile[Type].Value;
            Vector2 dir = Angle.ToRotationVector2();
            Vector2 centre = Projectile.Center - Main.screenPosition;
            Vector2 origin = tear.Size() / 2f;
            float step = tear.Width;

            // Opens fast, holds, then narrows to nothing; wide (2x) while it hurts.
            float open = MathHelper.Clamp((Timer + 1) / (float)Open, 0f, 1f);
            float close = MathHelper.Clamp((Lifetime - Timer) / (float)Close, 0f, 1f);
            float k = open * close;

            Color glow = PrototypeShotColors.Glow(Projectile, 0) * (0.6f + 0.3f * k);
            Color heart = Color.White * (0.5f * k);
            heart.A = 0;
            Vector2 scale = new Vector2(1f, 2f * k);

            for (float d = -Half; d < Half; d += step)
            {
                Vector2 at = centre + dir * (d + step / 2f);
                Main.EntitySpriteDraw(tear, at, null, glow, Angle, origin, scale, SpriteEffects.None);
                Main.EntitySpriteDraw(tear, at, null, heart, Angle, origin, scale * new Vector2(1f, 0.5f), SpriteEffects.None);
            }

            return false;
        }
    }
}
