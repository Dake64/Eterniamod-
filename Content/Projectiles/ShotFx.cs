using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.CameraModifiers;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles
{
    // THE LOOK OF A WEAPON'S OWN SHOT (D-065, 2026-12-13; the owner: "quiero q cada proyectil se
    // sienta unico como en calamity, que se sienta fantaseoso y asi, y que las armas no ocupen el
    // mismo proyectil"). Every weapon fires a projectile of its own -- its own sprite, its own flight,
    // its own trail, its own burst -- and these are the pieces those shots are drawn with. Like the
    // particles (CoreParticles), everything lands on the art-pixel grid (2x2 screen pixels): a trail
    // is a ribbon of art pixels, never a smooth smear.
    //
    //   Ribbon   a band of light along the remembered path (oldPos): widest and brightest at the
    //            head, thinning and fading to the tail; straight, waving (a helix is two waves half a
    //            turn apart) or jagged (lightning)
    //   Halo     the soft Glow sprite behind a shot
    //   Flare    a four-pointed glint of art pixels (FlareParticle uses it too)
    //   Arc      a jagged line of light from one point to another (ArcParticle uses it too)
    //   Muzzle   the flash where a shot leaves the gun, on its first update
    //   Cone, Shards, Punch   pieces of a burst: sparks thrown one way, glowing bits that fall, a
    //            small kick of the camera for the heavy ones
    //
    // In a projectile's PreDraw the batch blends premultiplied alpha, so a colour with no alpha ADDS
    // its light (Light); the overloads without a SpriteBatch are for there. A ribbon is first gathered
    // into art-pixel cells, each lit once at its brightest, so a wide ribbon does not pile its own
    // light up into white. Visual only and local: nothing here decides, syncs or runs on a server.
    public static class ShotFx
    {
        private const int ArtPixel = Particle.ArtPixel;

        // The cells a ribbon, a flare or an arc lights: art-pixel column and row on the screen, and
        // how far down its length the cell is (0 = the head). Reused, so drawing makes no garbage
        // (the game draws on one thread).
        private static readonly Dictionary<long, float> cells = new();

        public static Color Light(Color color, float brightness = 1f)
        {
            Color c = color * brightness;
            c.A = 0;
            return c;
        }

        // A shot's age in updates (localAI[0]), counted once an update; returns the age before this one.
        public static int Tick(Projectile projectile) => (int)projectile.localAI[0]++;

        // --- Ribbons ---------------------------------------------------------------------------

        // width: art pixels at the head. maxLength: screen pixels of path, at most. wave: sideways
        // swing in pixels (0 = straight), one swing every waveLength pixels, shifted by phase radians
        // and rolling back along the ribbon with time; jag: lightning, a sideways jump of up to this
        // many pixels every ten, re-rolled every three ticks; offset: a line that many pixels to one
        // side (two make a wake). Waves, jags and offsets open out from the head, so the ribbon always
        // leaves from the shot itself. light = false paints it instead (a dark ribbon: the antimatter's).
        public static void Ribbon(Projectile projectile, Color head, Color tail, int width, float opacity = 1f,
            float maxLength = 160f, float wave = 0f, float waveLength = 24f, float phase = 0f, float jag = 0f,
            float offset = 0f, bool light = true)
        {
            if (Main.dedServ)
            {
                return;
            }

            float total = PathLength(projectile, maxLength);

            if (total < ArtPixel)
            {
                return;
            }

            cells.Clear();

            Vector2 screen = Main.screenPosition;
            float time = Main.GlobalTimeWrappedHourly * 12f;
            int seed = (int)(Main.GameUpdateCount / 3) * 7919 + projectile.identity * 31;
            Vector2 a = projectile.Center;
            float walked = 0f;

            for (int i = 0; i < projectile.oldPos.Length && walked < total; i++)
            {
                if (projectile.oldPos[i] == Vector2.Zero)
                {
                    break;
                }

                Vector2 b = projectile.oldPos[i] + projectile.Size / 2f;
                Vector2 step = b - a;
                float length = step.Length();

                if (length < 0.01f)
                {
                    continue;
                }

                Vector2 along = step / length;
                Vector2 side = new Vector2(-along.Y, along.X);

                for (float s = 0f; s < length && walked < total; s += ArtPixel, walked += ArtPixel)
                {
                    float t = walked / total;
                    float open = Math.Min(1f, walked / 16f);
                    float sway = offset * open;

                    if (wave != 0f)
                    {
                        sway += wave * open * (float)Math.Sin(walked / waveLength * MathHelper.TwoPi + phase - time);
                    }

                    if (jag != 0f)
                    {
                        sway += jag * open * Jag(seed, walked / 10f);
                    }

                    int w = Math.Max(1, (int)Math.Round(width * (1f - 0.8f * t)));
                    Stamp(a + along * s + side * sway, screen, w, t);
                }

                a = b;
            }

            Flush(Main.spriteBatch, light ? Light(head) : head, light ? Light(tail) : tail, opacity, true);
        }

        private static float PathLength(Projectile projectile, float maxLength)
        {
            float total = 0f;
            Vector2 a = projectile.Center;

            for (int i = 0; i < projectile.oldPos.Length && total < maxLength; i++)
            {
                if (projectile.oldPos[i] == Vector2.Zero)
                {
                    break;
                }

                Vector2 b = projectile.oldPos[i] + projectile.Size / 2f;
                total += Vector2.Distance(a, b);
                a = b;
            }

            return Math.Min(total, maxLength);
        }

        // --- The sprite, halo, flare, arc ---------------------------------------------------------------

        // The shot's current frame at its centre plus offset, in a colour, at a scale (headFirst: as
        // ProjectileFx.Draw). For ghosts and echoes of a shot beside the shot itself.
        public static void Sprite(Projectile projectile, Color color, Vector2 offset, float scale = 1f, bool headFirst = false)
        {
            Texture2D texture = TextureAssets.Projectile[projectile.type].Value;
            Rectangle frame = ProjectileFx.Frame(projectile, texture);
            Vector2 origin = headFirst
                ? new Vector2(frame.Width / 2f, Math.Min(frame.Height / 2f, projectile.height / 2f))
                : frame.Size() / 2f;

            Main.EntitySpriteDraw(texture, projectile.Center + offset - Main.screenPosition, frame, color,
                projectile.rotation, origin, projectile.scale * scale, SpriteEffects.None, 0);
        }

        // The Glow sprite behind a shot, at a whole scale (1 = 24 px across).
        public static void Halo(Vector2 world, Color color, int scale = 1, float opacity = 0.5f)
        {
            Texture2D glow = ParticleSystem.GlowTexture?.Value;

            if (Main.dedServ || glow == null)
            {
                return;
            }

            Main.spriteBatch.Draw(glow, Particle.Snap(world - Main.screenPosition), null, Light(color, opacity), 0f,
                glow.Size() / 2f, Math.Max(1, scale), SpriteEffects.None, 0f);
        }

        // A four-pointed glint: arms of art pixels, brightest at the heart; diagonal turns it 45 degrees.
        public static void Flare(Vector2 world, Color color, int arm, float opacity = 1f, bool diagonal = false)
        {
            if (Main.dedServ)
            {
                return;
            }

            Flare(Main.spriteBatch, world, Main.screenPosition, Light(color), arm, opacity, diagonal);
        }

        public static void Flare(SpriteBatch spriteBatch, Vector2 world, Vector2 screen, Color color, int arm, float opacity, bool diagonal)
        {
            cells.Clear();

            Vector2 at = world - screen;
            int cx = (int)Math.Floor(at.X / ArtPixel);
            int cy = (int)Math.Floor(at.Y / ArtPixel);

            Cell(cx, cy, 0f);

            for (int k = 1; k <= arm; k++)
            {
                float t = k / (float)(arm + 1);

                if (diagonal)
                {
                    Cell(cx + k, cy + k, t);
                    Cell(cx - k, cy - k, t);
                    Cell(cx + k, cy - k, t);
                    Cell(cx - k, cy + k, t);
                }
                else
                {
                    Cell(cx + k, cy, t);
                    Cell(cx - k, cy, t);
                    Cell(cx, cy + k, t);
                    Cell(cx, cy - k, t);
                }
            }

            // a turned flare keeps a solid heart, so its X still reads as a point of light
            if (diagonal && arm >= 2)
            {
                Cell(cx + 1, cy, 0.3f);
                Cell(cx - 1, cy, 0.3f);
                Cell(cx, cy + 1, 0.3f);
                Cell(cx, cy - 1, 0.3f);
            }

            Flush(spriteBatch, color, color, opacity, true);
        }

        // A jagged line of light from one point to another, pinned at both ends; seed picks its
        // shape (change it to make it crackle).
        public static void Arc(Vector2 from, Vector2 to, Color color, float jag, int seed, float opacity = 1f, int width = 1)
        {
            if (Main.dedServ)
            {
                return;
            }

            Arc(Main.spriteBatch, from, to, Main.screenPosition, Light(color), jag, seed, opacity, width);
        }

        public static void Arc(SpriteBatch spriteBatch, Vector2 from, Vector2 to, Vector2 screen, Color color, float jag, int seed, float opacity, int width)
        {
            Vector2 span = to - from;
            float length = span.Length();

            if (length < 1f)
            {
                return;
            }

            cells.Clear();

            Vector2 along = span / length;
            Vector2 side = new Vector2(-along.Y, along.X);

            for (float s = 0f; s <= length; s += ArtPixel)
            {
                float t = s / length;
                float sway = jag * (float)Math.Sin(t * MathHelper.Pi) * Jag(seed, s / 10f);
                Stamp(from + along * s + side * sway, screen, width, 0f);
            }

            Flush(spriteBatch, color, color, opacity, false);
        }

        // --- Bursts (particles: spawned from AI or OnKill, on every client) --------------------------

        // The flash where a shot leaves the gun, at the barrel's end, with sparks thrown forward. Only
        // for a shot born near its owner: a chain's leap or a star called down is not fired from a gun.
        public static void Muzzle(Projectile projectile, Color color, int sparks = 4, float reach = 26f)
        {
            if (Main.dedServ)
            {
                return;
            }

            Player owner = Main.player[projectile.owner];

            if (Vector2.DistanceSquared(projectile.Center, owner.MountedCenter) > 80f * 80f)
            {
                return;
            }

            Vector2 forward = projectile.velocity.SafeNormalize(Vector2.UnitX * owner.direction);
            Vector2 at = owner.MountedCenter + forward * reach;

            ParticleBursts.Flash(at, color, 1, 2, 6);
            Cone(at, forward, color, sparks, 4f, 0.45f, 10);
        }

        // Sparks thrown one way, within spread radians either side.
        public static void Cone(Vector2 at, Vector2 direction, Color color, int count, float speed, float spread, int life = 14)
        {
            if (Main.dedServ)
            {
                return;
            }

            Vector2 forward = direction.SafeNormalize(Vector2.UnitY);

            for (int i = 0; i < count; i++)
            {
                Vector2 velocity = forward.RotatedBy(Main.rand.NextFloat(-spread, spread)) * speed * Main.rand.NextFloat(0.5f, 1f);
                ParticleSystem.Spawn(new SparkParticle(at, velocity, color, life + Main.rand.Next(-life / 4, life / 4 + 1)));
            }
        }

        // Bits that fly out and fall: glowing (light) or not (lit by the world, like shrapnel).
        public static void Shards(Vector2 at, Color color, int count, float speed, float gravity = 0.15f, int life = 30, bool glowing = true, int size = 1)
        {
            if (Main.dedServ)
            {
                return;
            }

            for (int i = 0; i < count; i++)
            {
                Vector2 velocity = Main.rand.NextVector2Circular(speed, speed);
                ParticleSystem.Spawn(new PixelParticle(at, velocity, color, life + Main.rand.Next(-life / 4, life / 4 + 1), size)
                {
                    Gravity = gravity,
                    Glowing = glowing,
                    Drag = 0.97f,
                });
            }
        }

        // Twinkles: four-pointed glints that flare and shrink.
        public static void Twinkle(Vector2 at, Color color, int arm = 3, int life = 16, bool diagonal = false)
        {
            if (Main.dedServ)
            {
                return;
            }

            ParticleSystem.Spawn(new FlareParticle(at, color, arm, life, diagonal));
        }

        // Lightning thrown out from a point: count arcs, each up to reach pixels long.
        public static void Crackle(Vector2 at, Color color, int count, float reach, int life = 10, float jag = 6f)
        {
            if (Main.dedServ)
            {
                return;
            }

            for (int i = 0; i < count; i++)
            {
                Vector2 to = at + Main.rand.NextVector2Unit() * reach * Main.rand.NextFloat(0.5f, 1f);
                ParticleSystem.Spawn(new ArcParticle(at, to, color, life, jag));
            }
        }

        // A short kick of the camera for the heavy shots; weak, and fading with distance from the screen.
        public static void Punch(Vector2 at, float strength, int frames = 10)
        {
            if (Main.dedServ)
            {
                return;
            }

            Main.instance.CameraModifiers.Add(new PunchCameraModifier(at, Main.rand.NextVector2Unit(), strength, 6f, frames, 900f, "EterniaShotPunch"));
        }

        // --- The cell grid ---------------------------------------------------------------------------

        private static void Stamp(Vector2 world, Vector2 screen, int width, float t)
        {
            Vector2 at = world - screen;
            int x0 = (int)Math.Floor(at.X / ArtPixel) - width / 2;
            int y0 = (int)Math.Floor(at.Y / ArtPixel) - width / 2;

            for (int y = 0; y < width; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Cell(x0 + x, y0 + y, t);
                }
            }
        }

        private static void Cell(int x, int y, float t)
        {
            long key = ((long)x << 32) | (uint)y;

            if (!cells.TryGetValue(key, out float old) || t < old)
            {
                cells[key] = t;
            }
        }

        // Every gathered cell, once: its colour from head to tail down the length, fading (fade) to the tail.
        private static void Flush(SpriteBatch spriteBatch, Color head, Color tail, float opacity, bool fade)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Rectangle one = new Rectangle(0, 0, 1, 1);

            foreach (KeyValuePair<long, float> cell in cells)
            {
                int x = (int)(cell.Key >> 32);
                int y = (int)(cell.Key & 0xFFFFFFFFL);
                float t = cell.Value;
                Color color = Color.Lerp(head, tail, t) * (opacity * (fade ? 1f - t : 1f));

                spriteBatch.Draw(pixel, new Vector2(x * ArtPixel, y * ArtPixel), one, color, 0f, Vector2.Zero, ArtPixel, SpriteEffects.None, 0f);
            }

            cells.Clear();
        }

        // A smooth wobble in -1..1 through hashed points one unit apart.
        private static float Jag(int seed, float x)
        {
            int i = (int)Math.Floor(x);
            return MathHelper.Lerp(Hash(seed + i * 57), Hash(seed + (i + 1) * 57), x - i);
        }

        private static float Hash(int n)
        {
            n = (n << 13) ^ n;
            return 1f - ((n * (n * n * 15731 + 789221) + 1376312589) & 0x7fffffff) / 1073741824f;
        }
    }
}
