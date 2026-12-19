using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Bosses
{
    // The fissure of the Meteor Slam (D-070, 2026-12-18): where Prototype-01 as a Warrior lands, two
    // of these tear along the ground, one each way, a low wall of violet fire running over the
    // floor. It follows the ground up and down small steps, and stops at a wall or a drop it cannot
    // follow. Jump it.
    // ai[0] = which way it runs (-1 / 1), ai[2] = its colour (PrototypeShotColors). The server
    // spawns it at the landing; every client follows the same ground. Its sprite
    // (tools/gen_bolts.ps1) is the wall of fire in 4 frames, drawn pale and tinted.
    public class PrototypeGroundRupture : ModProjectile
    {
        private const int Life = 64;
        private const int FireHeight = 48;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
        }

        public override void SetDefaults()
        {
            Projectile.width = 28;
            Projectile.height = FireHeight;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Life;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.aiStyle = -1;
        }

        // The ground under x, looked for a step above and a few below where it runs now; -1 if none.
        private static float GroundNear(float x, float y)
        {
            int i = (int)(x / 16f);
            int from = (int)(y / 16f) - 3;

            for (int j = from; j < from + 8; j++)
            {
                if (j < 10 || j >= Main.maxTilesY - 10)
                {
                    continue;
                }

                Tile tile = Framing.GetTileSafely(i, j);

                if (WorldGen.SolidTile(i, j) || (tile.HasTile && Main.tileSolidTop[tile.TileType]))
                {
                    return j * 16f;
                }
            }

            return -1f;
        }

        public override void AI()
        {
            // It runs on its feet: the bottom of its box sits on the ground.
            float ground = Projectile.Bottom.Y;
            float next = GroundNear(Projectile.Center.X + Projectile.velocity.X, ground);

            // A wall or a drop it cannot follow: it gutters out.
            if (next < 0f && Projectile.timeLeft > 12)
            {
                Projectile.timeLeft = 12;
                Projectile.velocity *= 0.3f;
            }
            else if (next >= 0f)
            {
                Projectile.Bottom = new Vector2(Projectile.Bottom.X, next);
            }

            if (Projectile.timeLeft < 12)
            {
                Projectile.alpha = (int)MathHelper.Lerp(255f, 0f, Projectile.timeLeft / 12f);
            }

            // The tongues of fire flicker: a frame every 4 ticks.
            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }

            Lighting.AddLight(Projectile.Center, PrototypeShotColors.Light(Projectile));

            if (!Main.dedServ)
            {
                Dust dust = Dust.NewDustDirect(
                    Projectile.BottomLeft - new Vector2(0f, 8f), Projectile.width, 8,
                    PrototypeShotColors.Dust(Projectile), 0f, -Main.rand.NextFloat(2f, 5f), 100, default, 1.4f);
                dust.noGravity = true;

                if (Main.rand.NextBool(3))
                {
                    Dust stone = Dust.NewDustDirect(Projectile.BottomLeft - new Vector2(0f, 4f), Projectile.width, 4, DustID.Stone,
                        -Projectile.velocity.X * 0.2f, -Main.rand.NextFloat(1f, 4f));
                    stone.noGravity = false;
                }

                if (Main.rand.NextBool(2))
                {
                    ParticleSystem.Spawn(new PixelParticle(
                        Projectile.Bottom + new Vector2(Main.rand.NextFloat(-12f, 12f), -4f),
                        new Vector2(0f, -Main.rand.NextFloat(1.5f, 3.5f)),
                        PrototypeShotColors.Spark(Projectile), Main.rand.Next(16, 28)) { Drag = 0.95f });
                }
            }
        }

        // The fire standing on its feet, in the Prototype's colour, a little white-hot light over its
        // crack; the one running left is mirrored, so the two do not flicker as one.
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D fire = TextureAssets.Projectile[Type].Value;
            int frameHeight = fire.Height / Main.projFrames[Type];
            Rectangle src = new Rectangle(0, Projectile.frame * frameHeight, fire.Width, frameHeight);
            Vector2 foot = Projectile.Bottom - Main.screenPosition;
            Vector2 origin = new Vector2(fire.Width / 2f, frameHeight);
            float fade = 1f - Projectile.alpha / 255f;
            SpriteEffects fx = Projectile.ai[0] < 0f ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            Main.EntitySpriteDraw(fire, foot, src, PrototypeShotColors.Glow(Projectile, 0) * (0.9f * fade), 0f, origin, 1f, fx);

            Color heart = Color.White * (0.35f * fade);
            heart.A = 0;
            Main.EntitySpriteDraw(fire, foot, src, heart, 0f, origin, new Vector2(1f, 0.5f), fx);

            return false;
        }
    }
}
