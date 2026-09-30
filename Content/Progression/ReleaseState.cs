using System.Collections.Generic;

namespace Eternia.Content.Progression
{
    // Which subclasses are FINISHED in the published build. Owner, 2026-09-16, publishing 0.2:
    // "la unica subclase que sirve es la del espadachin de sangrado y las demas siguen en
    // proceso". The Workshop page says so; this is the same fact for the game itself, so the
    // Eternal can warn a player whose soul leans toward a path that is still being built,
    // BEFORE the Wall of Flesh seals it. Grows as subclasses are finished; the descriptions'
    // STATE OF THE MOD must say the same (tests/ReleaseStateSourceSmokeTest.ps1).
    //
    // 2026-09-17: the Fighter joins, after a day of the owner playing it and shaping it live
    // ("yo creo que asi esta bien ya, el peleador ya es clase jugable").
    // 2026-09-19: the Guardian joins, played and balanced live over the 18th (the shields'
    // damage, the tree's defense, the aura's reach) -- "ya el escudero esta balanceado".
    // 2026-09-26: the Infinity Mage joins, the first Mage -- played by the owner and reshaped live
    // (the mage weapons' damage, the well that is its arsenal's, the mana it costs and holds, the
    // drop over its head, the Arcane Overload rebuilt around drops of mana): "ahora el mago
    // infinito esta por completo y jugable".
    public static class ReleaseState
    {
        public static readonly HashSet<string> FinishedSubclasses = new HashSet<string>
        {
            "Swordsman",
            "Fighter",
            "Guardian",
            "Infinity Mage"
        };

        // "the Swordsman and the Fighter", built from the set so the note never goes stale.
        public static string FinishedList()
        {
            var names = new List<string>();

            foreach (string name in FinishedSubclasses)
            {
                names.Add("the " + name);
            }

            if (names.Count <= 1)
            {
                return names.Count == 0 ? "nothing" : names[0];
            }

            string last = names[names.Count - 1];
            names.RemoveAt(names.Count - 1);

            return string.Join(", ", names) + " and " + last;
        }

        public static bool IsFinished(string subclass)
        {
            return !string.IsNullOrEmpty(subclass) && FinishedSubclasses.Contains(subclass);
        }

        // One sentence for a path that is still in progress; empty for a finished one.
        public static string InProgressNote(string subclass)
        {
            if (IsFinished(subclass))
            {
                return string.Empty;
            }

            return $"Know this: {subclass} is still being built in this version -- only " +
                $"{FinishedList()} are finished today. It plays, but it will change.";
        }
    }
}
