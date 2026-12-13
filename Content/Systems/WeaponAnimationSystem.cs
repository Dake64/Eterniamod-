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
            ("TrainingBlade", 4, 10),        // the tassel swings
            ("SerratedIronBlade", 4, 8),     // a drop of blood falls off the last tooth
            ("SilverlightRapier", 4, 6),     // a glint climbs to a star at the point
            ("HuntersWarblade", 4, 10),      // the claw charm swings
            ("CorruptorsRipper", 4, 8),      // cursed vein pulses, the eye blinks, the tip burns
            ("DreadReaver", 4, 9),           // the inner edge breathes crimson
            ("Thornrender", 4, 8),           // sap gathers on a thorn and falls
            ("BonewardenSabre", 4, 9),       // the blood rune smoulders, the skull's eyes kindle
            ("ReveniteCleaver", 4, 10),      // the ore nuggets wake in turn
            ("MoltenGutripper", 4, 7),       // lava runs the cracks, a drop falls
            ("BloodletterBlade", 4, 6),      // blood runs the temper line
            ("QuicksilverFang", 4, 7),       // a ripple runs the liquid edge, a bead drips
            ("SanguineCleaver", 4, 9),       // the vial at the guard fills (the charge)
            ("HallowedBloodletter", 4, 8),   // the facets' colours climb the blade
            ("NullsteelReaver", 4, 9),       // the broken pieces float, the void burns between them
            ("ChlorophyteHemoblade", 4, 9),  // the red veins beat
            ("TitansGutcleaver", 4, 10),     // a rune on each plate wakes, then all: the quake
            ("CrimsonRequiem", 4, 7),        // crimson light flows, the ring's runes turn
            ("Exsanguinator", 4, 9),         // the barrel fills with blood
            ("SoulforgedSabre", 4, 8),       // the caged Soul pulses, the chain swings
            ("SoulforgedGreatsaber", 4, 8),  // a glint runs the gold seams

            // tools/gen_guns.ps1 -- the Gunslinger
            ("ScrapPistol", 4, 10),          // the loose wire sways
            ("TwinDerringer", 4, 7),         // a glint runs each barrel in turn
            ("RattlerSMG", 4, 8),            // the rattle shakes, venom drips from the fang
            ("Chatterbox", 4, 6),            // the jaw chatters
            ("Autoloader", 4, 7),            // the drum turns a shell to the chamber
            ("MythrilRipper", 4, 8),         // the sight's lens breathes
            ("Suppressor", 4, 8),            // the laser diode pulses and throws its beam
            ("HellfireRepeater", 4, 7),      // lava runs the crack, flames lick the barrel
            ("FrostSweeper", 4, 8),          // the muzzle's cold light glows, frost sparkles
            ("ChlorophyteAutogun", 4, 9),    // the spore bulb breathes and lets a spore go
            ("SpectralShredder", 4, 8),      // the soul flickers in its lantern, the cloth waves
            ("VortexRipper", 4, 6),          // light turns round the four rings
            ("TwinVortexSMG", 4, 7),         // the two cells light and fire in turn
            ("StormMinigun", 4, 6),          // lightning crackles round the barrels
            ("SingularityBarrage", 4, 6),    // the black hole's disc turns
            ("TrainingPistol", 4, 10),       // the cylinder turns

            // tools/gen_guns.ps1 -- the Ranger's lab prototypes
            ("CoilPistol", 4, 7),            // current runs coil to coil
            ("SparkCarbine", 4, 6),          // a spark jumps between the prongs
            ("ElectromagneticRifle", 4, 7),  // the field wakes magnet by magnet, then all
            ("ExperimentalPhotonRifle", 4, 6), // photons run the glass tube, the prism's colours turn
            ("ExperimentalPlasmaShotgun", 4, 7), // the plasma canister bubbles
            ("PulseLauncher", 4, 8),         // the racked rounds glow in turn
            ("RailgunPrototype", 4, 8),      // the charge creeps between the open rails
            ("TeslaRepeater", 4, 6),         // the sphere throws arcs
            ("UnstablePlasmaCannon", 4, 9),  // the cracked window flickers, plasma drips

            // tools/gen_guns.ps1 -- the Energy Gunner
            ("BeamPistol", 4, 6),            // the beam runs down the spearhead
            ("PhotonBlaster", 4, 7),         // light flows down the neck, the bell blazes
            ("PulseSMG", 4, 5),              // the cooling fan spins
            ("PlasmaCarbine", 4, 6),         // the heat-sink fins glow one by one
            ("LaserRifle", 4, 6),            // light runs the ruby rod
            ("IonRifle", 4, 8),              // the charge lamps fill, an ion circles
            ("TeslaCannon", 4, 6),           // lightning leaps between the trident's prongs
            ("ArcCannon", 4, 6),             // an arc climbs the Jacob's ladder
            ("PlasmaShotgun", 4, 7),         // the five cells light down the row
            ("FusionRifle", 4, 6),           // the caged core blazes, the barrel end glows
            ("PulseAccelerator", 4, 5),      // light jumps ring to ring, ever closer
            ("RailgunMkII", 4, 8),           // heat pulses between the rails
            ("NovaCannon", 4, 7),            // the sun in the star flares
            ("HyperBeam", 4, 5),             // the beam crackles down the lance
            ("NeutronLauncher", 4, 7),       // the orb's light turns, a mote circles it
            ("QuantumRifle", 4, 8),          // the ghost barrel is, flickers, is not
            ("SingularityRifle", 4, 6),      // the light round the black hole turns
            ("StellarRailgun", 4, 9),        // the constellation twinkles star by star
            ("CelestialBeam", 4, 7),         // a star falls into the halo
            ("AntimatterCannon", 4, 7),      // the drop turns itself inside out
            ("EterniaReactorCannon", 4, 7),  // the twin cores pulse, light runs the barrels
            ("EnergySidearm", 4, 8),         // the heat gauge fills, then pings

            // tools/gen_bows.ps1 -- the Ranger's bows and the Archer's
            ("TrainingBow", 4, 10),          // the ribbon at the nocking point flutters
            ("HuntersBranch", 4, 9),         // the twig's leaves flutter
            ("WoodlandLongbow", 4, 10),      // a firefly circles it
            ("FalconBow", 4, 8),             // three pips count to the third shot, then flash
            ("WindWhisper", 4, 7),           // the wind streams past
            ("JungleStinger", 4, 8),         // a hornet buzzes round it
            ("CorruptHunter", 4, 9),         // the worm peeks out of the grip
            ("CrimsonHunter", 4, 8),         // the heart beats
            ("MoltenLongbow", 4, 7),         // lava runs down the limbs, sparks rise
            ("ReveniteLongbow", 4, 9),       // the soul-stones wake from the grip out
            ("MythrilPrecisionBow", 4, 8),   // the cams turn, the sight pin brightens
            ("Frostpiercer", 4, 8),          // an icicle grows under the tip and breaks
            ("ChlorophyteSniperBow", 4, 9),  // a tendril uncurls from the seed pod
            ("EclipseRecurve", 4, 9),        // the moon crosses the sun
            ("TempleJudgement", 4, 8),       // the glyphs light one after another
            ("DragonboneBow", 4, 8),         // the skull's eye glows, mist curls from its jaws
            ("CelestialHorizon", 4, 8),      // the four fragments flare in turn
            ("EternalHorizon", 4, 9),        // a dawn climbs the limbs toward the void
            ("NullsteelRepeater", 4, 8),     // a bolt slides into the groove, the void burns
            ("Longbow", 4, 10),              // the string hums
            ("ResonantCrossbow", 4, 8),      // the tuning fork rings, a note rises

            // tools/gen_magic.ps1 -- the Cursed Mage's, the Infinity Mage's, the Elementalist's, the Mage's
            ("InitiatesGrimoire", 4, 10),    // a spider lowers itself from the cover
            ("CursedApprenticeTome", 4, 7),  // the shadowflame on the cover flickers
            ("VoidRod", 4, 8),               // motes spiral into the hole at its tip
            ("EclipseStaff", 4, 7),          // the black sun's corona turns
            ("ForbiddenTome", 4, 8),         // ooze seeps past the lock and drips
            ("AbyssalCodex", 4, 8),          // the skull's sockets burn brighter
            ("CursedStaff", 4, 6),           // the cursed flame flickers in its brazier
            ("GrimoireOfSin", 4, 9),         // the chain swings
            ("TomeOfTheAbyss", 4, 8),        // the rift opens, throws its shards, closes
            ("DoomOrb", 4, 9),               // the eye in the orb looks round
            ("BookOfCollapse", 4, 7),        // rings close in and flash at the centre
            ("ScepterOfTheEnd", 4, 9),       // the sand runs through the hourglass
            ("NecronomiconOfEternia", 4, 8), // a specter rises off the pages, the eyes kindle
            ("ApprenticeWand", 4, 9),        // the crystal fills with charge and flashes
            ("ManaSpark", 4, 8),             // a mote of mana circles the star
            ("StarlitWand", 4, 8),           // a star falls into the sapphire, it glints
            ("WellspringTome", 4, 9),        // the cup fills, brims and spills
            ("ArcaneSiphon", 4, 7),          // a light mote and a dark one are drunk in
            ("RecursionScepter", 4, 8),      // the light falls inward, diamond by diamond
            ("Loopstaff", 4, 6),             // a spark runs round the loop
            ("BoundlessOrb", 4, 8),          // the ring of light turns round the hole
            ("CodexOfTheInfinite", 4, 6),    // a light runs round the infinity
            ("EmberSpark", 4, 8),            // the ember glows, cinders rise
            ("SparkRod", 4, 6),              // a spark leaps the striker's gap
            ("BorealStaff", 4, 8),           // a glint runs up the icicle
            ("GraniteCore", 4, 9),           // the core bobs, its veins pulse
            ("GaleScepter", 4, 7),           // a gust curls round the cloud
            ("MagmaTome", 4, 7),             // the cracks breathe, the flame glyph burns
            ("ElementalSageScepter", 4, 9),  // the light passes from gem to gem
            ("ElementalApprenticeStaff", 4, 8), // the prism takes each element's colour
            ("PhoenixStaff", 4, 6),          // the phoenix beats its wings
            ("GlacialScepter", 4, 8),        // a glint sweeps the ice
            ("StormOrb", 4, 6),              // lightning forks through the cloud
            ("HurricaneStaff", 4, 5),        // the funnel's bands roll, debris circles
            ("SeismicScepter", 4, 8),        // the crack glows, the stones hover
            ("GrimoireOfFiveElements", 4, 8), // each element's quarter lights in turn
            ("CataclysmStaff", 4, 6),        // four comets wheel round the nebula
            ("HeartOfGaia", 4, 8),           // the world turns, clouds drift over it
            ("ReveniteScepter", 4, 8),       // the red crystal pulses
            ("NullsteelScepter", 4, 8),      // the void swells and draws in

            // tools/gen_summon_items.ps1 -- the Summoner's: whips, grimoires, drone kits, legion standards,
            // the old pack's keepsakes and the Tamer's Whistle
            ("TrainingWhip", 4, 9),            // the rope sways, its knot swinging
            ("LeatherLash", 4, 8),             // the coil sways, the popper flicks
            ("ThornLash", 4, 8),               // a wave runs down the vine, its leaves stir
            ("BloodfangWhip", 4, 8),           // the sinew sways, a drop falls off the fang
            ("MoltenLash", 4, 7),              // heat runs down the looped chain
            ("ReveniteLash", 4, 8),            // its red stones wake one by one
            ("NullsteelLash", 4, 7),           // a light runs down the void beads
            ("BeastcallerWhip", 4, 9),         // the hide sways, its fur stirs
            ("FeralLash", 4, 8),               // the striped lash sways in its curl
            ("SavageLash", 4, 7),              // the jaw snaps shut and opens, poison drips
            ("AlphasLash", 4, 6),              // sunfire flares round the claw
            ("FusionLash", 4, 6),              // beads of light pulse down the lash
            ("LegionLash", 4, 7),              // a glint runs up the blade
            ("CircuitLash", 4, 6),             // cyan light runs down the cable to the node
            ("OmegaLash", 4, 5),               // light races down the cable, the prongs arc
            ("WildmendLash", 4, 9),            // the bloom opens and closes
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
            ("ScoutDroneKit", 4, 5),           // rotors spin, the camera blinks
            ("RepeaterDroneKit", 4, 4),        // rotors spin, the barrels flash by turns
            ("TeslaDroneKit", 4, 5),           // rotors spin, a spark jumps the prongs
            ("PlasmaDroneKit", 4, 6),          // rotors spin, the core heats, the cannon fires
            ("RailDroneKit", 4, 5),            // rotors spin, a charge slides down the rails
            ("MissileDroneKit", 4, 6),         // rotors spin, a missile launches
            ("OmegaDroneKit", 4, 5),           // rotors spin, the cannon's core charges
            ("WispLantern", 4, 9),             // the lantern sways, the wisp flickers
            ("SpiritBanner", 4, 8),            // the ghost banner ripples
            ("ConstructCore", 4, 9),           // the cube floats, its rune pulses
            ("FusionMatrix", 4, 6),            // two cores circle each other
            ("SentinelBeacon", 4, 5),          // sparks jump off the lamp
            ("PhantomReliquary", 4, 7),        // the phantom lance hovers and flickers
            ("SingularityCore", 4, 6),         // the black sun's rays flicker, a point runs round its rim
            ("WolfFangTotem", 4, 12),          // the eyes glow faintly
            ("BoarhideTotem", 4, 12),          // the eyes glow faintly
            ("RaptorTalon", 4, 12),            // the amber stone glows faintly
            ("UrsineTotem", 4, 12),            // the eyes glow faintly
            ("SabertoothFang", 4, 12),         // the eyes glow faintly
            ("Wyrmcaller", 4, 12),             // the eyes glow faintly
            ("TamerWhistle", 4, 8),            // a note rises from the window

            // tools/gen_fists.ps1 -- the Fighter's fists, each a fist punching right, knuckles first
            ("PaddedFists", 4, 9),             // the wrap's loose end flutters behind
            ("IronKnuckles", 4, 7),            // a glint runs down the knuckle-duster
            ("ProspectorsGauntlets", 4, 8),    // a coin flips over the knuckles
            ("ThornfistGauntlets", 4, 8),      // spores drift off the knuckles
            ("MoltenKnuckles", 4, 6),          // the lava pulses, flame licks off the knuckles
            ("BloodfeastGauntlets", 4, 8),     // the vein pulses, blood drips off a talon
            ("TrainingGauntlet", 4, 8),        // the little wing on the cuff beats
            ("MythrilBrawlers", 4, 8),         // the middle ice shard grows
            ("HallowedKnuckles", 4, 7),        // a light runs round the halo
            ("NightfallGauntlets", 4, 8),      // a glint runs along the crescent, ichor drips
            ("PlaguebringerFists", 4, 8),      // venom drips from the horn
            ("LuminiteKnuckles", 4, 6),        // motes of light fall into the fist
            ("EternalFury", 4, 6),             // the four fragments wake in turn, shadowflame flickers

            // tools/gen_shields.ps1 -- the Guardian's shields, face on, each moving with its signature
            ("WoodenShield", 4, 9),            // a splinter flies off the buckler's edge
            ("IronShield", 4, 10),             // the stud runs through the temper colours
            ("GlacialShield", 4, 8),           // frost glints round the ice crest
            ("CorruptShield", 4, 10),          // the eye looks about and blinks
            ("EmberShield", 4, 6),             // flame licks off the crest, an ember rises
            ("HolyShield", 4, 8),              // the rays of light turn
            ("TrainingShield", 4, 9),          // the chevrons light one by one
            ("MythrilBulwark", 4, 7),          // rings of resonance spread from the boss
            ("HallowedBulwark", 4, 8),         // the star twinkles
            ("NightfallBarrier", 4, 8),        // the diamond ring runs along the crescent
            ("PlaguebringerWall", 4, 8),       // venom bubbles up the spine
            ("LuminiteBarrier", 4, 10),        // the moon crystal breathes
            ("EternalAegis", 4, 8),            // the heart turns through the four fragments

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
