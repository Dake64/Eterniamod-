using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Systems
{
    // D-060: every weapon has its own design, and it moves -- a drop of blood falls, a glint climbs
    // the blade, a rune smoulders. The art is a vertical strip of frames drawn by the tools/gen_*.ps1
    // scripts; this table registers each strip the way ExampleMod's soul does
    // (Main.RegisterItemAnimation + ItemID.Sets.AnimatesAsSoul). Checked in tModLoader.dll 1.4.4.9:
    // the held item (PlayerDrawLayers.DrawPlayer_27_HeldItem -> Player.GetItemDrawFrame), the
    // inventory slot (ItemSlot.DrawItemIcon) and the item on the ground (Main.DrawItem_GetBasics,
    // with AnimatesAsSoul) all draw Main.itemAnimations' current frame; so do the mod's own draws
    // (HeldItemOnBackLayer, EterniaAffixGlobalItem, BossLogUI).
    //
    // WeaponAnimationSourceSmokeTest keeps this table and the PNGs in step: every listed PNG is
    // exactly Frames frames tall, and every weapon strip is listed.
    public class WeaponAnimationSystem : ModSystem
    {
        // Item class name, frames in its strip, ticks each frame shows.
        public static readonly (string Name, int Frames, int Ticks)[] Animated =
        {
            // tools/gen_swords.ps1
            ("TrainingBlade", 4, 10),        // the ribbon on the guard flutters
            ("SerratedIronBlade", 4, 8),     // a drop of blood falls off the last tooth
            ("SilverlightRapier", 4, 6),     // a glint climbs to a star at the point
            ("HuntersWarblade", 4, 10),      // the blood runs down the groove
            ("CorruptorsRipper", 4, 8),      // cursed vein pulses, the eye blinks, the tip burns
            ("DreadReaver", 4, 9),           // the inner edge breathes crimson
            ("Thornrender", 4, 8),           // sap gathers on a thorn and falls
            ("BonewardenSabre", 4, 9),       // the cord of blood smoulders, the skull's eyes kindle
            ("ReveniteCleaver", 4, 10),      // the heart in the blade beats, its veins fill
            ("MoltenGutripper", 4, 7),       // the heat runs up the crack
            ("BloodletterBlade", 4, 6),      // blood runs the temper line
            ("QuicksilverFang", 4, 7),       // a ripple runs the liquid edge, a bead drips
            ("SanguineCleaver", 4, 9),       // the three wells fill, one a frame (the charge)
            ("HallowedBloodletter", 4, 8),   // the facets' colours climb the blade
            ("NullsteelReaver", 4, 9),       // the broken pieces float, the void burns between them
            ("ChlorophyteHemoblade", 4, 9),  // the red veins beat
            ("TitansGutcleaver", 4, 10),     // a rune wakes at a time, then all: the quake
            ("CrimsonRequiem", 4, 7),        // light flows up the rib, a loose petal drifts
            ("Exsanguinator", 4, 9),         // the barrel fills with blood
            ("SoulforgedSabre", 4, 8),       // the caged Soul pulses, its light runs to the point
            ("SoulforgedGreatsaber", 4, 8),  // the cells fill, one a frame (its shots)

            // tools/gen_guns.ps1 -- the Gunslinger
            ("ScrapPistol", 5, 10),          // in hand, a STATE: its rounds two by two, and then it falls apart
            ("TwinDerringer", 4, 7),         // in hand, a STATE: how hot the two of them are in turn
            ("RattlerSMG", 4, 8),            // the rattle shakes; the last is the basket with nobody in it
            ("Chatterbox", 4, 6),            // in hand, a STATE: shut, hungry, firing, fed
            ("Autoloader", 4, 7),            // the drum turns a shell a shot; the last is off the ground
            ("MythrilRipper", 4, 8),         // in hand, a STATE: the cylinder turned, swung out, shining
            ("Suppressor", 4, 8),            // the slide back, a case out; the last two are the shadow shot
            ("HellfireRepeater", 4, 7),      // two frames cold, two with the coal in the chamber
            ("FrostSweeper", 4, 8),          // in hand, a STATE: the ice it has grown since its last blast
            ("ChlorophyteAutogun", 4, 9),    // the bud breathes; the last is its calyx, planted
            ("SpectralShredder", 4, 8),      // the soul flickers in its lantern; the last is dark (it is out)
            ("VortexRipper", 4, 6),          // the rings turn; then stand wide (stasis); then full
            ("TwinVortexSMG", 4, 7),         // the helix turns a quarter a shot
            ("StormMinigun", 4, 6),          // the six barrels go round, a step a shot
            ("SingularityBarrage", 4, 6),    // the black hole's disc turns, a step a shot
            ("TrainingPistol", 4, 10),       // the cylinder turns a chamber a shot; the last is the duel

            // tools/weapons/LabGuns.js -- the nine guns of the lab; their frames are what they hold
            ("CoilPistol", 4, 7),            // a coil wakes for every coin in the air
            ("SparkCarbine", 4, 6),          // the battery fills, and jumps from tine to tine
            ("ElectromagneticRifle", 4, 7),  // the magnets up and red, or down and blue; the field as it fires
            ("ExperimentalPhotonRifle", 4, 6), // two colours in the glass, four, the rainbow
            ("ExperimentalPlasmaShotgun", 4, 7), // the jar fills, a pump at a time
            ("PulseLauncher", 4, 8),         // the lamps of its trigger box, the aerial up
            ("RailgunPrototype", 4, 8),      // the charge creeps along the open rails
            ("TeslaRepeater", 4, 6),         // a coil less on its rail for each one out
            ("UnstablePlasmaCannon", 4, 9),  // the window dim, half, full, and white

            // tools/weapons/EnergyGuns.js -- the Energy Gunner; their frames are what they hold (D-078)
            ("BeamPistol", 4, 6),            // the beam cools after a shot; the quillons out, a sabre
            ("PhotonBlaster", 4, 7),         // three lamps, a step of the charge each
            ("PulseSMG", 4, 5),              // the needle of the boiler, and steam when it is full
            ("PlasmaCarbine", 4, 6),         // the glass fills with the drops on the foe
            ("LaserRifle", 4, 6),            // the ruby lit a third a shot, white for the line
            ("IonRifle", 4, 8),              // a lamp for every three hits, then the dish calls
            ("TeslaCannon", 4, 6),           // lightning climbs the coil; bare while the ball is out
            ("ArcCannon", 4, 6),             // an arc climbs the ladder while the stream is out
            ("PlasmaShotgun", 4, 7),         // a window for every shot it has eaten
            ("FusionRifle", 4, 6),           // light walks between the arms as the cells fill
            ("PulseAccelerator", 4, 5),      // a ring lit for a gear
            ("RailgunMkII", 4, 8),           // the rack empties as its rods go out
            ("NovaCannon", 4, 7),            // the rays lit as the little sun grows
            ("HyperBeam", 4, 5),             // the two hands open round what they gather
            ("NeutronLauncher", 4, 7),       // the star in its claws; empty while the heavy one is out
            ("QuantumRifle", 4, 8),          // a key spent for every door
            ("SingularityRifle", 4, 6),      // the hole in its ring; what the other one ate
            ("StellarRailgun", 4, 9),        // the constellation joins up, star by star
            ("CelestialBeam", 4, 7),         // the crystal in its halo, and the rainbow
            ("AntimatterCannon", 4, 7),      // two tanks, each empty while its half is out
            ("EterniaReactorCannon", 4, 7),  // the hull opens over its cores
            ("EnergySidearm", 4, 8),         // the four cells of the clip go out

            // tools/gen_bows.ps1 -- the Ranger's bows and the Archer's
            ("TrainingBow", 5, 11),          // drawn: its clicker snaps up
            ("HuntersBranch", 5, 10),        // drawn: its leaves shake
            ("WoodlandLongbow", 5, 11),      // drawn: the flower opens
            ("FalconBow", 5, 10),            // drawn: it folds its wings
            ("WindWhisper", 5, 8),           // drawn: the air streams off it
            ("JungleStinger", 5, 9),         // drawn: its wings go up, venom on the stings
            ("CorruptHunter", 5, 10),        // drawn: the orb fills, its eyes open
            ("CrimsonHunter", 5, 8),         // drawn: the heart fills, the ribs open
            ("MoltenLongbow", 5, 9),         // drawn: the fire climbs to the tips
            ("ReveniteLongbow", 5, 11),      // drawn: the soul-stones light one by one
            ("MythrilPrecisionBow", 5, 9),   // drawn: its wheels turn, its sight comes on
            ("Frostpiercer", 5, 9),          // drawn: crystals break out of its back
            ("ChlorophyteSniperBow", 5, 10), // drawn: the bulb opens on its eye
            ("EclipseRecurve", 5, 10),       // drawn: the dark goes over the sun
            ("TempleJudgement", 5, 10),      // drawn: the glyphs light, then the face
            ("DragonboneBow", 5, 9),         // drawn: the skull opens its jaws
            ("CelestialHorizon", 5, 9),      // drawn: the four stars come out
            ("EternalHorizon", 5, 10),       // drawn: the sun comes up over the line
            ("NullsteelRepeater", 4, 8),     // in hand, a STATE: its string, and its cable out
            ("Longbow", 5, 12),              // drawn: a silk band goes white with every breath
            ("ResonantCrossbow", 4, 8),      // the tuning fork rings, a note rises

            // tools/gen_magic.ps1 -- the Cursed Mage's, the Infinity Mage's, the Elementalist's, the Mage's
            ("InitiatesGrimoire", 6, 10),    // STATE: the nails in the straw doll
            ("CursedApprenticeTome", 3, 7),  // STATE: the word on its lips
            ("VoidRod", 6, 8),               // the mouth breathes; STATE: a mouth out, both out
            ("EclipseStaff", 5, 7),          // STATE: how grown the black sun is
            ("ForbiddenTome", 5, 8),         // it drools and rolls its eye; STATE: its jaws open
            ("AbyssalCodex", 5, 8),          // the skull's sockets burn; STATE: the skull gone
            ("CursedStaff", 5, 6),           // the fire flickers; STATE: how much of it is out in the world
            ("GrimoireOfSin", 7, 9),         // STATE: the sin on the wheel
            ("TomeOfTheAbyss", 5, 8),        // the arms sway; STATE: gone out, an eye in the pool
            ("DoomOrb", 5, 9),               // the eye in the orb looks round; STATE: the beast let out
            ("BookOfCollapse", 4, 7),        // its boards close on a seed of light
            ("ScepterOfTheEnd", 5, 9),       // STATE: the sand run through the glass
            ("NecronomiconOfEternia", 5, 8), // its dead go up; STATE: awake, in the domain
            ("ApprenticeWand", 4, 9),        // the light gathers at the brush, and drops
            ("ManaSpark", 5, 8),             // STATE: how many of its four lights burn
            ("StarlitWand", 5, 8),           // STATE: how many of its stars hang in the sky
            ("WellspringTome", 5, 9),        // STATE: how full the cup stands
            ("ArcaneSiphon", 4, 9),          // STATE: how many of its throats drink
            ("RecursionScepter", 4, 8),      // STATE: how deep the crystals have been split
            ("Loopstaff", 4, 7),             // STATE: how hot it runs, a third a ring
            ("BoundlessOrb", 5, 8),          // the disc turns; STATE 4: the hole is out
            ("CodexOfTheInfinite", 4, 9),    // STATE: how far it stands open, by its gates
            ("EmberSpark", 4, 7),            // the ember under the fingers breathes
            ("SparkRod", 4, 6),              // the fuse at the end of the string spits
            ("BorealStaff", 5, 7),           // a glint goes from lance to lance
            ("GraniteCore", 6, 9),           // in hand, a STATE: the stones gone from round the core
            ("GaleScepter", 4, 7),           // the wings beat, the ribbons fly
            ("MagmaTome", 4, 7),             // the lava brims and runs over
            ("ElementalSageScepter", 4, 9),  // the four elements ride their hoops
            ("ElementalApprenticeStaff", 4, 10),// in hand, a STATE: your element
            ("PhoenixStaff", 4, 6),          // the phoenix beats its wings
            ("GlacialScepter", 4, 8),        // a glint sweeps the ice
            ("StormOrb", 4, 8),              // in hand, a STATE: its charge
            ("HurricaneStaff", 4, 6),        // a wave rolls across the fan
            ("SeismicScepter", 4, 9),        // in hand, a STATE: the hand closing
            ("GrimoireOfFiveElements", 4, 12),// in hand, a STATE: the page it is open at
            ("CataclysmStaff", 4, 8),        // in hand, a STATE: how far the circle is open
            ("HeartOfGaia", 4, 14),          // in hand, a STATE: the season of its last cast
            ("ReveniteScepter", 5, 8),       // in hand, a STATE: the nails that are out
            ("NullsteelScepter", 2, 16),     // in hand, a STATE: its sphere in, and out

            // The Summoner's: the whips from tools/weapons (SummonerWhips.js, ThornLash.js; drawn again for D-078), the rest
            // from tools/gen_summon_items.ps1: grimoires, drone kits, legion standards,
            // the old pack's keepsakes and the Tamer's Whistle
            ("TrainingWhip", 4, 9),            // the hank of rope sways and its knot swings
            ("LeatherLash", 4, 8),             // the noose opens and closes
            ("ThornLash", 4, 8),               // a wave climbs the bramble, venom drips off the sting
            ("BloodfangWhip", 4, 8),           // the spine flexes, a drop runs down the fang
            ("MoltenLash", 4, 7),              // heat runs round the ring of chain
            ("ReveniteLash", 4, 8),            // its red stones wake one by one, the soul turns in the hook
            ("NullsteelLash", 4, 7),           // the rift opens and closes round the blade
            ("BeastcallerWhip", 4, 9),         // the lash swings under the horn
            ("FeralLash", 4, 8),               // the two whips cross and part
            ("SavageLash", 4, 7),              // the coils tighten, the jaws open
            ("AlphasLash", 4, 6),              // the wolf snarls, its mane of fire licks back
            ("FusionLash", 4, 6),              // the souls run down the thread into the ball
            ("LegionLash", 4, 7),              // a light runs round the laurel, the pennant flies
            ("CircuitLash", 4, 6),             // light runs round the reel to the plug
            ("OmegaLash", 4, 5),               // light runs along the route, the drone flies it
            ("WildmendLash", 4, 9),            // the fern uncurls, its flowers open in turn
            ("GrimoireOfDeath", 4, 8),         // a soul rises off the skull
            ("BeginnerNecromancyBook", 4, 10), // a little skull bobs up out of the gutter
            ("ArcaneGrimoire", 4, 8),          // a mote runs round the floating runes
            ("CommanderGrimoire", 4, 9),       // the quill sways
            ("DeadKingGrimoire", 4, 9),        // the crown floats, its jewel catches the light
            ("LichGrimoire", 4, 8),            // drops of life are drawn up into the phylactery
            ("PlagueGrimoire", 4, 6),          // flies circle the book
            ("SacrificeGrimoire", 4, 8),       // blood runs off the pierced heart
            ("SwarmGrimoire", 4, 6),           // tiny bats wheel over the pages
            ("TitanGrimoire", 4, 9),           // the skull's jaw drops and shuts
            ("VoidGrimoire", 4, 7),            // the eye looks about, shadowflame licks
            ("WarGrimoire", 4, 8),             // a glint runs up the blade
            ("ScoutDroneKit", 4, 5),           // the lamp gleams, its light blinks
            ("RepeaterDroneKit", 4, 4),        // the drum turns, the barrels flash by turns
            ("TeslaDroneKit", 4, 5),           // sparks jump off the ball
            ("PlasmaDroneKit", 4, 6),          // the plasma churns behind its window
            ("RailDroneKit", 4, 5),            // a charge runs down the rails
            ("MissileDroneKit", 4, 6),         // the three rockets push out by turns
            ("OmegaDroneKit", 4, 5),           // the ship of light flickers over the table
            ("WispLantern", 4, 9),             // the lantern sways, two wisps go round it
            ("SpiritBanner", 4, 8),            // the ghost cloth waves
            ("ConstructCore", 4, 9),           // its runes breathe, chips of stone hang around it
            ("FusionMatrix", 4, 6),            // the coal beats between the fists
            ("SentinelBeacon", 4, 5),          // sparks jump from horn to horn, the eye looks about
            ("PhantomReliquary", 4, 7),        // the horse's mane of cold fire streams back
            ("SingularityCore", 4, 6),         // its thorns stretch by turns, its eyes blink
            ("WolfFangTotem", 4, 12),          // the eyes glow faintly
            ("BoarhideTotem", 4, 12),          // the eyes glow faintly
            ("RaptorTalon", 4, 12),            // the amber stone glows faintly
            ("UrsineTotem", 4, 12),            // the eyes glow faintly
            ("SabertoothFang", 4, 12),         // the eyes glow faintly
            ("Wyrmcaller", 4, 12),             // the eyes glow faintly
            ("TamerWhistle", 4, 8),            // the sound comes out of the wolf's mouth, the feather sways

            // tools/gen_fists.ps1 -- the Fighter's fists, each a fist punching right, knuckles first
            ("PaddedFists", 4, 9),             // the wrap's loose end flutters behind (the fists: D-078)
            ("IronKnuckles", 4, 14),           // the bars of the block fill one by one (worn: the breaths held)
            ("ProspectorsGauntlets", 4, 7),    // the coin turns over the thumb
            ("ThornfistGauntlets", 4, 8),      // spores drift off the claws
            ("MoltenKnuckles", 4, 11),         // the rock heats, dark to white (worn: its heat)
            ("BloodfeastGauntlets", 4, 8),     // the jaws open and shut
            ("TrainingGauntlet", 4, 9),        // the shine goes round the glove
            ("MythrilBrawlers", 4, 9),         // the ice on its back grows
            ("HallowedKnuckles", 4, 12),       // the feathers light one by one (worn: the row of flashes)
            ("NightfallGauntlets", 4, 9),      // the forearm comes apart into shadow
            ("PlaguebringerFists", 4, 9),      // the vial's level moves, a drop falls off a needle
            ("LuminiteKnuckles", 4, 8),        // the sphere turns, blue and red
            ("EternalFury", 4, 12),            // the pairs of blades light one by one (worn: the pairs of arms)

            // tools/weapons/<Name>.js (D-078) -- the Guardian's shields: in hand a frame is a STATE (IHeldWeapon.HeldFrame)
            ("WoodenShield", 4, 9),            // a splinter flies off its edge
            ("IronShield", 4, 10),             // the stud runs through the temper colours (in hand: how tempered it is)
            ("GlacialShield", 4, 8),           // frost glints along the ice
            ("CorruptShield", 4, 10),          // the mouth opens and chews (in hand: hungry, or shut on its prey)
            ("EmberShield", 4, 6),             // the fire climbs behind the grate (in hand: the blows it took)
            ("HolyShield", 4, 8),              // the rays of the sun turn
            ("TrainingShield", 4, 9),          // the chevrons light one by one
            ("MythrilBulwark", 4, 7),          // its notes gather between the tines (in hand: the rings it stored)
            ("HallowedBulwark", 4, 8),         // a glint, then the light split in it (in hand: clear, or full)
            ("NightfallBarrier", 4, 8),        // the corona turns
            ("PlaguebringerWall", 4, 8),       // the plague bubbles, the roots feel about
            ("LuminiteBarrier", 4, 10),        // the tide rises (in hand: where it stands)
            ("EternalAegis", 5, 8),            // the petals light one by one (in hand: the blows it took)

            // tools/weapons/Promotion.js (D-069) -- the promotion weapons that are not guns, bows or whips (the tome: InfinityArsenal.js)
            ("ArcaneFocus", 4, 8),             // a string of the lyre sings, a note rises
            ("InfinityTome", 4, 9),          // STATE: how much of its paper is paid out
            ("ImpactMace", 4, 7),              // the stun leaps from flange to flange
            ("RageCleaver", 4, 8),             // the rage runes wake one by one, then all burn
            ("PracticeYoyo", 4, 6),            // it spins: a mark runs round the band

            // tools/weapons/SummonerWhips.js (D-069) -- the three promotion whips, animated with the rest
            ("BeastWhip", 4, 9),               // the tail wags, the claw glints
            ("FusionWhip", 4, 7),              // the two strands turn round each other
            ("TechWhip", 4, 6),                // the claw opens and closes on its nut

            // tools/gen_accessories.ps1 (D-063) -- the accessories, each its own object, moving
            // The Warrior
            ("HemophageSigil", 4, 8),          // the trail turns in the maw, a drop falls off a fang
            ("BloodletterBand", 4, 9),         // blood runs down the fleam to the band
            ("CrimsonChalice", 4, 8),          // a drop falls into the goblet and splashes
            ("CrimsonReliquary", 4, 8),        // the Sigil's trail turns behind the glass
            ("SanguineCovenant", 4, 8),        // the ruby beats like a heart
            ("BrawlersWraps", 4, 7),           // the loose end of the wrap ripples
            ("ChainBreaker", 4, 6),            // sparks fly off the snapped link
            ("EndlessRhythm", 4, 8),           // the metronome swings
            ("UnbrokenWraps", 4, 8),           // the knuckles glow on the beat
            ("IronCovenant", 4, 7),            // the fingertips light one by one, counting
            ("BulwarkCharm", 4, 8),            // the aura breaks off the tower's walls
            ("AegisCore", 4, 7),               // the armillary band turns round the core
            ("ResonatingWard", 4, 5),          // the fork rings, the note goes out
            ("Wardstone", 4, 8),               // the light runs out ring by ring
            ("AdamantCovenant", 4, 8),         // the aura spreads from under the seal
            ("EternalBulwark", 4, 9),          // the three stones light in turn, then all
            ("SoulOfSteel", 4, 7),             // the soul flickers through the crack
            ("ChainboundPauldron", 4, 8),      // the crack pulses, the chain's loose end swings
            // The Ranger
            ("HuntersLens", 4, 8),             // a glint sweeps the lens
            ("FalconEye", 4, 8),               // the falcon's eye narrows on its mark
            ("SteadyNerve", 4, 9),             // the Lens glints, the strap's end swings
            ("HuntmastersScope", 4, 8),        // the reticle's coordinates light along the tube
            ("HuntCovenant", 4, 8),            // the hawk's wings lift, the gem glints
            ("RecoilDamper", 4, 6),            // the spring takes the kick and comes back
            ("HotStreakRig", 4, 8),            // the rounds heat one by one, then all burn
            ("DeadEyeRegulator", 4, 7),        // the hand sweeps to the red mark
            ("QuickdrawHolster", 4, 8),        // the revolver's hammer glints, the dial turns
            ("DuelCovenant", 4, 8),            // a glint runs round the star's points
            ("CoolantRig", 4, 7),              // bubbles rise in the coolant
            ("HeatSinkArray", 4, 7),           // the heat climbs the fins and drains
            ("RefractoryPlating", 4, 8),       // the crack cools from white to red
            ("ArcCondenser", 4, 5),            // the arc jumps between the terminals
            ("ReactorCovenant", 4, 7),         // the vents light round the core
            ("EternalSight", 4, 9),            // the three stones light in turn, then all
            ("SoulOfTheHunt", 4, 7),           // the soul flickers off the arrowhead
            ("Chainstring", 4, 8),             // a pulse of light runs round the coil, the tips glint
            // The Mage (the Necromancer's pieces stay still until it opens, D-061)
            ("StarwellCharm", 4, 8),           // the star twinkles in the well
            ("SiphonRing", 4, 7),              // motes of mana are drawn into the stone
            ("OverloadCore", 4, 7),            // the drops orbit the cracking core
            ("InfinityLoop", 4, 6),            // a light runs round the loop without end
            ("BoundlessCovenant", 4, 8),       // stars drift in the flask, the mana runs over
            ("CursedTalisman", 4, 8),          // the curse burns, a wisp rises
            ("PactSeal", 4, 8),                // the sigil pulses in the wax
            ("BlightedHeart", 4, 7),           // the heart beats, the blight's veins flare
            ("Ruinstone", 4, 8),               // the split opens on the curse and closes
            ("RuinCovenant", 4, 8),            // the void's eye narrows
            ("BloodCurse", 4, 8),              // blood drips off the nail
            ("WeakCurse", 4, 10),              // the curse glows faintly in the crack
            ("AttunementCharm", 4, 8),         // the four element stones light in turn
            ("ElementalPrism", 4, 6),          // the four rays shimmer out of the prism
            ("PrimalConvergence", 4, 8),       // each petal brightens in turn
            ("ElementalNexus", 4, 7),          // the elements orbit the crystals
            ("PrimordialCovenant", 4, 8),      // the stones light in turn, then all with the spirit
            ("EternalGrimoire", 4, 9),         // the cover stone turns through the Mage's lights
            ("SoulOfEmber", 4, 7),             // the soul flickers off the ember
            ("CrownShard", 4, 8),              // the rune pulses, motes fall off the broken foot
            // The Summoner (the Necromancer's pieces stay still until it opens, D-061)
            ("AlphasFang", 4, 8),              // a gleam runs down the fang
            ("BeastlordsCollar", 4, 8),        // the Fang swings from the ring
            ("PrimalTotem", 4, 8),             // the totem's eyes flare
            ("WildheartMantle", 4, 8),         // the hem sways, the clasp's eyes glow
            ("WildCovenant", 4, 8),            // amber light kindles in the skull's sockets
            ("CommandersSigil", 4, 8),         // the chevrons light from the bottom up, then all
            ("LegionStandard", 4, 8),          // the banner waves
            ("OverclockGovernor", 4, 7),       // the Herald's Horn: its call goes out in rings
            ("WarlordsBanner", 4, 8),          // the war banner waves
            ("HostCovenant", 4, 8),            // the halo's echoes rise off it
            ("CapacitorBank", 4, 6),           // the three cells charge in turn
            ("FusionCapacitor", 4, 6),         // the fusion core pulses
            ("ReactivePlating", 4, 7),         // a ripple runs out across the plate
            ("AssemblyCore", 4, 6),            // the gear turns round the core
            ("MachineCovenant", 4, 7),         // the drones orbit the core
            ("EternalCrown", 4, 8),            // the three stones light in turn, then all
            ("SoulOfThePack", 4, 7),           // the soul flickers up between the toes
            ("Whipclaw", 4, 8),                // a light runs up the crack, the point glints

            // tools/gen_trinkets.js -- the class lines (D-095)
            ("FirstBloodSpur", 4, 7),          // the rowel turns, a drop falls off it
            ("HeadsmansBuckle", 4, 8),         // a glint goes round the axe's edges
            ("GiantfallGorget", 4, 8),         // the cracks breathe fire, side to side
            ("InkwellOfStars", 4, 8),          // a star at a time wakes in the ink
            ("LeylineLantern", 4, 7),          // the flame leans, the runes run along the foot
            ("StarfallAstrolabe", 4, 7),       // the inner ring turns round the star
            ("FletchersSatchel", 4, 9),        // an arrow at a time lifts, the next to be drawn
            ("LongshotMonocle", 4, 7),         // the reticle closes
            ("RicochetCompass", 4, 7),         // the needle hunts, the bolt leaps round the dial
            ("ShepherdsBell", 4, 8),           // it rings
            ("MenagerieRing", 4, 8),           // the four stones wake in turn
            ("Choirstone", 4, 6),              // a voice, a second, a third, and all of them
            // ... and the wings, beating (D-096)
            ("IronfeatherWings", 4, 8),
            ("MeteorfallWings", 4, 8),
            ("VellumWings", 4, 8),
            ("StarwrittenWings", 4, 8),
            ("KestrelWings", 4, 8),
            ("WindreaderWings", 4, 8),
            ("BroodmothWings", 4, 8),
            ("SwarmqueenWings", 4, 8),
            ("FourfoldWings", 4, 8),
            ("WingedTerrasparkBoots", 4, 8),
        };

        public override void PostSetupContent()
        {
            foreach ((string name, int frames, int ticks) in Animated)
            {
                if (!Mod.TryFind(name, out ModItem item))
                {
                    Mod.Logger.Warn($"WeaponAnimationSystem: no item named {name}; its animation is not registered.");
                    continue;
                }

                Main.RegisterItemAnimation(item.Type, new DrawAnimationVertical(ticks, frames));
                ItemID.Sets.AnimatesAsSoul[item.Type] = true;
            }
        }
    }
}
