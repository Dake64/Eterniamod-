using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Bosses
{
    // The column of fire a rune trap bursts into (D-070, 2026-12-18): it shoots up from the circle in
    // a few ticks, burns a moment, and narrows away. Only while it burns does it hurt.
    // ai[2] = its colour (PrototypeShotColors). Spawned by PrototypeRuneTrap's owner (the server).
    // Its sprite (tools/gen_bolts.ps1) is a stretch of the column, 4 frames of its edges licking,
    // drawn pale and tinted and stacked up the column (it repeats without a seam).
    public class PrototypeRunePillar : ModProjectile
    {
        public const int Height = 320;
        private const int Rise = 6;
        private const int Burns = 24;
        private const int Fade = 12;
        private const int Lifetime = Rise + Burns + Fade;
        private const float Wide = 1.75f;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
        }

        public override void SetDefaults()
        {
            Projectile.width = 52;
            Projectile.height = Height;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Lifetime;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.aiStyle = -1;
        }

        private int Timer => (int)Projectile.localAI[0];

        // How much of the column stands, from the ground up.
        private float Risen => MathHelper.Clamp((Timer + 1) / (float)Rise, 0f, 1f);

        public override void AI()
        {
            if (Timer == 0)
            {
                SoundEngine.PlaySound(SoundID.Item74 with { Pitch = -0.2f, Volume = 0.8f }, Projectile.Bottom);

                if (!Main.dedServ)
                {
                    ParticleBursts.Flash(Projectile.Bottom, Color.White, 1, 5, 12);
                    ParticleBursts.Sparks(Projectile.Bottom, PrototypeShotColors.Spark(Projectile), 14, 7f, 22);

                    if (Vector2.Distance(Main.LocalPlayer.Center, Projectile.Center) < 900f)
                    {
                        Main.instance.CameraModifiers.Add(new PunchCameraModifier(Projectile.Bottom, Vector2.UnitY, 4f, 6f, 10, 900f, "PrototypeRunePillar"));
                    }
                }
            }

            Projectile.localAI[0]++;
            Projectile.velocity = Vector2.Zero;
            ProjectileFx.Animate(Projectile, 3);

            for (float y = 0f; y < Height * Risen; y += 80f)
            {
                Lighting.AddLight(Projectile.Bottom - new Vector2(0f, y), PrototypeShotColors.Light(Projectile));
            }

            if (!Main.dedServ && Main.rand.NextBool())
            {
                Vector2 at = Projectile.Bottom - new Vector2(Main.rand.NextFloat(-20f, 20f), Main.rand.NextFloat(0f, Height * Risen));
                ParticleSystem.Spawn(new PixelParticle(at, new Vector2(0f, -Main.rand.NextFloat(2f, 5f)), PrototypeShotColors.Spark(Projectile), Main.rand.Next(14, 24)) { Drag = 0.95f });
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (Timer < 2 || Timer >= Rise + Burns)
            {
                return false;
            }

            int standing = (int)(Height * Risen);
            Rectangle hit = new Rectangle(projHitbox.X, projHitbox.Bottom - standing, projHitbox.Width, standing);
            return hit.Intersects(targetHitbox);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D fire = TextureAssets.Projectile[Type].Value;
            Rectangle src = ProjectileFx.Frame(Projectile, fire);
            Vector2 origin = new Vector2(src.Width / 2f, src.Height);
            Vector2 foot = Projectile.Bottom - Main.screenPosition;

            float fade = MathHelper.Clamp((Lifetime - Timer) / (float)Fade, 0f, 1f);
            Vector2 scale = new Vector2(Wide * fade, 1f);
            Color glow = PrototypeShotColors.Glow(Projectile, 0) * (0.85f * (0.4f + 0.6f * fade));
            Color heart = Color.White * (0.45f * fade);
            heart.A = 0;

            // Stacked up from the ground as far as it has risen.
            float standing = Height * Risen;

            for (float y = 0f; y < standing; y += src.Height)
            {
                int rows = (int)System.Math.Min(src.Height, standing - y);
                Rectangle part = new Rectangle(src.X, src.Y + src.Height - rows, src.Width, rows);
                Vector2 partOrigin = new Vector2(origin.X, rows);
                Vector2 at = foot - new Vector2(0f, y);
                Main.EntitySpriteDraw(fire, at, part, glow, 0f, partOrigin, scale, SpriteEffects.None);
                Main.EntitySpriteDraw(fire, at, part, heart, 0f, partOrigin, scale * new Vector2(0.5f, 1f), SpriteEffects.None);
            }

            return false;
        }
    }
}
