// The lines of the recipes (D-083): which weapon and which armour goes into the next one. It reads the recipes themselves
// (Content/Items/**/*.cs) and writes docs/recetas-linajes.md, so the table can never say something the game does not.
//
//   node tools/gen_recipe_lines.js                  the document
//   node tools/gen_recipe_lines.js --html <file>    also a page with the sprites, to look at
//
// The names come from docs/CONTENIDO.md: run tools/gen_content_table.ps1 first if an item was added.
const fs = require("fs"), path = require("path");
const root = path.join(__dirname, "..");
const read = f => fs.readFileSync(path.join(root, f), "utf8").replace(/^\uFEFF/, "").replace(/\r\n/g, "\n");

// "either of these" (EterniaRecipeGroups): the others of the group are not one more thing to bring
const names = {};
for (const m of read("docs/CONTENIDO.md").matchAll(/^\| `(\w+)` \| ([^|]+) \|/gm)) names[m[1]] = m[2].trim();
const label = n => names[n] || n.replace("LunarBar", "LuminiteBar").replace("Soulof", "SoulOf").replace(/([a-z])([A-Z])/g, "$1 $2").replace(" Of ", " of ");

const files = [];
(function walk(dir) {
    for (const e of fs.readdirSync(path.join(root, dir), { withFileTypes: true })) {
        const p = dir + "/" + e.name;
        if (e.isDirectory()) walk(p); else if (e.name.endsWith(".cs")) files.push(p);
    }
})("Content/Items");

const materials = {
    EterniaEvilBar: "Demonite/Crimtane Bar", EterniaEvilScale: "Shadow Scale/Tissue Sample", EterniaSilver: "Silver/Tungsten Bar", EterniaGold: "Gold/Platinum Bar",
    EterniaMythril: "Mythril/Orichalcum Bar", EterniaAdamantite: "Adamantite/Titanium Bar", EterniaHunterBow: "Corrupt Hunter/Crimson Hunter"
};
// the weapons of Terraria a recipe asks for (D-094), as the game calls them; where the world gives one or the other, both
const vanilla = {
    EterniaEvilSword: "Light's Bane/Blood Butcherer", EterniaIceBlade: "Ice Blade/Ice Boomerang", EterniaChestSpear: "Spear/Trident", EterniaMythrilHalberd: "Mythril/Orichalcum Halberd",
    EterniaSparkWand: "Wand of Sparking/Frosting", EterniaFireStaff: "Flower of Fire/Flamelash", EterniaStormStaff: "Thunder Zapper/Nimbus Rod", EterniaGemStaff: "Sapphire/Emerald Staff",
    EterniaFineStaff: "Ruby/Diamond Staff", EterniaEvilStaff: "Vilethorn/Crimson Rod", EterniaOldBook: "Water Bolt/Book of Skulls/Demon Scythe", EterniaEvilBook: "Cursed Flames/Golden Shower",
    EterniaGoldBow: "Gold/Platinum Bow", EterniaMythrilRepeater: "Mythril/Orichalcum Repeater", EterniaOrbGun: "Musket/The Undertaker",
    FieryGreatsword: "Volcano", BladeofGrass: "Blade of Grass", Excalibur: "Excalibur", ChlorophyteSaber: "Chlorophyte Saber", NightsEdge: "Night's Edge", SolarEruption: "Solar Eruption", DayBreak: "Daybreak",
    ThornChakram: "Thorn Chakram", Pwnhammer: "Pwnhammer", ChlorophyteWarhammer: "Chlorophyte Warhammer", Gungnir: "Gungnir", ChlorophytePartisan: "Chlorophyte Partisan",
    IceRod: "Ice Rod", NebulaArcanum: "Nebula Arcanum", NebulaBlaze: "Nebula Blaze", CrystalStorm: "Crystal Storm", RainbowRod: "Rainbow Rod",
    DemonBow: "Demon Bow", TendonBow: "Tendon Bow", MoltenFury: "Molten Fury", ChlorophyteShotbow: "Chlorophyte Shotbow", DaedalusStormbow: "Daedalus Stormbow", Phantasm: "Phantasm",
    FlintlockPistol: "Flintlock Pistol", Boomstick: "Boomstick", PhoenixBlaster: "Phoenix Blaster", Shotgun: "Shotgun", Minishark: "Minishark", VortexBeater: "Vortex Beater",
    SpaceGun: "Space Gun", OnyxBlaster: "Onyx Blaster", SuperStarCannon: "Super Star Shooter",
    ThornWhip: "Snapthorn", BoneWhip: "Spinal Tap", SwordWhip: "Durendal", ImpStaff: "Imp Staff", SpiderStaff: "Spider Staff", OpticStaff: "Optic Staff", StardustCellStaff: "Stardust Cell Staff"
};
const groups = { EterniaHunterBow: ["CorruptHunter", "CrimsonHunter"] };
const items = {};
for (const f of files.filter(f => /\/(Weapons|Armor)\//.test(f))) {
    const text = read(f), classes = [...text.matchAll(/^    public (?:sealed )?class (\w+)/gm)];
    classes.forEach((c, i) => {
        const body = text.slice(c.index, i + 1 < classes.length ? classes[i + 1].index : undefined);
        const recipes = [...body.matchAll(/CreateRecipe\([\s\S]*?\.Register\(\)/g)].map(r => r[0]);
        if (recipes.length) items[c[1]] = { name: c[1], file: f, armor: f.includes("/Armor/"), recipes, from: [], rest: "" };
    });
}
for (const it of Object.values(items)) {
    it.recipes.forEach((r, i) => {
        const rest = [];
        for (const m of r.matchAll(/(?:AddIngredient<(?:[\w.]+\.)?(\w+)>\((\d*)\))|(?:AddIngredient\(ItemID\.(\w+)(?:, (\d+))?\))|(?:AddRecipeGroup\((?:RecipeGroupID\.)?"?(\w+)"?, (\d+)\))/g)) {
            const what = m[1] || m[3] || m[5], many = +(m[2] || m[4] || m[6] || 1);
            const parts = groups[what] || (items[what] ? [what] : []);
            for (const p of parts) if (!it.from.includes(p)) it.from.push(p);
            if (vanilla[what]) it.vanilla = vanilla[what];
            else if (!parts.length) rest.push(`${many} ${materials[what] || label(what)}`);
        }
        if (it.vanilla && i === 0) rest.unshift(`**${it.vanilla}**`);
        if (i === 0) it.rest = rest.join(", ");
    });
}

// Families, by what starts them, in the order a player meets them.
const families = [
    ["Espadas (Swordsman)", ["TrainingBlade", "Thornrender", "ReveniteCleaver", "SoulforgedSabre"]],
    ["Puños (Fighter)", ["PaddedFists", "ThornfistGauntlets"]],
    ["Escudos (Guardian)", ["WoodenShield", "GlacialShield"]],
    ["Bastones (Elementalist)", ["ApprenticeWand", "EmberSpark", "GaleScepter", "GlacialScepter"]],
    ["Infinito (Infinity Mage)", ["ManaSpark", "WellspringTome", "ReveniteScepter"]],
    ["Maldiciones (Cursed Mage)", ["InitiatesGrimoire", "VoidRod", "EclipseStaff"]],
    ["Arcos (Archer)", ["TrainingBow", "HuntersBranch", "JungleStinger", "ReveniteLongbow"]],
    ["Armas de fuego (Gunslinger)", ["ScrapPistol", "RattlerSMG", "Chatterbox", "HellfireRepeater"]],
    ["Energía (Energy Gunner)", ["CoilPistol", "SparkCarbine", "TeslaRepeater", "ElectromagneticRifle", "RailgunPrototype", "ExperimentalPlasmaShotgun", "ExperimentalPhotonRifle", "UnstablePlasmaCannon", "PulseLauncher", "LaserRifle", "PulseSMG"]],
    ["Látigos (Summoner)", ["TrainingWhip", "ThornLash", "CircuitLash", "ReveniteLash"]],
    ["Legión y drones (Summoner)", ["WispLantern", "ScoutDroneKit"]],
    ["Grimorios (Necromancer)", ["GrimoireOfDeath"]],
    ["Armaduras", ["Soulstone", "Wraithite", "Steelbound", "Emberweave", "Ritualist", "HuntersGarb", "Packmaster", "LichRegalia"]]
];
const alone = ["TamerWhistle"];

// An armour set is one entry: its first piece stands for the others (helm from helm, and so on).
const sets = {};
for (const it of Object.values(items).filter(i => i.armor)) {
    const s = path.basename(it.file, ".cs").replace(/Set$/, "");
    const e = sets[s] ??= { name: s, armor: true, from: [], rest: it.rest, sprite: it, title: s.replace(/([a-z])([A-Z])/g, "$1 $2") };
    for (const p of it.from) { const q = path.basename(items[p].file, ".cs").replace(/Set$/, ""); if (!e.from.includes(q)) e.from.push(q); }
}
const all = {};
for (const it of Object.values(items)) if (!it.armor) all[it.name] = { ...it, title: label(it.name), sprite: it };
Object.assign(all, sets);

const next = {};
for (const it of Object.values(all)) for (const p of it.from) (next[p] ??= []).push(it.name);
const depth = n => 1 + Math.max(0, ...(next[n] || []).map(depth));

// The longest way first; what leaves it is a branch of its own, told from the piece it leaves.
const drawn = new Set();
function lines(start) {
    const out = [], todo = [[start, null]];
    while (todo.length) {
        const [first, parent] = todo.shift();
        if (drawn.has(first)) continue;       // a second part of one already told: its own entry names it
        const steps = [];
        let n = first, joins = null;
        while (n) {
            if (drawn.has(n)) { joins = n; break; }
            drawn.add(n); steps.push(n);
            const after = (next[n] || []).slice().sort((a, b) => depth(b) - depth(a) || a.localeCompare(b));
            for (const side of after.slice(1)) todo.push([side, n]);
            n = after[0];
        }
        out.push({ parent, steps, joins });
    }
    return out;
}
const told = families.map(([title, starts]) => ({ title, lines: starts.flatMap(s => { if (!all[s]) throw new Error("no such start: " + s); return lines(s); }) }));
const lost = Object.keys(all).filter(n => !drawn.has(n) && !alone.includes(n));
if (lost.length) throw new Error("in no line (add their start to a family): " + lost.join(", "));

const grown = Object.values(items).filter(i => i.from.length).length, foreign = Object.values(items).filter(i => i.vanilla).length;
let md = `# Linajes de recetas (D-083)

> **Se genera** con \`node tools/gen_recipe_lines.js\` leyendo las recetas del código: no se edita a mano.
> La regla: un arma nueva se hace con la que ya llevas, que se gasta y ocupa el lugar de parte de los lingotes. Lo vigila
> \`tests/RecipeLinesSourceSmokeTest.ps1\`.

${grown} de ${Object.keys(items).length} armas y piezas de armadura con receta salen de una anterior del mod. Las demás **empiezan** una línea
(la primera de cada una). En las armaduras, cada pieza sale de la misma pieza del conjunto anterior: casco de casco.

**${foreign} armas piden además un arma de Terraria** (en negrita; D-094), de su misma clase y de su etapa o anterior: el
escudo se queda con la lanza, el libro con otro libro, el arco con el arco. Ocupa el lugar de los lingotes que ella misma
cuesta. Todas se pueden volver a conseguir: se hacen, se compran o salen de cofres y jefes. Donde el mundo da una u otra,
vale cualquiera de las dos.

`;
for (const f of told) {
    md += `## ${f.title}\n\n`;
    for (const l of f.lines) {
        const t = l.steps.map((s, i) => i === 0 && !l.parent ? `**${all[s].title}**` : all[s].title);
        md += `- ${l.parent ? `*desde ${all[l.parent].title}* → ` : ""}${t.join(" → ")}${l.joins ? `${t.length ? " → " : ""}*se une en ${all[l.joins].title}*` : ""}\n`;
    }
    md += "\n### Lo que pide cada una además de la anterior\n\n| Se hace | Con | Y |\n|---|---|---|\n";
    for (const l of f.lines) for (const s of l.steps) if (all[s].from.length || all[s].vanilla) md += `| ${all[s].title} | ${!all[s].from.length ? "(empieza la línea)" : all[s].from.map(p => all[p].title).join(all[s].from.length > 1 && /Hunter/.test(all[s].from[1]) ? " o " : " + ")} | ${all[s].rest}${all[s].armor ? " (el casco)" : ""} |\n`;
    md += "\n";
}
md += `Aparte: ${alone.map(n => all[n].title).join(", ")} (se hace de madera y no mejora: llama a tus criaturas domadas).\n`;
fs.writeFileSync(path.join(root, "docs/recetas-linajes.md"), md);
console.log(`docs/recetas-linajes.md: ${grown} of ${Object.keys(items).length} grow from an earlier one`);

const at = process.argv.indexOf("--html");
if (at > 0) {
    // an animated icon is a strip of frames, one above another: the first one is shown
    const frames = Object.fromEntries([...read("Content/Systems/WeaponAnimationSystem.cs").matchAll(/\("(\w+)", (\d+), \d+\)/g)].map(m => [m[1], +m[2]]));
    const png = it => {
        const own = path.join(root, path.dirname(it.sprite.file), it.sprite.name + ".png");
        if (!fs.existsSync(own)) return null;
        const b = fs.readFileSync(own);
        return { src: "data:image/png;base64," + b.toString("base64"), w: b.readUInt32BE(16), h: b.readUInt32BE(20) / (frames[it.sprite.name] || 1) };
    };
    const cell = (n, dim, before) => {
        const it = all[n], or = Object.values(groups).find(g => it.from.every(p => g.includes(p)) && it.from.length === g.length),
            more = (or ? [] : it.from.filter(p => p !== before)).map(p => all[p].title).concat(it.rest || []).join(", ").replace(/\*\*/g, ""), p = png(it), k = p ? Math.min(1, 64 / Math.max(p.w, p.h)) : 1;
        return `<div class="it${dim ? " dim" : ""}"><div class="pic">${p ? `<i style="width:${Math.round(p.w * k)}px;height:${Math.round(p.h * k)}px;background:url(${p.src}) 0 0/${Math.round(p.w * k)}px auto no-repeat"></i>` : "?"}</div><b>${it.title}</b>${dim ? "" : `<span>${it.from.length ? "+ " + more : more}</span>`}</div>`;
    };
    const arrow = `<div class="ar">→</div>`;
    const html = `<!DOCTYPE html><html lang="es"><head><meta charset="utf-8"><title>Linajes de recetas</title><style>
:root{color-scheme:dark}*{box-sizing:border-box}body{margin:0;background:#14121d;color:#e9e4f2;font:14px/1.4 "Segoe UI",system-ui,sans-serif;padding:28px 24px 60px}
main{max-width:1320px;margin:auto}h1{font-size:26px;margin:0 0 6px}p{margin:0 0 6px;color:#b6adc9;max-width:76ch}h2{font-size:18px;margin:34px 0 10px;padding-bottom:6px;border-bottom:1px solid #37304d;color:#ffd98a}
.ln{display:flex;flex-wrap:wrap;align-items:stretch;gap:4px;margin:0 0 12px;padding:8px;background:#1c1929;border-radius:8px}
.it{width:128px;padding:8px 6px;text-align:center;background:#262138;border-radius:6px;display:flex;flex-direction:column;align-items:center;gap:4px}.it b{font-size:12.5px;font-weight:600;line-height:1.25}.it span{font-size:11px;color:#a79dbf;line-height:1.3}
.pic{height:64px;display:grid;place-items:center}.pic i{display:block;image-rendering:pixelated}.dim{background:none;border:1px dashed #4a4166;opacity:.75}.ar{display:grid;place-items:center;color:#ffd98a;font-size:18px;width:20px}.jn{align-self:center;color:#9fe0c0;font-size:12.5px;padding:0 8px}
</style></head><body><main><h1>Cada arma se hace con la anterior</h1><p>${grown} de ${Object.keys(items).length} armas y piezas de armadura salen ahora de una anterior del mod. La anterior se gasta y ocupa el lugar de parte de los lingotes.</p><p>Cada fila es una línea. El primer objeto la empieza; el borde punteado marca de cuál se separa una rama. Debajo de cada nombre, lo que pide además de la anterior.</p>
${told.map(f => `<h2>${f.title}</h2>` + f.lines.map(l => `<div class="ln">${[...(l.parent ? [cell(l.parent, true)] : []), ...l.steps.map((s, i) => cell(s, false, i ? l.steps[i - 1] : l.parent))].join(arrow)}${l.joins ? arrow + `<div class="jn">se une en<br><b>${all[l.joins].title}</b></div>` : ""}</div>`).join("")).join("")}
</main></body></html>`;
    fs.writeFileSync(process.argv[at + 1], html);
    console.log(process.argv[at + 1]);
}
