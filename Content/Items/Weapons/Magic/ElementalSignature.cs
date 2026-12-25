namespace Eternia.Content.Items.Weapons.Magic
{
    // THE ELEMENTAL ARSENAL'S SIGNATURES: what makes each staff ITS staff, in words the player reads.
    //
    // 2026-12-24 (D-077, the owner: "quiero que cada arma no se sienta otra arma de la subclase si no que
    // se sienta una identidad por arma"): until then every staff fired the one ElementalArsenalBolt and its
    // signature was what that bolt carried. Now each has a way of casting of its own (ElementalStaff.Gesture,
    // Projectiles.Mage), and its signature says what to DO with it:
    //
    //   Ember Spark       SNAP        hang the dust in the air, then snap your fingers
    //   Spark Rod         CRACKERS    sow the floor, and one sets off the next
    //   Magma Tome        MAGMA       lava that runs along the ground
    //   Phoenix Staff     PHOENIX     one bird led by the cursor; it dies, and is born of its egg
    //   Boreal Staff      LANCES      they wait behind you while you hold, and fly when you let go
    //   Glacial Scepter   GLACIER     stand a wall, and break it onto them
    //   Gale Scepter      TAILWIND    the blade bounces off the walls, and throws you the other way
    //   Storm Orb         THUNDERHEAD a cloud over the cursor, charged by its own lightning
    //   Hurricane Staff   TORNADO     it walks, drags them in, and bursts
    //   Granite Core      ORBIT       stones that guard you, until you throw them
    //   Seismic Scepter   UPHEAVAL    what burrows under them comes up
    //   Elemental Apprentice Staff    RALLY      a ball to be batted back
    //   Elemental Sage Scepter        REACTION   two elements on one foe
    //   Grimoire of the Four Elements FOUR SEALS the order of its pages
    //   Cataclysm Staff               COMET      the longer the circle, the greater
    //   Heart of Gaia                 WORLD TREE it grows with every cast
    //
    // The ids are the bolt's as well (ai[1]). Three of them still fly: the Gale's blade (Carom), the
    // Glacial's crystal (Glacier) and what a lance breaks into (Icicle). The rest are the bolt's of old.
    //
    // A burst never strikes every foe around: the nearest few (2026-10-01).
    //
    // AWAKENED (2026-10-01, the owner: "esta habilidad afecta de diferente maneras a todas las armas
    // elementales"): while an Elementalist's INFUSION runs, every staff casts its own way (AwakenedTextOf).
    //
    // THE NUMBERS (tests/MagicDpsSourceSmokeTest.ps1): held without a thought, every staff sits between 0.85x
    // and 1x the damage per second of the vanilla magic weapon of its stage; played the way it asks, it does
    // better, never past 1.7x (D-025).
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
            Hellfire => "Magma",
            Phoenix => "Phoenix",
            Glacier => "Glacier",
            Ricochet => "Thunderhead",
            Squall => "Tornado",
            Aftershock => "Upheaval",
            Cinders => "Snap",
            Flashpoint => "Crackers",
            Shards => "Lances",
            Carom => "Tailwind",
            Boulder => "Orbit",
            Lore => "Reaction",
            Apprentice => "Rally",
            Fourfold => "Four Seals",
            Attuned => "Comet",
            Worldheart => "World Tree",
            _ => "",
        };

        private static string Of(float share) => $"{(int)(share * 100f + 0.5f)}%";

        // How it is played, the controls first.
        public static string TextOf(int signature) => signature switch
        {
            Hellfire => $"lava tipped in an arc at your cursor; where it lands it runs along the ground and burns whoever stands in it, {Of(MagmaTome.FlowShare)} of the hit twice a second",
            Phoenix => $"HOLD, and one firebird flies where your cursor leads; let go, and it dies in a burst of flame and leaves an egg. Fly the next over the egg and it is born again, {Of(PhoenixStaff.RebirthBonus)} stronger, twice at most",
            Glacier => $"RIGHT CLICK stands a wall of ice that slows whoever wades through it; break it with the scepter's own crystal and it flies on at them in {GlacialScepter.WallShards} shards. One hit in five freezes a lesser foe",
            Ricochet => $"a cloud follows your cursor and throws lightning on the foe beneath it; every bolt that strikes charges it, {StormOrb.MostCharge} at most. RIGHT CLICK spends the charge in one great bolt that leaps to {StormOrb.GreatLeaps} more",
            Squall => "HOLD, and a tornado walks the ground after your cursor, grows, and drags the lesser foes in; let go, and it bursts and throws them out",
            Aftershock => $"HOLD, and something burrows along the ground to your cursor, swelling for {(int)SeismicScepter.MostCharge} casts; let go, and it comes up as a crown of rock worth them all",
            Cinders => $"ember dust hangs in the air, and burns no one until your fingers snap. RIGHT CLICK hangs up to {EmberSpark.MostDust} puffs; click, and they go off one after another",
            Flashpoint => $"they bounce and roll with the fuse lit; one that goes off sets off those beside it, each link of the chain {Of(SparkRod.LinkBonus)} harder, {SparkRod.MostLinks} times at most",
            Shards => $"HOLD, and each cast hangs a lance of ice behind you, {BorealStaff.MostLances} at most; let go, and they fly one after another, all of them {Of(BorealStaff.LanceBonus)} harder for each one more. A lance breaks into two shards",
            Carom => $"the blade bounces twice off walls and floors, and throws YOU the other way: aim down to rise, back to dash. Cast in the air, it cuts {Of(GaleScepter.AirBonus)} deeper",
            Boulder => $"each cast calls a stone to circle you, {GraniteCore.MostRocks} at most; they grind what comes near and stop small shots. RIGHT CLICK throws them all",
            Lore => $"an element stays on the foe it strikes; strike it with another, and the two react for {Of(ElementalSageScepter.ReactionShare)} of the hit on all around: steam, firestorm, magma, blizzard, mud or sandstorm. RIGHT CLICK casts the four at once",
            Apprentice => $"the ball comes back from whatever it strikes; cast as it reaches you and you bat it, {Of(ElementalApprenticeStaff.BatBonus)} harder each time, and the third time it bursts. Every strike fills your Elemental Link by 1",
            Fourfold => "each cast hangs its seal over your head, and the fifth spends the four: their ORDER decides what comes. RIGHT CLICK turns the page",
            Attuned => "HOLD, and a circle opens in the sky over your cursor; let go, and a comet comes through it, worth all the casts it took and more. Then you rest, for as long as it was great",
            Worldheart => $"RIGHT CLICK plants the World Tree. Every cast makes it grow, through four ages, and it sheds its leaves on the foes about it, {Of(HeartOfGaia.LeafShare)} of the hit each",
            _ => "",
        };

        // What it becomes while the infusion runs.
        public static string AwakenedTextOf(int signature) => signature switch
        {
            Hellfire => "the lava runs twice as far, and burns half as long again",
            Phoenix => "a greater bird, and its burst half as wide again",
            Glacier => $"a crystal twice as great, every hit freezes a lesser foe, and the wall breaks into {GlacialScepter.AwakenedShards} more shards",
            Ricochet => "every bolt leaps to two more foes",
            Squall => "a taller, wider tornado",
            Aftershock => $"two lesser crowns come up beside the first, {Of(SeismicScepter.AwakenedShare)} each",
            Cinders => $"three puffs a cast, {Of(AwakenedShotShare)} each",
            Flashpoint => "every blast half as wide again",
            Shards => $"each lance breaks into four icicles, {Of(IcicleShare)} each",
            Carom => $"twin blades, {Of(AwakenedShotShare)} each",
            Boulder => "greater stones, that go through five foes when thrown",
            Lore => $"two elements a cast, {Of(AwakenedDualShare)} each: they react where they strike",
            Apprentice => $"two balls at once, {Of(AwakenedDualShare)} each",
            Fourfold => $"what the fifth cast brings is greater, and {Of(GrimoireOfFiveElements.AwakenedShare - 1f)} stronger",
            Attuned => $"the circle opens {Of(CataclysmStaff.AwakenedHaste - 1f)} sooner, and two lesser comets fall beside the first, {Of(CataclysmStaff.AwakenedShare)} each",
            Worldheart => "the tree grows twice as fast, and sheds a leaf more",
            _ => "",
        };

        // What every strike of an element does, for anyone (ElementalArsenalBolt.Touch).
        public static string BaseTextOf(int element) => element switch
        {
            0 => "sets foes ablaze",
            1 => "soaks, with frostburn and a chill that slows",
            2 => "pierces one more foe",
            _ => "a quarter of the hit bursts onto the three foes nearest",
        };
    }
}
