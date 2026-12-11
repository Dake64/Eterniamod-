using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Projectiles.Bosses
{
    // Prototype-01's claw marks (D-056, 2026-12-11). The Failed Vessel has no sword, only its
    // claws, so its rush rakes three violet gashes where Prototype-02 throws a sword arc
    // (PrototypeEnergySlash). Short-lived and fast; fades as it flies.
    //
    // Its sprite (tools/gen_slashes.ps1) is authored pointing UP because the rotation below adds
    // PiOver2. Colour is in the sprite; GetAlpha keeps the additive glow and the fade.
    public class PrototypeClawSlash : ModProjectile
    {
        public override string Texture =>
            "ETERNIA/Content/Projectiles/Warrior/Slashes/PrototypeClawSlash";

        // Afterimages of the swing behind it, drawn centred on the hitbox (ProjectileFx,
        // 2026-12-05): tModLoader's own drawing pinned the 60 px arc's corner to the 44 px hitbox's,
        // so the arc you dodged sat off the arc that hit.
        public override void SetStaticDefaults()
        {
            ProjectileFx.KeepTrail(Type, 5);
        }

        public override void SetDefaults()
        {
            Projectile.width = 44;
            Projectile.height = 44;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 45;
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

            // Decelerate into a fade so the slash reads as a swing, not a bullet.
            Projectile.velocity *= 0.96f;
            Projectile.alpha += 5;

            Lighting.AddLight(Projectile.Center, 0.55f, 0.25f, 0.9f);

            if (Main.rand.NextBool())
            {
                Dust d = Dust.NewDustPerfect(
                    Projectile.Center,
                    DustID.PurpleTorch,
                    Main.rand.NextVector2Circular(1.5f, 1.5f),
                    100,
                    default,
                    1.2f);

                d.noGravity = true;
            }
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return new Color(255, 255, 255, 90) * (1f - Projectile.alpha / 255f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(lightColor), 0.35f);
            return false;
        }
    }
}
