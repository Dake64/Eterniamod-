using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;

namespace Eternia.Content.Rarities
{
    // THE OUTLINE OF A SPRITE, read from the sprite itself, once for each frame it ever shows.
    //
    // The rarity glow used to be a ring of tinted copies of the sprite. A copy is only as bright as
    // the sprite: a dark enemy had no glow, a big one wore a blurred shell. This reads the frame's
    // pixels and keeps two things: three rings of art pixels around the shape, in white, to be drawn
    // in any colour; and the points of that outline with the way each one faces, which is where
    // fire climbs, stars twinkle and the dark drips from.
    //
    // Only the client that draws makes one, on the main thread, at most two in a frame.
    public sealed class Silhouette
    {
        // Room around the frame for the rings, in pixels of the sprite.
        public const int Pad = 8;

        // Bigger than this is not a body but a piece of scenery (the Moon Lord's core): no outline.
        private const int LargestSide = 420;
        private const int CacheLimit = 480;
        private const int BuildsPerTick = 2;

        public readonly struct EdgePoint
        {
            public EdgePoint(Vector2 at, Vector2 normal)
            {
                At = at;
                Normal = normal;
            }

            // In pixels of the frame, from its top left corner.
            public readonly Vector2 At;

            // Out of the body.
            public readonly Vector2 Normal;
        }

        // The three rings side by side: 0 touches the body, 2 is the farthest.
        public Texture2D Rings { get; private set; }

        public EdgePoint[] Edge { get; private set; }

        // The drawn part of the sprite, over every frame of it seen so far: what circles a body must
        // not jump each time a wing opens or a skull shows its spikes.
        public Rectangle Body => reach.Drawn;

        private sealed class Reach
        {
            public Rectangle Drawn;
        }

        private Reach reach;
        private static readonly Dictionary<Texture2D, Reach> Reaches = new Dictionary<Texture2D, Reach>();

        public int FrameWidth { get; private set; }

        private int cellWidth;
        private int cellHeight;

        public Rectangle Ring(int ring) => new Rectangle(cellWidth * ring, 0, cellWidth, cellHeight);

        private static readonly Dictionary<(Texture2D, Rectangle), Silhouette> Known = new Dictionary<(Texture2D, Rectangle), Silhouette>();
        private static uint buildTick;
        private static int builtThisTick;

        // The outline of this frame, or null when it is not a sprite that can be read. `later`: two
        // were read already in this tick; ask again in the next one.
        public static Silhouette Of(Texture2D texture, Rectangle frame, out bool later)
        {
            later = false;

            if (texture == null || frame.Width <= 0 || frame.Height <= 0)
            {
                return null;
            }

            if (Known.TryGetValue((texture, frame), out Silhouette known))
            {
                return known;
            }

            if (buildTick != Main.GameUpdateCount)
            {
                buildTick = Main.GameUpdateCount;
                builtThisTick = 0;
            }

            if (builtThisTick >= BuildsPerTick)
            {
                later = true;
                return null;
            }

            builtThisTick++;

            if (Known.Count >= CacheLimit)
            {
                Forget();
            }

            Silhouette made = Read(texture, frame);
            Known[(texture, frame)] = made;
            return made;
        }

        private static Silhouette Read(Texture2D texture, Rectangle frame)
        {
            if (texture.IsDisposed || texture.Format != SurfaceFormat.Color ||
                frame.Width > LargestSide || frame.Height > LargestSide || !texture.Bounds.Contains(frame))
            {
                return null;
            }

            var pixels = new Color[frame.Width * frame.Height];
            texture.GetData(0, frame, pixels, 0, pixels.Length);

            // On the art grid: a cell is a 2x2 block of the sprite.
            int room = Pad / 2;
            int w = (frame.Width + 1) / 2 + room * 2;
            int h = (frame.Height + 1) / 2 + room * 2;
            var ring = new byte[w * h];   // 0 empty, 1 the body, 2..4 the rings
            int minX = w, minY = h, maxX = -1, maxY = -1;

            for (int y = 0; y < frame.Height; y++)
            {
                for (int x = 0; x < frame.Width; x++)
                {
                    if (pixels[y * frame.Width + x].A > 90)
                    {
                        int cx = x / 2 + room, cy = y / 2 + room;
                        ring[cy * w + cx] = 1;
                        minX = Math.Min(minX, cx);
                        maxX = Math.Max(maxX, cx);
                        minY = Math.Min(minY, cy);
                        maxY = Math.Max(maxY, cy);
                    }
                }
            }

            if (maxX < 0)
            {
                return null;
            }

            for (byte n = 2; n <= 4; n++)
            {
                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        if (ring[y * w + x] == 0 && Touches(ring, w, h, x, y, (byte)(n - 1)))
                        {
                            ring[y * w + x] = n;
                        }
                    }
                }
            }

            var edge = new List<EdgePoint>();
            int cw = w * 2, ch = h * 2;
            var drawn = new Color[cw * 3 * ch];

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int n = ring[y * w + x] - 2;

                    if (n < 0)
                    {
                        continue;
                    }

                    for (int q = 0; q < 4; q++)
                    {
                        drawn[(y * 2 + q / 2) * cw * 3 + cw * n + x * 2 + q % 2] = Color.White;
                    }

                    if (n == 0)
                    {
                        Vector2 normal = Facing(ring, w, h, x, y);

                        if (normal != Vector2.Zero)
                        {
                            edge.Add(new EdgePoint(new Vector2((x - room) * 2, (y - room) * 2), normal));
                        }
                    }
                }
            }

            var sheet = new Texture2D(Main.instance.GraphicsDevice, cw * 3, ch);
            sheet.SetData(drawn);

            var drawnPart = new Rectangle((minX - room) * 2, (minY - room) * 2, (maxX - minX + 1) * 2, (maxY - minY + 1) * 2);

            if (Reaches.TryGetValue(texture, out Reach reach))
            {
                reach.Drawn = Rectangle.Union(reach.Drawn, drawnPart);
            }
            else
            {
                Reaches[texture] = reach = new Reach { Drawn = drawnPart };
            }

            return new Silhouette
            {
                reach = reach,
                Rings = sheet,
                Edge = edge.ToArray(),
                FrameWidth = frame.Width,
                cellWidth = cw,
                cellHeight = ch,
            };
        }

        private static bool Touches(byte[] ring, int w, int h, int x, int y, byte what)
        {
            return (x > 0 && ring[y * w + x - 1] == what) || (x < w - 1 && ring[y * w + x + 1] == what) ||
                (y > 0 && ring[(y - 1) * w + x] == what) || (y < h - 1 && ring[(y + 1) * w + x] == what);
        }

        // Away from the body around this cell; zero in a hole of the body, where there is no "out".
        private static Vector2 Facing(byte[] ring, int w, int h, int x, int y)
        {
            Vector2 sum = Vector2.Zero;

            for (int dy = -2; dy <= 2; dy++)
            {
                for (int dx = -2; dx <= 2; dx++)
                {
                    int px = x + dx, py = y + dy;

                    if (px >= 0 && py >= 0 && px < w && py < h && ring[py * w + px] == 1)
                    {
                        sum -= new Vector2(dx, dy);
                    }
                }
            }

            return sum.LengthSquared() < 2f ? Vector2.Zero : Vector2.Normalize(sum);
        }

        // The textures belong to the graphics card: they are let go on the main thread.
        public static void Forget()
        {
            foreach (Silhouette known in Known.Values)
            {
                known?.Rings?.Dispose();
            }

            Known.Clear();
            Reaches.Clear();
        }
    }
}
