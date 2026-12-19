using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Bosses
{
    // A trap of runes (D-070, 2026-12-18): Prototype-01 as a Mage strikes the air with its staff and
    // these open on the ground -- a circle of runes lying flat, filling with light as its fuse burns,
    // flickering faster at the end -- then burst into a column of fire (PrototypeRunePillar). The
    // circle itself hurts nobody: it is the warning. Step off it.
    // ai[0] = its fuse in ticks, ai[2] = its colour (PrototypeShotColors). Its damage is the pillar's.
    // The server spawns it; the one who owns it (the server) raises the pillar. Its sprite
    // (tools/gen_bolts.ps1) is the circle seen from above, 4 frames of its glyphs turning, drawn pale
    // and tinted, squashed flat onto the ground.
    public class PrototypeRuneTrap : ModProjectile
    {
        private const float Flat = 0.4f;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
        }

        public override void SetDefaults()
        {
            Projectile.width = 96;
            Projectile.height = 16;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.aiStyle = -1;
        }

        private int Fuse => System.Math.Max(2, (int)Projectile.ai[0]);
        private int Timer => (int)Projectile.localAI[0];

        public override bool? CanDamage() => false;

        public override void AI()
        {
            if (Timer == 0)
            {
                Projectile.timeLeft = Fuse + 2;
                SoundEngine.PlaySound(SoundID.Item8 with { Pitch = 0.2f, Volume = 0.6f }, Projectile.Center);
            }

            Projectile.localAI[0]++;
            Projectile.velocity = Vector2.Zero;
            ProjectileFx.Animate(Projectile, Timer > Fuse - 12 ? 2 : 5);

            float k = MathHelper.Clamp(Timer / (float)Fuse, 0f, 1f);
            Lighting.AddLight(Projectile.Center, PrototypeShotColors.Light(Projectile) * (0.3f + 0.7f * k));

            // Motes rise off it as it fills.
            if (!Main.dedServ && Main.rand.NextFloat() < 0.2f + 0.6f * k)
            {
                Vector2 at = Projectile.Center + new Vector2(Main.rand.NextFloat(-40f, 40f), Main.rand.NextFloat(-4f, 4f));
                ParticleSystem.Spawn(new PixelParticle(at, new Vector2(0f, -Main.rand.NextFloat(1f, 2.5f + 2f * k)), PrototypeShotColors.Spark(Projectile), Main.rand.Next(14, 26)) { Drag = 0.96f });
            }

            if (Timer >= Fuse)
            {
                // The owner (the server) raises the column; everyone sees it through the spawn.
                if (Projectile.owner == Main.myPlayer)
                {
                    Projectile.NewProjectile(
                        Projectile.GetSource_FromThis(), Projectile.Center + new Vector2(0f, 2f - PrototypeRunePillar.Height / 2f), Vector2.Zero,
                        ModContent.ProjectileType<PrototypeRunePillar>(),
                        Projectile.damage, 0f, Main.myPlayer, 0f, 0f, Projectile.ai[2]);
                }

                Projectile.Kill();
            }
        }

        // The circle lies flat on the ground, opening from small, brighter as its fuse burns, its
        // light filling it from the middle out; in its last moments it flickers.
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D circle = TextureAssets.Projectile[Type].Value;
            Rectangle src = ProjectileFx.Frame(Projectile, circle);
            Vector2 origin = src.Size() / 2f;
            Vector2 at = Projectile.Center - Main.screenPosition;

            float k = MathHelper.Clamp(Timer / (float)Fuse, 0f, 1f);
            float open = MathHelper.Clamp(Timer / 10f, 0f, 1f);
            float size = 2f * (0.5f + 0.5f * open);
            float flicker = Timer > Fuse - 12 && (Timer / 2) % 2 == 0 ? 1.4f : 1f;

            Main.EntitySpriteDraw(circle, at, src, PrototypeShotColors.Glow(Projectile, 0) * ((0.45f + 0.45f * k) * flicker), 0f, origin, new Vector2(size, size * Flat), SpriteEffects.None);

            Color fill = Color.White * (0.5f * k * flicker);
            fill.A = 0;
            Main.EntitySpriteDraw(circle, at, src, fill, 0f, origin, new Vector2(size * k, size * k * Flat), SpriteEffects.None);

            return false;
        }
    }
}
