using System;

using Microsoft.Xna.Framework;

using Terraria;

namespace Eternia.Content.Items
{
    // Where a magic weapon is held and where its spell leaves it (D-069, 2026-12-17). Every staff and
    // tome of the three arsenals is drawn by tools/weapon-magic.js with its grip and its head at the
    // SAME fractions of its frame -- a staff on the diagonal, head at 71% of the way up; a tome turned
    // like vanilla's books, held by its spine, casting from its fore-edge -- so one rule places them
    // all; Item.width and Item.height are the frame's (each weapon sets them to its sprite's size).
    public static class HeldStaff
    {
        public const float StaffGripX = 0.17f;
        public const float StaffGripY = 0.81f;
        public const float StaffHeadX = 0.71f;
        public const float StaffHeadY = 0.29f;

        public const float TomeGripX = 0.3f;
        public const float TomeGripY = 0.6f;
        public const float TomeHeadX = 0.86f;
        public const float TomeHeadY = 0.42f;

        public static Vector2 Grip(Item item, bool staff) =>
            staff ? new Vector2(item.width * StaffGripX, item.height * StaffGripY) : new Vector2(item.width * TomeGripX, item.height * TomeGripY);

        public static Vector2 Head(Item item, bool staff) =>
            staff ? new Vector2(item.width * StaffHeadX, item.height * StaffHeadY) : new Vector2(item.width * TomeHeadX, item.height * TomeHeadY);

        // The colour of the spell just cast: the owner's bolt of this type nearest them (every client
        // sees the same bolts), or the fallback before the first.
        public static Color NearestBolt(Player player, int type, Func<Projectile, Color> colorOf, Color fallback)
        {
            Color color = fallback;
            float best = float.MaxValue;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (!p.active || p.owner != player.whoAmI || p.type != type)
                {
                    continue;
                }

                float d = Vector2.DistanceSquared(p.Center, player.Center);

                if (d < best)
                {
                    best = d;
                    color = colorOf(p);
                }
            }

            return color;
        }
    }
}
