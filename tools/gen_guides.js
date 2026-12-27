"use strict";
// tools/gen_guides.js -- the pictures of the Discord guides that show EVERYTHING a subclass has (owner, 2026-12-26: "muestra todas
// las armas, accesorios, armaduras de cada subclase ... que todo se vea visual"). For each of the twelve, into docs/discord-guides:
//
//   <card>-pre.png            the road before the Wall: what to carry against each boss
//   <card>-hard.png           the road after it, with what your mechanic gains on the way
//   <card>-weapons-pre.png    every weapon it has before the Wall (icon, damage, what each click does, how to get it)
//   <card>-weapons-hard.png   and after it
//   <card>-armour.png         every set it can wear, worn, with its bonus and what it is made of
//   <card>-accessories.png    its family of accessories and the ones of its class
//
// and for "Start here" the road of any class: start-pre.png and start-hard.png (how each boss is called, how far it raises the level
// cap, what it opens).
//
// The mechanic itself is <card>-play.png, drawn by tools/gen_guide_cards.ps1, which also holds each guide's title, colour and tiers:
// they are read from there. Numbers, words, recipes and drops come from tools/guides/items.json, written by the RUNNING game:
//   powershell -File tools/engine-bench.ps1 -Dump tools\guides\items.json      (after changing any item)
// The weapons' short lines are in tools/guides/lines.txt and the roads in tools/guides/routes.txt; tools/guides/routes.js refuses a
// weapon that cannot be had yet at a boss.
//
//   node tools/gen_guides.js                      all of them (about a minute)
//   node tools/gen_guides.js swordsman beast      only these
//   node tools/gen_guides.js --only pre,armour    only those pictures
//   node tools/gen_guides.js --out <dir>          somewhere else (a preview)
//   node tools/gen_guides.js news --out docs/discord-posts    news-poster.png, the #mod-news poster of this version (0.12: the four
//                                                 forms, every weapon by subclass, the recipes, the sets); never drawn unless named
//
// Needs Node.js 22+ (for its WebSocket), Edge or Chrome (the pictures are pages, photographed) and the game on disk (the player's
// body under the armour, never written to the repo). No Re-Logic texture is drawn but that body: vanilla things are named in words.
const fs = require("fs"), path = require("path"), os = require("os"), cp = require("child_process");
const K = require("./armor-kit.js"), P = K.P;
const F = require("./guides/facts.js"), U = require("./guides/subclasses.js"), R = require("./guides/routes.js"), E = require("./guides/emblems.js");

const repo = path.dirname(__dirname);
const args = process.argv.slice(2);
const opt = n => { const i = args.indexOf(n); return i < 0 ? null : args.splice(i, 2)[1]; };
const outDir = path.resolve(opt("--out") || path.join(repo, "docs", "discord-guides"));
const only = (opt("--only") || "").split(",").filter(Boolean);
const cardIds = ["start", ...Object.keys(R.route)], wanted = args.length ? args : cardIds;
for (const w of wanted) if (w !== "news" && !cardIds.includes(w)) throw new Error(`no such guide: ${w} (${cardIds.join(", ")})`);
const version = /version\s*=\s*(\S+)/.exec(fs.readFileSync(path.join(repo, "build.txt"), "utf8"))[1];

// ---- what gen_guide_cards.ps1 already says about each one ----------------------------------------------------------------
const ps1 = fs.readFileSync(path.join(__dirname, "gen_guide_cards.ps1"), "utf8");
function cardOf(id) {
    const at = ps1.search(new RegExp(`^  ${id} = @\\{`, "m")), text = ps1.slice(at, ps1.indexOf("\n  }", at));
    const str = k => (new RegExp(`${k}='((?:[^']|'')*)'`).exec(text) || [])[1]?.replace(/''/g, "'");
    const tiers = [...text.slice(text.indexOf("Tiers=")).matchAll(/Boss='((?:[^']|'')*)';\s*Name='((?:[^']|'')*)';\s*Text='((?:[^']|'')*)'/g)].slice(0, 3).map(m => ({ boss: m[1], name: m[2], text: m[3].replace(/''/g, "'") }));
    const accent = /Accent=@\((\d+),(\d+),(\d+)\)/.exec(text).slice(1).map(Number);
    if (tiers.length !== 3) throw new Error(`${id}: its three tiers were not found in gen_guide_cards.ps1`);
    const q = (/Head='(Q: (?:[^']|'')*)'; Text=/g.exec(text.slice(text.lastIndexOf("Head='Q:"))) || [])[1];
    // the Gunslinger's tiers speak of its weak points, not of its key
    return { title: str("Title"), line: str("Line"), branch: str("Branch"), gift: str("Gift"), accent, tiers, key: id === "gunslinger" ? "" : q.replace(/''/g, "'") + " \u2014 " };
}

// ---- pictures as data ---------------------------------------------------------------------------------------------------
const tmp = fs.mkdtempSync(path.join(os.tmpdir(), "eternia_guides_"));
let shots = 0;
const uri = b => { const f = path.join(tmp, `i${shots++}.png`); P.save(b, f); return "data:image/png;base64," + fs.readFileSync(f).toString("base64"); };
const icons = {};
function iconOf(key) {
    if (icons[key]) return icons[key];
    const it = F.items[key], sheet = P.load(path.join(repo, it.texture.replace(/^[^/]+\//, "") + ".png"));
    const b = P.trim(P.crop(sheet, 0, 0, sheet.w, Math.floor(sheet.h / (it.frames || 1))), 0);
    return icons[key] = { src: uri(b), w: b.w, h: b.h };
}
// an icon as big as it fits, always a whole number of screen pixels to each art pixel (art is 2x2: scale 0.5 is one to one)
function icon(key, max, cls, wide) {
    const i = iconOf(key);
    let s = 0.5; while ((s + 0.5) * i.h <= max && (s + 0.5) * i.w <= (wide || max) && s < 3) s += 0.5;
    return `<img class="px ${cls || ""}" src="${i.src}" style="width:${i.w * s}px;height:${i.h * s}px">`;
}
const emblems = {};
const emblem = (id, s) => { const e = emblems[id] = emblems[id] || (b => ({ src: uri(b), w: b.w, h: b.h }))(E.emblem(id)); return `<img class="px" src="${e.src}" style="width:${e.w * s}px;height:${e.h * s}px">`; };

// the set worn: the player's own body (tinted here, never saved to the repo by itself) under the mod's sheets
K.ensureVanilla(repo);
const SKIN = [255, 160, 120], EYES = [105, 90, 75], SHIRT = [120, 110, 100], PANTS = [120, 110, 100], HAIR = [140, 90, 50];
const worn = {};
function figure(set, scale) {
    if (!worn[set.key]) {
        const b = new P.Buf(K.W, K.H), dir = path.join(repo, "Content", "Items", "Armor");
        const def = fs.readdirSync(path.join(__dirname, "armor-sets")).find(f => f.toLowerCase() === set.key.toLowerCase() + ".js");
        const hair = def && require(path.join(__dirname, "armor-sets", def)).hair;
        const body = (n, cx, cy, t) => { const c = K.pixels(n, cx * 40, cy * 56, t); c.forEach((v, i) => v && b.pset(i % K.W, Math.floor(i / K.W), K.rgb(v))); };
        const part = (file, cx, cy) => {
            const p = path.join(dir, file + ".png"); if (!fs.existsSync(p)) return;
            const s = P.load(p);
            for (let y = 0; y < K.H; y++) for (let x = 0; x < K.W; x++) { const v = s.get(cx * 40 + x * 2, cy * 56 + y * 2); if (v >>> 24 > 8) b.pset(x, y, [v & 255, (v >>> 8) & 255, (v >>> 16) & 255]); }
        };
        const vanilla = n => fs.existsSync(path.join(K.VANILLA, n + ".rgba"));
        part(set.body + "_Back", 0, 0);
        body("Player_0_7", 8, 0, SKIN); body("Player_0_9", 8, 0, SKIN); part(set.body + "_Body", 1, 1); part(set.body + "_Body", 8, 0);
        body("Player_0_10", 0, 0, PANTS); part(set.legs + "_Legs", 0, 0);
        body("Player_0_3", 0, 0, SHIRT); part(set.body + "_Body", 0, 0);
        body("Player_0_0", 0, 0, SKIN); body("Player_0_1", 0, 0); body("Player_0_2", 0, 0, EYES);
        const h = hair === "full" ? "Player_Hair_1" : "Player_HairAlt_1"; if (hair && vanilla(h)) body(h, 0, 0, HAIR);
        part(set.head + "_Head", 0, 0);
        body("Player_0_7", 2, 0, SKIN); body("Player_0_9", 2, 0, SKIN); part(set.body + "_Body", 2, 0); part(set.body + "_Body", 0, 1);
        worn[set.key] = uri(b);
    }
    return `<img class="px" src="${worn[set.key]}" style="width:${K.W * scale}px;height:${K.H * scale}px">`;
}

// ---- words --------------------------------------------------------------------------------------------------------------
const esc = s => s.replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/ -- /g, " \u2014 ").replace(/ - /g, " \u2013 ");
const mouse = right => `<svg class="ms" viewBox="0 0 18 24"><rect x="1" y="1" width="16" height="22" rx="8" fill="#26262e" stroke="#8a8a98" stroke-width="1.6"/><path d="${right ? "M9.8 1.8h.4a6.8 6.8 0 0 1 6 6V10H9.8z" : "M8.2 1.8h-.4a6.8 6.8 0 0 0-6 6V10h6.4z"}" fill="var(--a)"/><path d="M9 1v9M1 10.4h16" stroke="#8a8a98" stroke-width="1.2"/></svg>`;
function clicks(key) {
    return R.moves(key).map(m => `<p>${m.button ? mouse(m.button === "right") : ""}<span>${m.tag ? `<b class="tag">${m.tag}</b>` : ""}${esc(m.text)}</span></p>`).join("");
}
function source(key, size) {
    const w = F.ways(key), out = [];
    if (F.items[key].recipes.length) out.push(w.from.map(k => `<i class="from">${icon(k, size || 34)}</i>`).join("<em>+</em>") + (w.from.length && w.also ? "<em>+</em>" : "") + `<span>${esc(w.also)}</span>`);
    if (w.found) out.push(`<span>${out.length ? "or " + esc(w.found[0].toLowerCase() + w.found.slice(1)) : esc(w.found)}</span>`);
    if (w.drop) out.push(`<span>${out.length ? "or dropped" : "Dropped"} by ${esc(w.drop)}</span>`);
    return out.join(" ");
}
const eraOf = R.eraOf;

// ---- the pages ----------------------------------------------------------------------------------------------------------
const css = `*{box-sizing:border-box;margin:0}body{width:1280px;background:#121216;color:#f3f3f6;font:15px/1.32 'Segoe UI',sans-serif;-webkit-font-smoothing:antialiased}
.px{image-rendering:pixelated;display:block}main{padding:26px 30px 14px;background:linear-gradient(180deg,color-mix(in srgb,var(--a) 26%,#121216) 0,#121216 190px)}
h1{font-size:46px;line-height:1.05;text-align:center;letter-spacing:.5px}h2{text-align:center;font-weight:400;font-size:19px;color:#cfcfd8;margin:6px 0 20px}
h3{color:var(--l);font-size:16px;letter-spacing:.6px;text-align:center;border-bottom:1px solid var(--d);padding-bottom:7px;margin:20px 0 12px}
.box{background:#1d1d23;border:1px solid var(--d);border-radius:10px}
.row{display:grid;grid-template-columns:196px 332px 196px 232px 1fr;align-items:center;gap:12px;padding:9px 14px 9px 10px;margin-bottom:7px;min-height:104px}
.row.own{background:color-mix(in srgb,var(--a) 13%,#1d1d23)}.boss{display:flex;align-items:center;gap:11px;font-weight:700;font-size:16px;line-height:1.15}.boss div{width:64px;display:flex;justify-content:center;flex:none}
.cell{display:flex;gap:8px;align-items:center}.it{flex:1;min-width:0;text-align:center;font-size:13.5px;line-height:1.18;font-weight:600}.it .ic{height:78px;display:flex;align-items:center;justify-content:center;margin-bottom:3px}.it small{color:var(--l);font-size:13.5px;font-weight:700}
.set{font-size:14px;font-weight:600;line-height:1.2}.set small{display:block;color:var(--l);font-size:13px;font-weight:700}.how{font-size:14.5px;color:#dcdce4;line-height:1.28}.how small{display:block;color:#9a9aa8;font-size:13px;margin-top:4px}
.heads{display:grid;grid-template-columns:196px 332px 196px 232px 1fr;gap:12px;padding:0 14px 6px 10px;color:#9a9aa8;font-size:13px;font-weight:700;letter-spacing:.5px}.heads span{text-align:center}.heads span:last-child{text-align:left}
.up{background:var(--k);border:1px solid var(--a);border-radius:10px;padding:10px 18px;margin:0 0 7px;text-align:center;font-size:16px}.up b{color:var(--l);margin-right:8px}
.grid{display:grid;grid-template-columns:1fr 1fr;gap:9px}.w{display:grid;grid-template-columns:92px 1fr;gap:12px;padding:10px 13px 10px 8px;align-items:center;min-height:112px}.w .ic{display:flex;justify-content:center;align-items:center;height:92px}
.w h4{font-size:18px;line-height:1.15;display:flex;align-items:center;gap:9px;margin-bottom:4px}.dmg{background:var(--k);border:1px solid var(--a);border-radius:6px;font-size:13px;padding:1px 7px;color:#fff;font-weight:700;white-space:nowrap}
.w p{display:flex;gap:7px;align-items:flex-start;margin:2px 0;color:#e2e2ea}.ms{width:13px;height:18px;flex:none;margin-top:1px}.tag{background:var(--a);color:#111;border-radius:4px;font-size:11.5px;padding:0 5px;margin-right:6px}
.src{display:flex;flex-wrap:wrap;align-items:center;gap:3px 6px;color:#a2a2b0;font-size:13px;margin-top:5px;font-style:normal}.src em{font-style:normal;color:#6f6f7c}.from{display:inline-flex;background:#2a2a32;border-radius:5px;padding:2px 3px}
.sets{display:grid;gap:9px}.s{padding:12px 11px;text-align:center;position:relative}.s .fig{display:flex;justify-content:center;background:radial-gradient(closest-side,color-mix(in srgb,var(--a) 30%,#1d1d23),#1d1d23);height:150px;align-items:flex-end;margin-bottom:7px}
.s h4{font-size:17px;line-height:1.15}.s .def{color:var(--l);font-weight:700;font-size:13.5px;margin:2px 0 6px}.s p{font-size:14px;color:#e2e2ea;line-height:1.27}.s .src{justify-content:center;font-size:12.5px;margin-top:7px}.pcs{display:flex;justify-content:center;gap:7px;align-items:center;height:36px;margin:4px 0}
.a{display:grid;grid-template-columns:78px 1fr;gap:12px;padding:11px 14px 11px 8px;align-items:center}.a .ic{display:flex;justify-content:center}.a h4{font-size:18px;margin-bottom:3px}.a p{color:#e2e2ea;font-size:14.5px}.a p.mine{color:var(--l)}.wide,.grid>:last-child:nth-child(odd){grid-column:1/-1}
.c{padding:9px 12px;display:grid;grid-template-columns:auto 1fr;gap:4px 12px;align-items:center;font-size:14px}.c h4{font-size:16px}.c small{color:#a2a2b0;font-size:13px}.c.great{grid-template-columns:1fr;justify-items:center;text-align:center;align-items:end}.creatures{display:grid;grid-template-columns:repeat(3,1fr);gap:8px}
.row.st,.heads.st{grid-template-columns:200px 318px 96px 214px 1fr}.call p{font-size:14.5px;color:#dcdce4;line-height:1.28;margin:2px 0}.call b{color:#fff}.cap{text-align:center}.cap b{display:block;font-size:34px;line-height:1;color:var(--l)}.cap small{color:#a2a2b0;font-size:13px}
.down{width:0;height:0;border:11px solid transparent;border-top:10px solid var(--a);border-bottom:0;margin:5px auto}
.forms{display:grid;grid-template-columns:repeat(4,1fr);gap:9px}.forms .body{height:360px;display:flex;align-items:center;justify-content:center;background:radial-gradient(closest-side,#3a2360,#1d1d23)}.forms .src{font-size:14px}
.wall{padding:8px 14px}.line{display:grid;grid-template-columns:170px 1fr;align-items:center;border-bottom:1px solid #2b2b33;min-height:58px}.line:last-child{border:0}.line b{color:var(--c);filter:brightness(1.35);font-size:16px}.line div{display:flex;flex-wrap:wrap}.line i{width:58px;height:54px;display:flex;align-items:center;justify-content:center}
.chains{padding:6px 14px}.chains div{display:flex;align-items:center;justify-content:center;gap:10px;min-height:78px;border-bottom:1px solid #2b2b33}.chains div:last-child{border:0}.chains i{width:96px;display:flex;justify-content:center}.chains em{font-style:normal;color:var(--l);font-size:30px;line-height:1}
.parade{display:flex;flex-wrap:wrap;justify-content:center;gap:12px 14px;padding:16px}
footer{color:#7d7d8a;font-size:12.5px;padding-top:12px}`;
const mix = (a, b, t) => a.map((v, i) => Math.round(v + (b[i] - v) * t));
const rgb = c => `rgb(${c.join(",")})`;
function page(card, title, line, inner) {
    const a = card.accent;
    return `<!doctype html><meta charset="utf-8"><style>:root{--a:${rgb(a)};--l:${rgb(mix(a, [255, 255, 255], 0.38))};--d:${rgb(mix(a, [20, 20, 26], 0.55))};--k:${rgb(mix(a, [16, 16, 20], 0.8))}}${css}</style><main><h1>${title}</h1><h2>${line}</h2>${inner}<footer>Eternia ${version} \u00b7 an RPG overhaul for Terraria</footer></main>`;
}
const item = (key, size) => { const it = F.items[key], dmg = it.damage > 0 ? `<br><small>${it.damage} damage</small>` : ""; return `<div class="it"><div class="ic">${icon(key, size, "", size * 1.4)}</div>${esc(it.name)}${dmg}</div>`; };

function road(id, hard) {
    const u = U[id], card = cardOf(id), stops = R.route[id].filter((s, i) => (i >= 8) === hard);
    let h = `<div class="heads"><span>BOSS</span><span>WEAPONS</span><span>ARMOUR</span><span>ACCESSORIES</span><span>HOW</span></div>`;
    if (hard) h += `<div class="up"><b>${card.tiers[0].name}</b>The Wall is down and you are ${/^[AEIOU]/.test(u.who) ? "an" : "a"} ${u.who.toUpperCase()}. ${esc(card.key + card.tiers[0].text)}</div>`;
    for (const s of stops) {
        h += `<div class="row box${s.own ? " own" : ""}"><div class="boss"><div>${emblem(s.id, 4)}</div>${s.name}</div>
<div class="cell">${s.weapons.map(k => item(k, 76)).join("")}</div>
<div class="cell">${figure(s.set, 3)}<div class="set">${esc(s.set.title + (/'s$/.test(s.set.title) ? " set" : ""))}<small>${s.set.defense} defense</small></div></div>
<div class="cell">${s.accessories.map(k => `<div class="it"><div class="ic">${icon(k, 64)}</div>${esc(F.items[k].name)}</div>`).join("")}</div>
<div class="how">${esc(s.how)}${s.tame ? `<small style="color:var(--l)">TAME: ${esc(s.tame)}</small>` : ""}${s.vanilla ? `<small>+ ${esc(s.vanilla)}</small>` : ""}</div></div>`;
        const t = s.id === "PLANT" ? card.tiers[1] : s.id === "ML" ? card.tiers[2] : null;
        if (t) h += `<div class="up"><b>${t.name}</b>${esc(card.key + t.text)}</div>`;
    }
    if (!hard) h += `<div class="up"><b>LEVEL 20</b>Kill the Wall at level 20 with most of your points in the ${card.branch} branch: you become ${/^[AEIOU]/.test(u.who) ? "an" : "a"} ${u.who.toUpperCase()} and get the ${esc(F.items[card.gift].name)}</div>`;
    return page(card, `${card.title}: ${hard ? "HARDMODE" : "PRE-HARDMODE"}`, hard ? "What to carry against each boss, and what your mechanic gains on the way" : "What to carry against each boss, up to the Wall of Flesh", h);
}

// the creatures of the Beast Tamer, out of the guide's own table
function creatures(hard) {
    const text = fs.readFileSync(path.join(repo, "docs", "en", "beast-tamer-guide.md"), "utf8"), rows = text.slice(text.indexOf("| Creature |")).split(/\r?\n\r?\n/)[0].split(/\r?\n/).slice(2).map(l => l.split("|").slice(1, -1).map(c => c.replace(/\*\*/g, "").trim()));
    const mythicFrames = Number(/ Frames = (\d+)/.exec(fs.readFileSync(path.join(repo, "Content", "NPCs", "Mythic", "BeastSheet.cs"), "utf8"))[1]);
    const sprites = { Griffin: 0, Manticore: 0, Phoenix: 0, Hydra: 0, "Star Dragon": 0 };
    const list = rows.filter(r => (Number(r[6]) > 10) === hard).map(r => {
        const name = r[0].replace(/ \(.*/, ""), own = name in sprites;
        let pic = "";
        if (own) {
            const cls = name.replace(" ", ""), n = mythicFrames;
            const sheet = P.load(path.join(repo, "Content", "NPCs", "Mythic", cls + ".png")), b = P.trim(P.crop(sheet, 0, 0, sheet.w, Math.floor(sheet.h / n)), 0);
            // the wild one, one screen pixel to each art pixel: as large beside the others as in the game
            const s = 0.5; pic = `<img class="px" src="${uri(b)}" style="width:${b.w * s}px;height:${b.h * s}px">`;
        }
        return `<div class="c${own ? " great" : ""} box">${pic || "<i></i>"}<div><h4>${name} <span class="dmg">${r[5]}</span></h4>${esc(r[1])}<br><small>${esc(r[2])} \u00b7 eats ${esc(r[3])} \u00b7 ${r[4]} slot${Number(r[4]) > 1 ? "s" : ""}${r[7] ? " \u00b7 " + esc(r[7]) : ""}</small></div></div>`;
    });
    return `<h3>${hard ? "THE CREATURES ONLY A BEAST TAMER CAN TAME" : "THE CREATURES ANY SUMMONER CAN TAME"}</h3><div class="creatures">${list.join("")}</div>`;
}
function weapons(id, hard) {
    const u = U[id], card = cardOf(id), list = u.weapons.filter(k => (F.stage(k) >= F.HARD) === hard).sort((a, b) => F.stage(a) - F.stage(b) || F.items[a].damage - F.items[b].damage);
    let h = "", era = "", open = false;
    for (const k of list) {
        const e = eraOf(F.stage(k)), it = F.items[k];
        if (e !== era) { h += `${open ? "</div>" : ""}<h3>${(era = e).toUpperCase()}</h3><div class="grid">`; open = true; }
        h += `<div class="w box"><div class="ic">${icon(k, 88)}</div><div><h4>${esc(it.name)}${it.damage > 0 ? `<span class="dmg">${it.damage}</span>` : ""}</h4>${clicks(k)}<div class="src">${source(k)}</div></div></div>`;
    }
    h += "</div>" + (id === "beast" ? creatures(hard) : "");
    return page(card, `${card.title}: ALL THE WEAPONS`, `${hard ? "Hardmode" : "Before the Wall of Flesh"}: ${list.length} in all. The number is the damage; the mouse says which click`, h);
}
function setCard(s, scale, whose) {
    const pieces = [s.head, s.body, s.legs], m = R.madeOf(s), made = m.from.map(f => `The ${f} set`).concat(m.also).join(", ");
    return `<div class="s box"><div class="fig">${figure(s, scale)}</div><h4>${esc(s.title)}</h4><div class="def">${s.defense} defense \u00b7 ${whose}</div><div class="pcs">${pieces.map(p => icon(p, 36)).join("")}</div><p>${esc(s.bonus.replace(/\s*\n\s*/g, " "))}</p><div class="src"><span>${esc(made)}</span></div></div>`;
}
function armour(id) {
    const u = U[id], card = cardOf(id), get = k => { if (!R.sets[k]) throw new Error("no such set " + k); return R.sets[k]; };
    const own = [get(u.classSet), ...u.sets.map(get)];
    let h = `<h3>YOURS: EACH ONE IS MADE FROM THE ONE BEFORE</h3><div class="sets" style="grid-template-columns:repeat(4,1fr)">${own.map((s, i) => setCard(s, 5, i ? eraOf(s.stage) : "Before the Wall")).join("")}</div>`;
    h += `<h3>FOR ANY CLASS: THE SOUL METALS, DUG OUT OF THE GROUND</h3><div class="sets" style="grid-template-columns:repeat(6,1fr)">${U.ores.map(k => setCard(get(k), 4, get(k).stage < 7 ? "Pre-hardmode" : "Hardmode")).join("")}</div>`;
    return page(card, `${card.title}: ALL THE ARMOUR`, "Every set it can wear, with its bonus when you wear the three pieces", h);
}
function effects(key) {
    return R.effects(key).map(w => `<p${/^(Archer|Gunslinger|Energy Gunner|Infinity Mage|Cursed Mage|Elementalist|Advanced Summoner|Beast Tamer|Tech Summoner):/.test(w) ? ' class="mine"' : ""}>${esc(w)}</p>`).join("");
}
function accessories(id) {
    const u = U[id], card = cardOf(id);
    const one = (k, wide) => `<div class="a box${wide ? " wide" : ""}"><div class="ic">${icon(k, 72)}</div><div><h4>${esc(F.items[k].name)}</h4>${effects(k)}<div class="src">${source(k)}</div></div></div>`;
    // the family reads like the tree it is: the first ones, the one they all grow from, its branches, the fusion, the covenant
    const fam = u.accessories, uses = k => fam.filter(o => F.ways(o).from.includes(k)).length, tier = k => { const f = F.ways(k).from.filter(x => fam.includes(x)); return f.length ? 1 + Math.max(...f.map(tier)) : uses(k) ? 0.5 : 0; };
    const tiers = [...new Set(fam.map(tier))].sort((a, b) => a - b);
    let h = `<h3>YOUR FAMILY: THEY FUSE UNTIL THE WHOLE FAMILY FITS IN ONE SLOT</h3>${tiers.map(t => { const l = fam.filter(k => tier(k) === t); return `<div class="grid">${l.map(k => one(k, l.length === 1)).join("")}</div>` + (t && t !== tiers[tiers.length - 1] ? '<div class="down"></div>' : '<div style="height:9px"></div>'); }).join("")}`;
    h += `<h3>FOR ANY ${u.cls.toUpperCase()}</h3><div class="grid">${U.any[u.cls].map((k, i) => one(k, i === 2)).join("")}</div>`;
    h += `<h3>FOR ANY ${u.cls.toUpperCase()}: ONE THAT GROWS WITH YOU, EACH MADE FROM THE ONE BEFORE</h3><div class="grid">${U.line[u.cls].map(k => one(k, true)).join("")}</div>`;
    h += `<h3>THE WINGS OF A ${u.cls.toUpperCase()}</h3><div class="grid">${U.wings[u.cls].map((k, i) => one(k, i === 2)).join("")}</div>`;
    return page(card, `${card.title}: ALL THE ACCESSORIES`, "What each one does, and what it is made from", h);
}

// "Start here": the same road for everyone
function startRoad(hard) {
    const card = { accent: [190, 150, 255] }, stops = R.start.filter((s, i) => (i >= 8) === hard);
    let h = `<div class="heads st"><span>BOSS</span><span>HOW TO CALL IT</span><span>LEVEL CAP</span><span>ARMOUR FOR ANY CLASS</span><span>WHAT IT IS WORTH</span></div>`;
    for (const s of stops) {
        const call = s.calls.map(c => `<p><b>${esc(c.with)}.</b> ${esc(c.how)}</p>`).join("") || "<p>Every boss of the road is down.</p>";
        h += `<div class="row st box${s.own ? " own" : ""}"><div class="boss"><div>${emblem(s.id, 4)}</div>${s.name}</div><div class="call">${call}</div>
<div class="cap"><b>${s.cap}</b>${s.step ? `<small>+${s.step}${s.road ? "" : " \u00b7 bonus"}</small>` : "<small>the top</small>"}</div>
<div class="cell">${figure(s.set, 3)}<div class="set">${esc(s.set.title)}<small>${s.set.defense} defense</small></div></div><div class="how">${esc(s.opens)}</div></div>`;
    }
    h += hard ? `<div class="up"><b>LEVEL 100</b>The cap shown is with every boss before it down: the bonus ones can wait, but 100 asks for them all</div>` : `<div class="up"><b>NEW WORLD</b>A world starts at level cap 10. Make it with Eternia on: the soul metals only grow in worlds made with the mod</div>`;
    return page(card, hard ? "THE ROAD: HARDMODE" : "THE ROAD: PRE-HARDMODE", hard ? "From the Wall of Flesh to the Moon Lord, for any class" : "From your first Soul to the Wall of Flesh, for any class", h);
}

// the poster of this version
function news() {
    const card = { accent: [235, 185, 80] };
    const body = f => { // the form at rest, its glow over it, frame 0 of 4
        const dir = path.join(repo, "Content", "NPCs", "Bosses", "Prototype01_" + f), b = P.load(dir + ".png"), g = P.load(dir + "_Glow.png"), h = Math.floor(b.h / 4), one = P.crop(b, 0, 0, b.w, h);
        for (let y = 0; y < h; y++) for (let x = 0; x < b.w; x++) { const v = g.get(x, y); if (v >>> 24 > 8) one.pset(x, y, [v & 255, (v >>> 8) & 255, (v >>> 16) & 255]); }
        const t = P.trim(one, 0); return `<img class="px" src="${uri(t)}" style="width:${t.w}px;height:${t.h}px">`;
    };
    const forms = [["Warrior", "ChainboundPauldron"], ["Mage", "CrownShard"], ["Ranger", "Chainstring"], ["Summoner", "Whipclaw"]];
    let h = `<h3>PROTOTYPE-01 IS FOUR BOSSES NOW: IT TAKES THE FORM OF YOUR SOUL</h3><div class="forms">${forms.map(([f, loot]) => `<div class="box s"><div class="body">${body(f)}</div><h4>If you are a ${f}</h4><div class="src">${icon(loot, 40)}<span>It drops the ${esc(F.items[loot].name)}</span></div></div>`).join("")}</div>`;
    const shown = ["HallowedBloodletter", "CursedApprenticeTome", "TempleJudgement", "HyperBeam", "RecursionScepter", "BonewardenSabre"];
    h += `<h3>${Object.keys(R.lines).length} WEAPONS, EACH WITH MOVES OF ITS OWN: SIX OF THEM</h3><div class="grid">${shown.map(k => `<div class="w box"><div class="ic">${icon(k, 84)}</div><div><h4>${esc(F.items[k].name)}</h4>${clicks(k)}</div></div>`).join("")}</div>`;
    h += `<h3>ALL OF THEM, REDRAWN TO SHOW HOW THEY FIGHT</h3><div class="box wall">${Object.keys(R.route).map(id => `<div class="line" style="--c:rgb(${U[id].accent})"><b>${U[id].who}</b><div>${U[id].weapons.map(k => `<i>${icon(k, 46, "", 56)}</i>`).join("")}</div></div>`).join("")}</div>`;
    const grows = k => { const up = F.ways(k).from.filter(x => F.items[x].damage > 0).map(grows).sort((a, b) => b.length - a.length)[0]; return [...(up || []), k]; };
    const chains = ["EternalFury", "Exsanguinator", "CodexOfTheInfinite", "EternalHorizon", "SingularityCore"].map(grows);
    h += `<h3>RECIPES THAT BUILD ON EACH OTHER: WHAT YOU CARRY BECOMES WHAT YOU WANT</h3><div class="box chains">${chains.map(c => `<div>${c.map(k => `<i>${icon(k, 60)}</i>`).join('<em>\u203a</em>')}</div>`).join("")}</div>`;
    const sets = Object.values(R.sets).sort((a, b) => a.stage - b.stage);
    h += `<h3>${sets.length} ARMOUR SETS, EACH WITH A SILHOUETTE OF ITS OWN</h3><div class="box parade">${sets.map(s => figure(s, 3)).join("")}</div>`;
    return page(card, `ETERNIA ${version}`, "Every weapon fights its own way", h);
}
const newsKinds = { poster: news };
const startKinds = { pre: () => startRoad(false), hard: () => startRoad(true) };
const kinds = { pre: id => road(id, false), hard: id => road(id, true), "weapons-pre": id => weapons(id, false), "weapons-hard": id => weapons(id, true), armour, accessories };

// ---- the camera: one browser, one tab, a picture at a time ---------------------------------------------------------------
(async () => {
    const exe = ["C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe", "C:/Program Files/Microsoft/Edge/Application/msedge.exe", "C:/Program Files/Google/Chrome/Application/chrome.exe"].find(fs.existsSync);
    if (!exe) throw new Error("no Edge and no Chrome to photograph the pages with");
    const profile = path.join(tmp, "profile"), browser = cp.spawn(exe, ["--headless=new", "--disable-gpu", "--hide-scrollbars", "--no-first-run", "--remote-debugging-port=0", `--user-data-dir=${profile}`, "about:blank"], { stdio: "ignore" });
    try {
        const portFile = path.join(profile, "DevToolsActivePort");
        for (let i = 0; !fs.existsSync(portFile); i++) { if (i > 150) throw new Error("the browser did not start"); await new Promise(r => setTimeout(r, 100)); }
        await new Promise(r => setTimeout(r, 100));
        const port = fs.readFileSync(portFile, "utf8").split("\n")[0].trim();
        const tab = (await (await fetch(`http://127.0.0.1:${port}/json`)).json()).find(t => t.type === "page");
        const ws = new WebSocket(tab.webSocketDebuggerUrl), waiting = {}; let n = 0, loaded = null;
        await new Promise((r, j) => { ws.onopen = r; ws.onerror = j; });
        ws.onmessage = m => { const d = JSON.parse(m.data); if (d.id) { waiting[d.id](d); delete waiting[d.id]; } else if (d.method === "Page.loadEventFired" && loaded) loaded(); };
        const send = (method, params) => new Promise((r, j) => { waiting[++n] = d => d.error ? j(new Error(method + ": " + d.error.message)) : r(d.result); ws.send(JSON.stringify({ id: n, method, params: params || {} })); });
        await send("Page.enable");
        fs.mkdirSync(outDir, { recursive: true });
        for (const id of wanted) for (const [k, draw] of Object.entries(id === "start" ? startKinds : id === "news" ? newsKinds : kinds)) {
            if (only.length && !only.includes(k)) continue;
            const file = path.join(tmp, `${id}-${k}.html`); fs.writeFileSync(file, draw(id));
            await send("Emulation.setDeviceMetricsOverride", { width: 1280, height: 900, deviceScaleFactor: 1, mobile: false });
            const done = new Promise(r => { loaded = r; });
            await send("Page.navigate", { url: "file:///" + file.replace(/\\/g, "/") }); await done;
            const height = (await send("Runtime.evaluate", { expression: "Math.ceil(document.querySelector('main').getBoundingClientRect().height)", returnByValue: true })).result.value;
            const wide = (await send("Runtime.evaluate", { expression: "document.documentElement.scrollWidth", returnByValue: true })).result.value;
            if (wide > 1280) console.log(`  ${id}-${k}: something sticks out (${wide} wide)`);
            await send("Emulation.setDeviceMetricsOverride", { width: 1280, height, deviceScaleFactor: 1, mobile: false });
            const shot = await send("Page.captureScreenshot", { format: "png", clip: { x: 0, y: 0, width: 1280, height, scale: 1 } });
            fs.writeFileSync(path.join(outDir, `${id}-${k}.png`), Buffer.from(shot.data, "base64"));
            console.log(`${id}-${k}.png  1280x${height}  ${Math.round(shot.data.length * 0.75 / 1024)} KB`);
        }
        await send("Browser.close").catch(() => { }); ws.close();
    } finally { browser.kill(); }
    await new Promise(r => setTimeout(r, 400));
    fs.rmSync(tmp, { recursive: true, force: true, maxRetries: 5, retryDelay: 200 });
})().catch(e => { console.error(e.stack); process.exit(1); });
