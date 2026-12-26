"use strict";
// tools/gen_rarity.js -- the art of the seven rarities (D-081), drawn with codixel at 2x2.
//
//   Content/Rarities/RarityMarks.png     the emblem of each rarity (7 cells, top to bottom)
//   Content/Rarities/RarityStar.png      a four-point twinkle (4 frames): Uncommon, Super Rare
//   Content/Rarities/RaritySeal.png      the magic circle behind a Mythic (white: tinted in code)
//   Content/Rarities/RarityHalo.png      a soft round light or dark, in two sizes (white)
//   Content/Rarities/RarityShards.png    the crystals that orbit it (3)
//   Content/Rarities/RaritySlabs.png     the stones that orbit an Ancient (6; left stone, right glyph)
//   Content/Rarities/RarityTablet.png    the tablet its name is carved on (top stone, bottom glyphs)
//   Content/Rarities/RarityEye.png       an eye in the dark of a Nightmare (4 frames, closed to open)
//   Content/Rarities/RarityGreatEye.png  the great eye of its boss screen (5 frames)
//
//   node tools/gen_rarity.js                 writes them into Content/Rarities
//   node tools/gen_rarity.js --out <dir>     writes them (and preview.png) into <dir> instead
//
// The colours are RarityLook's (Content/Rarities/RarityLook.cs): a rarity is read by its colour, so
// the ramps here are that colour and its shade, never another hue. What is white is tinted in code.
const path = require("path");
const fs = require("fs");
const P = require("./codixel/pixel.js");

const repo = path.dirname(__dirname);
const args = process.argv.slice(2);
const outAt = args.indexOf("--out");
const outDir = outAt >= 0 ? path.resolve(args[outAt + 1]) : path.join(repo, "Content", "Rarities");
fs.mkdirSync(outDir, { recursive: true });

const W = [255, 255, 255];
const INK = [14, 11, 22];
const made = [];
const save = (name, art) => {
  const big = art.scaled(2);
  P.save(big, path.join(outDir, name + ".png"));
  made.push({ buf: big, label: name });
};

// A map of letters into a buffer; then, if asked, every empty neighbour becomes the outline.
function map(buf, rows, pal, x0, y0, outline) {
  rows.forEach((row, y) => [...row].forEach((c, x) => {
    if (c !== ".") buf.pset(x0 + x, y0 + y, pal[c]);
  }));
  if (!outline) return;
  const h = rows.length, w = Math.max(...rows.map(r => r.length));
  const full = (x, y) => y >= 0 && y < h && x >= 0 && x < (rows[y] || "").length && rows[y][x] !== ".";
  for (let y = -1; y <= h; y++) for (let x = -1; x <= w; x++) {
    if (!full(x, y) && (full(x - 1, y) || full(x + 1, y) || full(x, y - 1) || full(x, y + 1))) {
      buf.pset(x0 + x, y0 + y, outline);
    }
  }
}

// ------------------------------------------------------------------------------ the emblems
// 12x12 art pixels a cell. Each is the motif its rarity moves with, so the plate over a head
// says the rarity before its word is read.
const MARKS = [
  // Uncommon: a glint.
  { pal: { a: [226, 244, 255], b: [173, 216, 230], c: [104, 150, 178] }, rows: [
    "....a....", "....a....", "...aab...", "..aaabb..", "aaaaabbbc", "..babbc..", "...bbc...", "....b....", "....c....",
  ] },
  // Rare: a light and its orbit.
  { pal: { a: [226, 255, 222], b: [144, 238, 144], c: [62, 148, 84] }, rows: [
    "......bbb", "...bbb..b", "..b.....b", ".b.aab.b.", ".b.abb.b.", ".b.bbc.b.", "b.....c..", "b..ccc...", "bcc......",
  ] },
  // Super Rare: a five-point star.
  { pal: { a: [255, 248, 200], b: [255, 215, 0], c: [184, 122, 14] }, rows: [
    "....a....", "....a....", "...aab...", "aaaaabbbb", ".aaabbbc.", "..abbbc..", "..abbbc..", ".abb.bbc.", ".b.....c.",
  ] },
  // Legendary: a flame.
  { pal: { a: [255, 236, 150], b: [255, 150, 40], c: [255, 69, 0], d: [150, 26, 14] }, rows: [
    "....c....", "....cc...", "..c.ccc..", "..ccbcc..", ".ccbbccc.", ".cbbabcd.", ".cbaabcd.", ".dcbabcd.", "..dccdd..",
  ] },
  // Mythic: a cut crystal.
  { pal: { a: [250, 220, 255], b: [226, 130, 255], c: [176, 56, 232], d: [92, 24, 140] }, rows: [
    "...abb...", "..aabbc..", ".aaabbcc.", ".aabbbcc.", "..abbcc..", "..abbcd..", "...bcd...", "...bcd...", "....c....",
  ] },
  // Ancient: a standing stone and its glyph.
  { pal: { a: [150, 172, 172], b: [96, 116, 122], c: [54, 68, 78], g: [120, 255, 236] }, rows: [
    "..aaab...", ".aabbbb..", ".abgggbc.", ".abgbbbc.", ".abgggbc.", ".abbbgbc.", ".abgggbc.", ".abbbbcc.", "aabbbbccc",
  ] },
  // Nightmare: an open eye.
  { pal: { a: [255, 196, 190], b: [236, 60, 70], c: [168, 14, 36], d: [84, 4, 24], k: [8, 4, 10] }, rows: [
    ".........", "...bbb...", "..bcccb..", ".bcakkcb.", "bccckkccb", ".dcckkcd.", "..dcccd..", "...ddd...", "....c....",
  ] },
];
const marks = new P.Buf(12, 12 * MARKS.length);
MARKS.forEach((m, i) => map(marks, m.rows, m.pal, 1, i * 12 + 1, INK));
save("RarityMarks", marks);

// ------------------------------------------------------------------------------ the twinkle
const star = new P.Buf(9, 36);
[
  [[4, 4]],
  [[4, 3], [3, 4], [4, 4], [5, 4], [4, 5]],
  [[4, 1], [4, 2], [4, 3], [1, 4], [2, 4], [3, 4], [4, 4], [5, 4], [6, 4], [7, 4], [4, 5], [4, 6], [4, 7]],
  [[4, 0], [4, 1], [4, 2], [4, 3], [0, 4], [1, 4], [2, 4], [3, 4], [4, 4], [5, 4], [6, 4], [7, 4], [8, 4], [4, 5], [4, 6], [4, 7], [4, 8], [3, 3], [5, 3], [3, 5], [5, 5]],
].forEach((pts, f) => pts.forEach(([x, y]) => star.pset(x, f * 9 + y, W)));
save("RarityStar", star);

// ------------------------------------------------------------------------------ the seal
// Two rings, a six-point star and twelve runes, in white: one art pixel of line, so it reads as
// light drawn in the air and never as a plate behind the body.
const RUNES = [
  ["#.#", "##.", "#.#", "#.#"], ["###", ".#.", ".##", ".#."], ["#..", "###", "..#", "###"], [".#.", "#.#", ".#.", ".#."],
  ["##.", "#.#", "##.", "#.."], ["#.#", "#.#", ".#.", "#.#"], ["###", "#..", "###", "..#"], [".#.", "###", "#.#", ".#."],
  ["#.#", "###", "..#", "..#"], ["##.", ".##", "#.#", "###"], [".##", "#..", "#.#", ".##"], ["#.#", ".#.", "###", ".#."],
];
function ring(buf, cx, cy, r, colour) {
  const n = Math.ceil(r * 8);
  let last = null;
  for (let i = 0; i < n; i++) {
    const a = i / n * Math.PI * 2, x = Math.round(cx + Math.cos(a) * r), y = Math.round(cy + Math.sin(a) * r);
    if (last && last[0] === x && last[1] === y) continue;
    buf.pset(x, y, colour);
    last = [x, y];
  }
}
// Three sizes, side by side, so a big body gets a bigger circle and never a stretched one.
const SEALS = [49, 81, 129];
const seal = new P.Buf(SEALS.reduce((a, b) => a + b, 0), 129);
SEALS.forEach((size, n) => {
  const ox = SEALS.slice(0, n).reduce((a, b) => a + b, 0), c = (size - 1) / 2, cx = ox + c;
  const out = c - 1, band = n === 0 ? 5 : 9, inner = out - band, core = Math.round(inner * 0.47);
  [out, inner, core].forEach(r => ring(seal, cx, c, r, W));
  if (n === 2) ring(seal, cx, c, out - 2, W);
  for (let k = 0; k < 6; k++) {
    const at = q => [cx + Math.cos(q * Math.PI / 3 - Math.PI / 2) * inner, c + Math.sin(q * Math.PI / 3 - Math.PI / 2) * inner];
    const [x0, y0] = at(k), [x1, y1] = at(k + 2);
    seal.line(Math.round(x0), Math.round(y0), Math.round(x1), Math.round(y1), W);
  }
  const count = [12, 12, 20][n], mid = (out - (n === 2 ? 2 : 0) + inner) / 2;
  for (let k = 0; k < count; k++) {
    const a = (k + 0.5) / count * Math.PI * 2, x = Math.round(cx + Math.cos(a) * mid), y = Math.round(c + Math.sin(a) * mid);
    if (n === 0) seal.rect(x, y, 1, 1, W);
    else map(seal, RUNES[k % 12], { "#": W }, x - 1, y - 2);
  }
});
save("RaritySeal", seal);

// ------------------------------------------------------------------------------ the halo
// A soft round light (or dark) in flat bands with a dithered edge, white, in two sizes: the
// particle library's Glow stretched to a boss was a stack of big squares.
const HALOS = [48, 136];
const halo = new P.Buf(HALOS[0] + HALOS[1], HALOS[1]);
HALOS.forEach((size, n) => {
  const c = (size - 1) / 2, ox = n ? HALOS[0] : 0;
  for (let y = 0; y < size; y++) for (let x = 0; x < size; x++) {
    const d = Math.hypot(x - c, y - c) / (size / 2);
    if (d >= 1) continue;
    const step = P.band(Math.min(0.999, Math.pow(1 - d, 1.25)), 9, x, y, 0.3);
    if (step > 0) halo.px[y * halo.w + ox + x] = ((Math.round(step / 8 * 235) << 24) | 0xffffff) >>> 0;
  }
});
save("RarityHalo", halo);

// ------------------------------------------------------------------------------ the crystals
const SHARD_PAL = { a: [255, 232, 255], b: [232, 140, 255], c: [190, 66, 244], d: [104, 30, 156] };
const SHARDS = [
  ["..a..", ".aab.", ".abb.", "aabbc", "aabcc", "abbcc", ".bccd", ".bcd.", "..cd.", "..d.."],
  [".a...", ".ab..", "aabb.", "abbc.", "abbcc", ".bccd", "..cd.", "...d."],
  ["..a.", ".abb", "aabc", "abbc", ".bcd", ".bd.", "..d."],
];
const shards = new P.Buf(8 * 3, 12);
SHARDS.forEach((rows, i) => map(shards, rows, SHARD_PAL, i * 8 + 1, 1, [40, 12, 62]));
save("RarityShards", shards);

// ------------------------------------------------------------------------------ the stones
// Six broken slabs. The stone and its glyph are two halves of the sheet: the glyph is white and
// lights up by itself, in turn, while the stone takes the world's light.
const STONE = P.palette([[30, 38, 48], [54, 66, 76], [84, 100, 108], [122, 142, 146], [168, 190, 188]], 5);
function stone(buf, x0, y0, w, h, seed, chip) {
  const rng = P.rng(seed);
  const cut = [0, 0, 0, 0].map(() => rng() * chip);
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) {
    const corner = Math.min(x + y - cut[0], (w - 1 - x) + y - cut[1], x + (h - 1 - y) - cut[2], (w - 1 - x) + (h - 1 - y) - cut[3]);
    if (corner < 0) continue;
    const edge = x === 0 || y === 0 || x === w - 1 || y === h - 1 || corner < 1;
    let v = 2 + (P.fbm(x * 0.22 + seed, y * 0.22) - 0.5) * 2.4 + (y < h / 3 ? 0.5 : y > h * 0.75 ? -0.6 : 0);
    if (edge) v = x === 0 || (y === 0) ? 3.4 : 0;
    else if (x === 1 || y === 1) v += 0.8;
    else if (x === w - 2 || y === h - 2) v -= 0.9;
    buf.pset(x0 + x, y0 + y, STONE[Math.max(0, Math.min(4, Math.round(v)))]);
  }
}
const GLYPHS = [
  ["#####", "#...#", "#.###", "#....", "#####"], ["..#..", ".###.", "#.#.#", "..#..", "..#.."], ["#.#.#", "#.#.#", "#####", "..#..", "..#.."],
  ["#####", "....#", ".####", ".#...", ".####"], [".###.", "#...#", "#.#.#", "#...#", ".###."], ["#...#", ".#.#.", "..#..", ".#.#.", "#...#"],
];
// The third and fourth columns are the same for a body no bigger than a zombie, whose stones must
// not hide it: a chip of stone with a mark of three pixels.
const slabs = new P.Buf(40, 16 * 6);
GLYPHS.forEach((g, i) => {
  stone(slabs, 1, i * 16 + 1, 10, 13 + (i % 2), 11 + i * 7, 5);
  map(slabs, g, { "#": W }, 12 + 3, i * 16 + 5);
  stone(slabs, 25, i * 16 + 4, 6, 8 + (i % 2), 5 + i * 11, 2.6);
  map(slabs, RUNES[i * 2], { "#": W }, 32 + 2, i * 16 + 6);
});
save("RaritySlabs", slabs);

// ------------------------------------------------------------------------------ the tablet
// 232x62 art pixels: the name stands on its smooth middle; the glyphs run along its two edges.
const TW = 232, TH = 62;
const tablet = new P.Buf(TW, TH * 2);
{
  const rng = P.rng(5);
  const top = [], bottom = [];
  let a = 3, b = 3;
  for (let x = 0; x < TW; x++) {
    if (rng() < 0.12) a = Math.max(0, Math.min(6, a + Math.round((rng() - 0.5) * 4)));
    if (rng() < 0.12) b = Math.max(0, Math.min(6, b + Math.round((rng() - 0.5) * 4)));
    const end = Math.max(0, 9 - Math.min(x, TW - 1 - x));
    top.push(a + end); bottom.push(TH - 1 - b - end);
  }
  const crack = new Set();
  [[60, 1], [171, -1], [120, 1]].forEach(([x, dir], k) => {
    let cx = x, y = k === 2 ? TH - 1 : 0;
    const len = [30, 24, 20][k];
    for (let n = 0; n < len; n++) { crack.add(Math.round(cx) + "," + y); y += k === 2 ? -1 : 1; if (rng() < 0.55) cx += dir * (rng() < 0.75 ? 1 : -1); }
  });
  for (let x = 0; x < TW; x++) for (let y = top[x]; y <= bottom[x]; y++) {
    const dTop = y - top[x], dBot = bottom[x] - y, dEnd = Math.min(x, TW - 1 - x), edge = Math.min(dTop, dBot, dEnd);
    let v = 1.55 + (P.fbm(x * 0.09, y * 0.13 + 40) - 0.5) * 2.2;
    if (edge === 0) v = dTop === 0 || x === 0 ? 3.6 : 0;
    else if (edge === 1) v = dTop === 1 || x === 1 ? 3 : 0.6;
    else if (dTop === 12 || dBot === 12) v = dTop === 12 ? 0.2 : 3;   // the frame: a groove, lit below
    else if (dTop === 13 || dBot === 11) v = dTop === 13 ? 2.8 : 0.2;
    else if (dTop < 12 || dBot < 12) v += 0.7;
    if (crack.has(x + "," + y)) v = 0; else if (crack.has((x - 1) + "," + y)) v = 3.2;
    tablet.pset(x, y, STONE[Math.max(0, Math.min(4, Math.round(v)))]);
  }
  for (let k = 0; k < 19; k++) {
    const x = 13 + k * 11;
    map(tablet, GLYPHS[k % 6], { "#": W }, x, TH + 6);
    map(tablet, GLYPHS[(k * 5 + 2) % 6], { "#": W }, x + 2, TH + TH - 12);
  }
}
save("RarityTablet", tablet);

// ------------------------------------------------------------------------------ the eyes
// A ball between two lids. The pupil is not here: the code draws it, looking at the player.
const LID = [20, 4, 12], LID2 = [86, 10, 28], LID3 = [150, 26, 44];
const BALL = [[74, 16, 32], [138, 48, 58], [196, 118, 112], [232, 190, 170], [250, 232, 212]];
const IRIS = [[60, 2, 18], [132, 8, 32], [210, 24, 44], [250, 84, 56], [255, 176, 96]];
const lens = (x, rx) => { const q = Math.abs(x) / rx; return q >= 1 ? 0 : Math.pow(1 - q * q, 0.85); };
function smallEye(buf, cx, cy, open) {
  const rx = 7, ry = 4.6;
  for (let x = -rx; x <= rx; x++) {
    const up = Math.round(lens(x, rx) * ry * open), low = Math.round(lens(x, rx) * ry * 0.75 * open);
    if (open > 0) for (let y = -up; y <= low; y++) {
      const d = Math.hypot(x, y);
      buf.pset(cx + x, cy + y, d <= 3 ? IRIS[d > 2.2 ? 1 : y < 0 ? 2 : 3] : BALL[Math.max(1, 4 - Math.round(Math.abs(x) * 0.42) - (y === -up ? 1 : 0))]);
    }
    if (Math.abs(x) === rx && open > 0.5) continue;
    buf.pset(cx + x, cy - up - (open > 0 ? 1 : 0), LID2);
    if (open > 0) buf.pset(cx + x, cy + low + 1, LID);
  }
}
function greatEye(buf, cx, cy, open) {
  const rx = 52, ry = 25, irisR = 16;
  const rng = P.rng(9), veins = new Set();
  for (let k = 0; k < 16; k++) {            // the veins: from the corners to the iris, forking once
    const side = k % 2 ? 1 : -1;
    let x = side * rx * (0.96 - rng() * 0.1), y = (rng() - 0.5) * 5, slope = (rng() - 0.5) * 1.5;
    for (let n = 0, len = 12 + rng() * 16; n < len; n++) {
      veins.add(Math.round(x) + "," + Math.round(y));
      x -= side; y += slope; slope += (rng() - 0.5) * 0.9; slope *= 0.86;
    }
  }
  for (let x = -rx; x <= rx; x++) {
    const up = Math.round(lens(x, rx) * ry * open), low = Math.round(lens(x, rx) * ry * 0.7 * open);
    if (open > 0) for (let y = -up; y <= low; y++) {
      const d = Math.hypot(x, y), under = y + up;           // under: art pixels below the upper lid
      const lid = under < 2 + 5 * open ? (2 + 5 * open - under) * 0.13 : 0;
      let c;
      if (d <= irisR) {
        // streaks out from the pupil, a dark rim, the light gathered at the bottom
        const angle = Math.atan2(y, x), streak = P.fbm(Math.cos(angle) * 5 + 9, Math.sin(angle) * 5 + 9) - 0.5;
        const v = 0.62 + streak * 0.9 + y / irisR * 0.3 - Math.pow(d / irisR, 5) * 0.75 - lid;
        c = IRIS[P.band(Math.max(0, Math.min(0.999, v)), 5, cx + x, cy + y, 0.12)];
      } else {
        const v = 1.02 - Math.pow(Math.abs(x) / rx, 1.7) * 0.95 - Math.pow(Math.abs(y) / ry, 2) * 0.45 - lid - (d < irisR + 2 ? 0.25 : 0);
        c = veins.has(x + "," + y) ? [170, 22, 40] : BALL[P.band(Math.max(0, Math.min(0.999, v)), 5, cx + x, cy + y, 0.14)];
      }
      buf.pset(cx + x, cy + y, c);
    }
    // The lids: flesh, then the dark; they thin to nothing at the corners.
    const w = lens(x, rx);
    const upper = Math.round(1 + w * 5), lower = Math.round(1 + w * 2.4);
    for (let k = 1; k <= upper; k++) buf.pset(cx + x, cy - up - k, k === 1 ? LID : k === 2 ? LID3 : k < upper ? LID2 : LID);
    for (let k = 1; k <= lower; k++) buf.pset(cx + x, cy + low + k, k === 1 ? LID3 : k < lower ? LID2 : LID);
  }
  // Lashes of shadow: they lean outward, longer in the middle.
  for (let k = -7; k <= 7; k++) {
    const x = k * 6.6, up = lens(x, rx) * ry * open + 1 + lens(x, rx) * 5, len = 4 + lens(x, rx) * 6 * (0.6 + 0.4 * open);
    for (let n = 0; n < len; n++) {
      const px = Math.round(cx + x + k * 0.09 * n), py = Math.round(cy - up - n);
      buf.pset(px, py, LID);
      if (n < len * 0.45) buf.pset(px + 1, py, LID);
    }
  }
}
// Left, the eye; right, a smaller one for a body that is small itself.
const TINY = [
  ["", "", "", ".ddddd.", ""],
  ["", "", ".ddddd.", "dbriibd", ".kkkkk."],
  ["", ".ddddd.", "dwrrrwd", "dwiiiwd", ".kkkkk."],
  [".ddddd.", "dwrrrwd", "wwiiiww", "dwiiiwd", ".kkkkk."],
];
const small = new P.Buf(30, 12 * 4);
[0, 0.3, 0.66, 1].forEach((open, f) => {
  smallEye(small, 9, f * 12 + 6, open);
  map(small, TINY[f], { d: LID2, k: LID, w: BALL[4], b: BALL[2], r: IRIS[2], i: IRIS[3] }, 20, f * 12 + 3);
});
save("RarityEye", small);
const great = new P.Buf(112, 66 * 5);
[0, 0.22, 0.5, 0.8, 1].forEach((open, f) => greatEye(great, 56, f * 66 + 41, open));
save("RarityGreatEye", great);

if (outAt >= 0) {
  const show = made.map(({ buf, label }) => {
    const b = new P.Buf(buf.w, buf.h);
    b.rect(0, 0, buf.w, buf.h, [44, 40, 62]);
    for (let i = 0; i < buf.px.length; i++) if (buf.px[i] >>> 24) b.px[i] = buf.px[i];
    return { buf: b, label, scale: buf.w > 300 ? 1 : buf.w > 150 ? 2 : 3 };
  });
  P.save(P.sheet(show, { cols: 4 }), path.join(outDir, "preview.png"));
}
console.log("rarity art: " + made.length + " sheets -> " + outDir);
