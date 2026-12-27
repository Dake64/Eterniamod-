using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace Eternia.Content.Projectiles
{
    // Shared drawing for the projectiles that animate (2026-12-05, owner: "mejora todos los
    // proyectiles y dales mejor animacion"): the sheet's frames stacked top to bottom
    // (tools/gen_bolts.ps1), a trail of fading copies behind the flight, and the projectile on top.
    //
    //   SetStaticDefaults:  Main.projFrames[Type] = 4;  ProjectileFx.KeepTrail(Type, 6);
    //   AI:                 ProjectileFx.Animate(Projectile, 4);
    //   PreDraw:            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(Color.White), 0.4f);
    //                       return false;
    //
    // Visual only. Animate runs in AI on every client, like vanilla's frame counters; nothing here
    // is synced, and nothing here decides anything.
    public static class ProjectileFx
    {
        // Remembers the last few positions and turns, so the trail follows a curve (TrailingMode 2:
        // position, rotation and sprite direction -- tModLoader.xml, ProjectileID.Sets.TrailingMode).
        public static void KeepTrail(int type, int length)
        {
            ProjectileID.Sets.TrailCacheLength[type] = length;
            ProjectileID.Sets.TrailingMode[type] = 2;
        }

        // Steps through the sheet's frames, one every ticksPerFrame ticks, round and round.
        public static void Animate(Projectile projectile, int ticksPerFrame)
        {
            int frames = Main.projFrames[projectile.type];

            if (frames <= 1)
            {
                return;
            }

            if (++projectile.frameCounter >= ticksPerFrame)
            {
                projectile.frameCounter = 0;
                projectile.frame = (projectile.frame + 1) % frames;
            }
        }

        // The current frame's rectangle on the sheet.
        public static Rectangle Frame(Projectile projectile, Texture2D texture)
        {
            int frames = System.Math.Max(1, Main.projFrames[projectile.type]);
            int height = texture.Height / frames;
            int frame = projectile.frame % frames;

            return new Rectangle(0, height * frame, texture.Width, height);
        }

        // Fading copies along the remembered path, the oldest faintest and smallest, then the
        // projectile itself in its current frame. trail = the newest copy's opacity (0 = no trail);
        // trailColor tints the copies (the projectile's own colour when left out); grow scales the
        // drawing only, on top of projectile.scale (which other globals may already have changed).
        //
        // other: another drawing of it, of the same size (its own when left out).
        //
        // headFirst is for darts drawn pointing UP that are longer than their hitbox: the hitbox
        // sits on the head and the tail streams behind, as vanilla's own drawing placed them. Left
        // centred, the head ran up to 11 px past the hitbox and sank into walls before it burst.
        public static void Draw(Projectile projectile, Color color, float trail, Color? trailColor = null, float grow = 1f, bool headFirst = false, Texture2D other = null)
        {
            Texture2D texture = other ?? TextureAssets.Projectile[projectile.type].Value;
            Rectangle frame = Frame(projectile, texture);
            Vector2 origin = headFirst
                ? new Vector2(frame.Width / 2f, System.Math.Min(frame.Height / 2f, projectile.height / 2f))
                : frame.Size() / 2f;
            Vector2 lift = new Vector2(0f, projectile.gfxOffY);

            if (trail > 0f)
            {
                Color tint = trailColor ?? color;
                int length = projectile.oldPos.Length;

                for (int i = length - 1; i > 0; i--)
                {
                    if (projectile.oldPos[i] == Vector2.Zero)
                    {
                        continue;
                    }

                    float fade = (length - i) / (float)length;

                    Main.EntitySpriteDraw(
                        texture,
                        projectile.oldPos[i] + projectile.Size / 2f + lift - Main.screenPosition,
                        frame,
                        tint * (trail * fade),
                        projectile.oldRot[i],
                        origin,
                        projectile.scale * grow * (0.7f + 0.3f * fade),
                        SpriteEffects.None,
                        0);
                }
            }

            Main.EntitySpriteDraw(
                texture,
                projectile.Center + lift - Main.screenPosition,
                frame,
                color,
                projectile.rotation,
                origin,
                projectile.scale * grow,
                SpriteEffects.None,
                0);
        }
    }
}
