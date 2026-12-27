using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Content;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Bosses
{
    // The crescent Prototype-01 throws off its greatsword as a Warrior (D-070, 2026-12-18): from
    // phase 2 every cut sends one at you, and in phase 3 the Whirlwind sheds them as it turns.
    // Slower than a bullet so it can be jumped or dashed through between its teeth of light; it
    // fades at the end of its flight.
    //
    // Its sprite (tools/gen_slashes.ps1, PrototypeCleaveWave) points UP because the rotation below
    // adds PiOver2; the colour is in the sprite. ai[2] = its colour (PrototypeShotColors), sent by the
    // boss like every Prototype shot: 02's Warrior throws the same crescent in its embers (D-097).
    public class PrototypeCleaveWave : ModProjectile
    {
        public override string Texture =>
            "ETERNIA/Content/Projectiles/Warrior/Slashes/PrototypeCleaveWave";

        private const int Life = 80;

        private static Asset<Texture2D> emberAsset;

        public override void SetStaticDefaults()
        {
            ProjectileFx.KeepTrail(Type, 6);
        }

        public override void SetDefaults()
        {
            Projectile.width = 48;
            Projectile.height = 48;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Life;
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

            // It leaves the blade slow and gathers speed: readable where it starts, a threat where it goes.
            if (Projectile.velocity.Length() < 13f)
            {
                Projectile.velocity *= 1.02f;
            }

            if (Projectile.timeLeft < 20)
            {
                Projectile.alpha = (int)MathHelper.Lerp(255f, 0f, Projectile.timeLeft / 20f);
            }

            Lighting.AddLight(Projectile.Center, PrototypeShotColors.Light(Projectile) * 0.8f);

            // Sparks peel off its two tips.
            if (!Main.dedServ && Main.rand.NextBool(3))
            {
                Vector2 side = Projectile.velocity.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2);
                Vector2 tip = Projectile.Center + side * (Main.rand.NextBool() ? 30f : -30f);
                ParticleSystem.Spawn(new PixelParticle(tip, -Projectile.velocity * 0.15f, PrototypeShotColors.Spark(Projectile), Main.rand.Next(14, 24)));
            }
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return new Color(255, 255, 255, 90) * (1f - Projectile.alpha / 255f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            bool ember = Projectile.ai[2] == PrototypeShotColors.Warrior;

            if (ember)
            {
                emberAsset ??= ModContent.Request<Texture2D>(Texture + "Ember", AssetRequestMode.ImmediateLoad);
            }

            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(lightColor), 0.4f, other: ember ? emberAsset.Value : null);
            return false;
        }
    }
}
