// Reads routes.txt and lines.txt, and checks them against the game's own data: a weapon, a set or an accessory that cannot be had yet
// at that boss is an error, and so is a weapon without its line (tools/gen_guides.js).
const fs = require("fs"), path = require("path");
const F = require("./facts.js"), U = require("./subclasses.js");

const STOPS = [
    { id: "KS", name: "KING SLIME", have: 0 }, { id: "EYE", name: "EYE OF CTHULHU", have: 1 }, { id: "EVIL", name: "EATER / BRAIN", have: 2 }, { id: "BEE", name: "QUEEN BEE", have: 3 },
    { id: "SKEL", name: "SKELETRON", have: 4 }, { id: "DEER", name: "DEERCLOPS", have: 5 }, { id: "P1", name: "PROTOTYPE-01", have: 5, own: true }, { id: "WALL", name: "WALL OF FLESH", have: 6 },
    { id: "QS", name: "QUEEN SLIME", have: 7 }, { id: "TWINS", name: "THE TWINS", have: 7 }, { id: "DEST", name: "THE DESTROYER", have: 8 }, { id: "PRIME", name: "SKELETRON PRIME", have: 8.3 },
    { id: "P2", name: "PROTOTYPE-02", have: 9, own: true }, { id: "PLANT", name: "PLANTERA", have: 10 }, { id: "GOLEM", name: "GOLEM", have: 11 }, { id: "FISH", name: "DUKE FISHRON / EMPRESS", have: 12 },
    { id: "CULT", name: "CULTIST + PILLARS", have: 12.5 }, { id: "ML", name: "MOON LORD", have: 13 }, { id: "END", name: "AFTER THE MOON LORD", have: 14 }
];
const rows = file => fs.readFileSync(path.join(__dirname, file), "utf8").split(/\r?\n/).filter(l => l.trim() && l[0] !== "#");
const cells = l => l.split("|").map(c => c.trim());

const sets = {};
for (const s of F.dump.sets) {
    const name = s.head.replace(/(Helm|Hood|Hat|Cap|Crown|Mask|Skull|Tricorne|Goggles|Wrap)$/, "");
    sets[name] = { key: name, title: F.items[s.head].name.replace(/ [^ ]+$/, ""), ...s, defense: [s.head, s.body, s.legs].reduce((a, k) => a + F.items[k].defense, 0), stage: Math.max(...[s.head, s.body, s.legs].map(F.stage)) };
}

const lines = {}, blocks = {}, wrong = [];
for (const l of rows("lines.txt")) { const c = cells(l); lines[c[0]] = { left: c[1], right: c[2] }; if (!F.items[c[0]]) wrong.push("lines.txt: no such item " + c[0]); }
let block = null;
for (const l of rows("routes.txt")) {
    if (l[0] === "=") { blocks[l.slice(1).trim()] = block = {}; continue; }
    const c = cells(l); block[c[0]] = c.slice(1);
}
const list = s => (s || "").split(/\s+/).filter(Boolean);

const route = {};
for (const id of Object.keys(U).filter(k => U[k].weapons)) {
    const u = U[id], how = u.cls === "Warrior" ? 0 : u.cls === "Summoner" ? 2 : 1;
    for (const w of u.weapons) if (!lines[w]) wrong.push(`lines.txt: ${w} has no line`);
    route[id] = STOPS.map(s => {
        const r = blocks[id][s.id];
        if (!r) { wrong.push(`${id} has no row for ${s.id}`); return null; }
        const o = { ...s, weapons: list(r[0]), set: sets[r[1]], accessories: list(r[2]), tame: r[3] || "", vanilla: blocks[u.cls][s.id][0], how: blocks.how[s.id][how] };
        if (!o.set) wrong.push(`${id} ${s.id}: no such set ${r[1]}`); else if (o.set.stage > s.have) wrong.push(`${id} ${s.id}: ${r[1]} is only had after ${F.STAGES[Math.floor(o.set.stage)]}`);
        for (const k of o.weapons.concat(o.accessories)) {
            if (!F.items[k]) wrong.push(`${id} ${s.id}: no such item ${k}`);
            else if (F.stage(k) > s.have) wrong.push(`${id} ${s.id}: ${k} is only had after ${F.STAGES[Math.floor(F.stage(k))]} (${F.stage(k)})`);
        }
        return o;
    });
}
// the road of "Start here": the calls and the steps of the level cap come from the mod's code
const code = f => fs.readFileSync(path.join(__dirname, "..", "..", "Content", "Progression", f), "utf8");
const CALLED = { SuspiciousLookingEye: "Suspicious Looking Eye", QueenSlimeCrystal: "Gelatin Crystal", EmpressButterfly: "Prismatic Lacewing", GuideVoodooDoll: "Guide Voodoo Doll" };
const spaced = k => CALLED[k] || k.replace(/([a-z])([A-Z])/g, "$1 $2");
const calls = {};
for (const m of code("BossGuide.cs").matchAll(/(?:case NPCID\.(\w+): |NPCType<(\w+)>\(\)\)\s*\{\s*)return new Call\((?:ItemID\.(\w+)|ModContent\.ItemType<(\w+)>\(\)|0), (?:null|"([^"]*)"), "([^"]*)"\)/g)) calls[m[1] || m[2]] = { with: m[5] || spaced(m[3] || m[4]), how: m[6] };
const steps = Object.fromEntries([...code("LevelCapRules.cs").matchAll(/new Boss\("[^"]*", "([^"]*)", (\d+), (true|false)\)/g)].map(m => [m[1], { step: Number(m[2]), road: m[3] === "true" }]));
const WHO = { KS: ["KingSlime", "King Slime"], EYE: ["EyeofCthulhu", "Eye of Cthulhu"], EVIL: ["EaterofWorldsHead+BrainofCthulhu", "Eater/Brain"], BEE: ["QueenBee", "Queen Bee"], SKEL: ["SkeletronHead", "Skeletron"], DEER: ["Deerclops", "Deerclops"], P1: ["Prototype01", "Prototype-01"], WALL: ["WallofFlesh", "Wall of Flesh"], QS: ["QueenSlimeBoss", "Queen Slime"], TWINS: ["Retinazer", "the Twins"], DEST: ["TheDestroyer", "the Destroyer"], PRIME: ["SkeletronPrime", "Skeletron Prime"], P2: ["Prototype02", "Prototype-02"], PLANT: ["Plantera", "Plantera"], GOLEM: ["Golem", "Golem"], FISH: ["DukeFishron+HallowBoss", "Duke Fishron+the Empress"], CULT: ["CultistBoss", "the Cultist"], ML: ["MoonLordCore", "Moon Lord"] };
let cap = Number(/StartCap = (\d+)/.exec(code("LevelCapRules.cs"))[1]);
const start = STOPS.map(s => {
    const r = blocks.start[s.id], who = WHO[s.id], o = { ...s, set: sets[r[0]], opens: r[1], calls: [], step: 0, road: false };
    if (!o.set || o.set.stage > s.have) wrong.push(`start ${s.id}: ${r[0]} cannot be worn yet`);
    if (who) {
        for (const n of who[0].split("+")) if (calls[n]) o.calls.push(calls[n]); else wrong.push(`start ${s.id}: BossGuide.cs has no call for ${n}`);
        for (const n of who[1].split("+")) if (steps[n]) { o.step += steps[n].step; o.road = steps[n].road; } else wrong.push(`start ${s.id}: LevelCapRules.cs has no ${n}`);
    }
    o.cap = cap += o.step;
    return o;
});
if (cap !== 100) wrong.push(`the caps add up to ${cap}, not to 100`);
if (wrong.length) throw new Error("the guides' data is wrong:\n  " + wrong.join("\n  "));
// what each click of a weapon does: { button: "left", "right" or "" (neither, or it says so itself), tag: "HOLD", "PARRY"..., colon: "HOLD: ..." and not "HOLD to...", text }
function moves(key, line) {
    const l = line || lines[key], words = F.items[key].words.join(" / "), out = [];
    const rightHold = /^HOLD/.test(l.right) && /hold right click|RIGHT CLICK - Hold/i.test(words);
    if (l.left) out.push({ button: "left", tag: "", colon: true, text: l.left });
    if (l.right) {
        const m = /^(HOLD|RAISED|STRUCK|LOWER IT|PARRY)\b([,:]?)\s*(.*)$/.exec(l.right);
        out.push({ button: !m || m[1] === "PARRY" || rightHold ? "right" : m[1] === "HOLD" ? "left" : "", tag: m ? m[1] : "", colon: !m || !!m[2], text: m ? m[3] : l.right });
    }
    return out;
}
// what the three pieces of a set are made of, added up: { from: [the sets it grows from], also: ["30 Bone", ...] }
function madeOf(s) {
    const pieces = [s.head, s.body, s.legs], from = new Set(), mats = {};
    for (const p of pieces) for (const n of F.items[p].recipes[0].needs) {
        if (F.gear(n.key)) from.add(Object.values(sets).find(x => [x.head, x.body, x.legs].includes(n.key)).title);
        else mats[n.key] = { name: F.ways(p).also.split(", ").map(t => t.replace(/^\d+ /, "")).find((t, i) => F.items[p].recipes[0].needs.filter(x => !F.gear(x.key))[i].key === n.key), n: (mats[n.key]?.n || 0) + n.n };
    }
    return { from: [...from], also: Object.values(mats).map(m => `${m.n} ${m.name}`) };
}
const ERAS = [[0, 1, "From the start"], [2, 4, "The evil biome, the jungle, the Underworld"], [5, 6, "After Skeletron"], [7, 7, "Early hardmode"], [8, 10, "After the mechanical bosses"], [11, 11, "After Plantera"], [12, 13, "After Golem"], [14, 14, "After the Moon Lord"]];
const eraOf = s => ERAS.find(e => Math.floor(s) >= e[0] && Math.floor(s) <= e[1])[2];
// what an accessory does, without what every fused piece repeats
function effects(key) {
    const said = F.items[key].words.join("\n").replace(/ --\n/g, " -- ").replace(/([a-z,])\n([a-z])/g, "$1 $2").split("\n");
    const u = said.filter(w => !/^Will not be worn|^And the |^'|^With the /.test(w) && !/^The (whole|[A-Z][a-z']+ [A-Z][a-z]+( [A-Z][a-z]+)?(,| and the| Bank))/.test(w));
    return u.length ? u : said;
}
module.exports = { STOPS, sets, lines, route, start, moves, madeOf, effects, eraOf };
