using Microsoft.Xna.Framework;

namespace Eternia.Content.Progression
{
    // THE ATTUNEMENT: what the Elementalist's casting buys -- "one element answers you, and it
    // answers whole" (the Awakening's line). The single source of the numbers; ElementalistPlayer
    // runs them, ElementalAttunementUI reads them.
    //
    // ONE ELEMENT (2026-10-01). The Elementalist cycled five elements with the mode key until the
    // owner chose "que el elementalista se especialice solo en un elemento", and kept the four
    // that are the elements -- "fuego agua viento y tierra" (Ice became Water, Lightning went). Of
    // the two ways to pick it, the owner chose the tree: YOUR ELEMENT IS THE CHAIN OF THE
    // ELEMENTAL BRANCH YOU FED MOST (Chains below; a tie goes to the chain you bought into first),
    // the way the branch you fed most picked the subclass. The Soul Reforge hands the points back
    // to choose again. There is no switching any more, and nothing that served it.
    //
    // YOUR ELEMENT reshapes EVERY magic weapon you cast:
    //   FIRE   damage, for bosses    +12% magic damage; every hit burns; more against what burns.
    //   WATER  control, and staying  every hit soaks and chills (a real slow), some freeze a lesser
    //          alive                 foe; you regenerate life.
    //   WIND   speed                 cheaper and faster casting, faster projectiles that pierce one
    //                                more foe; you move faster.
    //   EARTH  defense, crowds       +12 defense and no knockback with magic in hand; every hit
    //                                bursts rock onto the nearest few foes. It burst onto EVERY foe
    //                                around until today, at half the hit, from any magic weapon: in
    //                                a pack, or on a worm's segments, it was several times any other
    //                                element.
    //
    // THE CHARGE: every spell that costs mana fills it -- any magic weapon -- by rhythm and by
    // weight. Full, the SKILL KEY unleashes your element's ULTIMATE: real damage to everything
    // around you, grown by your MASTERY (the casts you have made in your element) and the tier:
    //   INFERNO     (Fire)   Hellfire on everything it burns; bosses take half again as much.
    //   TIDAL WAVE  (Water)  frostbite and a soak; lesser foes frozen solid, bosses chilled deep;
    //                        it heals you and every ally it reaches.
    //   CYCLONE     (Wind)   lesser foes blasted away and confused; you run faster for a while.
    //   EARTHQUAKE  (Earth)  120%, and armour shattered (Ichor).
    // The THUNDERSTORM (Lightning) is gone with its element; its place against bosses is Fire's.
    //   AWAKENED  (Wall)      the Ultimate as above.
    //   DEEPENED  (Plantera)  half again the damage over a wider ring.
    //   PERFECTED (Moon Lord) double the damage over a far wider ring.
    public static class ElementalAttunement
    {
        public const int Fire = 0;
        public const int Water = 1;
        public const int Wind = 2;
        public const int Earth = 3;
        public const int Count = 4;

        public static readonly string[] Names = { "Fire", "Water", "Wind", "Earth" };

        public static readonly string[] UltimateNames = { "INFERNO", "TIDAL WAVE", "CYCLONE", "EARTHQUAKE" };

        // The Elemental branch's chains, one per element, in ring order: your element is the one
        // you fed most (ElementalistPlayer.ElementFromTree). PassiveRegistry declares the nodes.
        public static readonly string[][] Chains =
        {
            new[] { "Kindling", "Ember Fury", "Pyromancer", "Wildfire" },
            new[] { "Ripple", "Undertow", "Frozen Tide", "Tidecaller" },
            new[] { "Zephyr", "Gale Force", "Tempest Winds", "Eye of the Storm" },
            new[] { "Stone Skin", "Tremor", "Tectonic", "Mountain Heart" },
        };

        // --- The charge -------------------------------------------------------------------
        public const float ChargeMax = 100f;

        // A cast: two, plus a tenth per point of mana it cost -- 3 for a 10-mana bolt, 4 for a
        // 20-mana tome, 6 for a 40-mana staff. Casting without pause, about ten seconds of a
        // cheap staff fills it, a little more of a heavy one.
        public const float ChargeBase = 2f;
        public const float ChargePerMana = 0.1f;

        // --- Mastery: your element's level, from the casts made in it --------------------------
        // Level L takes MasteryStep x L x (L - 1) casts: 100 for the second, 1,000 for the fifth,
        // 4,500 for the tenth -- hours of play. It took fifty a level until 2026-10-01, the whole
        // ladder in a few minutes of casting.
        public const int MasteryStep = 50;
        public const int MaxLevel = 10;

        // --- The Ultimate -----------------------------------------------------------------
        public const int UltimateBaseDamage = 200;
        public const float UltimatePerLevel = 0.10f;   // +10% per mastery level past the first
        public const float UltimateRadius = 320f;      // twenty tiles
        public const int UltimateRest = 120;           // the key rests two seconds after one

        public const int InfernoBurnTicks = 600;       // Hellfire
        public const float InfernoBossMult = 1.5f;     // bosses take half again as much
        public const int TideFrostbiteTicks = 480;
        public const int TideSoakTicks = 600;          // Wet
        public const int TideFreezeTicks = 120;        // lesser foes only
        public const int TideChillTicks = 300;         // what bosses get instead
        public const float TideHeal = 0.10f;           // of the max life of you and each ally reached
        public const float CycloneMult = 0.8f;
        public const int CycloneConfuseTicks = 240;
        public const float CycloneKnockback = 14f;
        public const int CycloneHasteTicks = 300;
        public const float QuakeMult = 1.2f;
        public const int QuakeIchorTicks = 600;

        // --- The branch: each chain's third node masters its Ultimate, its fourth crowns it ------
        public const float PyromancerInfernoMult = 1.3f;   // Pyromancer: the Inferno hits 30% harder
        public const int FrozenTideHoldMult = 2;           // Frozen Tide: the Tidal Wave holds twice as long
        public const float TempestWindsReach = 1.25f;      // Tempest Winds: the Cyclone reaches 25% further
        public const float TectonicQuakeMult = 1.3f;       // Tectonic: the Earthquake hits 30% harder
        public const float WildfireRadius = 128f;          // Wildfire: a foe that dies burning sets eight tiles ablaze
        public const int WildfireBurnTicks = 300;
        public const int TidecallerHealMult = 2;           // Tidecaller: the Tidal Wave heals twice as much
        public const int TidecallerRegen = 4;              // ... and two more life a second
        public const float EyeCastSpeed = 0.10f;           // Eye of the Storm: +10% cast speed
        public const float EyeCycloneMult = 1.5f;          // ... and the Cyclone hits half again as hard
        public const int MountainBurstTargets = 2;         // Mountain Heart: the rock burst reaches two more foes
        public const float MountainEndurance = 0.10f;      // ... and you take 10% less damage
        public const float FluxMasteryGain = 0.5f;         // Elemental Flux: mastery grows half again as fast
        public const float PrimordialTideCharge = 0.25f;   // Primordial Tide: every cast charges 25% more

        // ELEMENTAL SURGE (the merge, 2026-10-01): your Ultimate leaves a surge. It was Momentum
        // Shift's and Grand Attunement's, given by every switch.
        public const float SurgeDamage = 0.20f;
        public const int SurgeTicks = 300;

        // AVATAR (the keystone, 2026-10-01; it was CATACLYSM, all five Ultimates at once): your
        // Ultimate makes you your element for six seconds.
        //   Fire   every hit bursts into flame -- a third of it onto the foes around -- and burns
        //          with Hellfire.
        //   Water  every hit heals you (1% of your life, three times a second at most) and freezes
        //          a lesser foe one time in three.
        //   Wind   a quarter faster casting and running, and two more foes pierced.
        //   Earth  +20 defense, and the rock burst reaches six foes.
        public const int AvatarTicks = 360;
        public const float AvatarFlameShare = 1f / 3f;
        public const float AvatarFlameRadius = 80f;
        public const float AvatarHeal = 0.01f;
        public const int AvatarHealEvery = 20;
        public const int AvatarFreezeOneIn = 3;
        public const float AvatarWindHaste = 0.25f;
        public const int AvatarWindPierce = 2;
        public const int AvatarEarthDefense = 20;
        public const int AvatarBurstTargets = 6;

        // --- Your element on every hit --------------------------------------------------------
        public const float FireDamage = 0.12f;
        public const int FireBurnTicks = 240;
        public const int EmberFuryBurnTicks = 360;
        public const float FireVsBurning = 1.15f;
        public const float PyromancerVsBurning = 1.30f;

        public const int SoakTicks = 300;              // Wet: the soak shows
        public const int ChillTicks = 120;
        public const float ChillSlow = 0.40f;          // lesser foes move 40% less (bosses 15%)
        public const float DeepChillSlow = 0.55f;      // Undertow (bosses 20%)
        public const float BossChillSlow = 0.15f;
        public const float BossDeepChillSlow = 0.20f;
        public const int FreezeTicks = 45;             // a lesser foe frozen
        public const int FreezeOneIn = 8;
        public const int FrozenTideFreezeOneIn = 4;
        public const int WaterRegen = 2;               // a life a second, with magic in hand

        public const float WindManaCost = 0.15f;
        public const float WindCastSpeed = 0.15f;
        public const float WindMoveSpeed = 0.10f;
        public const float WindVelocity = 1.25f;
        public const float TempestWindsVelocity = 1.4f;

        public const int EarthDefense = 12;
        public const float BurstShare = 0.5f;          // half the hit...
        public const int BurstTargets = 3;             // ...onto the nearest three foes...
        public const float BurstRadius = 96f;          // ...within six tiles (Tremor 7.5, Tectonic 9)
        public const float TremorBurstRadius = 120f;
        public const float TectonicBurstRadius = 140f;

        public const float ArcFraction = 1f / 3f;      // a lightning bolt's arc (the old bolts keep it)
        public const float AffinityArcFraction = 0.5f; // ... from mastery 2

        public static Color ColorOf(int element)
        {
            return element switch
            {
                Fire => new Color(255, 110, 50),
                Water => new Color(70, 150, 255),
                Wind => new Color(150, 240, 170),
                Earth => new Color(210, 160, 100),
                _ => Color.White,
            };
        }

        // The casts level L takes in all.
        public static int CastsForLevel(int level)
        {
            return MasteryStep * level * (level - 1);
        }

        public static int LevelOf(int casts)
        {
            int level = 1;

            while (level < MaxLevel && casts >= CastsForLevel(level + 1))
            {
                level++;
            }

            return level;
        }

        public static float ChargeForCast(int mana)
        {
            return ChargeBase + ChargePerMana * System.Math.Max(0, mana);
        }

        public static float DamageMult(int tier)
        {
            return tier >= MechanicTier.Perfected ? 2f : tier >= MechanicTier.Deepened ? 1.5f : 1f;
        }

        public static float RadiusMult(int tier)
        {
            return tier >= MechanicTier.Perfected ? 1.6f : tier >= MechanicTier.Deepened ? 1.3f : 1f;
        }

        // The Ultimate's damage at this mastery level and tier, before the element's own share
        // and the equipment.
        public static int UltimateDamage(int level, int tier)
        {
            float mastery = 1f + UltimatePerLevel * (System.Math.Clamp(level, 1, MaxLevel) - 1);

            return (int)(UltimateBaseDamage * mastery * DamageMult(tier));
        }
    }
}
