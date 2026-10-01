namespace Eternia.Content.Items.Weapons.Magic
{
    // THE ELEMENTAL ARSENAL'S SIGNATURES (2026-09-24, the Elementalist pass). Fifteen staves fired
    // one bolt and differed only in their numbers, and five tooltips promised what that bolt never
    // did: "fiery explosions", "giant crystals with a chance to freeze", "bolts that bounce between
    // foes", "rock pillars", "its whole playstyle changes". Every staff prints its element now, and
    // the ones that promised more carry a SIGNATURE -- the bolt's ai[1] -- that does it:
    //
    //   Magma Tome        HELLFIRE    its fire is Hellfire
    //   Phoenix Staff     PHOENIX     bursts into flame where it lands: a third of the hit around it
    //   Glacial Scepter   GLACIER     a great crystal; one hit in five freezes a lesser foe
    //   Storm Orb         RICOCHET    leaps to the next foe, twice
    //   Hurricane Staff   SQUALL      pierces five foes and hurls them back
    //   Seismic Scepter   AFTERSHOCK  the ground bursts twice as wide, for half the hit
    //   Grimoire of the Four Elements   FOURFOLD    every fourth cast looses all four elements
    //   Cataclysm Staff                 ATTUNED     your element's hardmode signature
    //   Heart of Gaia                   WORLDHEART  both: attuned, and fourfold with signatures
    //
    // The staves of many elements (the Sage, the Grimoire, the Cataclysm, the Heart) fire the
    // Elementalist's element and CYCLE through the four for anyone else -- the Sage's tooltip
    // always said "cycles"; it drew one at random. Four since 2026-10-01: Ice became Water,
    // Lightning went, and the Storm Orb's Ricochet is Wind's.
    //
    // AWAKENED (2026-10-01, the owner: "esta habilidad afecta de diferente maneras a todas las armas
    // elementales"): while an Elementalist's INFUSION runs, every elemental staff fires its own
    // way -- its bolt's ai[2] is 1 -- on top of what the infusion does to every missile:
    //   Ember Spark      three embers a cast           Spark Rod         LEAP: the spark leaps on
    //   Boreal Staff     ICICLES: the crystal bursts   Gale Scepter      twin air blades
    //   Granite Core     an AFTERSHOCK                 Magma Tome        its Hellfire spreads
    //   Elemental Sage   two elements a cast           Phoenix Staff     the burst twice as wide
    //   Glacial Scepter  twice as great, every hit freezes   Storm Orb   five leaps
    //   Hurricane Staff  ten pierced, hurled twice as far    Seismic Scepter  nine tiles of ground
    //   the Grimoire and the Heart: fourfold every second cast; the attuned: awakened signatures.
    public static class ElementalSignature
    {
        public const int None = 0;
        public const int Hellfire = 1;
        public const int Phoenix = 2;
        public const int Glacier = 3;
        public const int Ricochet = 4;
        public const int Squall = 5;
        public const int Aftershock = 6;
        public const int Leap = 7;        // the Spark Rod's, awakened
        public const int Icicles = 8;     // the Boreal Staff's, awakened

        public const int HellfireTicks = 300;
        public const float PhoenixRadius = 80f;
        public const float PhoenixShare = 1f / 3f;
        public const float GlacierScale = 1.5f;
        public const int GlacierFreezeOneIn = 5;
        public const int GlacierFreezeTicks = 90;
        public const int RicochetLeaps = 2;
        public const float RicochetRange = 320f;
        public const int SquallPierce = 5;
        public const float SquallKnockback = 3f;
        public const float AftershockRadius = 96f;
        public const float AftershockShare = 0.5f;

        // The base Earth burst every Earth bolt carries (Aftershock doubles both).
        public const float RockRadius = 48f;
        public const float RockShare = 0.25f;

        // FOURFOLD: the fourth cast looses all four elements, each at this share of the hit.
        public const int FourfoldEvery = 4;
        public const float FourfoldShare = 0.4f;

        // --- AWAKENED: the staves while the infusion runs ------------------------------------
        public const float AwakenedPhoenixShare = 2f / 3f;
        public const float AwakenedPhoenixRadius = 160f;   // ten tiles
        public const float AwakenedGlacierScale = 2f;      // and every hit freezes a lesser foe
        public const int AwakenedRicochetLeaps = 5;
        public const int AwakenedSquallPierce = 10;
        public const float AwakenedSquallKnockback = 6f;
        public const float AwakenedAftershockRadius = 144f; // nine tiles
        public const float AwakenedAftershockShare = 0.75f;
        public const float AwakenedHellfireRadius = 80f;   // five tiles
        public const int LeapLeaps = 1;
        public const int IcicleCount = 4;
        public const float IcicleShare = 0.3f;
        public const int AwakenedFourfoldEvery = 2;
        public const int AwakenedEmberShots = 3;
        public const int AwakenedGaleShots = 2;
        public const float AwakenedShotShare = 0.6f;       // each of the Ember Spark's three, the Gale's two
        public const float AwakenedDualShare = 0.75f;      // the Sage's two elements, the Apprentice's two bolts

        // The hardmode staff of each element, whose signature the attuned staves carry.
        public static int OfElement(int element) => element switch
        {
            0 => Phoenix,
            1 => Glacier,
            2 => Squall,
            _ => Aftershock,
        };

        public static string NameOf(int signature) => signature switch
        {
            Hellfire => "Hellfire",
            Phoenix => "Phoenix",
            Glacier => "Glacier",
            Ricochet => "Ricochet",
            Squall => "Squall",
            Aftershock => "Aftershock",
            Leap => "Leap",
            Icicles => "Icicles",
            _ => "",
        };

        public static string TextOf(int signature) => signature switch
        {
            Hellfire => "its fire is Hellfire",
            Phoenix => "bursts into flame where it lands, a third of the hit to every foe around it",
            Glacier => "a great crystal; one hit in five freezes a lesser foe",
            Ricochet => "leaps to the next foe, twice",
            Squall => "pierces five foes and hurls them back",
            Aftershock => "the ground bursts twice as wide, for half the hit",
            Leap => "the spark leaps to one more foe",
            Icicles => "the crystal bursts into four icicles",
            _ => "",
        };

        // What a signature becomes while the infusion runs.
        public static string AwakenedTextOf(int signature) => signature switch
        {
            Hellfire => "its Hellfire spreads to every foe within 5 tiles",
            Phoenix => "the flame burst twice as wide, at two thirds of the hit",
            Glacier => "a crystal twice as great, and every hit freezes a lesser foe",
            Ricochet => "leaps to the next foe five times",
            Squall => "pierces ten foes and hurls them twice as far",
            Aftershock => "the ground bursts nine tiles wide, for three quarters of the hit",
            Leap => "the spark leaps to one more foe",
            Icicles => "the crystal bursts into four icicles",
            _ => "",
        };

        // What every bolt of an element does, for anyone (ElementalArsenalBolt.OnHitNPC).
        public static string BaseTextOf(int element) => element switch
        {
            0 => "sets foes ablaze",
            1 => "soaks, with frostburn and a chill that slows",
            2 => "pierces one more foe",
            _ => "a quarter of the hit bursts onto foes close by",
        };
    }
}
