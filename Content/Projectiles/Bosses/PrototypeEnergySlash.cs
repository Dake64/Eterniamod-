using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Projectiles.Bosses
{
    // A thrown crescent from Prototype-02's great sword. Short-lived and fast -- it punctuates
    // its dash-slashes. Fades as it flies. (Prototype-01 has no sword since D-056: its rush throws
    // PrototypeClawSlash instead.)
    //
    // Its own arc, gold like the Vessel Repaired's core (D-057; ice-blue until 2026-12-11).
    // Authored pointing UP because the rotation below adds PiOver2. Colour is in the sprite;
    // GetAlpha keeps the additive glow and the fade.
    public class PrototypeEnergySlash : ModProjectile
    {
        public override string Texture =>
            "ETERNIA/Content/Projectiles/Warrior/Slashes/PrototypeEnergySlash";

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

            Lighting.AddLight(Projectile.Center, 0.9f, 0.7f, 0.25f);

            if (Main.rand.NextBool())
            {
                Dust d = Dust.NewDustPerfect(
                    Projectile.Center,
                    DustID.GoldFlame,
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
