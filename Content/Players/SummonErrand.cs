using Microsoft.Xna.Framework;

namespace Eternia.Content.Players
{
    // What a summon with nothing to fight is at right now (SummonCampPlayer.Roam).
    public struct SummonErrand
    {
        // Where it is going, or where it stays.
        public Vector2 To;
        public bool Stays;

        // Ticks since it got there, or since it set out.
        public int Since;

        // How many it has run: every other one can be different.
        public int Count;

        // Which way it looks while it stays.
        public int Look;

        // Ticks into the little thing of its own it does now and then while it stays, or -1.
        public int Antic;
    }
}
