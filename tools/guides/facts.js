// What the guides know about the items (tools/gen_guides.js): read out of items.json, which the running game wrote
// (tools/engine-bench.ps1 -Dump tools\guides\items.json). Here is only what the game does not say by itself: from which boss on a
// material can be had, what comes from a chest or the Eternal, and whose each thing is.
const fs = require("fs"), path = require("path");
const dump = JSON.parse(fs.readFileSync(path.join(__dirname, "items.json"), "utf8"));
const items = Object.fromEntries(dump.items.map(i => [i.key, i]));

// AFTER which boss a thing can be had. The mechanical bosses fall in the guides' order (the Twins, the Destroyer, Skeletron Prime),
// so their souls are 8, 8.3 and 8.6; the chlorophyte and the Nullsteel ask for the pickaxe of all three
const STAGES = ["FROM THE START", "KING SLIME", "EYE OF CTHULHU", "EATER / BRAIN", "QUEEN BEE", "SKELETRON", "PROTOTYPE-01", "WALL OF FLESH",
    "A MECHANICAL BOSS", "ALL 3 MECHANICAL BOSSES", "PROTOTYPE-02", "PLANTERA", "GOLEM", "LUNATIC CULTIST", "MOON LORD"];
const HARD = 7;

const material = {
    Wood: 0, Torch: 0, Cobweb: 0, Gel: 0, FallenStar: 0, Cloud: 0, IronBar: 0, SilverBar: 0, GoldBar: 0, Leather: 0, IceBlock: 0, Sapphire: 0, Feather: 0, Silk: 0,
    Shackle: 0, Aglet: 0, LifeCrystal: 0, ManaCrystal: 0, Obsidian: 0, SoulstoneBar: 0, AnimiteBar: 1,
    Stinger: 2, JungleSpores: 2, Vine: 2, BandofStarpower: 2, PanicNecklace: 2, IllegalGunParts: 2, DemoniteBar: 2, CrimtaneBar: 2, RottenChunk: 0, Vertebrae: 0,
    ShadowScale: 3, TissueSample: 3, EnergeticFragment: 3, EnergyCrystal: 3, PlasmaCore: 3, HellstoneBar: 3, ReveniteBar: 3, BeeWax: 4,
    Bone: 5, Book: 5, DamagedCircuit: 5, AncientBattery: 5, ObsidianShield: 5, PrototypeCore: 6,
    SoulofLight: 7, SoulofNight: 7, SoulofFlight: 7, MythrilBar: 7, AdamantiteBar: 7, CrystalShard: 7, CursedFlame: 7, Ichor: 7, WraithiteBar: 7, AetheriumBar: 7,
    WarriorEmblem: 7, SorcererEmblem: 7, RangerEmblem: 7, SummonerEmblem: 7, PhilosophersStone: 7, PowerGlove: 7, CrossNecklace: 7, MagicQuiver: 7, ManaFlower: 7, GriffinFeather: 7,
    HallowedBar: 8, SoulofSight: 8, SoulofMight: 8.3, SoulofFright: 8.6, AvengerEmblem: 9, ManticoreSpine: 8, ChlorophyteBar: 9, LifeFruit: 8, NullsteelBar: 9,
    RefinedPrototypeCore: 10, Ectoplasm: 11, SpectreBar: 11, ShroomiteBar: 11, BrokenHeroSword: 11, NecromanticScroll: 11, PapyrusScarab: 11, HydraScale: 11,
    SpiderFang: 7, SpellTome: 7, BlackInk: 0, Lens: 0, BottledWater: 0, Mushroom: 0, CookedFish: 0, Fireblossom: 0,
    // (the game's own weapons that a recipe eats: D-094; the ones made, by what they are made of)
    IceBlade: 0, Spear: 0, WandofSparking: 0, SapphireStaff: 0, RubyStaff: 0, ThunderStaff: 0, GoldBow: 0, FlintlockPistol: 0, Minishark: 0,
    BladeofGrass: 2, LightsBane: 2, ThornChakram: 2, ThornWhip: 2, Vilethorn: 2, Musket: 2, Boomstick: 2, DemonBow: 2, TendonBow: 2,
    FieryGreatsword: 3, MoltenFury: 3, SpaceGun: 3, ImpStaff: 3, BoneWhip: 5,
    Pwnhammer: 7, MythrilHalberd: 7, CursedFlames: 7, IceRod: 7, OnyxBlaster: 7, SpiderStaff: 7, Excalibur: 8, SwordWhip: 8, SuperStarCannon: 8, OpticStaff: 8, ChlorophyteShotbow: 9,
    FlowerofFire: 5, PhoenixBlaster: 5, NightsEdge: 5, WaterBolt: 3, Shotgun: 7, CrystalStorm: 7, MythrilRepeater: 7, Gungnir: 8, RainbowRod: 8, ChlorophytePartisan: 9, ChlorophyteWarhammer: 9, ChlorophyteSaber: 9,
    SolarEruption: 13, DayBreak: 13, NebulaArcanum: 13, NebulaBlaze: 13, DaedalusStormbow: 7, Phantasm: 13, VortexBeater: 13, StardustCellStaff: 13,
    BeetleHusk: 12, FragmentSolar: 13, FragmentVortex: 13, FragmentNebula: 13, FragmentStardust: 13, LunarBar: 14, StarDragonScale: 14
};
const dropper = {
    KingSlime: 1, EyeofCthulhu: 2, BrainofCthulhu: 3, EaterofWorldsHead: 3, QueenBee: 4, SkeletronHead: 5, Prototype01: 6, UndeadMiner: 0, GraniteGolem: 0, AngryBones: 5, BigBoned: 5, ShortBones: 5,
    IceMimic: 7, PirateCaptain: 7, TheDestroyer: 8, Retinazer: 8, SkeletronPrime: 8, Prototype02: 10, Plantera: 11, Mothron: 11, Golem: 12, MartianSaucerCore: 12, DukeFishron: 12.5,
    LunarTowerNebula: 13, MoonLordCore: 14
};
// neither made nor dropped by an NPC as the game tells it: where it comes from, in a player's words
const found = {
    TrainingGauntlet: [7, "Your gift when you awaken (the Eternal sells one too)"], TrainingShield: [7, "Your gift when you awaken (the Eternal sells one too)"],
    TrainingPistol: [7, "Your gift when you awaken (the Eternal sells one too)"],
    SoulOfSteel: [0, "Sold by the Eternal"], SoulOfEmber: [0, "Sold by the Eternal"], SoulOfTheHunt: [0, "Sold by the Eternal"], SoulOfThePack: [0, "Sold by the Eternal"],
    BorealStaff: [0, "Chests of the ice caves"], WindWhisper: [0, "Chests of the sky islands"], WoodlandLongbow: [2, "Sold by the Merchant once the Eye of Cthulhu is down"],
    BonewardenSabre: [5, "Chests of the Dungeon"], ProspectorsGauntlets: [0, "Chests underground"], GlacialShield: [0, "Chests underground"]
};
for (const k of ["BloodletterBlade", "InfinityTome", "CursedApprenticeTome", "ElementalApprenticeStaff", "Longbow", "EnergySidearm", "FusionWhip", "BeastWhip", "TechWhip"]) found[k] = [7, "Your gift when you awaken"];

const memo = {};
function stage(key) {
    if (key in memo) return memo[key];
    if (key in material) return material[key];
    const it = items[key];
    if (!it) throw new Error("no stage for the material " + key + " (tools/guides/facts.js)");
    memo[key] = 99;
    const ways = it.recipes.map(r => Math.max(...r.needs.map(n => stage(n.key))));
    for (const d of it.drops) if (d.npc in dropper) ways.push(dropper[d.npc]);
    if (found[key]) ways.push(found[key][0]);
    if (!ways.length) throw new Error("nobody knows where " + key + " comes from (tools/guides/facts.js)");
    return memo[key] = Math.min(...ways);
}

const anyOf = { IronBar: "Iron/Lead Bar", SilverBar: "Silver/Tungsten Bar", GoldBar: "Gold/Platinum Bar", DemoniteBar: "Demonite/Crimtane Bar", ShadowScale: "Shadow Scale/Tissue Sample",
    MythrilBar: "Mythril/Orichalcum Bar", AdamantiteBar: "Adamantite/Titanium Bar", Wood: "Wood", LightsBane: "Light's Bane/Blood Butcherer", IceBlade: "Ice Blade/Ice Boomerang", Spear: "Spear/Trident", MythrilHalberd: "Mythril/Orichalcum Halberd",
    WandofSparking: "Wand of Sparking/Frosting", FlowerofFire: "Flower of Fire/Flamelash", ThunderStaff: "Thunder Zapper/Nimbus Rod", SapphireStaff: "Sapphire/Emerald Staff", RubyStaff: "Ruby/Diamond Staff",
    Vilethorn: "Vilethorn/Crimson Rod", WaterBolt: "Water Bolt/Book of Skulls/Demon Scythe", CursedFlames: "Cursed Flames/Golden Shower", GoldBow: "Gold/Platinum Bow", MythrilRepeater: "Mythril/Orichalcum Repeater",
    Musket: "Musket/The Undertaker", MeteorfallWings: "any class's second wings", DemonWings: "any wings", CorruptHunter: "Corrupt/Crimson Hunter", CrimsonHunter: "Corrupt/Crimson Hunter" };
const gear = k => items[k] && /Weapons|Armor|Accessories/.test(items[k].ns);

// how it is had: { from: [the pieces of the mod it eats], also: "8 Iron/Lead Bar, ...", drop: "Queen Bee (33%)", found: "..." }
function ways(key) {
    const it = items[key], out = { from: [], also: "", drop: "", found: found[key] ? found[key][1] : "" };
    if (it.recipes.length) {
        const r = it.recipes[0];
        for (const n of r.needs) if (gear(n.key)) out.from.push(n.key);
        out.also = r.needs.filter(n => !gear(n.key)).map(n => `${n.n} ${n.any ? anyOf[n.key] || n.name : n.name}`).join(", ");
    }
    const seen = {};
    for (const d of it.drops) if (d.npc in dropper && !seen[d.rate]) { seen[d.rate] = 1; out.drop += (out.drop ? ", " : "") + dropName(d); }
    return out;
}
function dropName(d) {
    const name = { SkeletronHead: "Skeletron", MartianSaucerCore: "Martian Saucer", MoonLordCore: "Moon Lord", Retinazer: "any mechanical boss", LunarTowerNebula: "Nebula Pillar", AngryBones: "Dungeon enemies",
        BigBoned: "Dungeon enemies", ShortBones: "Dungeon enemies", GraniteGolem: "Granite enemies", BrainofCthulhu: "Eater / Brain" }[d.npc] || d.name;
    return `${name} (${d.rate >= 1 ? "always" : Math.round(d.rate * 1000) / 10 + "%"})`;
}

module.exports = { dump, items, STAGES, HARD, stage, ways, gear };
