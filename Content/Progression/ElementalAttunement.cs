using Microsoft.Xna.Framework;

namespace Eternia.Content.Progression
{
    // THE ATTUNEMENT: what the Elementalist's casting buys -- "one element answers you, and it
    // answers whole" (the Awakening's line). The single source of the numbers; ElementalistPlayer
    // runs them, the affinity globals and the arsenal's bolt read them, ElementalAttunementUI shows
    // them.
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
    //                                around until 2026-10-01, at half the hit, from any magic
    //                                weapon: in a pack, or on a worm's segments, several times any
    //                                other element.
    //
    // THE ELEMENTAL LINK (2026-10-01, the owner's words: "entre mas tire un elemento ... su habilidad
    // cargue algo llamado enlace elemental ... cuando llegue al enlace elemental al 100 puedas
    // mejorar los misiles de manera visual y de daño, y esta habilidad afecta de diferente maneras a
    // todas las armas elementales"). Every spell that costs mana fills the Link -- any magic weapon
    // -- by the time it takes to cast. Full, the SKILL KEY spends it on an INFUSION: for eight seconds
    // (ten after Plantera, twelve after the Moon Lord) every missile you cast is your element's --
    // bigger, harder, and its own way -- and the Link does not fill while it lasts:
    //   INFERNO     (Fire)   wreathed in fire, a third bigger, and it EXPLODES: half the hit onto
    //                        every foe within four tiles, and Hellfire.
    //   TIDAL WAVE  (Water)  frozen water: it pierces two more foes, freezes a lesser foe one hit in
    //                        three, and every hit heals you a little.
    //   CYCLONE     (Wind)   it flies 60% faster and SEEKS the nearest foe, pierces three more, and
    //                        you cast a quarter faster.
    //   EARTHQUAKE  (Earth)  a stone, 40% bigger, that hurls back and breaks armour (Ichor), and
    //                        SHATTERS onto the three nearest foes; you stand 10 defense firmer.
    // And every missile hits harder by its element's share (InfusionDamage), grown by your MASTERY
    // (how long you have held your element) and by the tier. The elemental staves AWAKEN on top:
    // each fires its own way while the infusion lasts (ElementalSignature, ElementalStaff).
    // It replaced the ULTIMATE -- a blast around you by the mastery and the tier -- the same day.
    public static class ElementalAttunement
    {
        public const int Fire = 0;
        public const int Water = 1;
        public const int Wind = 2;
        public const int Earth = 3;
        public const int Count = 4;

        public static readonly string[] Names = { "Fire", "Water", "Wind", "Earth" };

        public static readonly string[] InfusionNames = { "INFERNO", "TIDAL WAVE", "CYCLONE", "EARTHQUAKE" };

        // The Elemental branch's chains, one per element, in ring order: your element is the one
        // you fed most (ElementalistPlayer.ElementFromTree). PassiveRegistry declares the nodes.
        public static readonly string[][] Chains =
        {
            new[] { "Kindling", "Ember Fury", "Pyromancer", "Wildfire" },
            new[] { "Ripple", "Undertow", "Frozen Tide", "Tidecaller" },
            new[] { "Zephyr", "Gale Force", "Tempest Winds", "Eye of the Storm" },
            new[] { "Stone Skin", "Tremor", "Tectonic", "Mountain Heart" },
        };

        // --- The Elemental Link -----------------------------------------------------------
        public const float LinkMax = 100f;

        // A cast fills it by the time it takes: ten seconds of casting fill it, whatever the staff
        // -- 3.7 for a staff of 22 ticks, 3 for one of 18. It was two and a tenth per point of mana
        // until the balance pass of 2026-10-01 (tools\sim_elemental_infusion.ps1): the late staves,
        // quick and costly, filled it in four seconds while the infusion lasted twenty -- always on,
        // not a window (the owner: "que eso dure solo un tiempo"). For the same reason the tiers no
        // longer fill it faster: they lengthen and strengthen the infusion.
        public const float LinkPerSecond = 10f;

        // --- Mastery: your element's level, from the casts made in it --------------------------
        // Level L takes MasteryStep x L x (L - 1) casts: 100 for the second, 1,000 for the fifth,
        // 4,500 for the tenth -- hours of play. It took fifty a level until 2026-10-01, the whole
        // ladder in a few minutes of casting. Every level past the first makes the infusion's
        // damage 5% stronger (x1.45 at the tenth).
        public const int MasteryStep = 50;
        public const int MaxLevel = 10;
        public const float MasteryPower = 0.05f;

        // --- The INFUSION -------------------------------------------------------------------
        public const int InfusionTicks = 480;          // eight seconds...
        public const int InfusionTierTicks = 120;      // ...two more after Plantera and after the Moon Lord
        public const int InfusionRest = 60;            // the key rests a second after one

        // What every infused missile hits harder by: Fire 30%, Water 20%, Wind 10%, Earth 30%. Wind
        // was 20% and Earth 40% until the balance pass: the Cyclone's haste multiplies on top of
        // Wind's share, and Earth outhit Fire, the boss element.
        public static readonly float[] InfusionDamage = { 0.30f, 0.20f, 0.10f, 0.30f };

        // INFERNO (Fire)
        public const float InfernoScale = 1.3f;
        public const float InfernoBlastShare = 0.5f;
        public const float PyromancerBlastShare = 0.15f;   // Pyromancer: the blast at 65%
        public const float InfernoBlastRadius = 64f;       // four tiles
        public const int InfernoHellfireTicks = 180;

        // TIDAL WAVE (Water)
        public const float TideScale = 1.15f;
        public const int TidePierce = 2;
        public const int TideFreezeOneIn = 3;
        public const int FrozenTideFreezeOneIn = 2;        // Frozen Tide: one hit in two
        public const int TideFreezeTicks = 60;
        public const float TideHeal = 0.01f;               // of your max life, a hit...
        public const int TideHealEvery = 20;               // ...three times a second at most
        public const int TidecallerHealMult = 2;           // Tidecaller: twice as much

        // CYCLONE (Wind)
        public const float CycloneVelocity = 1.6f;
        public const float CycloneSeekRange = 400f;        // twenty-five tiles
        public const float TempestWindsSeekRange = 560f;   // Tempest Winds: thirty-five
        public const float CycloneSeekTurn = 0.12f;
        public const int CyclonePierce = 3;
        public const float CycloneCastSpeed = 0.25f;
        public const float EyeCycloneCastSpeed = 0.10f;    // Eye of the Storm: 10% more

        // EARTHQUAKE (Earth)
        public const float QuakeScale = 1.4f;
        public const float QuakeKnockback = 2f;
        public const int QuakeShards = 3;
        public const int TectonicShards = 5;               // Tectonic: five
        public const float QuakeShardShare = 1f / 3f;
        public const float QuakeShardRadius = 80f;         // five tiles
        public const int QuakeIchorTicks = 300;
        public const int QuakeDefense = 10;
        public const int MountainQuakeDefense = 5;         // Mountain Heart: 5 more

        // AVATAR (the keystone): the infusion lasts a quarter longer, and its element's effect is
        // doubled -- the blast's share (up to the whole hit), the freeze's odds, the heal, the
        // pierce, the shards, the stance. It made you your element for six seconds after the
        // Ultimate until the infusion took the Ultimate's place; until the balance pass it lasted
        // half again as long and doubled the Cyclone's haste too (a Wind Elementalist cast 70%
        // faster, and the infusion ran four fifths of every fight).
        public const float AvatarDuration = 1.25f;
        public const int AvatarEffect = 2;

        // ELEMENTAL SURGE: when the infusion fades, a last surge.
        public const float SurgeDamage = 0.20f;
        public const int SurgeTicks = 300;

        // --- Your element on every hit (the infusion or not) -----------------------------------
        public const float FireDamage = 0.12f;
        public const int FireBurnTicks = 240;
        public const int EmberFuryBurnTicks = 360;
        public const float FireVsBurning = 1.15f;
        public const float PyromancerVsBurning = 1.30f;
        public const float WildfireRadius = 128f;          // Wildfire: a foe that dies burning sets eight tiles ablaze
        public const int WildfireBurnTicks = 300;

        public const int SoakTicks = 300;              // Wet: the soak shows
        public const int ChillTicks = 120;
        public const float ChillSlow = 0.40f;          // lesser foes move 40% less (bosses 15%)
        public const float DeepChillSlow = 0.55f;      // Undertow (bosses 20%)
        public const float BossChillSlow = 0.15f;
        public const float BossDeepChillSlow = 0.20f;
        public const int FreezeTicks = 45;             // a lesser foe frozen
        public const int FreezeOneIn = 8;
        public const int FrozenTideHitFreezeOneIn = 4; // Frozen Tide on every hit
        public const int WaterRegen = 2;               // a life a second, with magic in hand
        public const int TidecallerRegen = 4;          // Tidecaller: two more

        public const float WindManaCost = 0.15f;
        public const float WindCastSpeed = 0.15f;
        public const float WindMoveSpeed = 0.10f;
        public const float WindVelocity = 1.25f;
        public const float TempestWindsVelocity = 1.4f;
        public const float EyeCastSpeed = 0.10f;       // Eye of the Storm: +10% cast speed

        public const int EarthDefense = 12;
        public const float BurstShare = 0.5f;          // half the hit...
        public const int BurstTargets = 3;             // ...onto the nearest three foes...
        public const float BurstRadius = 96f;          // ...within six tiles (Tremor 7.5, Tectonic 9)
        public const float TremorBurstRadius = 120f;
        public const float TectonicBurstRadius = 140f;
        public const int MountainBurstTargets = 2;     // Mountain Heart: the rock burst reaches two more foes
        public const float MountainEndurance = 0.10f;  // ...and you take 10% less damage

        // --- The branch's plain shares the Elementalist reads ------------------------------------
        public const float FluxMasteryGain = 0.5f;         // Elemental Flux: mastery grows half again as fast
        public const float PrimordialTideCharge = 0.25f;   // Primordial Tide: every cast fills the Link 25% more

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

        // The Link a cast fills: the time it takes (its use time, in ticks).
        public static float LinkForCast(int useTime)
        {
            return LinkPerSecond * System.Math.Max(1, useTime) / 60f;
        }

        // The tier's hold on the infusion's damage: half again after Plantera, double after the
        // Moon Lord.
        public static float DamageMult(int tier)
        {
            return tier >= MechanicTier.Perfected ? 2f : tier >= MechanicTier.Deepened ? 1.5f : 1f;
        }

        // How long an infusion lasts at this tier, before the equipment and AVATAR.
        public static int InfusionTicksFor(int tier)
        {
            int steps = tier >= MechanicTier.Perfected ? 2 : tier >= MechanicTier.Deepened ? 1 : 0;

            return InfusionTicks + InfusionTierTicks * steps;
        }

        // What an infused missile hits harder by: the element's share, your mastery, the tier, and
        // the equipment's bonus on top.
        public static float InfusionPower(int element, int level, int tier, float bonus)
        {
            float mastery = 1f + MasteryPower * (System.Math.Clamp(level, 1, MaxLevel) - 1);

            return InfusionDamage[System.Math.Clamp(element, 0, Count - 1)] * mastery * DamageMult(tier) * (1f + bonus);
        }
    }
}
