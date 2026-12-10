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
    // 2026-10-01: the Cursed Mage joins, the second Mage -- reworked idea by idea by the owner (the
    // Energy that is its mana, the Corruption you wear, a Burst of power that eats your life, the
    // Ritualist, a signature for every curse weapon) and its Burst balanced in simulated fights
    // (tools/sim_cursed_burst.ps1). Ready, and the players say what still needs fixing: "deja que
    // el cursed mage este listo y ya luego me digan si tenemos que arreglarlo".
    // 2026-10-01: the Elementalist joins, the third Mage -- reworked by the owner's ideas in one day
    // (ONE element of four, chosen by the tree; the INFUSION the Elemental Link charges, which makes
    // every missile your element's; every staff with a missile and a signature of its own) and its
    // infusion balanced in simulated fights (tools/sim_elemental_infusion.ps1). Finished the way the
    // Cursed Mage was: "Simular y terminar".
    // 2026-10-03: the Archer joins, the first Ranger -- rebuilt in one pass on the owner's ideas
    // ("me gusta la idea de marca de presa y ojo de halcón", "Las dos en la Q": the skill key marks
    // the prey and opens the Hawk's Eye), its branch written to the keystone, an armour ladder and a
    // fusing accessory family, its bows balanced against vanilla's, and the hunt balanced in
    // simulated fights (tools/sim_archer_hunt.ps1). Finished the way the Mages were, unplayed: the
    // players say what still needs fixing.
    // 2026-10-07: the Gunslinger joins, the second Ranger -- it was the Gunner (Momentum and a Dead Eye
    // that went off by itself), rebuilt on the owner's own design, WEAK POINTS ("bueno hazlo", then
    // "haz todo lo necesario para tener la subclase lista"): the points only it sees, the verbs, the
    // windows and the COUNTERSHOT, DEAD EYE's called shot on the key; its branch written to the
    // keystone, an armour ladder, a fusing accessory family, its guns balanced against vanilla's, and
    // the Dead Eye shot balanced in simulated fights (tools/sim_gunslinger_weakpoints.ps1). Unplayed,
    // like the others: the players say what still needs fixing.
    // 2026-12-05: the Energy Gunner joins, the third Ranger -- its heat was a thermostat; rebuilt on
    // the owner's design (D-051, four rounds of /grill-me, then "haz todo el energy gunner"): the heat
    // is SPENT -- every shot stores its damage, the DISCHARGE on the key lets it all out as a ray, the
    // red line from Plantera; its branch written to the MELTDOWN keystone, an armour ladder, a fusing
    // accessory family, 21 weapons with signatures balanced against vanilla's, and the Discharge
    // balanced in simulated fights (tools/sim_energy_discharge.ps1). Unplayed, like the others.
    // 2026-12-06: the Advanced Summoner joins, the first Summoner -- it had an Overclock and staves
    // that hit two to four times vanilla's; rebuilt on the owner's design (D-052, "el Invocador
    // mejorado"): the COMMAND bar its summons fill, the ASCENSION on the key with its echoes, the
    // most summon slots of anyone; its Fusion branch written to the ETERNAL HOST keystone, an armour
    // ladder, the Host accessory family, seven legion staves with signatures balanced against
    // vanilla's summons, and the Ascension balanced in simulated fights
    // (tools/sim_advanced_ascension.ps1). Unplayed, like the others.
    // 2026-12-09: the Beast Tamer joins, the second Summoner -- it had six fixed beasts on staves and
    // a Primal Roar; rebuilt on the owner's design (D-053, "what you tame is what you get"): any
    // creature subdued with the whip and fed is THAT creature, kept in the Stable with its name,
    // level, quality and life; Ferocity is blood, spent on the PRIMAL FORM that turns the leader (two
    // after Plantera, the pack after the Moon Lord); its Beast branch written to the WILD HUNT
    // keystone, an armour ladder, the Pack accessory family, 23 species and the whips balanced
    // against vanilla's (tests/BeastDpsSourceSmokeTest.ps1), and the form balanced in simulated
    // fights (tools/sim_beast_primal.ps1). Unplayed, like the others.
    public static class ReleaseState
    {
        public static readonly HashSet<string> FinishedSubclasses = new HashSet<string>
        {
            "Swordsman",
            "Fighter",
            "Guardian",
            "Infinity Mage",
            "Cursed Mage",
            "Elementalist",
            "Archer",
            "Gunslinger",
            "Energy Gunner",
            "Advanced Summoner",
            "Beast Tamer",
            "Tech Summoner"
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
