using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Items;

namespace Eternia.Content.Players
{
    // Where a player is in a held sword's COMBO (IHeldSwing, D-069). Kept on the swinging player's
    // own client, the only one that starts swings (Shoot); every other client learns the swing from
    // the projectile it spawns. The combo starts over when the player stops swinging for a moment or
    // changes sword.
    public class HeldSwingPlayer : ModPlayer
    {
        // Ticks after a swing ends before the combo starts over.
        public const int ResetTicks = 40;

        private int next;
        private int itemType;
        private uint resetAt;

        // The swing the next use of this sword will be (0 = the first).
        public int Peek(Item item, IHeldSwing swing)
        {
            if (item.type != itemType || Main.GameUpdateCount > resetAt)
            {
                return 0;
            }

            return next % System.Math.Max(1, swing.ComboLength);
        }

        public bool NextIsFinisher(Item item, IHeldSwing swing) =>
            swing.ComboLength > 1 && Peek(item, swing) == swing.ComboLength - 1;

        // A swing starts: returns which one it is and moves the combo on.
        public int Advance(Item item, IHeldSwing swing, int swingTicks)
        {
            int step = Peek(item, swing);
            next = step + 1;
            itemType = item.type;
            resetAt = Main.GameUpdateCount + (uint)System.Math.Max(1, swingTicks) + ResetTicks;
            return step;
        }
    }
}
