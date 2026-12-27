"use strict";
// tools/gen_guide_tables.js -- the tables of the full guides (docs/<subclass>-guide.md in Spanish and docs/en/ in English): every weapon,
// every set, every accessory and the road boss by boss, out of the same data as the Discord pictures (tools/gen_guides.js). A table is
// known by its first line, so what is written around it by hand stays; what is inside is written over.
//
//   node tools/gen_guide_tables.js            writes them
//   node tools/gen_guide_tables.js --check    changes nothing; says which are old, and any "Weapon (30)" whose number is not the game's
//
// The Spanish words are in tools/guides/es.txt, row by row the same as lines.txt and routes.txt: a missing one stops the script.
const fs = require("fs"), path = require("path");
const F = require("./guides/facts.js"), U = require("./guides/subclasses.js"), R = require("./guides/routes.js");
const repo = path.dirname(__dirname), check = process.argv.includes("--check");

const es = {}; let part = null;
for (const l of fs.readFileSync(path.join(__dirname, "guides", "es.txt"), "utf8").split(/\r?\n/)) {
    if (!l.trim() || l[0] === "#") continue;
    if (l[0] === "=") { es[l.slice(1).trim()] = part = {}; continue; }
    const c = l.split("|").map(x => x.trim()); part[c[0]] = c.slice(1);
}
const need = (kind, key) => { const v = (es[kind] || {})[key]; if (!v) throw new Error(`es.txt: "${key}" is missing under "= ${kind}"`); return v; };

const GUIDES = { swordsman: "swordsman", fighter: "fighter", guardian: "guardian", infinity: "infinity-mage", cursed: "cursed-mage", elementalist: "elementalist", archer: "archer", gunslinger: "gunslinger",
    energy: "energy-gunner", advanced: "advanced-summoner", beast: "beast-tamer", tech: "tech-summoner" };
const NAMES = { KS: "King Slime", EYE: "Eye of Cthulhu", EVIL: "Eater / Brain", BEE: "Queen Bee", SKEL: "Skeletron", DEER: "Deerclops", P1: "Prototype-01", WALL: "Wall of Flesh", QS: "Queen Slime", TWINS: "The Twins",
    DEST: "The Destroyer", PRIME: "Skeletron Prime", P2: "Prototype-02", PLANT: "Plantera", GOLEM: "Golem", FISH: "Duke Fishron / Empress of Light", CULT: "Lunatic Cultist + Pillars", ML: "Moon Lord", END: "After the Moon Lord" };

// the few words around the data, in both languages. The Spanish of a piece's tooltip is put together from its parts: they are all "+N% something"
const W = {
    en: { left: "Left", right: "Right", "HOLD left": "Hold left", "HOLD right": "Hold right", RAISED: "Raised", STRUCK: "When struck", "LOWER IT": "As you lower it", PARRY: "Right, a parry", or: "or", drop: "Dropped by", theSet: f => `the ${f} set`, tame: "Tame", damage: "damage", defense: "defense",
        weapons: "| When | Weapon | Damage | What it does | How to get it |", sets: "| When | Set | Defense | The pieces | With all three | Made of |", accessories: "| Accessory | What it does | Made of |", road: "| Boss | Weapons | Armour | Accessories | How |" },
    es: { left: "Izquierdo", right: "Derecho", "HOLD left": "Mantén el izquierdo", "HOLD right": "Mantén el derecho", RAISED: "En alto", STRUCK: "Cuando te golpean", "LOWER IT": "Al bajarlo", PARRY: "Derecho, una parada", or: "o", drop: "Cae de", theSet: f => `el set ${f}`, tame: "Doma", damage: "de daño", defense: "de defensa",
        weapons: "| Cuándo | Arma | Daño | Qué hace | Cómo se consigue |", sets: "| Cuándo | Set | Defensa | Las piezas | Con las tres | De qué se hace |", accessories: "| Accesorio | Qué hace | De qué se hace |", road: "| Jefe | Armas | Armadura | Accesorios | Cómo |" }
};
const PIECE = [[/melee critical strike chance/g, "de crítico cuerpo a cuerpo"], [/ranged critical strike chance/g, "de crítico a distancia"], [/magic critical (strike )?chance/g, "de crítico mágico"], [/critical chance|(?<=% )crit\b/g, "de crítico"],
    [/a little life steal/g, "un poco de robo de vida"], [/20% chance not to consume ammo/g, "un 20% de no gastar munición"], [/much faster mana regeneration/g, "el maná vuelve mucho más rápido"], [/faster mana regeneration/g, "el maná vuelve más rápido"],
    [/faster life regeneration/g, "la vida vuelve más rápido"], [/melee speed and movement speed/g, "de velocidad cuerpo a cuerpo y al moverte"], [/movement speed/g, "de velocidad al moverte"], [/(melee|ranged|ranged attack|summon|whip) speed/g, (_, k) => "de velocidad " + { melee: "cuerpo a cuerpo", ranged: "a distancia", "ranged attack": "a distancia", summon: "de invocación", whip: "de látigo" }[k]],
    [/melee damage/g, "de daño cuerpo a cuerpo"], [/ranged damage/g, "de daño a distancia"], [/magic damage/g, "de daño mágico"], [/summon damage/g, "de daño de invocación"], [/damage reduction/g, "de reducción de daño"], [/aura damage/g, "de daño del aura"], [/(?<=% )damage/g, "de daño"],
    [/maximum mana/g, "de maná máximo"], [/maximum life/g, "de vida máxima"], [/mana cost/g, "de coste de maná"], [/(?<=\d )defense/g, "de defensa"], [/(?<=\+1 )minion/g, "invocación"], [/ and /g, " y "]];
function piece(words, lang) {
    if (lang === "en") return words;
    const t = PIECE.reduce((s, [a, b]) => s.replace(a, b), words), left = t.match(/\b(the|chance|damage|speed|faster|strike|mana|life|minion|defense|and)\b/);
    if (left) throw new Error(`no Spanish for "${words}" (${t})`);
    return t;
}
const said = (t, lang) => lang === "en" ? t : need("sources", t)[0];

function what(key, lang) {
    const line = lang === "en" ? R.lines[key] : (([left, right]) => ({ left: left || "", right: right || "" }))(need("weapons", key));
    if (!!line.left !== !!R.lines[key].left || !!line.right !== !!R.lines[key].right) throw new Error(`es.txt: ${key} does not have the same clicks as lines.txt`);
    // which button it is was decided with the English line: the marks are the same in both
    const m = R.moves(key), mine = R.moves(key, line);
    if (m.length === 1 && m[0].button === "left" && !m[0].tag) return line.left;
    return m.map((x, i) => { const name = x.tag === "HOLD" ? W[lang][`HOLD ${x.button || "left"}`] : W[lang][x.tag || x.button], t = mine[i].text; return mine[i].colon ? `**${name}:** ${t[0].toUpperCase()}${t.slice(1)}` : `**${name}** ${t}`; }).join(". ").replace(/([.!?])\. /g, "$1 ");
}
// its damage, and what a cast costs a Mage: mana, or Cursed Energy (which only the tooltip tells)
function cost(key, lang) {
    const it = F.items[key], energy = /Costs (\d+) Cursed Energy/.exec(it.words.join(" "));
    return it.damage <= 0 ? "\u2014" : energy ? `${it.damage} \u00b7 ${energy[1]} ${lang === "en" ? "Energy" : "de Energía"}` : it.mana > 0 ? `${it.damage} \u00b7 ${it.mana} ${lang === "en" ? "mana" : "de maná"}` : String(it.damage);
}
function how(key, lang) {
    const w = F.ways(key), out = [], t = W[lang];
    if (F.items[key].recipes.length) out.push([...w.from.map(k => `**${F.items[k].name}**`), ...(w.also ? w.also.split(", ") : [])].join(" + "));
    if (w.found) out.push(said(w.found, lang));
    if (w.drop) out.push(`${t.drop} ` + (lang === "en" ? w.drop : w.drop.replace(/(^|, )([^(]+) \((always|[\d.]+%)\)/g, (_, a, who, rate) => `${a}${(es.sources[who] || [who])[0]} (${rate === "always" ? "siempre" : rate})`)));
    return out.map((s, i) => i ? `${t.or} ${s[0].toLowerCase()}${s.slice(1)}` : s).join(", ");
}
const row = c => { for (const x of c) if (/\||undefined/.test(x)) throw new Error("a broken cell: " + x); return `| ${c.join(" | ")} |`; };
const table = (head, rows) => [head, "|" + "---|".repeat(head.split("|").length - 2), ...rows.map(row)];
const setsOf = u => [u.classSet, ...u.sets, ...U.ores].map(k => R.sets[k]).sort((a, b) => a.stage - b.stage);
const make = {
    weapons: (id, lang) => U[id].weapons.slice().sort((a, b) => F.stage(a) - F.stage(b) || F.items[a].damage - F.items[b].damage).map(k => [said(R.eraOf(F.stage(k)), lang), `**${F.items[k].name}**`, cost(k, lang), what(k, lang), how(k, lang)]),
    sets: (id, lang) => setsOf(U[id]).map(s => { const m = R.madeOf(s); return [said(R.eraOf(s.stage), lang), `**${s.title}**`, String(s.defense), [s.head, s.body, s.legs].map(p => piece(F.items[p].words.join(", "), lang)).join(" / "), lang === "en" ? s.bonus.replace(/\s*\n\s*/g, " ") : need("sets", s.key)[0], [...m.from.map(W[lang].theSet), ...m.also].join(" + ")]; }),
    accessories: (id, lang) => [...U[id].accessories, ...U.any[U[id].cls], ...U.line[U[id].cls], ...U.wings[U[id].cls]].map(k => [`**${F.items[k].name}**`, lang === "en" ? R.effects(k).map(w => w.replace(/\.$/, "")).join(". ") : need("accessories", k)[0], how(k, lang)]),
    road: (id, lang, hard) => R.route[id].filter((s, i) => (i >= 8) === hard).map(s => {
        const col = U[id].cls === "Warrior" ? 0 : U[id].cls === "Summoner" ? 2 : 1;
        return [`**${NAMES[s.id]}**`, s.weapons.map(k => F.items[k].damage > 0 ? `${F.items[k].name} (${F.items[k].damage})` : F.items[k].name).join(", "), `${s.set.title} (${s.set.defense})`,
            s.accessories.map(k => F.items[k].name).join(", ") + (s.vanilla ? (s.accessories.length ? ", " : "") + s.vanilla : ""), (lang === "en" ? s.how : need("how", s.id)[col]) + (s.tame ? `. **${W[lang].tame}:** ${s.tame}` : "")];
    })
};

const wrong = [], byName = {}; let written = 0;
for (const it of Object.values(F.items)) if (it.damage > 0) byName[it.name] = it.damage;
const names = Object.keys(byName).sort((a, b) => b.length - a.length).map(n => n.replace(/[.*+?^${}()|[\]\\]/g, "\\$&")).join("|");
for (const [id, file] of Object.entries(GUIDES)) for (const lang of ["es", "en"]) {
    const f = path.join(repo, "docs", lang === "en" ? "en" : "", file + "-guide.md"), raw = fs.readFileSync(f, "utf8"), eol = raw.includes("\r\n") ? "\r\n" : "\n";
    const lines = raw.split(/\r?\n/), out = []; let seen = { weapons: 0, sets: 0, accessories: 0, road: 0 };
    for (let i = 0; i < lines.length; i++) {
        const kind = Object.keys(seen).find(k => lines[i] === W[lang][k]);
        if (!kind) { out.push(lines[i]); continue; }
        out.push(...table(lines[i], make[kind](id, lang, kind === "road" && seen.road === 1))); seen[kind]++;
        while (i + 1 < lines.length && lines[i + 1].startsWith("|")) i++;
    }
    const name = path.relative(repo, f).replace(/\\/g, "/");
    for (const [k, n] of Object.entries(seen)) if (n !== (k === "road" ? 2 : 1)) wrong.push(`${name}: ${n} tables of ${k}`);
    // a number written by hand beside a weapon's name is the game's, or it is a mistake
    for (const m of out.join(" ").replace(/ > /g, " ").matchAll(new RegExp(`(?<![A-Za-z] )(${names})\\*{0,2} \\((\\d+)(?=[ ),/])`, "g"))) if (Number(m[2]) !== byName[m[1]]) wrong.push(`${name}: says ${m[1]} (${m[2]}), and it is ${byName[m[1]]}`);
    const text = out.join(eol);
    if (text !== raw) { if (check) wrong.push(`${name}: its tables are old; run node tools/gen_guide_tables.js`); else { fs.writeFileSync(f, text); written++; } }
}
if (wrong.length) { console.error(wrong.join("\n")); process.exitCode = 1; }
console.log(check ? (wrong.length ? "the full guides are out of date" : "the full guides say what the game says") : `${written} guides written`);
