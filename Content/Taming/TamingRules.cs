using System;

using Eternia.Content.Globals;

namespace Eternia.Content.Taming
{
    // The numbers of taming (D-053, docs/beast-tamer-taming.md section 1). One place, so the
    // floating texts, the Stable (step 2) and the guide read the same values (D-040). The
    // quality and damage figures are provisional: the simulation (step 9) fixes them.
    public static class TamingRules
    {
        // A whip strike from a Summoner carrying its food SUBDUES a creature at or below this
        // fraction of its life (and never kills it: the strike leaves it at 1 life at least).
        public const float SubdueLife = 0.20f;

        // How long it stays down before it wakes and fights again.
        public const int SubdueTicks = 30 * 60;

        // A meal is digested into the taming bar over this long.
        public const int MealTicks = 90;

        // Every hit a subdued creature takes (from you or anyone) costs the bar and the quality.
        public const float HitBarLoss = 0.10f;
        public const int HitCleanLoss = 20;

        // How close you must stand to feed it (15 tiles), and how far past its body the cursor
        // may be.
        public const float FeedRange = 240f;
        public const int FeedReach = 24;

        // The Stable holds this many creatures.
        public const int MaxStable = 60;

        // Quality, 0-100: half of how clean the tame was (100 = never hit), +20 for a perfect
        // meal, plus the enemy's rarity in the mod.
        public const int PerfectMealQuality = 20;

        public static int RarityQuality(EterniaGlobalNPC.EnemyRarity rarity)
        {
            switch (rarity)
            {
                case EterniaGlobalNPC.EnemyRarity.Uncommon:
                    return 5;
                case EterniaGlobalNPC.EnemyRarity.Rare:
                    return 10;
                case EterniaGlobalNPC.EnemyRarity.SuperRare:
                    return 20;
                case EterniaGlobalNPC.EnemyRarity.Legendary:
                    return 30;
                case EterniaGlobalNPC.EnemyRarity.Mythic:
                    return 40;
                case EterniaGlobalNPC.EnemyRarity.Ancient:
                    return 45;
                case EterniaGlobalNPC.EnemyRarity.Nightmare:
                    return 50;
                default:
                    return 0;
            }
        }

        public static int Quality(int clean, bool perfectMeal, EterniaGlobalNPC.EnemyRarity rarity) =>
            Math.Clamp(clean / 2 + (perfectMeal ? PerfectMealQuality : 0) + RarityQuality(rarity), 0, 100);

        // Quality 100 = +15% damage (D-053 section 8: "hasta +15 %").
        public const float DamagePerQuality = 0.0015f;

        // Every level past the first: +3% damage (a creature from before the Wall, at its
        // ceiling of 10, +27%). Added to the quality's share, not multiplied.
        public const float DamagePerLevel = 0.03f;

        public static float DamageBonus(int quality, int level) =>
            quality * DamagePerQuality + (Math.Max(1, level) - 1) * DamagePerLevel;

        public static int CreatureDamage(TameSpecies species, int quality, int level) =>
            (int)Math.Round(species.BaseDamage * (1f + DamageBonus(quality, level)));

        // LEVELS (D-053 rule 5, step 2): a creature grows by fighting -- every point of damage
        // it deals is a point of experience -- but only at a Beast Tamer's side. From level L to
        // L+1 it needs 100 x L x L: a creature from before the Wall reaches its 10 after 28,500
        // damage. Provisional, as the rest (step 9).
        public static int ExperienceToNext(int level) => 100 * level * level;

        // The name you give it, at most this long.
        public const int MaxNameLength = 16;

        public static string Grade(int quality) =>
            quality >= 90 ? "Perfect"
            : quality >= 70 ? "Fine"
            : quality >= 50 ? "Good"
            : quality >= 30 ? "Fair"
            : "Crude";
    }
}
