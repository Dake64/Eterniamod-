using System.Collections.Generic;

using Terraria;

namespace Eternia.Content.Players
{
    // WHO STANDS WHERE (D-077, 2026-12-25). A legion that fights in formation and a fleet that flies in one need to know
    // each creature's place among its own kind: they report every tick, in order, and read last tick's list, which is whole.
    // Every client makes its own from the same creatures, so nothing travels.
    public sealed class SummonRanks
    {
        private Dictionary<int, List<int>> reporting = new();
        private Dictionary<int, List<int>> ranks = new();

        // A new tick: what was reported in the last one is the list.
        public void Turn()
        {
            (ranks, reporting) = (reporting, ranks);

            foreach (List<int> kind in reporting.Values)
            {
                kind.Clear();
            }
        }

        // Its rank among its own kind, from 0.
        public int Report(Projectile creature)
        {
            if (!reporting.TryGetValue(creature.type, out List<int> kind))
            {
                reporting[creature.type] = kind = new List<int>();
            }

            kind.Add(creature.whoAmI);
            return kind.Count - 1;
        }

        public int CountOf(int type) => ranks.TryGetValue(type, out List<int> kind) ? kind.Count : 0;

        // The one of this kind at that place, or null.
        public Projectile Member(int type, int rank)
        {
            if (!ranks.TryGetValue(type, out List<int> kind) || rank < 0 || rank >= kind.Count)
            {
                return null;
            }

            Projectile member = Main.projectile[kind[rank]];
            return member.active && member.type == type ? member : null;
        }
    }
}
