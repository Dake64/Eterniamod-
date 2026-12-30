"use strict";
// tools/gen_icon.js -- the mod's logo: icon.png (80x80, the mod menu), icon_small.png (30x30, the game's lists) and
// icon_workshop.png (640x640, the Steam Workshop).
//
// THE CRYSTAL OF THE SOUL (D-105, owner, 2026-12-30: "me gustaria que cambiaras el logo de eternia del mod, inspirate en esos y haz
// algo asi pero para eternia", with two mods' logos as the example of what he meant: a thick frame, a dark ground and one burning
// thing in the middle). Of three sketches he chose this one:
//   - the crystal of the Soul, its four faces in the colours of the classes (Warrior red, Mage blue, Ranger green, Summoner amber)
//     round a white core, the one the menu's frame wears (D-062);
//   - four fires leaving it, one to each corner, three feathers each: every Soul comes out of the same crystal;
//   - an iron frame with gold clasps and a gem at the top corners, and ETERNIA in gold on its plate.
//
// Drawn at 40x40 (the small one, crystal and fires alone, at 15x15) and written 2x2 like the mod's sprites; the Workshop's is the
// same drawing 16 times its size, so that Steam shrinks a sharp picture instead of blowing up a small one. tModLoader takes it from the
// source folder when the mod is published (UIModSourceItem.PublishMod; if it were missing it would send icon.png), so build.txt
// keeps it out of the .tmod.
//
// It replaces the cracked iron E (D-064), which tools/gen_icon.ps1 drew: that script must not be run again.
//
//   node tools/gen_icon.js                the three of them, into the mod's folder
//   node tools/gen_icon.js --out <dir>    somewhere else
const path = require("path");
const P = require("./codixel/pixel.js");
const at = process.argv.indexOf("--out"), outDir = at > 0 ? path.resolve(process.argv[at + 1]) : path.dirname(__dirname);

const hex = s => [1, 3, 5].map(i => parseInt(s.slice(i, i + 2), 16)), ramp = l => l.split(" ").map(h => hex("#" + h));
const mix = (a, b, t) => a.map((v, i) => Math.round(v + (b[i] - v) * Math.max(0, Math.min(1, t))));
const BAYER = [[0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5]].map(r => r.map(v => (v + 0.5) / 16));
// a value 0..1 as one flat step of a ramp, dithered only where two steps meet
function step(r, v, x, y, w = 0.28) {
    v = Math.max(0, Math.min(0.9999, v)) * r.length;
    let i = Math.floor(v); const f = v - i, b = BAYER[y & 3][x & 3];
    if (f > 1 - w && (f - (1 - w)) / (2 * w) > b) i++; else if (f < w && (f + w) / (2 * w) <= b) i--;
    return r[Math.max(0, Math.min(r.length - 1, i))];
}
const BLACK = hex("#07040e"), GOLD = ramp("3a1e14 7a4a1c b8802a e8bc48 ffeea0"), IRON = ramp("120c20 2a2142 43366a 6a5a9a a89cd0");
const NIGHT = ramp("0a0618 140a2c 221048 3a1c70"), LETTERS = ramp("fffff0 fff6c8 ffe890 ffd45c f0b038 cc8424 9c5a1c");
const WARRIOR = ramp("4a0a24 9a1a30 e0403c ff8a60 ffe6c8"), MAGE = ramp("14145a 2a3ab8 4a78f0 8ac4ff e8fcff");
const RANGER = ramp("0a3a34 1a7a3c 46c04a a4ec6c f4ffd0"), SUMMONER = ramp("5a2410 b05c14 f0a428 ffd860 fffce0");
const FOUR = [WARRIOR, MAGE, RANGER, SUMMONER]; // up left, up right, down left, down right

class Art {
    constructor(n) { this.n = n; this.p = new Array(n * n).fill(null); }
    set(x, y, c) { x = Math.floor(x); y = Math.floor(y); if (x >= 0 && y >= 0 && x < this.n && y < this.n && c) this.p[y * this.n + x] = c; }
    get(x, y) { return x >= 0 && y >= 0 && x < this.n && y < this.n ? this.p[y * this.n + x] : null; }
    blend(x, y, c, t) { const o = this.get(x, y); if (o) this.set(x, y, mix(o, c, t)); }
    each(f) { for (let y = 0; y < this.n; y++) for (let x = 0; x < this.n; x++) f(x, y); }
    scaled(k) { const b = new P.Buf(this.n, this.n); this.each((x, y) => b.pset(x, y, [...(this.get(x, y) || [0, 0, 0]), 255])); return b.scaled(k); }
}
const SIDES = [[1, 0], [-1, 0], [0, 1], [0, -1]];

function night(a, cx, cy, reach) {
    a.each((x, y) => { const d = Math.hypot(x + 0.5 - cx, y + 0.5 - cy) / reach; a.set(x, y, step(NIGHT, 1.05 - d + (P.fbm(x * 0.16, y * 0.16) - 0.5) * 0.5, x, y)); });
}
// one of the four fires: feathers [end x, end y, width, start y], drawn from the back one to the front one
function fire(a, cx, cy, sx, sy, r, feathers, from, hot, wide) {
    feathers.slice().reverse().forEach(([ex, ey, w0, y0], n) => {
        const own = {};
        for (let t = 0; t < 1; t += 0.006) {
            const x = cx + sx * (from + (ex - from) * t), y = cy + sy * (y0 + (ey - y0) * Math.pow(t, 1.5) + (n === 2 ? 1.2 * Math.sin(t * 3.1) : 0));
            const w = w0 * Math.sqrt(Math.max(0, 1 - t)) * (0.75 + 0.5 * Math.sin(Math.min(1, t * 1.6) * 3.14) * 0.7) + 0.2;
            for (let j = -5; j <= 5; j++) for (let i = -5; i <= 5; i++) {
                const d = Math.hypot(i, j) / w;
                if (d > 1) continue;
                const k = Math.floor(x + i) + "," + Math.floor(y + j), v = 1.06 - d * 0.5 - t * 0.55 - (j > 0 ? 0.12 : 0);
                if ((own[k] ?? -9) < v) own[k] = v;
            }
        }
        const cells = Object.keys(own).map(k => k.split(",").map(Number));
        for (const [x, y] of cells) for (const [i, j] of SIDES) if (own[(x + i) + "," + (y + j)] === undefined) a.set(x + i, y + j, hex("#0a0418"));
        for (const [x, y] of cells) { hot.add(x + "," + y); a.set(x, y, step(r, own[x + "," + y], x, y, wide)); }
    });
}
function glow(a, cx, cy, reach, c, power) {
    a.each((x, y) => { const d = Math.hypot(x + 0.5 - cx, y + 0.5 - cy) / reach; if (d < 1) { const t = step([[0], [0.14], [0.3], [0.5], [0.72]], 1 - d, x, y, 0.25)[0] * power; if (t) a.blend(x, y, c, t); } });
}
function crystal(a, cx, cy, rx, ry, core) {
    for (let y = Math.floor(cy - ry - 2); y <= cy + ry + 2; y++) for (let x = Math.floor(cx - rx - 2); x <= cx + rx + 2; x++) {
        const dx = (x + 0.5 - cx) / rx, dy = (y + 0.5 - cy) / ry, m = Math.abs(dx) + Math.abs(dy);
        if (m > 1) { if (m <= 1 + 1.25 / Math.min(rx, ry)) a.set(x, y, hex("#0b0618")); continue; }
        const r = FOUR[(dy < 0 ? 0 : 2) + (dx < 0 ? 0 : 1)], steep = Math.abs(dy) > Math.abs(dx);
        let k = dy < 0 ? (steep || dx < 0 ? 3 : 2) : (steep || dx >= 0 ? 1 : 2);
        if (m > 0.8 && dx + dy < 0.05) k = Math.min(4, k + 1);
        a.set(x, y, m < core ? [255, 255, 255] : m < core + 0.2 ? r[4] : r[k]);
    }
}

// ---- the frame: iron, bevelled, a gold clasp in the middle of each side, a gold plate in each corner, a gem in the top two
const PLATE = [".#######.", "#4444432#", "#4333331#", "#43##321#", "#43#32#..", "#433#1#..", "#3321#...", "#211#....", ".####...."];
function frame(a) {
    const N = a.n;
    for (let i = 0; i < N; i++) for (let k = 0; k < 4; k++) for (const [x, y, lit] of [[i, k, 1], [k, i, 1], [i, N - 1 - k, 0], [N - 1 - k, i, 0]]) {
        if (k > 0 && Math.min(x, y, N - 1 - x, N - 1 - y) < k) continue;
        a.set(x, y, k === 0 ? BLACK : k === 1 ? IRON[lit ? 4 : 2] : k === 2 ? IRON[lit ? 2 : 1] : hex("#0b0716"));
    }
    for (let i = -4; i <= 4; i++) for (const [x, lit] of [[1, 1], [2, 1], [3, 1], [38, 0], [37, 0], [36, 0]]) {
        const d = Math.min(x, 39 - x), far = Math.abs(i);
        if (far <= 4 - d * 0.5 + 0.6) a.set(x, 19.5 + i, far > 3 ? IRON[0] : GOLD[lit ? (d === 1 ? 4 : d === 2 ? 3 : 1) : (d === 1 ? 2 : d === 2 ? 3 : 1)]);
    }
    for (let q = 0; q < 4; q++) {
        const fx = q & 1, fy = q >> 1, put = (i, j, c) => a.set(fx ? N - 1 - i : i, fy ? N - 1 - j : j, c);
        PLATE.forEach((row, j) => [...row].forEach((ch, i) => { if (ch !== ".") put(i, j, ch === "#" ? BLACK : fx || fy ? GOLD[Math.max(1, +ch - (fx && fy ? 2 : 1))] : GOLD[+ch]); }));
        const gx = fx ? N - 4 : 3, gy = fy ? N - 4 : 3;
        for (const [i, j, k] of [[0, -1, 3], [-1, 0, 3], [0, 0, 4], [1, 0, 2], [0, 1, 2], [-1, -1, 2], [1, 1, 1], [1, -1, 2], [-1, 1, 2]]) a.set(gx + i, gy + j, FOUR[q][k]);
        for (const [i, j] of [[-2, 0], [2, 0], [0, -2], [0, 2], [-2, -1], [-2, 1], [2, -1], [2, 1], [-1, -2], [1, -2], [-1, 2], [1, 2]]) a.set(gx + i, gy + j, BLACK);
    }
}
const FONT = {
    E: "1111 1100 1100 1110 1100 1100 1111", T: "1111 0110 0110 0110 0110 0110 0110", R: "1110 1101 1101 1110 1101 1101 1101",
    N: "11001 11001 11101 11111 11011 11001 11001", I: "11 11 11 11 11 11 11", A: "0110 1101 1101 1111 1101 1101 1101"
};
function title(a, y0) {
    const N = a.n, px = [];
    let x = Math.round((N - 33) / 2);
    for (const ch of "ETERNIA") { const g = FONT[ch].split(" "); g.forEach((r, j) => [...r].forEach((v, i) => v === "1" && px.push([x + i, y0 + j, j]))); x += g[0].length + 1; }
    for (let y = y0 - 2; y < y0 + 9; y++) for (let i = 1; i < N - 1; i++)
        a.set(i, y, y === y0 - 2 || y === y0 + 8 ? BLACK : i === 1 ? GOLD[4] : i === N - 2 ? GOLD[2] : y === y0 - 1 ? GOLD[3] : y === y0 + 7 ? GOLD[1] : hex("#160a30"));
    const on = new Set(px.map(p => p[0] + "," + p[1]));
    for (const [cx, cy] of px) for (let j = -1; j <= 2; j++) for (let i = -1; i <= 1; i++) if (!on.has((cx + i) + "," + (cy + j))) a.set(cx + i, cy + j, j === 2 ? hex("#1c0c34") : BLACK);
    for (const [cx, cy, j] of px) a.set(cx, cy, LETTERS[j]);
}

function logo() {
    const a = new Art(40), cx = 20, cy = 15.5, hot = new Set();
    night(a, cx, cy, 24);
    FOUR.forEach((r, q) => fire(a, cx, cy, q & 1 ? 1 : -1, q >> 1 ? 1 : -1, r, [[16, 1.5, 3.2, 2.2], [16, 7.2, 3.0, 3.6], [11.5, 11.5, 2.7, 5.2]], 3.5, hot, 0.12));
    a.each((x, y) => { if (!hot.has(x + "," + y) && SIDES.some(([i, j]) => hot.has((x + i) + "," + (y + j)))) a.set(x, y, hex("#0a0418")); });
    glow(a, cx, cy, 10, hex("#fff0ff"), 0.85);
    for (let i = 0; i < 17; i++) for (const x of [20 + i, 19 - i]) { a.blend(x, 15, [255, 255, 255], 1 - i / 17); if (i < 11) a.blend(x, 14, [255, 255, 255], (1 - i / 17) * 0.5); }
    crystal(a, cx, cy, 7, 11, 0.26);
    frame(a); title(a, 29);
    return a;
}
// the small one: no room for the name nor for feathers
function small() {
    const a = new Art(15), hot = new Set(), c = 7.5;
    night(a, c, c, 9);
    FOUR.forEach((r, q) => fire(a, c, c, q & 1 ? 1 : -1, q >> 1 ? 1 : -1, r, [[6.4, 5.2, 1.9, 1.6]], 1.4, hot, 0.05));
    crystal(a, c, c, 3.4, 5.4, 0.3);
    for (let i = 0; i < 15; i++) { a.set(i, 0, GOLD[3]); a.set(0, i, GOLD[3]); a.set(i, 14, GOLD[1]); a.set(14, i, GOLD[2]); }
    for (const [x, y] of [[0, 0], [14, 0], [0, 14], [14, 14]]) a.set(x, y, BLACK);
    return a;
}

const big = logo(), tiny = small();
for (const [name, art, k] of [["icon.png", big, 2], ["icon_small.png", tiny, 2], ["icon_workshop.png", big, 16]]) {
    P.save(art.scaled(k), path.join(outDir, name));
    console.log(`${name}  ${art.n * k}x${art.n * k}`);
}
