using System;

using Terraria.ModLoader;

using Eternia.Content.Globals;
using Eternia.Content.Items.Weapons.Promotion;
using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Progression;

namespace Eternia.Content.Taming
{
    // The numbers of taming (D-053, docs/beast-tamer-taming.md section 1). One place, so the
    // floating texts, the Stable (step 2) and the guide read the same values (D-040). The
    // quality and damage figures are provisional: the simulation (step 9) fixes them.
    public static class TamingRules
    {
        // A Summoner's whip strike SUBDUES a creature at or below this fraction of its life. With its
        // food in the bag the strike never kills it: it leaves it at 1 life at least.
        public const float SubdueLife = 0.20f;

        // How long it stays down before it wakes and fights again.
        public const int SubdueTicks = 30 * 60;

        // Without its food nothing keeps it alive once it is down -- a Summoner who farms bats goes on
        // farming them -- but for this first moment: the lash that is already coming does not take
        // it before you see it on the ground (D-089).
        public const int MercyTicks = 90;

        // How long after a summon's or a whip's strike a creature that goes under the line by itself, bleeding or burning, still
        // falls for whoever struck it (D-093).
        public const int ClaimTicks = 8 * 60;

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

        // LEVELS (step 8, D-053 section 8: "hasta +15 %"): a creature at its species' ceiling hits
        // 15% harder, spread evenly over the levels between -- a bat reaches it at 10, a Star Dragon
        // at 30. Added to the quality's share, not multiplied: a perfect creature at its ceiling,
        // +30%. Until 2026-12-08 every level gave +3%, so a Star Dragon at its 30 hit 87% harder and
        // the base numbers could not be weighed against vanilla.
        public const float LevelDamageCap = 0.15f;

        public static float LevelShare(int level, int maxLevel) =>
            maxLevel <= 1 ? 0f : LevelDamageCap * (Math.Clamp(level, 1, maxLevel) - 1) / (maxLevel - 1);

        public static float DamageBonus(int quality, int level, int maxLevel) =>
            quality * DamagePerQuality + LevelShare(level, maxLevel);

        public static int CreatureDamage(TameSpecies species, int quality, int level) =>
            (int)Math.Round(species.BaseDamage * (1f + DamageBonus(quality, level, species.MaxLevel)));

        // HOW OFTEN A CREATURE STRIKES (step 8; tests/BeastDpsSourceSmokeTest weighs every species
        // with these): a biter, a flyer or a swimmer touches one foe every ContactHitCooldown ticks
        // (its own clock: two small ones in a slot both strike), and the Hornet, a Shooter, stings
        // every StingTicks -- 45 until 2026-12-08, a quarter of the Flinx Staff it stands beside.
        public const int ContactHitCooldown = 20;
        public const int StingTicks = 30;

        // LEVELS (D-053 rule 5, step 2): a creature grows by fighting -- every point of damage
        // it deals is a point of experience -- but only at a Beast Tamer's side. From level L to
        // L+1 it needs 100 x L x L: a creature from before the Wall reaches its 10 after 28,500
        // damage. Provisional, as the rest (step 9).
        public static int ExperienceToNext(int level) => 100 * level * level;

        // The name you give it, at most this long.
        public const int MaxNameLength = 16;

        // LIFE (D-053 rule 7, step 3). A creature's life is a share of YOUR maximum life by its
        // size -- small 40%, normal 70%, large 120%, huge 160% -- and +3% for every level past the first. It
        // grows with you; what leaves an old creature behind is its ceiling of damage, not its life.
        // Provisional, as the rest (step 9).
        public const float SmallLifeShare = 0.40f;
        public const float NormalLifeShare = 0.70f;
        public const float LargeLifeShare = 1.20f;
        public const float HugeLifeShare = 1.60f;
        public const float LifePerLevel = 0.03f;

        public static float SizeLifeShare(float slots) =>
            slots < 1f ? SmallLifeShare : slots > SummonSize.Large ? HugeLifeShare : slots > 1f ? LargeLifeShare : NormalLifeShare;

        // lifeMult: the Beast branch's Thick Hide (1 without it).
        public static int MaxLife(TameSpecies species, int level, int ownerLifeMax, float lifeMult = 1f) =>
            Math.Max(1, (int)Math.Round(
                ownerLifeMax * SizeLifeShare(species.Slots) * (1f + (Math.Max(1, level) - 1) * LifePerLevel) * lifeMult));

        // After a blow it cannot be hurt again for this long: a second. A player has 40 ticks, but a
        // player dodges; a creature fights pressed against its foe. With 40, a leader that kept
        // touching the boss of its stage fainted in 8-15 s (3-6 s in Expert), the tamer whip hardly
        // keeping up (step 9, toolssim_beast_primal.ps1).
        public const int HurtImmuneTicks = 60;

        // What a blow costs it, the game's own sums (Projectile.Damage, read off tModLoader.dll): a
        // hostile shot hits for twice its damage, a body for its damage; the defence of the
        // creature it was takes half its value off, as it does for an NPC.
        public const int HostileShotMultiplier = 2;

        public static int BlowDamage(int damage, int defense) => Math.Max(1, damage - defense / 2);

        // The Phoenix (step 5): once per call, the blow that would make it faint burns it up and
        // it is reborn with this share of its life (the wild one comes back with the same share).
        public const float RebornLife = 0.5f;

        // THE TAMER WHIPS (D-053 rule 8): the lash heals every creature of yours it passes over, once
        // a swing, by a share of its life. They hit foes softer than the combat whips (Bloodfang,
        // Feral, Savage, Alpha's), which heal nothing. A fainted creature is not out: only its food
        // brings it back (FEED, in the Stable).
        public const float BeastWhipHeal = 0.06f;
        public const float BeastcallerHeal = 0.08f;
        public const float WildmendHeal = 0.10f;

        public static float WhipHeal(int itemType)
        {
            if (itemType == ModContent.ItemType<BeastWhip>())
            {
                return BeastWhipHeal;
            }

            if (itemType == ModContent.ItemType<BeastcallerWhip>())
            {
                return BeastcallerHeal;
            }

            if (itemType == ModContent.ItemType<WildmendLash>())
            {
                return WildmendHeal;
            }

            return 0f;
        }

        // "6": a whip's heal as its tooltip prints it ("{0}% of their life").
        public static int WhipHealPercent(int itemType) => (int)Math.Round(WhipHeal(itemType) * 100f);

        // THE BEAST BRANCH (D-053 step 6): what its nodes turn of taming, life and healing for the
        // Beast Tamer (BeastTamerPlayer.ApplyBranch reads them every frame; the cards quote these
        // numbers, and BeastBranchSourceSmokeTest pins them).

        // Gentle Hand: a creature can be subdued at 30% of its life, not 20%.
        public const float GentleHandSubdueLife = 0.30f;

        public static float SubdueLifeFor(bool gentleHand) => gentleHand ? GentleHandSubdueLife : SubdueLife;

        // Patient Hunter: a subdued creature stays down 45 seconds, not 30, and eats twice as fast.
        public const int PatientSubdueTicks = 45 * 60;
        public const float PatientMealSpeed = 2f;

        public static int SubdueTicksFor(bool patient) => patient ? PatientSubdueTicks : SubdueTicks;

        // Mending Lash: the tamer whips heal half again as much.
        public const float MendingLashMult = 1.5f;

        // Thick Hide: your creatures have 15% more life.
        public const float ThickHideLife = 0.15f;

        // Seasoned Pack: your creatures gain experience 50% faster.
        public const float SeasonedPackExperience = 1.5f;

        public static string Grade(int quality) =>
            quality >= 90 ? "Perfect"
            : quality >= 70 ? "Fine"
            : quality >= 50 ? "Good"
            : quality >= 30 ? "Fair"
            : "Crude";
    }
}
