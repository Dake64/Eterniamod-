using Microsoft.Xna.Framework;

namespace Eternia.Content.Tech
{
    // One piece of SCRAP on the ground (D-054). Only its Tech Summoner sees it: it lives on that
    // player's client (ScrapSystem) and never travels the network. Its sprite sheet sits beside this
    // file (tools/gen_summons.ps1): three frames -- a bolt, a gear, a bent plate.
    public class ScrapPiece
    {
        public const int Size = 12;
        public const int Frames = 3;

        public Vector2 Position;
        public Vector2 Velocity;
        public int TimeLeft;
        public int Frame;
        public float Rotation;
        public float Spin;

        public Rectangle Hitbox => new Rectangle((int)Position.X, (int)Position.Y, Size, Size);

        public Vector2 Center => Position + new Vector2(Size / 2f);
    }
}
