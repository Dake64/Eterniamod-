using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Content;

using Terraria.ModLoader;

namespace Eternia.Content.NPCs.Mythic
{
    // One sheet of a great beast (tools/gen_beasts.js writes them all: BeastSheets). There are two of each: the WILD one,
    // which is also the tamed one's PRIMAL FORM, and the smaller one that follows you. The same ten frames in both.
    public class BeastSheet
    {
        // It moves (six), gathers itself -- the signal --, strikes (two), and lies subdued.
        public const int MoveFrames = 6;
        public const int GatherFrame = 6;
        public const int StrikeFrame = 7;
        public const int FallenFrame = 9;
        public const int Frames = 10;

        public readonly int FrameHeight;

        // The row of a frame its feet stand on: the bottom of its body.
        public readonly int Ground;

        // Its body: the hitbox.
        public readonly int Width;
        public readonly int Height;

        // Where its shots are born, from the middle of its body, facing left.
        private readonly Vector2[] points;
        private readonly string name;
        private Asset<Texture2D> texture;

        public BeastSheet(string name, int frameHeight, int ground, int width, int height, params Vector2[] points)
        {
            this.name = name;
            this.points = points;
            FrameHeight = frameHeight;
            Ground = ground;
            Width = width;
            Height = height;
        }

        public Texture2D Texture =>
            (texture ??= ModContent.Request<Texture2D>("ETERNIA/Content/NPCs/Mythic/" + name, AssetRequestMode.ImmediateLoad)).Value;

        public int Points => points.Length;

        // direction: 1 looks right, -1 left.
        public Vector2 Point(int index, int direction)
        {
            Vector2 point = points[index % points.Length];
            return new Vector2(point.X * -direction, point.Y);
        }

        public Rectangle Frame(int index) => new Rectangle(0, index * FrameHeight, Texture.Width, FrameHeight);

        // The middle of a frame, for a body whose feet are here.
        public Vector2 Middle(Vector2 bottom) => new Vector2(bottom.X, bottom.Y - Ground + FrameHeight / 2f);
    }
}
