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
    public static class ElementalSignature
    {
        public const int None = 0;
        public const int Hellfire = 1;
        public const int Phoenix = 2;
        public const int Glacier = 3;
        public const int Ricochet = 4;
        public const int Squall = 5;
        public const int Aftershock = 6;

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
