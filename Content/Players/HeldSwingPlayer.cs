using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Players
{
    // Where a player is in a held sword's COMBO (IHeldSwing, D-069), and the swing that starts it.
    // Kept on the swinging player's own client, the only one that starts swings; every other client
    // learns the swing from the projectile it spawns. The combo starts over when the player stops
    // swinging for a moment or changes sword.
    //
    // A swing starts with the sword's USE, not its shot: HeldWeaponGlobalItem.UseAnimation queues it
    // and PostItemCheck spawns it, once the game has set how long this use lasts. So a sword's thrown
    // slash keeps its own rhythm (SlashCadencePlayer) and its own code, swing or no swing.
    public class HeldSwingPlayer : ModPlayer
    {
        // Ticks after a swing ends before the combo starts over.
        public const int ResetTicks = 40;

        private int next;
        private int itemType;
        private uint resetAt;
        private bool queued;
        private bool queuedRight;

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

        // The use animation of a held sword began (its owner's client).
        public void Queue(bool right = false)
        {
            queued = true;
            queuedRight = right;
        }

        public override void PostItemCheck()
        {
            if (!queued)
            {
                return;
            }

            queued = false;
            Item item = Player.HeldItem;

            if (Player.whoAmI != Main.myPlayer || Player.itemAnimation <= 0 || item.ModItem is not IHeldSwing swing)
            {
                return;
            }

            Microsoft.Xna.Framework.Vector2 aim = Main.MouseWorld - Player.RotatedRelativePoint(Player.MountedCenter);

            // A sword with moves of its own (IHeldMoves, D-077) says which one this use is.
            if (swing is IHeldMoves moves)
            {
                moves.StartMove(Player, item, aim, Player.GetWeaponDamage(item), Player.GetWeaponKnockback(item), queuedRight);
                return;
            }

            HeldSwing.Spawn(Player, Player.GetSource_ItemUse(item), item, swing, aim,
                Player.GetWeaponDamage(item), Player.GetWeaponKnockback(item));
        }
    }
}
