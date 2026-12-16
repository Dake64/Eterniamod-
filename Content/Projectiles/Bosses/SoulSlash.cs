using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Bosses
{
    // The energy crescent thrown by the Soulforged Sabre (Prototype-01's signature drop).
    //
    // Its own arc, authored pointing UP because the rotation below adds PiOver2. The colour is in
    // the sprite; GetAlpha keeps the low alpha (the additive glow) and the fade, but no longer
    // tints -- it used to borrow the Swordsman crescent and paint it blue. Violet since 2026-12-13
    // (D-065), the Sabre's core: it was the old machine's ice, and the Greatsaber threw the same arc
    // -- it throws its own now (SoulGreatSlash), which changes only the look. As it flies, sparks
    // of its colour peel off its two tips.
    public class SoulSlash : ModProjectile
    {
        public override string Texture =>
            "ETERNIA/Content/Projectiles/Warrior/Slashes/SoulSlash";

        // The arc's light and the sparks off its tips (a blade of its own overrides them).
        protected virtual Color Glow => new(200, 120, 255);
        protected virtual float Reach => 20f;

        // Afterimages of the swing behind it, drawn centred on the hitbox (ProjectileFx,
        // 2026-12-05): tModLoader's own drawing pinned the 52 px arc's corner to the 40 px hitbox's.
        public override void SetStaticDefaults()
        {
            ProjectileFx.KeepTrail(Type, 5);
        }

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 3;
            Projectile.timeLeft = 40;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.aiStyle = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override void AI()
        {
            if (Projectile.velocity != Vector2.Zero)
            {
                Projectile.rotation =
                    Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            }

            Projectile.velocity *= 0.97f;
            Projectile.alpha += 6;

            Lighting.AddLight(Projectile.Center, Glow.ToVector3() * 0.6f);

            // Sparks peel off the arc's two tips, falling behind it.
            if (!Main.dedServ && Projectile.timeLeft % 2 == 0 && Projectile.velocity != Vector2.Zero)
            {
                Vector2 along = Vector2.Normalize(Projectile.velocity);
                Vector2 side = new Vector2(-along.Y, along.X) * Reach * (Projectile.timeLeft % 4 == 0 ? 1f : -1f);
                ParticleSystem.Spawn(new SparkParticle(Projectile.Center + side - along * 6f, -along * 1.5f + side * 0.02f,
                    Glow * (1f - Projectile.alpha / 255f), 12));
            }
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return new Color(255, 255, 255, 80) * (1f - Projectile.alpha / 255f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(lightColor), 0.35f);
            return false;
        }
    }
}
