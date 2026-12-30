"use strict";
// tools/gen_gallery.js -- the pictures of the Steam Workshop page, so that who opens it sees what the mod has and not only its logo
// (owner, 2026-12-30: "me gustaria que agregaras fotos para cuando vean el mod en steam no solo vean el logo si no vean q mas hay").
//
// 1920x1080 (the page shows them 16:9), few words and big ones: the page first shows them a third of that size. Everything drawn
// is the mod's own sprites, straight from Content/; the player's body under the armour is read from the game on disk. The owner
// uploads them by hand on the page ("Add/edit images & videos"): tModLoader only sends the logo.
//
//   node tools/gen_gallery.js                     all of them, into docs/steam
//   node tools/gen_gallery.js cover beasts        only these
//   node tools/gen_gallery.js --out <dir>         somewhere else
//   --ui <dir>    where the pictures of the mod's own pages are (tree.png, soul.png: 1366x768), for "build"; without it, it is skipped
//
// A picture may only promise what the version the players have really has: `since` says from which one each is true.
const fs = require("fs"), path = require("path");
const K = require("./armor-kit.js"), P = K.P;
const F = require("./guides/facts.js"), U = require("./guides/subclasses.js"), R = require("./guides/routes.js");
const repo = path.dirname(__dirname);
const args = process.argv.slice(2), opt = n => { const i = args.indexOf(n); return i < 0 ? null : args.splice(i, 2)[1]; };
const outDir = path.resolve(opt("--out") || path.join(repo, "docs", "steam")), uiDir = opt("--ui");
const W = 1920, H = 1080;

// ---- colour and paint ---------------------------------------------------------------------------------------------------
const hex = s => [0, 2, 4].map(i => parseInt(s.slice(i, i + 2), 16)), ramp = s => s.split(" ").map(hex);
const mix = (a, b, t) => a.map((v, i) => v + (b[i] - v) * Math.max(0, Math.min(1, t)));
const BAYER = [[0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5]];
// a value 0..1 as one flat step of a ramp, dithered only where two steps meet
function band(r, v, x, y, w = 0.22) {
    v = Math.max(0, Math.min(0.9999, v)) * r.length;
    let i = Math.floor(v); const f = v - i, b = (BAYER[y & 3][x & 3] + 0.5) / 16;
    if (f > 1 - w && (f - 1 + w) / (2 * w) > b) i++; else if (f < w && (f + w) / (2 * w) <= b) i--;
    return r[Math.max(0, Math.min(r.length - 1, i))];
}
const CLASS = { Warrior: ramp("3a0c1c 7a1a28 c8383a ff7a58 ffd8b8"), Mage: ramp("10143e 22308e 4068e0 80b4ff def4ff"), Ranger: ramp("0a2c2c 16603a 3aa84a 92e066 ecffc4"), Summoner: ramp("3e1c10 8a4814 e09a28 ffd058 fff4c8") };
const GOLD = ramp("fffff0 fff6c8 ffe890 ffd45c f0b038 cc8424 9c5a1c"), VIOLET = ramp("ffffff ffffff f4e8ff e2c8ff c89cff a870f0 8048cc"), WHITE = ramp("ffffff ffffff f4f2ff e8e4f8 d4cee8 bcb4d4 a49cc0");

class Page {
    constructor() { this.b = new P.Buf(W, H); this.px = this.b.px; }
    dot(x, y, c, a = 1) {
        if (x < 0 || y < 0 || x >= W || y >= H) return;
        const i = y * W + x;
        if (a < 1) { const o = this.px[i]; c = mix([o & 255, (o >>> 8) & 255, (o >>> 16) & 255], c, a); }
        this.px[i] = (255 << 24 | Math.round(c[2]) << 16 | Math.round(c[1]) << 8 | Math.round(c[0])) >>> 0;
    }
    cell(x, y, k, c, a) { for (let j = 0; j < k; j++) for (let i = 0; i < k; i++) this.dot(x + i, y + j, c, a); }
    // a sprite in art pixels, k screen pixels each; `edge` draws a dark line round it so that it stands out of the background
    sprite(s, x, y, k, { edge = null, flip = false, dark = 0 } = {}) {
        x = Math.round(x); y = Math.round(y);
        const at = (i, j) => i >= 0 && j >= 0 && i < s.w && j < s.h ? s.px[j * s.w + (flip ? s.w - 1 - i : i)] : 0;
        for (let j = -1; j <= s.h; j++) for (let i = -1; i <= s.w; i++) {
            const v = at(i, j), a = v >>> 24;
            if (a > 8) { const c = [v & 255, (v >>> 8) & 255, (v >>> 16) & 255]; this.cell(x + i * k, y + j * k, k, dark ? mix(c, [8, 5, 16], dark) : c, a / 255); }
            else if (edge && (at(i - 1, j) >>> 24 > 200 || at(i + 1, j) >>> 24 > 200 || at(i, j - 1) >>> 24 > 200 || at(i, j + 1) >>> 24 > 200)) this.cell(x + i * k, y + j * k, k, edge);
        }
    }
    // soft light in bands, k screen pixels a dot
    light(cx, cy, rx, ry, c, power, k = 4) {
        for (let y = Math.floor((cy - ry) / k); y <= (cy + ry) / k; y++) for (let x = Math.floor((cx - rx) / k); x <= (cx + rx) / k; x++) {
            const d = Math.hypot((x * k + k / 2 - cx) / rx, (y * k + k / 2 - cy) / ry);
            if (d < 1) { const a = band([[0], [0.12], [0.26], [0.42], [0.6], [0.8]], 1 - d, x & 255, y & 255, 0.3)[0] * power; if (a > 0) this.cell(x * k, y * k, k, c, a); }
        }
    }
    box(x, y, w, h, fill, line, k = 4) {
        for (let j = 0; j < h; j++) for (let i = 0; i < w; i++) {
            const d = Math.min(i, j, w - 1 - i, h - 1 - j), corner = (i < k || i >= w - k) && (j < k || j >= h - k);
            if (!corner) this.dot(x + i, y + j, d < k ? line : fill, d < k ? 1 : 0.86);
        }
    }
}

// ---- letters ------------------------------------------------------------------------------------------------------------
// The logo's letters, seven rows high, two pixels to a stem.
const A7 = {
    A: "0110 1101 1101 1111 1101 1101 1101", B: "1110 1101 1101 1110 1101 1101 1110", C: "0111 1100 1100 1100 1100 1100 0111", D: "1110 1101 1101 1101 1101 1101 1110",
    E: "1111 1100 1100 1110 1100 1100 1111", F: "1111 1100 1100 1110 1100 1100 1100", G: "01111 11000 11000 11011 11001 11001 01111", H: "1101 1101 1101 1111 1101 1101 1101",
    I: "11 11 11 11 11 11 11", J: "0011 0011 0011 0011 0011 1011 0110", K: "11001 11001 11010 11100 11010 11001 11001", L: "1100 1100 1100 1100 1100 1100 1111",
    M: "1100011 1110111 1111111 1101011 1100011 1100011 1100011", N: "110011 111011 111011 111111 110111 110111 110011", O: "01110 11001 11001 11001 11001 11001 01110", P: "1110 1101 1101 1110 1100 1100 1100",
    Q: "01110 11001 11001 11001 11001 01110 00011", R: "1110 1101 1101 1110 1101 1101 1101", S: "0111 1100 1100 0110 0011 0011 1110", T: "111111 001100 001100 001100 001100 001100 001100",
    U: "11001 11001 11001 11001 11001 11001 01110", V: "110011 110011 110011 110011 110011 011110 001100", W: "1100011 1100011 1100011 1101011 1111111 1110111 1100011", X: "110011 110011 011110 001100 011110 110011 110011",
    Y: "110011 110011 110011 011110 001100 001100 001100", Z: "1111 0011 0011 0110 1100 1100 1111", "0": "01110 11001 11001 11001 11001 11001 01110", "1": "011 111 011 011 011 011 011",
    "2": "01110 11011 00011 00110 01100 11000 11111", "3": "11110 00011 00011 01110 00011 00011 11110", "4": "11011 11011 11011 11111 00011 00011 00011", "5": "11111 11000 11110 00011 00011 11011 01110",
    "6": "01110 11000 11000 11110 11011 11011 01110", "7": "11111 00011 00011 00110 00110 01100 01100", "8": "01110 11011 11011 01110 11011 11011 01110", "9": "01110 11011 11011 01111 00011 00011 01110",
    ".": "00 00 00 00 00 11 11", ",": "00 00 00 00 11 11 10", ":": "00 11 11 00 11 11 00", "-": "0000 0000 0000 1111 0000 0000 0000", "'": "11 11 10 00 00 00 00", "+": "000000 001100 001100 111111 001100 001100 000000", " ": "000 000 000 000 000 000 000"
};
const glyph = ch => { const g = A7[ch]; if (!g) throw new Error(`no letter "${ch}"`); return g.split(" "); };
const widthOf = (s, k) => ([...s].reduce((w, ch) => w + glyph(ch)[0].length + 1, 0) - 1) * k;
function words(page, s, x, y, k, cols, { center = false, right = false, shadow = Math.max(2, Math.round(k * 0.8)), edge = Math.max(2, Math.round(k / 2)) } = {}) {
    if (center) x -= widthOf(s, k) / 2; if (right) x -= widthOf(s, k);
    x = Math.round(x); y = Math.round(y);
    const cells = []; let at = x;
    for (const ch of s) { const g = glyph(ch); g.forEach((r, j) => [...r].forEach((v, i) => v === "1" && cells.push([at + i * k, y + j * k, j]))); at += (g[0].length + 1) * k; }
    const o = edge;
    for (const [cx, cy] of cells) for (let j = -o; j < k + o + shadow; j++) for (let i = -o; i < k + o; i++) page.dot(cx + i, cy + j, [10, 6, 20]);
    for (const [cx, cy, j] of cells) page.cell(cx, cy, k, cols[j] || cols[0]);
}
const tint = r => [r[4], r[4], mix(r[4], r[3], 0.4), r[3], r[3], mix(r[3], r[2], 0.5), r[2]];

// ---- sprites ------------------------------------------------------------------------------------------------------------
const halve = b => { const o = new P.Buf(b.w >> 1, b.h >> 1); for (let y = 0; y < o.h; y++) for (let x = 0; x < o.w; x++) o.px[y * o.w + x] = b.px[y * 2 * b.w + x * 2]; return o; };
const load = rel => P.load(path.join(repo, rel));
const over = (b, g) => { for (let i = 0; i < b.px.length; i++) if (g.px[i] >>> 24 > 8) b.px[i] = g.px[i]; return b; };
const icons = {};
function icon(key) {
    if (icons[key]) return icons[key];
    const it = F.items[key], s = load(it.texture.replace(/^[^/]+\//, "") + ".png");
    return icons[key] = halve(P.trim(P.crop(s, 0, 0, s.w, Math.floor(s.h / (it.frames || 1))), 0));
}
// one frame of a tall sheet, its light over it, in art pixels
function frame(rel, height, n = 0, glow = true) {
    const s = load(rel + ".png"), one = P.crop(s, 0, n * height, s.w, height), g = path.join(repo, rel + "_Glow.png");
    if (glow && fs.existsSync(g)) over(one, P.crop(P.load(g), 0, n * height, s.w, height));
    return P.trim(halve(one), 0);
}
// the set worn: the player's own body under the mod's sheets (the same drawing as tools/gen_guides.js)
K.ensureVanilla(repo);
const SKIN = [255, 160, 120], EYES = [105, 90, 75], CLOTH = [120, 110, 100], HAIR = [140, 90, 50], worn = {};
function figure(key) {
    if (worn[key]) return worn[key];
    const set = Object.values(R.sets).find(s => s.key === key), b = new P.Buf(K.W, K.H), dir = path.join(repo, "Content", "Items", "Armor");
    const def = fs.readdirSync(path.join(__dirname, "armor-sets")).find(f => f.toLowerCase() === key.toLowerCase() + ".js"), hair = def && require(path.join(__dirname, "armor-sets", def)).hair;
    const body = (n, cx, cy, t) => K.pixels(n, cx * 40, cy * 56, t).forEach((v, i) => v && b.pset(i % K.W, Math.floor(i / K.W), K.rgb(v)));
    const part = (file, cx, cy) => {
        const p = path.join(dir, file + ".png"); if (!fs.existsSync(p)) return;
        const s = P.load(p);
        for (let y = 0; y < K.H; y++) for (let x = 0; x < K.W; x++) { const v = s.get(cx * 40 + x * 2, cy * 56 + y * 2); if (v >>> 24 > 8) b.pset(x, y, [v & 255, (v >>> 8) & 255, (v >>> 16) & 255]); }
    };
    part(set.body + "_Back", 0, 0);
    body("Player_0_7", 8, 0, SKIN); body("Player_0_9", 8, 0, SKIN); part(set.body + "_Body", 1, 1); part(set.body + "_Body", 8, 0);
    body("Player_0_10", 0, 0, CLOTH); part(set.legs + "_Legs", 0, 0); body("Player_0_3", 0, 0, CLOTH); part(set.body + "_Body", 0, 0);
    body("Player_0_0", 0, 0, SKIN); body("Player_0_1", 0, 0); body("Player_0_2", 0, 0, EYES);
    const h = hair === "full" ? "Player_Hair_1" : "Player_HairAlt_1"; if (hair && fs.existsSync(path.join(K.VANILLA, h + ".rgba"))) body(h, 0, 0, HAIR);
    part(set.head + "_Head", 0, 0);
    body("Player_0_7", 2, 0, SKIN); body("Player_0_9", 2, 0, SKIN); part(set.body + "_Body", 2, 0); part(set.body + "_Body", 0, 1);
    return worn[key] = P.trim(b, 0);
}
const EDGE = [9, 6, 18];

// ---- backgrounds --------------------------------------------------------------------------------------------------------
// a night with a slow cloud of the picture's colour, stars, and (ground) the dark land they stand on
function night(page, r, { seed = 1, ground = 0, cx = 0.5, cy = 0.4, k = 4 } = {}) {
    const w = W / k, h = H / k, rnd = P.rng(seed * 97 + 5);
    for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) {
        const d = Math.hypot((x / w - cx) * 1.25, y / h - cy), n = P.fbm(x * 0.013 + seed * 9, y * 0.021 + seed * 4) - 0.5;
        page.cell(x * k, y * k, k, band(r, 0.86 - d * 1.05 + n * 0.75, x, y));
    }
    for (let i = 0; i < 170; i++) {
        const x = Math.floor(rnd() * w), y = Math.floor(rnd() * h * (ground ? 0.72 : 1)), s = rnd(), c = mix(r[r.length - 1], [255, 255, 255], 0.55);
        page.cell(x * k, y * k, k, c, 0.25 + s * 0.6);
        if (s > 0.93) for (const [a, b] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) page.cell((x + a) * k, (y + b) * k, k, c, 0.35);
    }
    if (!ground) return;
    for (const [lift, dark, sc] of [[70, 0.62, 0.011], [0, 0.85, 0.02]]) for (let x = 0; x < w; x++) {
        const top = Math.round((ground - lift) / k + (P.fbm(x * sc + seed * 3 + lift, lift + 2) - 0.5) * (lift ? 46 : 9));
        for (let y = top; y < h; y++) { const e = y - top, n = P.fbm(x * 0.09 + 3, y * 0.13 + lift) - 0.5; page.cell(x * k, y * k, k, mix(band(r, (lift ? 0.5 : 0.62) - e * (lift ? 0.012 : 0.022) + n * 0.5, x, y), [7, 4, 14], e === 0 ? dark - 0.4 : dark)); }
    }
}
const NIGHT = { violet: ramp("07040f 0d0820 170e36 26164f 3a2172 55329c"), red: ramp("0a040a 180812 2c0c1c 4a1226 701c30 9a2c38"), blue: ramp("040612 080e24 0e1a42 162a66 224092 3460bc"), green: ramp("040a0c 071618 0c2a26 124234 1a6040 2a8448"), gold: ramp("0a0608 180c10 2e1814 4c2a16 744418 a4681e") };
function title(page, s, sub, { y = 48, k = 14, cols = GOLD } = {}) {
    while (widthOf(s, k) > W - 120) k--;
    words(page, s, W / 2, y, k, cols, { center: true });
    if (sub) words(page, sub, W / 2, y + k * 7 + 34, 5, WHITE, { center: true });
}
const stand = (page, cx, y, w) => { for (let j = -3; j <= 3; j++) for (let i = -w; i <= w; i += 4) if (Math.hypot(i / w, j / 3.2) < 1) page.cell(Math.round((cx + i) / 4) * 4, Math.round(y / 4 + j) * 4, 4, [4, 2, 10], 0.55); };

// ---- the pictures -------------------------------------------------------------------------------------------------------
// each subclass: its class, the set and the weapon it is shown with, and its mechanic in a few words
const TWELVE = [
    ["swordsman", "Warrior", "Carnifex", "Exsanguinator", ["BLEED THEM,", "EXECUTE THEM"]], ["fighter", "Warrior", "Titanfist", "EternalFury", ["COMBOS AND", "FIVE GATES"]], ["guardian", "Warrior", "Rampart", "EternalAegis", ["THE SHIELD", "HITS BACK"]],
    ["elementalist", "Mage", "Quintessence", "CataclysmStaff", ["ONE ELEMENT,", "MASTERED"]], ["cursed", "Mage", "Ruinsworn", "NecronomiconOfEternia", ["POWER PAID", "IN LIFE"]], ["infinity", "Mage", "Boundless", "CodexOfTheInfinite", ["MANA THAT", "OVERFLOWS"]],
    ["archer", "Ranger", "Sunhawk", "EternalHorizon", ["MARK YOUR", "PREY"]], ["gunslinger", "Ranger", "Marshal", "SingularityBarrage", ["WEAK POINTS", "ONLY YOU SEE"]], ["energy", "Ranger", "FusionExo", "StellarRailgun", ["HEAT INTO", "ONE RAY"]],
    ["beast", "Summoner", "Primeval", "AlphasLash", ["TAME THEM,", "LEAD THEM"]], ["advanced", "Summoner", "Ascendant", "SingularityCore", ["THE BIGGEST", "ARMY"]], ["tech", "Summoner", "Dreadnought", "OmegaDroneKit", ["DRONES YOU", "WEAR"]]];

function cover(p) {
    night(p, NIGHT.violet, { seed: 2, ground: 930, cy: 0.3 });
    const four = [["Warrior", "Hemocarnage", "MoltenGutripper"], ["Mage", "Manaweave", "CataclysmStaff"], ["Ranger", "HawkeyeGarb", "CelestialHorizon"], ["Summoner", "Primeval", "AlphasLash"]];
    p.light(W / 2, 250, 900, 330, [150, 90, 255], 0.55);
    four.forEach(([c, set, weapon], i) => {
        const x = 270 + i * 460, r = CLASS[c], f = figure(set), k = 13, w = icon(weapon);
        p.light(x, 760, 250, 330, r[2], 0.62);
        stand(p, x, 962, 150);
        const kw = Math.max(5, Math.min(8, Math.floor(210 / Math.max(w.w, w.h)))), fx = x - 62;
        p.sprite(f, fx - f.w * k / 2, 962 - f.h * k, k, { edge: EDGE });
        p.sprite(w, Math.max(fx + f.w * k / 2 - 44, x + 118 - w.w * kw / 2), 812 - w.h * kw / 2, kw, { edge: EDGE });
        words(p, c.toUpperCase(), x, 1002, 6, tint(r), { center: true });
    });
    words(p, "ETERNIA", W / 2, 64, 38, GOLD, { center: true, shadow: 14, edge: 9 });
    words(p, "AN RPG OVERHAUL FOR TERRARIA", W / 2, 390, 8, WHITE, { center: true });
}
function subclasses(p) {
    night(p, NIGHT.violet, { seed: 4 });
    title(p, "4 SOULS, 12 SUBCLASSES", null, { y: 40, k: 12 });
    TWELVE.forEach(([id, c, set, weapon, line], n) => {
        const col = Math.floor(n / 3), row = n % 3, x = 36 + col * 464, y = 168 + row * 296, r = CLASS[c], f = figure(set), w = icon(weapon), k = 7;
        p.box(x, y, 452, 284, mix(r[0], [14, 9, 26], 0.45), mix(r[1], r[2], 0.35));
        p.light(x + 118, y + 172, 112, 112, r[2], 0.6);
        p.sprite(f, x + 118 - f.w * k / 2, y + 268 - f.h * k, k, { edge: EDGE });
        const name = U[id].who.toUpperCase(), kn = widthOf(name, 5) > 420 ? 4 : 5;
        words(p, name, x + 226, y + 18, kn, tint(r), { center: true });
        const kw = Math.max(2, Math.min(5, Math.floor(118 / Math.max(w.w, w.h))));
        p.sprite(w, x + 330 - w.w * kw / 2, y + 130 - w.h * kw / 2, kw, { edge: EDGE });
        line.forEach((s, i) => words(p, s, x + 330, y + 208 + i * 32, 3, WHITE, { center: true }));
    });
}
function weapons(p) {
    night(p, NIGHT.gold, { seed: 6 });
    const all = Object.entries(U).filter(([id]) => R.route[id]).flatMap(([id, u]) => u.weapons.filter(k => R.lines[k])).filter((k, i, a) => a.indexOf(k) === i);
    title(p, `${all.length} WEAPONS`, "EVERY ONE FIGHTS IN ITS OWN WAY", { y: 36, k: 15 });
    const cols = 21, cw = 88, rows = Math.ceil(all.length / cols), ch = Math.floor((H - 236 - 24) / rows), x0 = (W - cols * cw) / 2;
    p.box(x0 - 12, 226, cols * cw + 24, rows * ch + 24, [16, 10, 20], [140, 92, 36]);
    all.forEach((key, i) => {
        const w = icon(key), k = Math.max(1, Math.min(4, Math.floor(Math.min((cw + 4) / w.w, (ch - 8) / w.h))));
        p.sprite(w, x0 + (i % cols) * cw + (cw - w.w * k) / 2, 238 + Math.floor(i / cols) * ch + (ch - w.h * k) / 2, k, { edge: EDGE });
    });
}
function prototype01(p) {
    night(p, NIGHT.violet, { seed: 8, ground: 960 });
    title(p, "THE BOSS THAT COPIES YOU", "PROTOTYPE-01 WAKES WITH THE CLASS OF YOUR SOUL", { y: 40, k: 12 });
    Object.keys(CLASS).forEach((c, i) => {
        const b = frame("Content/NPCs/Bosses/Prototype01_" + c, load(`Content/NPCs/Bosses/Prototype01_${c}.png`).h / 4), x = 260 + i * 467, k = 4;
        p.light(x, 620, 240, 400, CLASS[c][2], 0.6); stand(p, x, 968, 170);
        p.sprite(b, x - b.w * k / 2, 972 - b.h * k, k, { edge: EDGE });
        words(p, c.toUpperCase(), x, 1012, 6, tint(CLASS[c]), { center: true });
    });
}
function prototype02(p) {
    night(p, NIGHT.violet, { seed: 11, cx: 0.68, cy: 0.5 });
    const T = require("./gen_prototype02.js"), fr = T.compose(false, 0), whole = new P.Buf(T.FW, T.FH), k = 4;
    fr.forEach((q, i) => q && whole.pset(i % T.FW, Math.floor(i / T.FW), q.c));
    const b = P.trim(whole, 0);
    p.light(1310, 560, 640, 620, [150, 90, 255], 0.7);
    p.sprite(b, 1310 - b.w * k / 2, 22, k, { edge: EDGE });
    words(p, "PROTOTYPE-02", 64, 230, 11, GOLD);
    ["EIGHT ARMS.", "FOUR SOULS.", "ALL AT ONCE."].forEach((s, i) => words(p, s, 68, 400 + i * 84, 9, WHITE));
    Object.keys(CLASS).forEach((c, i) => words(p, c.toUpperCase(), 68, 720 + i * 62, 6, tint(CLASS[c])));
}
function beasts(p) {
    night(p, NIGHT.green, { seed: 13, ground: 940, cy: 0.35 });
    title(p, "HUNT THEM. TAME THEM. LEAD THEM.", "THE GREAT BEASTS OF THE BEAST TAMER", { y: 40, k: 11 });
    const M = "Content/NPCs/Mythic/";
    const put = (name, h, cx, foot, k, c, flip) => { const b = frame(M + name, h, 0); p.light(cx, foot - b.h * k / 2, b.w * k * 0.62, b.h * k * 0.72, c, 0.5); p.sprite(b, cx - b.w * k / 2, foot - b.h * k, k, { edge: EDGE, flip }); };
    put("StarDragon", 322, 1010, 640, 3, [120, 110, 255], false);
    put("Phoenix", 246, 270, 560, 3, [255, 130, 50], true);
    put("Griffin", 210, 1650, 620, 3, [255, 220, 120], false);
    put("Hydra", 234, 420, 1010, 4, [90, 230, 120], true);
    put("Manticore", 182, 1510, 1010, 4, [255, 90, 80], false);
    const f = figure("Primeval"), w = icon("AlphasLash"); stand(p, 960, 1010, 90);
    p.sprite(w, 1000, 880, 4, { edge: EDGE }); p.sprite(f, 960 - f.w * 4, 1010 - f.h * 8, 8, { edge: EDGE });
}
function armours(p) {
    night(p, NIGHT.blue, { seed: 15 });
    const sets = Object.values(R.sets).sort((a, b) => a.stage - b.stage);
    title(p, `${sets.length} ARMOUR SETS`, "EACH WITH A SILHOUETTE AND A BONUS OF ITS OWN", { y: 36, k: 14 });
    const cols = 12, cw = 154, ch = 204, x0 = (W - cols * cw) / 2;
    sets.forEach((s, i) => { const f = figure(s.key), k = 6, x = x0 + (i % cols) * cw + cw / 2, y = 236 + (Math.floor(i / cols) + 1) * ch; p.light(x, y - 80, 84, 100, [110, 150, 255], 0.35); stand(p, x, y - 6, 56); p.sprite(f, x - f.w * k / 2, y - 6 - f.h * k, k, { edge: EDGE }); });
}
function build(p) {
    night(p, NIGHT.blue, { seed: 17 });
    title(p, "BUILD YOUR SOUL", "LEVELS, STATS AND A PASSIVE TREE FOR EVERY CLASS", { y: 36, k: 14, cols: VIOLET });
    const cut = f => P.crop(P.load(path.join(uiDir, f)), 202, 69, 962, 628), soul = cut("soul.png");
    // the character of the preview is a stand-in: the page shows the player as they are dressed
    const plain = soul.get(240, 292);
    for (let y = 244; y < 341; y++) for (let x = 243; x < 302; x++) { const v = soul.get(x, y); if (y < 326 || (v & 255) < 200) soul.px[y * soul.w + x] = plain; }
    const hero = figure("Gorewrought"); for (let y = 0; y < hero.h * 4; y++) for (let x = 0; x < hero.w * 4; x++) { const v = hero.px[(y >> 2) * hero.w + (x >> 2)]; if (v >>> 24 > 8) soul.px[(339 - hero.h * 4 + y) * soul.w + 272 - hero.w * 2 + x] = v; }
    for (const [s, x, y] of [[soul, 946, 330], [cut("tree.png"), 12, 330]]) { for (let j = 0; j < s.h + 24; j++) for (let i = 0; i < s.w + 24; i++) p.dot(x - 12 + i, y - 4 + j, [2, 1, 6], 0.4); for (let j = 0; j < s.h; j++) for (let i = 0; i < s.w; i++) { const v = s.px[j * s.w + i]; p.dot(x + i, y + j, [v & 255, (v >>> 8) & 255, (v >>> 16) & 255]); } }
}
const PICTURES = {
    cover: { n: 1, draw: cover, since: "0.12" }, subclasses: { n: 2, draw: subclasses, since: "0.12" }, prototype01: { n: 3, draw: prototype01, since: "0.12" }, weapons: { n: 4, draw: weapons, since: "0.12" },
    armours: { n: 5, draw: armours, since: "0.12" }, build: { n: 6, draw: build, since: "0.12", ui: true }, beasts: { n: 7, draw: beasts, since: "0.12.1" }, prototype02: { n: 8, draw: prototype02, since: "0.12.1" }
};
for (const w of args) if (!PICTURES[w]) throw new Error(`no such picture: ${w} (${Object.keys(PICTURES).join(", ")})`);
fs.mkdirSync(outDir, { recursive: true });
for (const [name, d] of Object.entries(PICTURES)) {
    if (args.length && !args.includes(name)) continue;
    if (d.ui && !uiDir) { console.log(`${name}: skipped, it needs --ui`); continue; }
    const page = new Page(); d.draw(page);
    const file = path.join(outDir, `${d.n}-${name}.png`); P.save(page.b, file);
    console.log(`${path.basename(file)}  ${W}x${H}  ${Math.round(fs.statSync(file).size / 1024)} KB  (true since ${d.since})`);
}
