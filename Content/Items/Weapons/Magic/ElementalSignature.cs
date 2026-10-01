namespace Eternia.Content.Items.Weapons.Magic
{
    // THE ELEMENTAL ARSENAL'S SIGNATURES. Every elemental staff fires the one ElementalArsenalBolt,
    // and what makes it ITS bolt is the signature it carries in ai[1]: its look (each staff's own
    // missile, ElementalArsenalBolt.PreDraw) and what it does.
    //
    // 2026-09-24 (the Elementalist pass): fifteen staves fired one bolt and five tooltips promised
    // what it never did; the six that promised got a signature. 2026-10-01 (the owner: "las armas
    // hazlas unicas tambien para cada elemento ... y balancealas teniendo en cuenta el daño del
    // vanilla", choosing "Cada bastón único"): sixteen staves still fired one round dot in four
    // colours, and seven had no signature at all. EVERY staff has its own now, and its own missile:
    //
    //   Ember Spark       CINDERS     sheds burning cinders as it flies
    //   Spark Rod         FLASHPOINT  every third spark that strikes flares for 60% more
    //   Magma Tome        HELLFIRE    its fire is Hellfire
    //   Phoenix Staff     PHOENIX     bursts into flame where it lands
    //   Boreal Staff      SHARDS      the crystal breaks into two shards that fly on
    //   Glacial Scepter   GLACIER     a great crystal; one hit in five freezes a lesser foe
    //   Gale Scepter      CAROM       the blade bounces off walls and floors
    //   Storm Orb         RICOCHET    leaps to the next foe, twice
    //   Hurricane Staff   SQUALL      pierces five foes and hurls them back
    //   Granite Core      BOULDER     a stone thrown in an arc that rolls along the ground
    //   Seismic Scepter   AFTERSHOCK  the ground bursts under the foes nearest
    // and the staves of many elements, whose missile takes the form of YOUR element (four looks
    // each) -- the Elementalist's element, or each of the four in turn for anyone else:
    //   Elemental Apprentice Staff   APPRENTICE  every bolt that strikes fills the Elemental Link
    //   Elemental Sage Scepter       LORE        your element's FIRST staff's signature
    //   Grimoire of the Four Elements FOURFOLD   every fourth cast looses all four elements
    //   Cataclysm Staff              ATTUNED     your element's HARDMODE staff's signature
    //   Heart of Gaia                WORLDHEART  attuned, and fourfold
    // What a signature leaves behind -- a cinder, a shard, an icicle -- is a bolt too, with a
    // signature of its own.
    //
    // A burst never strikes every foe around: the nearest few. Phoenix and Aftershock struck every
    // foe within reach, like Earth's burst before 2026-10-01 -- in a pack, or on a worm's segments,
    // several times the staff.
    //
    // AWAKENED (2026-10-01, the owner: "esta habilidad afecta de diferente maneras a todas las armas
    // elementales"): while an Elementalist's INFUSION runs, every staff fires its own way -- the
    // bolt's ai[2] is 1 -- on top of what the infusion does to every missile (AwakenedTextOf).
    //
    // THE NUMBERS (tests/MagicDpsSourceSmokeTest.ps1): every staff sits between 0.85x and 1x the
    // damage per second of the vanilla magic weapon of its stage, counting what its signature adds
    // on ONE foe -- Flashpoint's flare (+20%) and Fourfold's fourth cast (+15%); the rest strike
    // other foes, or shape the flight.
    public static class ElementalSignature
    {
        public const int None = 0;
        public const int Hellfire = 1;     // Magma Tome
        public const int Phoenix = 2;      // Phoenix Staff
        public const int Glacier = 3;      // Glacial Scepter
        public const int Ricochet = 4;     // Storm Orb
        public const int Squall = 5;       // Hurricane Staff
        public const int Aftershock = 6;   // Seismic Scepter
        public const int Cinders = 7;      // Ember Spark
        public const int Flashpoint = 8;   // Spark Rod
        public const int Shards = 9;       // Boreal Staff
        public const int Carom = 10;       // Gale Scepter
        public const int Boulder = 11;     // Granite Core
        public const int Lore = 12;        // Elemental Sage Scepter
        public const int Apprentice = 13;  // Elemental Apprentice Staff
        public const int Fourfold = 14;    // Grimoire of the Four Elements
        public const int Attuned = 15;     // Cataclysm Staff
        public const int Worldheart = 16;  // Heart of Gaia
        public const int Cinder = 17;      // the Ember Spark's falling cinder
        public const int Icicle = 18;      // the Boreal Staff's shard (and its awakened icicle)
        public const int Count = 19;

        // --- Fire ---------------------------------------------------------------------------
        public const int CinderEvery = 8;            // a cinder every eight ticks of flight...
        public const float CinderShare = 0.2f;       // ...a fifth of the hit
        public const int CinderTicks = 50;
        public const float CinderGravity = 0.18f;

        public const int FlashpointEvery = 3;        // every third spark that strikes...
        public const float FlashpointBonus = 0.6f;   // ...flares for 60% more (+20% on one foe)
        public const int LeapLeaps = 1;              // awakened: the spark leaps to one more foe

        public const int HellfireTicks = 300;
        public const float AwakenedHellfireRadius = 80f;   // five tiles

        public const float PhoenixRadius = 80f;             // five tiles
        public const float PhoenixShare = 1f / 3f;
        public const int PhoenixTargets = 5;
        public const float AwakenedPhoenixRadius = 160f;    // ten tiles
        public const float AwakenedPhoenixShare = 2f / 3f;
        public const int AwakenedPhoenixTargets = 8;

        // --- Water --------------------------------------------------------------------------
        public const int ShardCount = 2;             // the crystal breaks into two shards...
        public const float ShardShare = 0.25f;       // ...a quarter of the hit each
        public const int IcicleCount = 4;            // awakened: four icicles...
        public const float IcicleShare = 0.3f;       // ...30% each
        public const int IcicleTicks = 60;

        public const float GlacierScale = 1.5f;
        public const int GlacierFreezeOneIn = 5;
        public const int GlacierFreezeTicks = 90;
        public const float AwakenedGlacierScale = 2f;       // and every hit freezes a lesser foe

        // --- Wind ---------------------------------------------------------------------------
        public const int CaromBounces = 2;

        public const int RicochetLeaps = 2;
        public const int AwakenedRicochetLeaps = 5;
        public const float RicochetRange = 320f;

        public const int SquallPierce = 5;
        public const float SquallKnockback = 3f;
        public const int AwakenedSquallPierce = 10;
        public const float AwakenedSquallKnockback = 6f;

        // --- Earth --------------------------------------------------------------------------
        public const float BoulderGravity = 0.3f;
        public const int BoulderFoes = 3;            // it rolls through three foes...
        public const int AwakenedBoulderFoes = 6;    // ...six, awakened, twice as big
        public const float AwakenedBoulderScale = 2f;
        public const float BoulderKnockback = 1.5f;
        public const int BoulderTicks = 240;

        // The rock burst every Earth bolt carries: a quarter of the hit onto the nearest three
        // within three tiles. AFTERSHOCK doubles the reach and the share, onto the nearest five
        // (awakened: nine tiles, three quarters, eight foes).
        public const float RockRadius = 48f;
        public const float RockShare = 0.25f;
        public const int RockTargets = 3;
        public const float AftershockRadius = 96f;
        public const float AftershockShare = 0.5f;
        public const int AftershockTargets = 5;
        public const float AwakenedAftershockRadius = 144f; // nine tiles
        public const float AwakenedAftershockShare = 0.75f;
        public const int AwakenedAftershockTargets = 8;

        // --- The staves of many elements ------------------------------------------------------
        public const float ApprenticeLink = 1f;      // Link a strike fills (never while infused)

        // FOURFOLD: the fourth cast (the second, awakened) looses all four elements, each at this
        // share of the hit.
        public const int FourfoldEvery = 4;
        public const float FourfoldShare = 0.4f;
        public const int AwakenedFourfoldEvery = 2;

        // --- AWAKENED: the staves of many bolts ---------------------------------------------
        public const int AwakenedEmberShots = 3;
        public const int AwakenedGaleShots = 2;
        public const float AwakenedShotShare = 0.6f;       // each of the Ember Spark's three, the Gale's two
        public const float AwakenedDualShare = 0.6f;       // the Sage's two elements, the Apprentice's two bolts (75% until the balance pass)

        // The FIRST staff of each element, whose signature the Sage carries (LORE)...
        public static int EarlyOf(int element) => element switch
        {
            0 => Cinders,
            1 => Shards,
            2 => Carom,
            _ => Boulder,
        };

        // ...and the HARDMODE staff of each, whose signature the attuned staves carry.
        public static int OfElement(int element) => element switch
        {
            0 => Phoenix,
            1 => Glacier,
            2 => Squall,
            _ => Aftershock,
        };

        // What a bolt of this signature DOES: the Sage's, the Cataclysm's and the Heart's do what
        // their element's staff does.
        public static int Behaviour(int signature, int element) => signature switch
        {
            Lore => EarlyOf(element),
            Attuned or Worldheart => OfElement(element),
            _ => signature,
        };

        // The staves of many elements: their missile has a look for each of the four.
        public static bool LooksByElement(int signature) =>
            signature is Lore or Apprentice or Fourfold or Attuned or Worldheart;

        public static string NameOf(int signature) => signature switch
        {
            Hellfire => "Hellfire",
            Phoenix => "Phoenix",
            Glacier => "Glacier",
            Ricochet => "Ricochet",
            Squall => "Squall",
            Aftershock => "Aftershock",
            Cinders => "Cinders",
            Flashpoint => "Flashpoint",
            Shards => "Shards",
            Carom => "Carom",
            Boulder => "Boulder",
            Lore => "Lore",
            Apprentice => "Apprentice",
            Fourfold => "Fourfold",
            Attuned => "Attuned",
            Worldheart => "Worldheart",
            _ => "",
        };

        public static string TextOf(int signature) => signature switch
        {
            Hellfire => "its fire is Hellfire",
            Phoenix => "bursts into flame where it lands, a third of the hit to the five foes nearest",
            Glacier => "a great crystal; one hit in five freezes a lesser foe",
            Ricochet => "leaps to the next foe, twice",
            Squall => "pierces five foes and hurls them back",
            Aftershock => "the ground bursts under the five foes nearest, twice as wide, for half the hit",
            Cinders => "sheds burning cinders as it flies, a fifth of the hit each",
            Flashpoint => "every third spark that strikes flares for 60% more",
            Shards => "the crystal breaks into two shards that fly on, a quarter of the hit each",
            Carom => "the blade bounces off walls and floors, twice",
            Boulder => "a stone thrown in an arc that rolls along the ground through three foes",
            Lore => "carries your element's first signature: the Ember Spark's cinders, the Boreal Staff's shards, the Gale Scepter's carom or the Granite Core's boulder",
            Apprentice => "every bolt that strikes fills your Elemental Link by 1",
            Fourfold => $"every fourth cast looses all four elements at once, at {(int)(FourfoldShare * 100)}% each",
            Attuned => "carries your element's hardmode signature: Phoenix, Glacier, Squall or Aftershock",
            Worldheart => $"attuned, and every fourth cast looses all four elements at {(int)(FourfoldShare * 100)}%, each with its own signature",
            _ => "",
        };

        // What a signature becomes while the infusion runs (the staves of many bolts say it
        // themselves: ElementalStaff.AwakenedText).
        public static string AwakenedTextOf(int signature) => signature switch
        {
            Hellfire => "its Hellfire spreads to every foe within 5 tiles",
            Phoenix => "the flame burst twice as wide, two thirds of the hit, the eight foes nearest",
            Glacier => "a crystal twice as great, and every hit freezes a lesser foe",
            Ricochet => "leaps to the next foe five times",
            Squall => "pierces ten foes and hurls them twice as far",
            Aftershock => "the ground bursts nine tiles wide under the eight foes nearest, for three quarters of the hit",
            Flashpoint => "the spark also leaps to one more foe",
            Shards => "the crystal breaks into four icicles, 30% each",
            Boulder => "a boulder twice as big that rolls through six foes",
            Fourfold => "every second cast looses all four elements",
            Attuned => "every bolt carries your element's awakened signature",
            Worldheart => "attuned to your awakened signature, and every second cast looses all four elements",
            _ => "",
        };

        // What every bolt of an element does, for anyone (ElementalArsenalBolt.OnHitNPC).
        public static string BaseTextOf(int element) => element switch
        {
            0 => "sets foes ablaze",
            1 => "soaks, with frostburn and a chill that slows",
            2 => "pierces one more foe",
            _ => "a quarter of the hit bursts onto the three foes nearest",
        };
    }
}
