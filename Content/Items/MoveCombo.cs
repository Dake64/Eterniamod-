using Terraria;

namespace Eternia.Content.Items
{
    // Where a sword with moves of its own (IHeldMoves, D-077) is in its round: which step the next use
    // is, starting over when the sword rests for a moment. Kept by the item on its owner's client, the
    // only one that starts moves; the others learn the step from the move it spawns.
    public struct MoveCombo
    {
        // Ticks after a move ends before the round starts over.
        public const int RestTicks = 40;

        private int next;
        private uint until;

        public readonly int Peek(int length) => Main.GameUpdateCount > until ? 0 : next % length;

        // The step this use is; ticks: how long it lasts.
        public int Take(int length, int ticks)
        {
            int step = Peek(length);
            next = step + 1;
            until = Main.GameUpdateCount + (uint)System.Math.Max(1, ticks) + RestTicks;
            return step;
        }

        public void Reset() => until = 0;
    }
}
