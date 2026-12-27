// Whose each thing is: the twelve guides (tools/gen_guides.js).
const { dump } = require("./facts.js");
const of = (ns, base) => dump.items.filter(i => i.ns.endsWith(ns) && (!base || i.bases.split(" ")[0] === base)).map(i => i.key);
const whips = ["TrainingWhip", "LeatherLash", "ThornLash", "BloodfangWhip", "ReveniteLash", "MoltenLash", "NullsteelLash"];
const ores = ["Soulstone", "Animite", "Revenite", "Wraithite", "Aetherium", "Nullsteel"];

module.exports = {
    ores,
    swordsman: { who: "Swordsman", cls: "Warrior", file: "swordsman-guide.md", accent: [220, 50, 64], what: "sword",
        weapons: [...of("Weapons.Warrior"), "BloodletterBlade", "SoulforgedSabre", "SoulforgedGreatsaber"], classSet: "Steelbound", sets: ["Hemocarnage", "Gorewrought", "Carnifex"],
        accessories: ["BloodletterBand", "HemophageSigil", "CrimsonChalice", "CrimsonReliquary", "SanguineCovenant"] },
    fighter: { who: "Fighter", cls: "Warrior", file: "fighter-guide.md", accent: [240, 140, 40], what: "pair of fists",
        weapons: of("Weapons.Fighter"), classSet: "Steelbound", sets: ["Ironknuckle", "Ironchain", "Titanfist"],
        accessories: ["BrawlersWraps", "ChainBreaker", "EndlessRhythm", "UnbrokenWraps", "IronCovenant"] },
    guardian: { who: "Guardian", cls: "Warrior", file: "guardian-guide.md", accent: [80, 150, 235], what: "shield",
        weapons: of("Weapons.Guardian"), classSet: "Steelbound", sets: ["Wardplate", "AegisBulwark", "Rampart"],
        accessories: ["BulwarkCharm", "AegisCore", "ResonatingWard", "Wardstone", "AdamantCovenant"] },
    infinity: { who: "Infinity Mage", cls: "Mage", file: "infinity-mage-guide.md", accent: [120, 140, 255], what: "spell",
        weapons: [...of("Weapons.Magic", "InfinityWeapon"), "ReveniteScepter", "NullsteelScepter", "InfinityTome"], classSet: "Emberweave", sets: ["Manaweave", "Everflow", "Boundless"],
        accessories: ["StarwellCharm", "SiphonRing", "OverloadCore", "InfinityLoop", "BoundlessCovenant"] },
    cursed: { who: "Cursed Mage", cls: "Mage", file: "cursed-mage-guide.md", accent: [170, 90, 220], what: "curse",
        weapons: [...of("Weapons.Magic", "CurseWeapon"), "CursedApprenticeTome"], classSet: "Ritualist", sets: ["Hexbinder", "Blightweave", "Ruinsworn"],
        accessories: ["WeakCurse", "BloodCurse", "CursedTalisman", "PactSeal", "BlightedHeart", "Ruinstone", "RuinCovenant"] },
    elementalist: { who: "Elementalist", cls: "Mage", file: "elementalist-guide.md", accent: [90, 200, 170], what: "staff",
        weapons: [...of("Weapons.Magic", "ElementalStaff"), "ApprenticeWand", "ElementalApprenticeStaff"], classSet: "Emberweave", sets: ["Attuner", "Prismatic", "Quintessence"],
        accessories: ["AttunementCharm", "ElementalPrism", "PrimalConvergence", "ElementalNexus", "PrimordialCovenant"] },
    archer: { who: "Archer", cls: "Ranger", file: "archer-guide.md", accent: [120, 200, 90], what: "bow",
        weapons: [...of("Weapons.Ranger", "ArcherBow"), "TrainingBow", "ReveniteLongbow", "NullsteelRepeater", "Longbow"], classSet: "HuntersGarb", sets: ["Stalker", "HawkeyeGarb", "Sunhawk"],
        accessories: ["HuntersLens", "FalconEye", "SteadyNerve", "HuntmastersScope", "HuntCovenant"] },
    gunslinger: { who: "Gunslinger", cls: "Ranger", file: "gunslinger-guide.md", accent: [230, 180, 80], what: "gun",
        weapons: [...of("Weapons.Ranger", "GunnerGun"), "TrainingPistol"], classSet: "HuntersGarb", sets: ["Duelist", "GunslingerRig", "Marshal"],
        accessories: ["RecoilDamper", "HotStreakRig", "DeadEyeRegulator", "QuickdrawHolster", "DuelCovenant"] },
    energy: { who: "Energy Gunner", cls: "Ranger", file: "energy-gunner-guide.md", accent: [70, 200, 240], what: "gun",
        weapons: [...of("Weapons.Ranger", "PrototypeGun"), ...of("Weapons.Ranger", "EnergyWeapon"), "EnergySidearm"], classSet: "HuntersGarb", sets: ["Coilwright", "ReactorSuit", "FusionExo"],
        accessories: ["CoolantRig", "HeatSinkArray", "RefractoryPlating", "ArcCondenser", "ReactorCovenant"] },
    advanced: { who: "Advanced Summoner", cls: "Summoner", file: "advanced-summoner-guide.md", accent: [240, 205, 90], what: "legion",
        weapons: [...of("Weapons.Summoner", "LegionStaff"), "FusionWhip", "FusionLash", "LegionLash", ...whips], classSet: "Packmaster", sets: ["Herald", "LegionRegalia", "Ascendant"],
        accessories: ["CommandersSigil", "LegionStandard", "OverclockGovernor", "WarlordsBanner", "HostCovenant"] },
    beast: { who: "Beast Tamer", cls: "Summoner", file: "beast-tamer-guide.md", accent: [205, 120, 60], what: "whip",
        weapons: ["TamerWhistle", "BeastWhip", "BeastcallerWhip", "FeralLash", "WildmendLash", "SavageLash", "AlphasLash", ...whips], classSet: "Packmaster", sets: ["Wildstalker", "Alphahide", "Primeval"],
        accessories: ["AlphasFang", "BeastlordsCollar", "PrimalTotem", "WildheartMantle", "WildCovenant"] },
    tech: { who: "Tech Summoner", cls: "Summoner", file: "tech-summoner-guide.md", accent: [100, 215, 205], what: "drone",
        weapons: [...of("Weapons.Summoner", "DroneKit"), "TechWhip", "CircuitLash", "OmegaLash", ...whips], classSet: "Packmaster", sets: ["Salvager", "Exoframe", "Dreadnought"],
        accessories: ["CapacitorBank", "FusionCapacitor", "ReactivePlating", "AssemblyCore", "MachineCovenant"] },
    // for every subclass of the class: the first one, the prototype's (its form is yours), and the capstone; then the line of
    // three that grows with you (D-095) and the wings (D-096), with the boots any pair is joined to (D-099)
    any: { Warrior: ["SoulOfSteel", "ChainboundPauldron", "EternalBulwark"], Mage: ["SoulOfEmber", "CrownShard", "EternalGrimoire"],
        Ranger: ["SoulOfTheHunt", "Chainstring", "EternalSight"], Summoner: ["SoulOfThePack", "Whipclaw", "EternalCrown"] },
    line: { Warrior: ["FirstBloodSpur", "HeadsmansBuckle", "GiantfallGorget"], Mage: ["InkwellOfStars", "LeylineLantern", "StarfallAstrolabe"],
        Ranger: ["FletchersSatchel", "LongshotMonocle", "RicochetCompass"], Summoner: ["ShepherdsBell", "MenagerieRing", "Choirstone"] },
    wings: { Warrior: ["IronfeatherWings", "MeteorfallWings", "WingedTerrasparkBoots", "FourfoldWings"], Mage: ["VellumWings", "StarwrittenWings", "WingedTerrasparkBoots", "FourfoldWings"],
        Ranger: ["KestrelWings", "WindreaderWings", "WingedTerrasparkBoots", "FourfoldWings"], Summoner: ["BroodmothWings", "SwarmqueenWings", "WingedTerrasparkBoots", "FourfoldWings"] }
};
