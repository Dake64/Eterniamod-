using Terraria;

namespace Eternia.Content.Projectiles.Guardian
{
    // Where the floor is, for what a shield leaves standing on it (D-077): a dome, roots, ice, fire. Every
    // client reads the world for itself: it is the same for all.
    public static class ShieldGround
    {
        // The top of the floor at x (world pixels), looking `up` tiles over `near` and `down` under it, or
        // null: a wall, or nothing to stand on.
        public static float? Floor(float x, float near, int up = 3, int down = 6)
        {
            int column = (int)(x / 16f);
            int row = (int)((near + 2f) / 16f);

            if (Solid(column, row - up - 1))
            {
                return null;
            }

            for (int y = row - up; y <= row + down; y++)
            {
                if (Solid(column, y) || Platform(column, y))
                {
                    return y * 16f;
                }
            }

            return null;
        }

        private static bool Solid(int x, int y) => WorldGen.InWorld(x, y, 2) && WorldGen.SolidTile(x, y);

        private static bool Platform(int x, int y) => WorldGen.InWorld(x, y, 2) && Main.tile[x, y].HasTile && Main.tileSolidTop[Main.tile[x, y].TileType];
    }
}
