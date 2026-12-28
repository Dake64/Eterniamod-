// THE TEST KITS (D-101): what the owner's command /eternia kit gives, for each subclass against each boss. The weapons, the armour, the
// accessories and the creatures are the guides' own roads (tools/guides/routes.txt); here is only what every class shares at each stop.
//
//   node tools/gen_kits.js            writes tools/kits.txt
//   node tools/gen_kits.js --check    says whether it is in step
//
// tools\ never enters the .tmod (build.txt, buildIgnore), and without this file the command does not even load
// (Content/Testing/KitCommand.cs): no player has it.
const fs = require("fs"), path = require("path");
const F = require("./guides/facts.js"), U = require("./guides/subclasses.js"), R = require("./guides/routes.js");
const OUT = path.join(__dirname, "kits.txt");

// from which stop on: the last one that has come counts
const from = (stop, table) => table.filter(([s]) => at(s) <= at(stop)).pop()[1];
const at = id => R.STOPS.findIndex(s => s.id === id);

const LIFE = [["KS", "5 0"], ["EVIL", "10 0"], ["BEE", "15 0"], ["PLANT", "15 10"], ["GOLEM", "15 20"]];      // life crystals, life fruit
const MANA = [["KS", 4], ["EVIL", 9]];
const TOOLS = [["KS", "GoldPickaxe IronAxe IronHammer"], ["EVIL", "NightmarePickaxe IronAxe IronHammer"], ["BEE", "MoltenPickaxe MoltenHamaxe"], ["QS", "AdamantitePickaxe Pwnhammer"],
    ["P2", "PickaxeAxe Pwnhammer"], ["GOLEM", "Picksaw Pwnhammer"], ["END", "SolarFlarePickaxe LunarHamaxeSolar"]];
const HOOK = [["KS", "GrapplingHook"], ["SKEL", "IvyWhip"], ["QS", "DualHook"], ["END", "LunarHook"]];
const HEAL = [["KS", "LesserHealingPotion"], ["BEE", "HealingPotion"], ["QS", "GreaterHealingPotion"], ["END", "SuperHealingPotion"]];
const MANAPOTION = [["KS", "LesserManaPotion"], ["BEE", "ManaPotion"], ["QS", "GreaterManaPotion"], ["ML", "SuperManaPotion"]];
const ARROW = [["KS", "WoodenArrow"], ["EVIL", "JestersArrow"], ["QS", "HolyArrow"], ["GOLEM", "ChlorophyteArrow"]];
const BULLET = [["KS", "MusketBall"], ["BEE", "MeteorShot"], ["QS", "CrystalBullet"], ["GOLEM", "ChlorophyteBullet"]];
const FEET = [["KS", "HermesBoots CloudinaBottle BandofRegeneration"], ["SKEL", "HermesBoots ObsidianSkull CloudinaBottle"], ["DEER", "LightningBoots ObsidianShield CloudinaBottle"]];
const EMBLEM = { Warrior: "WarriorEmblem", Mage: "SorcererEmblem", Ranger: "RangerEmblem", Summoner: "SummonerEmblem" };
// what wakes the boss of the stop, for those that wake with something
const CALL = { KS: "SlimeCrown", EYE: "SuspiciousLookingEye", EVIL: "WormFood BloodySpine", BEE: "Abeemination", DEER: "DeerThing", P1: "CorruptedSoulCore", WALL: "GuideVoodooDoll", QS: "QueenSlimeCrystal",
    TWINS: "MechanicalEye", DEST: "MechanicalWorm", PRIME: "MechanicalSkull", P2: "AwakenedSoulCore", GOLEM: "LihzahrdPowerCell", FISH: "TruffleWorm GoldenFishingRod EmpressButterfly", ML: "CelestialSigil" };
const SPECIES = { "Slime": "Slime", "Cave Bat": "CaveBat", "Demon Eye": "DemonEye", "Crab": "Crab", "Vulture": "Vulture", "Snow Flinx": "SnowFlinx", "Hornet": "Hornet", "Shark": "Shark", "Wall Creeper": "WallCreeper",
    "Eater of Souls or Crimera": "EaterOfSouls", "Hellbat (with a Lavafly)": "Hellbat", "Unicorn": "Unicorn", "Pigron": "Pigron", "Basilisk": "Basilisk", "Griffin": "Griffin", "Manticore": "Manticore",
    "Phoenix": "Phoenix", "Hydra": "Hydra", "Star Dragon": "StarDragon" };

const L = ["# Made by tools/gen_kits.js: do not write here. subclass | stop | weapons | armour | accessories, the first are worn | bag | life crystals, fruit, mana crystals | creatures, the newest first"];

for (const id of Object.keys(R.route)) {
    const u = U[id], tame = [];

    for (const s of R.route[id]) {
        for (const c of s.tame.split(",").map(t => t.trim()).filter(Boolean)) { if (!SPECIES[c]) throw new Error("gen_kits.js does not know the creature " + c); tame.unshift(SPECIES[c]); }

        const wings = U.wings[u.cls].filter(k => k !== "WingedTerrasparkBoots" && F.stage(k) <= s.have).pop();
        const line = U.line[u.cls].filter(k => F.stage(k) <= s.have).pop();
        const worn = [...s.accessories, ...(wings ? [wings, "TerrasparkBoots", EMBLEM[u.cls]] : from(s.id, FEET).split(" "))];
        const weapons = [...s.weapons];
        if (id === "beast" && !weapons.includes("TamerWhistle")) weapons.push("TamerWhistle");

        const bag = [...from(s.id, TOOLS).split(" "), from(s.id, HOOK), "MagicMirror", from(s.id, HEAL) + ":30"];
        if (u.cls === "Mage") bag.push(from(s.id, MANAPOTION) + ":75");
        if (u.cls === "Ranger") bag.push(from(s.id, ARROW) + ":3996", from(s.id, BULLET) + ":3996");
        bag.push("IronskinPotion:10", "RegenerationPotion:10", "SwiftnessPotion:10", "WoodPlatform:999", "Torch:99");
        if (CALL[s.id]) bag.push(...CALL[s.id].split(" ").map(k => k + ":5"));
        if (line) bag.push(line);

        L.push([u.who, s.id, weapons.join(" "), [s.set.head, s.set.body, s.set.legs].join(" "), worn.join(" "), bag.join(" "), from(s.id, LIFE) + " " + from(s.id, MANA), id === "beast" ? tame.join(" ") : ""].join("|"));
    }
}

const text = L.join("\n") + "\n";
if (process.argv.includes("--check")) {
    if (!fs.existsSync(OUT) || fs.readFileSync(OUT, "utf8").replace(/\r\n/g, "\n") !== text) { console.error("tools/kits.txt is not in step: node tools/gen_kits.js"); process.exit(1); }
    console.log("the kits are the guides' own roads");
} else { fs.writeFileSync(OUT, text); console.log(`${L.length - 1} kits written`); }
