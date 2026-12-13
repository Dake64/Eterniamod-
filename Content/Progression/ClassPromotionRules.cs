using System.Collections.Generic;

using Eternia.Content.Souls;

namespace Eternia.Content.Progression
{
    public readonly record struct ClassAffinitySnapshot(
        int BleedAffinity,
        int ComboAffinity,
        int DefenseAffinity,
        int PrecisionAffinity,
        int RageAffinity,
        int ControlAffinity,
        int EnergyAffinity,
        int BowAffinity,
        int GunAffinity,
        int MusicAffinity,
        int ElementalAffinity,
        int CurseAffinity,
        int InfinityAffinity,
        int ArcaneAffinity,
        int BeastAffinity,
        int FusionAffinity,
        int TechAffinity,
        int ShadowAffinity)
    {
        public static ClassAffinitySnapshot Empty => default;
    }

    public static class ClassPromotionRules
    {
        public const string None = "None";
        public const string Warrior = "Warrior";
        public const string Mage = "Mage";
        public const string Ranger = "Ranger";
        public const string Summoner = "Summoner";

        public static string ResolveSubclass(
            SoulId activeSoul,
            bool hardMode,
            ClassAffinitySnapshot affinities)
        {
            string baseClass = GetBaseClassName(activeSoul);

            if (baseClass == None ||
                !hardMode)
            {
                return baseClass;
            }

            // Only a FINISHED subclass can be reached (D-061): the branches of the ones still
            // being built count for nothing here.
            affinities = OpenOnly(affinities);

            return activeSoul switch
            {
                SoulId.Warrior => ResolveWarriorPromotion(
                    affinities,
                    baseClass),
                SoulId.Mage => ResolveMagePromotion(
                    affinities,
                    baseClass),
                SoulId.Ranger => ResolveRangerPromotion(
                    affinities,
                    baseClass),
                SoulId.Summoner => ResolveSummonerPromotion(
                    affinities,
                    baseClass),
                _ => baseClass
            };
        }

        public static string ResolveSubclass(
            SoulId activeSoul,
            bool hardMode,
            ClassAffinitySnapshot affinities,
            string lockedPromotion)
        {
            string baseClass = GetBaseClassName(activeSoul);

            if (baseClass == None ||
                !hardMode)
            {
                return baseClass;
            }

            if (IsPromotionForSoul(activeSoul, lockedPromotion) &&
                IsPromotionOpen(lockedPromotion))
            {
                return lockedPromotion;
            }

            return ResolveSubclass(
                activeSoul,
                hardMode,
                affinities);
        }

        // The promotions each Soul can lock into. One list per Soul, and the ONLY place these
        // names are enumerated: save sanitising, the reward roster and the rules below all read
        // from here, so renaming a promotion is one edit plus a LegacyPromotions entry.
        public static readonly string[] WarriorPromotions =
            { "Swordsman", "Fighter", "Guardian", "Yoyo Master", "Berserker", "Stunner" };

        // 2026-09-19 (owner: "que el mago del infinito de mana sea el de overflow y el
        // nigromante aparte"): the Infinity path is the Infinity Mage's again (Overflow /
        // Arcane Overload), and the Necromancer has a route of its own -- Shadow, the
        // affinity its code always read, moved from the Summoner's tree into the Mage's.
        public static readonly string[] MagePromotions =
            { "Elementalist", "Cursed Mage", "Infinity Mage", "Necromancer", "Arcane Bard" };

        public static readonly string[] RangerPromotions =
            { "Energy Gunner", "Archer", "Gunslinger", "Virtuoso" };

        public static readonly string[] SummonerPromotions =
            { "Beast Tamer", "Advanced Summoner", "Tech Summoner" };

        // Names a save may still carry from before a promotion was renamed or folded into
        // another. (From 2026-07-10 to 2026-09-19 "Infinity Mage" folded into "Necromancer";
        // the Infinity Mage is a live promotion again, so the map is empty -- a lock that was
        // rewritten to Necromancer in between stays a Necromancer, now reached through Shadow.)
        // 2026-10-07: the Gunner became the GUNSLINGER (the weak points; the owner: "bueno hazlo"),
        // so a save locked as a Gunner wakes as a Gunslinger.
        public static readonly Dictionary<string, string> LegacyPromotions =
            new Dictionary<string, string>
            {
                { "Gunner", "Gunslinger" }
            };

        // Each promotion and the passive branch (affinity) that leads to it.
        public static readonly Dictionary<string, string> PromotionAffinity =
            new Dictionary<string, string>
            {
                { "Swordsman", "Bleed" },
                { "Fighter", "Combo" },
                { "Guardian", "Defense" },
                { "Yoyo Master", "Precision" },
                { "Berserker", "Rage" },
                { "Stunner", "Control" },
                { "Elementalist", "Elemental" },
                { "Cursed Mage", "Curse" },
                { "Infinity Mage", "Infinity" },
                { "Necromancer", "Shadow" },
                { "Arcane Bard", "Arcane" },
                { "Energy Gunner", "Energy" },
                { "Archer", "Bow" },
                { "Gunslinger", "Gun" },
                { "Virtuoso", "Music" },
                { "Beast Tamer", "Beast" },
                { "Advanced Summoner", "Fusion" },
                { "Tech Summoner", "Tech" }
            };

        // THE LOCK (D-061, owner 2026-12-12: "bloquealas en el juego"): a subclass still being
        // built is for a future version. It cannot be reached -- no promotion into it, no lock
        // on it, its passive branch hidden and closed -- until ReleaseState lists it as
        // finished; then all of it opens by itself.
        public static bool IsPromotionOpen(string promotion)
        {
            return ReleaseState.IsFinished(promotion);
        }

        // An affinity whose promotion is still being built is closed; one tied to no
        // promotion stays open.
        public static bool IsAffinityOpen(string affinity)
        {
            foreach (KeyValuePair<string, string> pair in PromotionAffinity)
            {
                if (pair.Value == affinity)
                {
                    return IsPromotionOpen(pair.Key);
                }
            }

            return true;
        }

        // The snapshot with every closed branch's affinity at 0.
        public static ClassAffinitySnapshot OpenOnly(ClassAffinitySnapshot a)
        {
            return a with
            {
                BleedAffinity = Open("Bleed", a.BleedAffinity),
                ComboAffinity = Open("Combo", a.ComboAffinity),
                DefenseAffinity = Open("Defense", a.DefenseAffinity),
                PrecisionAffinity = Open("Precision", a.PrecisionAffinity),
                RageAffinity = Open("Rage", a.RageAffinity),
                ControlAffinity = Open("Control", a.ControlAffinity),
                EnergyAffinity = Open("Energy", a.EnergyAffinity),
                BowAffinity = Open("Bow", a.BowAffinity),
                GunAffinity = Open("Gun", a.GunAffinity),
                MusicAffinity = Open("Music", a.MusicAffinity),
                ElementalAffinity = Open("Elemental", a.ElementalAffinity),
                CurseAffinity = Open("Curse", a.CurseAffinity),
                InfinityAffinity = Open("Infinity", a.InfinityAffinity),
                ArcaneAffinity = Open("Arcane", a.ArcaneAffinity),
                BeastAffinity = Open("Beast", a.BeastAffinity),
                FusionAffinity = Open("Fusion", a.FusionAffinity),
                TechAffinity = Open("Tech", a.TechAffinity),
                ShadowAffinity = Open("Shadow", a.ShadowAffinity)
            };
        }

        private static int Open(string affinity, int value)
        {
            return IsAffinityOpen(affinity) ? value : 0;
        }

        public static string[] PromotionsFor(SoulId activeSoul)
        {
            return activeSoul switch
            {
                SoulId.Warrior => WarriorPromotions,
                SoulId.Mage => MagePromotions,
                SoulId.Ranger => RangerPromotions,
                SoulId.Summoner => SummonerPromotions,
                _ => System.Array.Empty<string>()
            };
        }

        public static bool IsPromotionForSoul(
            SoulId activeSoul,
            string promotion)
        {
            return System.Array.IndexOf(PromotionsFor(activeSoul), promotion) >= 0;
        }

        // What a saved locked promotion should become on load: legacy names are carried to
        // their successor, anything that is not a promotion of that Soul (a typo, a removed
        // subclass, a hand-edited save) drops to None, so the affinity rule decides again.
        // Since 2026-12-12 (D-061) so does a subclass still being built: a save locked as a
        // Necromancer, say, wakes free to take one of the finished paths.
        public static string SanitizeLockedPromotion(
            SoulId soul,
            string saved)
        {
            if (string.IsNullOrEmpty(saved))
            {
                return None;
            }

            if (LegacyPromotions.TryGetValue(saved, out string successor))
            {
                saved = successor;
            }

            return IsPromotionForSoul(soul, saved) && IsPromotionOpen(saved) ? saved : None;
        }

        public static string GetBaseClassName(SoulId activeSoul)
        {
            return activeSoul switch
            {
                SoulId.Warrior => Warrior,
                SoulId.Mage => Mage,
                SoulId.Ranger => Ranger,
                SoulId.Summoner => Summoner,
                _ => None
            };
        }

        public static string GetDominantAffinityName(
            SoulId activeSoul,
            ClassAffinitySnapshot affinities)
        {
            affinities = OpenOnly(affinities);

            return activeSoul switch
            {
                SoulId.Warrior => GetHighestName(
                    ("Bleed", affinities.BleedAffinity),
                    ("Combo", affinities.ComboAffinity),
                    ("Defense", affinities.DefenseAffinity),
                    ("Precision", affinities.PrecisionAffinity),
                    ("Rage", affinities.RageAffinity),
                    ("Control", affinities.ControlAffinity)),
                SoulId.Mage => GetHighestName(
                    ("Elemental", affinities.ElementalAffinity),
                    ("Curse", affinities.CurseAffinity),
                    ("Infinity", affinities.InfinityAffinity),
                    ("Shadow", affinities.ShadowAffinity),
                    ("Arcane", affinities.ArcaneAffinity)),
                SoulId.Ranger => GetHighestName(
                    ("Energy", affinities.EnergyAffinity),
                    ("Bow", affinities.BowAffinity),
                    ("Gun", affinities.GunAffinity),
                    ("Music", affinities.MusicAffinity)),
                SoulId.Summoner => GetHighestName(
                    ("Beast", affinities.BeastAffinity),
                    ("Fusion", affinities.FusionAffinity),
                    ("Tech", affinities.TechAffinity)),
                _ => None
            };
        }

        public static int GetDominantAffinityValue(
            SoulId activeSoul,
            ClassAffinitySnapshot affinities)
        {
            affinities = OpenOnly(affinities);

            return activeSoul switch
            {
                SoulId.Warrior => Highest(
                    affinities.BleedAffinity,
                    affinities.ComboAffinity,
                    affinities.DefenseAffinity,
                    affinities.PrecisionAffinity,
                    affinities.RageAffinity,
                    affinities.ControlAffinity),
                SoulId.Mage => Highest(
                    affinities.ElementalAffinity,
                    affinities.CurseAffinity,
                    affinities.InfinityAffinity,
                    affinities.ShadowAffinity,
                    affinities.ArcaneAffinity),
                SoulId.Ranger => Highest(
                    affinities.EnergyAffinity,
                    affinities.BowAffinity,
                    affinities.GunAffinity,
                    affinities.MusicAffinity),
                SoulId.Summoner => Highest(
                    affinities.BeastAffinity,
                    affinities.FusionAffinity,
                    affinities.TechAffinity),
                _ => 0
            };
        }

        private static string ResolveWarriorPromotion(
            ClassAffinitySnapshot affinities,
            string fallback)
        {
            int highest = Highest(
                affinities.BleedAffinity,
                affinities.ComboAffinity,
                affinities.DefenseAffinity,
                affinities.PrecisionAffinity,
                affinities.RageAffinity,
                affinities.ControlAffinity);

            if (highest <= 0)
            {
                return fallback;
            }

            if (highest == affinities.BleedAffinity)
            {
                return "Swordsman";
            }

            if (highest == affinities.ComboAffinity)
            {
                return "Fighter";
            }

            if (highest == affinities.DefenseAffinity)
            {
                return "Guardian";
            }

            if (highest == affinities.PrecisionAffinity)
            {
                return "Yoyo Master";
            }

            if (highest == affinities.RageAffinity)
            {
                return "Berserker";
            }

            return "Stunner";
        }

        private static string ResolveRangerPromotion(
            ClassAffinitySnapshot affinities,
            string fallback)
        {
            int highest = Highest(
                affinities.EnergyAffinity,
                affinities.BowAffinity,
                affinities.GunAffinity,
                affinities.MusicAffinity);

            if (highest <= 0)
            {
                return fallback;
            }

            if (highest == affinities.EnergyAffinity)
            {
                return "Energy Gunner";
            }

            if (highest == affinities.BowAffinity)
            {
                return "Archer";
            }

            if (highest == affinities.GunAffinity)
            {
                return "Gunslinger";
            }

            return "Virtuoso";
        }

        private static string ResolveMagePromotion(
            ClassAffinitySnapshot affinities,
            string fallback)
        {
            int highest = Highest(
                affinities.ElementalAffinity,
                affinities.CurseAffinity,
                affinities.InfinityAffinity,
                affinities.ShadowAffinity,
                affinities.ArcaneAffinity);

            if (highest <= 0)
            {
                return fallback;
            }

            if (highest == affinities.ElementalAffinity)
            {
                return "Elementalist";
            }

            if (highest == affinities.CurseAffinity)
            {
                return "Cursed Mage";
            }

            // Infinity is the mana path: the Infinity Mage (Overflow / Arcane Overload).
            if (highest == affinities.InfinityAffinity)
            {
                return "Infinity Mage";
            }

            // Shadow is the Necromancer's own route (dark magic that raises the dead).
            if (highest == affinities.ShadowAffinity)
            {
                return "Necromancer";
            }

            return "Arcane Bard";
        }

        private static string ResolveSummonerPromotion(
            ClassAffinitySnapshot affinities,
            string fallback)
        {
            // Shadow left the Summoner with the Necromancer (it lives in the Mage's tree).
            int highest = Highest(
                affinities.BeastAffinity,
                affinities.FusionAffinity,
                affinities.TechAffinity);

            if (highest <= 0)
            {
                return fallback;
            }

            if (highest == affinities.BeastAffinity)
            {
                return "Beast Tamer";
            }

            if (highest == affinities.FusionAffinity)
            {
                return "Advanced Summoner";
            }

            if (highest == affinities.TechAffinity)
            {
                return "Tech Summoner";
            }

            return "Tech Summoner";
        }

        private static int Highest(params int[] values)
        {
            int highest = 0;

            foreach (int value in values)
            {
                if (value > highest)
                {
                    highest = value;
                }
            }

            return highest;
        }

        private static string GetHighestName(
            params (string Name, int Value)[] values)
        {
            string name = None;
            int highest = 0;

            foreach ((string valueName, int value) in values)
            {
                if (value > highest)
                {
                    highest = value;
                    name = valueName;
                }
            }

            return name;
        }
    }
}
