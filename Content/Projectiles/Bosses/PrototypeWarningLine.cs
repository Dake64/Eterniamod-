using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Eternia.Content.Projectiles.Bosses
{
    // A warning, never a hit (D-070, 2026-12-18): a line of chevrons in the Prototype's colour along
    // the path of a blow still to come, pointing the way it will go and flickering brighter as it
    // comes -- Prototype-01's thrust, the column it will drop down in the Meteor Slam (with a bar
    // where it lands), the X of its Execution. Its sprite (tools/gen_bolts.ps1) is one chevron,
    // drawn pale and tinted, repeated every 16 px.
    // ai[0] = the angle, ai[1] = the length, ai[2] = its colour (PrototypeShotColors); how long it
    // warns travels as its knockback (it hurts nobody, and Terraria sends the knockback with it).
    public class PrototypeWarningLine : ModProjectile
    {
        private float Angle => Projectile.ai[0];
        private float Length => Projectile.ai[1];

        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.aiStyle = -1;
        }

        private int Total => System.Math.Max(2, (int)Projectile.knockBack);

        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.timeLeft = Total;
            }

            Projectile.localAI[0]++;
            Projectile.velocity = Vector2.Zero;
        }

        public override bool? CanDamage() => false;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D chevron = TextureAssets.Projectile[Type].Value;
            Vector2 start = Projectile.Center - Main.screenPosition;
            Vector2 dir = Angle.ToRotationVector2();
            Vector2 origin = chevron.Size() / 2f;
            float step = chevron.Width;

            float k = MathHelper.Clamp(Projectile.localAI[0] / Total, 0f, 1f);
            float flicker = ((int)Projectile.localAI[0] / 3) % 2 == 0 ? 1f : 0.6f;
            Color warn = PrototypeShotColors.Glow(Projectile, 0) * (0.25f + 0.55f * k) * flicker;

            // The chevrons march along the line as the blow comes (a few px a tick).
            float shift = (Projectile.localAI[0] * 1.5f) % step;

            for (float d = step / 2f + shift; d < Length; d += step)
            {
                Main.EntitySpriteDraw(chevron, start + dir * d, null, warn, Angle, origin, 1f, SpriteEffects.None);
            }

            // Straight down: a bar of chevrons lying flat where it will land, widening as it comes.
            if (System.Math.Abs(System.Math.Cos(Angle)) < 0.1f)
            {
                Vector2 end = start + dir * Length;
                int half = 2 + (int)(4 * k);

                for (int i = -half; i <= half; i++)
                {
                    Main.EntitySpriteDraw(chevron, end + new Vector2(i * step, -4f), null, warn, Angle, origin, 1f, SpriteEffects.None);
                }
            }

            return false;
        }
    }
}
