"use strict";
// tools/gen_ores.js -- the six soul-metals: the block in the rock, the mineral that drops and the bar
// it smelts into, drawn with codixel at 2x2 (D-082). It replaces gen_ores.ps1.
//
//   node tools/gen_ores.js                 writes them into Content
//   node tools/gen_ores.js --out <dir>     writes them into <dir> instead (to look at them first)
//
// THE BLOCK. A sheet of 16x15 cells of 18 px. Each cell knows its neighbours (ore-frames.js, read out
// of the game), so a vein has a contour: a dark line and small bites where it meets stone or air,
// earth creeping in where it meets dirt, and nothing at all between two blocks of the same ore. The
// sheets before this had one whole square for every case, and a vein looked like a tiled floor.
//
// THE METAL. The six used to be the same three spots in the same grey rock, in six colours. Each has a
// formation of its own, that crosses from block to block, and the same colours as its armour:
//
//   Soulstone  rounded pale stones with threads of gold        Wraithite  folded crimson strands
//   Animite    cubes of brass, like pyrite                     Aetherium  leaning sky-blue crystals
//   Revenite   rings of green with a red seam                  Nullsteel  dark plates, cracked with light
const path = require("path");
const fs = require("fs");
const P = require("./codixel/pixel.js");
const FRAMES = require("./ore-frames.js");

const repo = path.dirname(__dirname);
const args = process.argv.slice(2);
const outAt = args.indexOf("--out");
const outDir = outAt >= 0 ? path.resolve(args[outAt + 1]) : null;

const rgb = h => [parseInt(h.slice(0, 2), 16), parseInt(h.slice(2, 4), 16), parseInt(h.slice(4, 6), 16)];
const tones = s => s.split(" ").map(rgb);
const hash = (x, y, s) => { const v = Math.sin(x * 12.9898 + y * 78.233 + s * 37.719) * 43758.5453; return v - Math.floor(v); };

// t: the metal, from its darkest crevice to its glint.  a: what makes it this metal and no other.
// line: the contour.
const ORES = {
  Soulstone: { line: "161a2c", t: tones("2a3148 4c5872 7f8ba4 b4bfcc e6edf2 ffffff"), a: tones("8a5a1c d8a23c ffe48a") },
  Animite: { line: "2a120c", t: tones("4a2612 80481a b87a28 e2ac44 ffdd84 fffae0"), a: tones("8c7a5c e0d0ac fffff0") },
  Revenite: { line: "061a10", t: tones("0c3420 17593a 2a8a50 54bc6c 9ae890 e0ffd0"), a: tones("8a1824 e03c38 ff9a78") },
  Wraithite: { line: "1c0614", t: tones("340a1c 641630 94264a c44460 ec8490 ffd8d4"), a: tones("8c1c60 f054ac ffc4ea") },
  Aetherium: { line: "0c163c", t: tones("1a3470 2c5cac 4c94e0 84c4f6 c8ecff ffffff"), a: tones("7c84c8 d4dcfa ffffff") },
  Nullsteel: { line: "08050f", t: tones("140e26 281f46 40346a 62549a 9484cc d0c4f4"), a: tones("5a1cae b45cff f0ccff") },
};
// Not dug out of the rock, but kin to it: what is left of a Soul, and energy gone solid.
const KIN = {
  SoulAlloy: { line: "0a1626", t: tones("14304a 1e5470 3488a4 6cc4d8 b4f0f4 ffffff"), a: tones("4a2c98 9c6cff f0e4ff") },
  EnergyCrystal: { line: "0a1626", t: tones("123c5c 1c6c94 2ca4cc 6cdcf4 c0f8ff ffffff"), a: tones("4c5868 8c9cac d0dce4") },
  EnergeticFragment: { line: "0a1626", t: tones("123c5c 1c6c94 2ca4cc 6cdcf4 c0f8ff ffffff"), a: tones("4c5868 8c9cac d0dce4") },
};
const DIRT = tones("725138 976b4b ac7a66");

// ------------------------------------------------------------------------------ the formations
// Each returns, for one 8x8 cell and one of its three variants, a map of [tone, accent?]. What lies
// near the border is the same in the three, so the formation runs on into the next block.
const wrap = d => d - 8 * Math.round(d / 8);

// The nearest and second nearest seed of a point, in a plane that repeats every 8.
function cells(seeds, x, y, warp) {
  let a = null, b = null;
  seeds.forEach((s, i) => {
    let dx = wrap(x - s[0]), dy = wrap(y - s[1]);
    if (warp) [dx, dy] = warp(dx, dy);
    const d = Math.hypot(dx, dy) * (s[2] || 1);
    if (!a || d < a.d) { b = a; a = { i, d, dx, dy }; } else if (!b || d < b.d) b = { i, d, dx, dy };
  });
  return [a, b];
}

const FORM = {
  // Rounded stones: each a small dome lit from the top left, gold in some of the gaps.
  Soulstone(x, y, v) {
    const seeds = [[0.3, 1.2], [7.6, 5.3], [3.6, 7.7], [[4.2, 3.4], [3.4, 3.0], [4.6, 4.0]][v], [[1.9, 4.9, 1.2], [5.7, 1.0, 1.2], [1.6, 5.4, 1.2]][v]];
    const [a, b] = cells(seeds, x + 0.5, y + 0.5);
    const gap = b.d - a.d;
    if (gap < 0.75) return (a.i + b.i) % 3 === v % 3 && a.i > 1 | b.i > 2 ? { a: gap < 0.35 ? 2 : 1 } : { t: 0 + (gap > 0.45) };
    const lit = -(a.dx + a.dy) / 2.2;
    return { t: lit > 0.75 ? 4 : lit > 0.05 ? 3 : 2 };
  },
  // Cubes: hard squares of three sizes grown at random in dark rock, one across each border.
  Animite: (() => {
    const shared = [[7, 2, 3, 0], [3, 7, 3, 1], [0, 6, 2, 0]];
    const own = [
      [[3, 3, 3, 1], [6, 6, 2, 0], [2, 1, 1, 2], [5, 1, 1, 1]],
      [[2, 2, 2, 0], [4, 3, 3, 0], [2, 5, 2, 1], [6, 6, 1, 2]],
      [[3, 2, 2, 1], [5, 4, 2, 0], [2, 4, 3, 1], [6, 7, 1, 1]],
    ];
    const face = { 3: ["443", "432", "321"], 2: ["43", "31"], 1: ["4"] };
    return (x, y, v) => {
      let tone = hash(x, y, 3) > 0.62 ? 1 : 0;
      for (const [cx, cy, n, dim] of [...shared, ...own[v]]) {
        const dx = (x - cx + 8) % 8, dy = (y - cy + 8) % 8;
        if (dx < n && dy < n) tone = Math.max(1, +face[n][dy][dx] - (dim === 1 ? 1 : 0) + (n === 1 && dim === 2 ? 1 : 0));
      }
      return { t: tone };
    };
  })(),
  // Rings inside rings, as malachite grows; here and there a red seam between two growths.
  Revenite(x, y, v) {
    const seeds = [[0.2, 0.4], [7.2, 4.8, 1.2], [[3.8, 4.0], [4.5, 3.2], [3.3, 4.8]][v]];
    const [a, b] = cells(seeds, x + 0.5, y + 0.5);
    const gap = b.d - a.d;
    if (gap < 0.6) {
      const seam = (a.i === 2 || b.i === 2) && a.i + b.i === [2, 3, 2][v] && hash(x, y, v + 6) > 0.3;
      return seam ? { a: hash(x, y, v) > 0.7 ? 1 : 0 } : { t: 0 };
    }
    const ring = Math.floor(a.d * 1.15 + 0.1) % 2;
    const lit = -(a.dx + a.dy) > 0.5;
    return { t: a.d < 0.8 ? 4 : ring ? (lit ? 2 : 1) : (lit ? 3 : 2) };
  },
  // Ribbons that wave side by side, dark between them, each fraying where a pale knot sits.
  Wraithite(x, y, v) {
    const s = (((x + Math.sin(y * Math.PI / 4) * 1.5 + 0.5) % 4) + 4) % 4, n = Math.floor((((x + Math.sin(y * Math.PI / 4) * 1.5 + 0.5) % 8) + 8) % 8 / 4);
    const knot = [[3, 2], [4, 5], [2, 4]][v];
    const far = Math.abs(x - knot[0]) + Math.abs(y - knot[1]);
    if (far === 0) return { a: 2 };
    if (far === 1) return { a: s < 3 ? 1 : 0 };
    if (s >= 3) return { t: 0 };
    const long = Math.sin((y + n * 4 + 1) * Math.PI / 4);
    return { t: Math.max(1, (s < 1 ? 3 : s < 2 ? 2 : 1) + (long > 0.6 ? 1 : 0) - (long < -0.75 ? 1 : 0)) };
  },
  // Long crystals leaning right out of dark rock: a lit face and a dark face each.
  Aetherium(x, y, v) {
    const seeds = [[0.4, 1.6], [6.6, 6.2, 1.15], [[3.8, 3.0], [4.6, 2.2], [3.2, 4.0]][v]];
    const lean = (dx, dy) => { const u = dx * 0.86 + dy * 0.5, w = -dx * 0.5 + dy * 0.86; return [u * 1.55, w * 0.7]; };
    const [a, b] = cells(seeds, x + 0.5, y + 0.5, lean);
    if (b.d - a.d < 0.95 || a.d > 2.5) return { t: hash(x, y, 1) > 0.7 ? 1 : 0 };
    const face = a.dx < -0.5 ? 4 : a.dx < 0.35 ? 3 : 2;
    return { t: Math.abs(a.dx + 0.3) < 0.55 && a.dy < -0.7 && a.i !== 1 ? 5 : face - (a.i === 1 && face > 2 ? 1 : 0) };
  },
  // Plates: flat and dark, each with one lit edge; some of the cracks shine.
  Nullsteel(x, y, v) {
    const seeds = [[0.6, 0.8], [6.9, 5.2], [[3.9, 3.0], [4.4, 3.6], [3.5, 2.4]][v], [[2.6, 6.6], [2.2, 6.0], [3.4, 7.0]][v]];
    const [a, b] = cells(seeds, x + 0.5, y + 0.5);
    const gap = b.d - a.d, pair = a.i * b.i + a.i + b.i;
    if (gap < 0.7) return [3, 5, 11][v] === pair || pair === 7 ? { a: gap < 0.36 ? 2 : 1 } : { t: 0 };
    if (gap < 1.5 && a.dx + a.dy < -0.6) return { t: 4 - (hash(x, y, 2) > 0.5) };
    return { t: a.i % 2 ? 2 : (hash(x, y, 5) > 0.75 ? 3 : 2) - (a.dx + a.dy > 1.4 ? 1 : 0) };
  },
};

// ------------------------------------------------------------------------------ one cell of a sheet
// How far the edge bites in along a side, one number per pixel; the ends stay at 0 so that the
// contour of a block meets the contour of the next one.
const BITES = [[0, 0, 0, 1, 1, 0, 0, 0], [0, 1, 1, 0, 0, 0, 0, 0], [0, 0, 0, 0, 0, 1, 1, 0], [0, 0, 1, 0, 0, 0, 0, 0], [0, 0, 0, 0, 1, 1, 1, 0]];
const CREEP = [[1, 1, 2, 2, 1, 1, 2, 1], [1, 2, 1, 1, 1, 2, 2, 1], [1, 1, 1, 2, 2, 2, 1, 1], [1, 2, 2, 1, 1, 1, 2, 1]];

function cell(name, spec, v, seed) {
  const ore = ORES[name], art = Array.from({ length: 8 }, () => Array(8).fill(null));
  const side = { U: spec[0], R: spec[1], D: spec[2], L: spec[3] };
  const corner = spec.length > 5 ? spec.slice(5) : "----";
  const at = { U: (x, y) => [y, x], R: (x, y) => [7 - x, y], D: (x, y) => [7 - y, x], L: (x, y) => [x, y] };
  const bite = {}, creep = {};
  "URDL".split("").forEach((k, i) => {
    bite[k] = BITES[Math.floor(hash(seed, i, 3) * BITES.length)];
    creep[k] = CREEP[Math.floor(hash(seed, i, 4) * CREEP.length)];
  });

  for (let y = 0; y < 8; y++) for (let x = 0; x < 8; x++) {
    let kind = "body", under = false, over = false, buried = false;
    // the open sides
    const deep = {};
    for (const k of "URDL") deep[k] = at[k](x, y);
    const open = "URDL".split("").filter(k => side[k] === ".");
    let gone = false, line = false;
    for (const k of open) {
      const [d, p] = deep[k];
      if (d < bite[k][p]) gone = true; else if (d === bite[k][p]) line = true;
      if (d === bite[k][p] + 1) { if (k === "U" || k === "L") under = true; else over = true; }
    }
    // two open sides meet: the corner is cut
    for (const [a, b] of [["U", "L"], ["U", "R"], ["D", "L"], ["D", "R"]]) {
      if (side[a] !== "." || side[b] !== ".") continue;
      const s = deep[a][0] + deep[b][0];
      if (s < 2) gone = true; else if (s === 2) line = true;
    }
    if (gone) continue;
    if (line) kind = "line";
    // dirt
    for (const k of "URDL") {
      if (side[k] !== "d") continue;
      const [d, p] = deep[k];
      if (d === creep[k][p]) buried = true;
      if (d < creep[k][p]) kind = kind === "line" ? "line" : d === creep[k][p] - 1 && (d > 0 || hash(x, y, seed) > 0.4) ? "root" : "dirt";
    }
    for (const [a, b] of [["U", "L"], ["U", "R"], ["D", "L"], ["D", "R"]]) {
      if (side[a] !== "d" || side[b] !== "d") continue;
      const s = deep[a][0] + deep[b][0];
      if (s < 3) kind = "dirt"; else if (s === 3) kind = "root";
    }
    // a corner alone
    [["U", "L"], ["U", "R"], ["D", "L"], ["D", "R"]].forEach(([a, b], i) => {
      const s = deep[a][0] + deep[b][0];
      if (corner[i] === "." && s === 0) kind = "line";
      if (corner[i] === "d") { if (s === 0) kind = "dirt"; else if (s === 1) kind = "root"; }
    });

    let c;
    if (kind === "line") c = rgb(ore.line);
    else if (kind === "dirt") c = DIRT[hash(x, y, seed + 9) > 0.86 ? 2 : 1];
    else if (kind === "root") c = DIRT[0];
    else {
      const f = FORM[name](x, y, v);
      if (f.a !== undefined) c = ore.a[f.a];
      else c = ore.t[Math.max(0, Math.min(5, f.t + (under && f.t < 4 ? 1 : 0) - (over && f.t > 0 ? 1 : 0) - (buried && f.t > 0 ? 1 : 0)))];
    }
    art[y][x] = c;
  }
  return art;
}

// One pixel of art: a block of 2x2.
function dot(buf, x, y, c) {
  for (let b = 0; b < 2; b++) for (let a = 0; a < 2; a++) buf.pset(x + a, y + b, c);
}

function sheet(name) {
  const buf = new P.Buf(288, 270), seen = {};
  for (let row = 0; row < 15; row++) for (let col = 0; col < 16; col++) {
    let spec = FRAMES[row][col];
    if (spec === "----") spec = "oooo";
    const v = (seen[spec] = (seen[spec] === undefined ? -1 : seen[spec]) + 1) % 3;
    const art = cell(name, spec, v, row * 16 + col + 1);
    for (let y = 0; y < 8; y++) for (let x = 0; x < 8; x++) {
      if (art[y][x]) dot(buf, col * 18 + x * 2, row * 18 + y * 2, art[y][x]);
    }
  }
  return buf;
}

// ------------------------------------------------------------------------------ what drops
// 12x12 of art. A piece of the vein in the hand: each has the outline of its own formation, so the
// six are told apart in a hotbar by their shape before their colour.
//   # the contour   0-5 the metal, dark to glint   a b c its accent, dark to light
const CUBE = { 4: ["5443", "4432", "4322", "3211"], 3: ["543", "432", "321"], 2: ["53", "31"] };
const DROPS = {
  Soulstone: [
    "............", "....####....", "..##4543#...", ".#455433b#..", ".#45433bc2#.", ".#4433bb32#.",
    ".#33bbb322#.", ".#3bc33321#.", "..#a332211#.", "...##2211#..", ".....####...", "............",
  ],
  Animite: [[5, 1, 3], [1, 3, 4], [6, 6, 3], [3, 8, 2]],
  Revenite: [
    "............", "...####.....", "..#4332##...", ".#434321#...", ".#3323a###..", ".#2321b4432#",
    "..#1aab4343#", ".#43#a33232#", ".#321#22321#", "..#1##11210#", "...#..#####.", "............",
  ],
  Wraithite: [
    "............", "....####....", "...#4433#...", "..#44##32#..", ".#443#a#32#.", ".#43#bcb#2#.",
    ".#43##b#32#.", ".#332##321#.", "..#332221#..", "...#3211#...", "....####....", "............",
  ],
  Aetherium: [
    "............", ".......##...", "..##..#54#..", ".#54#.#543#.", ".#543##543#.", "..#543#543#.",
    "..#54335432#", "...#5434321#", "...#4332211#", "....#32110#.", ".....#####..", "............",
  ],
  Nullsteel: [
    "............", "...#####....", "..#44332##..", ".#4332b221#.", ".#332bc221#.", ".#322b12b1#.",
    ".#32bc22b0#.", ".#2b1b2bc1#.", "..#112b110#.", "...##1b10#..", ".....####...", "............",
  ],
  // A whole crystal, cut, held by the claws of its socket.
  EnergyCrystal: [
    "............", ".....##.....", "....#54#....", "...#5543#...", "..#554332#..", ".#55443221#.", ".#54433221#.",
    ".#c443221b#.", ".#cb4321ba#.", "..#cb32ba#..", "...#cbba#...", "....####....", "............",
  ],
  // A splinter of one, and two crumbs still holding on to it.
  EnergeticFragment: [
    "............", "......##....", ".....#54#...", "..#.#543#...", ".#5##543#...", ".#43#5432#..", "..##54321#..",
    "..#443210##.", "..#4321#53#.", "...#321#32#.", "....##.###..", "............",
  ],
};
// Revenite and Aetherium lean one column further right than the rest: 13 wide would clip, so their
// maps are read from the left edge and the canvas is as wide as the widest.
function drop(name) {
  const ore = ORES[name] || KIN[name], src = DROPS[name];
  const grid = Array.from({ length: 14 }, () => Array(13).fill("."));
  if (typeof src[0] === "string") src.forEach((row, y) => [...row].forEach((c, x) => { grid[y][x] = c; }));
  else for (const [x, y, n] of src) {
    for (let b = -1; b <= n; b++) for (let a = -1; a <= n; a++) {
      const edge = a < 0 || b < 0 || a === n || b === n;
      if (edge && (a < 0 || a === n) && (b < 0 || b === n)) continue;
      grid[y + b][x + a] = edge ? "#" : CUBE[n][b][a];
    }
  }
  const buf = new P.Buf(26, 28);
  grid.forEach((row, y) => row.forEach((c, x) => { if (c !== ".") dot(buf, x * 2, y * 2, inkOf(ore, c)); }));
  return centred(buf);
}

const inkOf = (ore, c) => c === "#" ? rgb(ore.line) : "abc".includes(c) ? ore.a["abc".indexOf(c)] : ore.t[+c];

// The drawing in the middle of its canvas, with one free pixel of art around it.
function centred(buf) {
  const t = P.trim(buf, 0), out = new P.Buf(t.w + 4, t.h + 4);
  for (let y = 0; y < t.h; y++) for (let x = 0; x < t.w; x++) out.px[(y + 2) * out.w + x + 2] = t.px[y * t.w + x];
  return out;
}

// ------------------------------------------------------------------------------ the bar
// An ingot lying across the corner of the icon: a bright top, an end that faces the light and a long
// side in shade, with the ridge between them catching a line of light. The metal of the vein is still
// in it: gold in the seams, stamped cubes, rings, scales under two bands, facets, a lit crack.
//
// Each face is a corner and two sides, so a point on it has u (along) and v (across), 0 to 1. The top
// and the long side share u where they meet: a seam that leaves one goes on in the other.
const A = [1.2, 4.9], B = [10.4, 1], C = [14.9, 3.1], D = [5.4, 7.3];
const FACES = {
  top: [A, B, D],
  side: [D, C, [4.9, 11.2]],
  end: [A, D, [1.1, 8.5]],
};
function facing(x, y) {
  for (const k of ["top", "side", "end"]) {
    const [o, a, b] = FACES[k], ax = a[0] - o[0], ay = a[1] - o[1], bx = b[0] - o[0], by = b[1] - o[1], q = ax * by - ay * bx;
    const u = ((x - o[0]) * by - (y - o[1]) * bx) / q, v = (ax * (y - o[1]) - ay * (x - o[0])) / q;
    if (u >= 0 && u <= 1 && v >= 0 && v <= 1) return { k, u, v };
  }
  return null;
}
// The distance to a broken line, with u stretched to the length of the bar.
const near = (pts, u, v) => {
  let best = 99;
  for (let i = 0; i + 1 < pts.length; i++) {
    const ax = pts[i][0] * 10, ay = pts[i][1] * 4, bx = pts[i + 1][0] * 10, by = pts[i + 1][1] * 4, px = u * 10, py = v * 4;
    const l = (bx - ax) ** 2 + (by - ay) ** 2, w = Math.max(0, Math.min(1, ((px - ax) * (bx - ax) + (py - ay) * (by - ay)) / l));
    best = Math.min(best, Math.hypot(px - ax - (bx - ax) * w, py - ay - (by - ay) * w));
  }
  return best;
};
const WORK = {
  Soulstone({ k, u, v }, t) {
    const d = k === "top" ? Math.min(near([[0.2, 0], [0.42, 0.5], [0.4, 1]], u, v), near([[0.42, 0.5], [0.8, 0.35], [1, 0.6]], u, v))
      : k === "side" ? Math.min(near([[0.4, 0], [0.3, 0.5], [0.45, 1]], u, v), near([[0.3, 0.5], [0.75, 0.6]], u, v)) : near([[1, 0.3], [0.4, 0.6]], u / 2, v);
    return d < 0.6 ? { a: k === "top" ? 2 : k === "side" ? 1 : 1 } : { t };
  },
  Animite({ k, u, v }, t) {
    if (k === "top" && u > 0.18 && u < 0.84 && v > 0.28 && v < 0.74) return { t: v < 0.5 ? 2 : 5 };
    if (k === "side" && v > 0.3 && v < 0.85) { const c = (u * 3.4 + 0.2) % 1; if (c > 0.3) return { t: c < 0.62 ? 4 : 1 }; }
    return { t };
  },
  Revenite({ k, u, v }, t) {
    if (k === "side" && (v < 0.2 && u > 0.12 && u < 0.8 || near([[0.34, 0], [0.32, 0.75]], u, v) < 0.5)) return { a: v < 0.2 && u > 0.3 && u < 0.5 ? 2 : 1 };
    const w = k === "top" ? v * 3.2 + Math.sin(u * 7) * 0.6 : u * 4.4 + Math.sin(v * 4) * 0.5;
    return { t: Math.max(0, t - (Math.floor(w + 10) % 2 ? 1 : 0)) };
  },
  Wraithite({ k, u, v }, t) {
    if (k !== "end" && (u > 0.2 && u < 0.36 || u > 0.66 && u < 0.82)) return { a: k === "top" ? 1 : v > 0.35 && v < 0.7 ? 2 : 0 };
    const s = (u * 9 + Math.floor(v * 3) * 0.5) % 1;
    return { t: Math.max(0, t - (k === "side" && s < 0.4 ? 1 : 0)) };
  },
  Aetherium({ k, u, v }, t) {
    if (k === "top") return { t: u + v * 0.5 < 0.38 ? 5 : u - v * 0.45 > 0.42 ? (u > 0.8 ? 4 : 3) : 4 };
    if (k === "side") return { t: [3, 1, 2, 3, 1][Math.floor((u + v * 0.22) * 3.9)] };
    return { t: u + v < 0.9 ? 4 : 2 };
  },
  Nullsteel({ k, u, v }, t) {
    const d = k === "top" ? near([[0.62, 0], [0.45, 0.45], [0.56, 1]], u, v)
      : k === "side" ? Math.min(near([[0.56, 0], [0.42, 0.45], [0.5, 1]], u, v), near([[0.42, 0.45], [0.12, 0.6]], u, v)) : 9;
    return d < 0.55 ? { a: 2 } : d < 1.05 ? { a: 1 } : { t };
  },
};

// The alloy: a window in the top, with the Soul still burning in it.
WORK.SoulAlloy = ({ k, u, v }, t) => {
  if (k === "top" && u > 0.24 && u < 0.78 && v > 0.22 && v < 0.8) return { a: v < 0.45 ? 0 : u > 0.4 && u < 0.64 ? 2 : 1 };
  if (k === "side" && v > 0.3 && v < 0.7 && u > 0.2 && u < 0.82) return { a: Math.floor(u * 10) % 3 === 0 ? 1 : 0 };
  return { t };
};

function bar(name) {
  const ore = ORES[name] || KIN[name], W = 16, H = 12, ink = Array.from({ length: H }, () => Array(W).fill(null));
  const faces = ink.map((row, y) => row.map((_, x) => facing(x + 0.5, y + 0.5)));
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
    const f = faces[y][x];
    if (!f) continue;
    const below = y + 1 < H && faces[y + 1][x], right = faces[y][x + 1];
    let t = f.k === "top" ? 4 : f.k === "end" ? 3 : f.v < 0.55 ? 2 : 1;
    const w = WORK[name](f, t);
    // the ridges
    if (w.a === undefined && f.k === "top" && below && below.k !== "top") w.t = 5;
    if (w.a === undefined && f.k === "end" && right && right.k === "side") w.t = Math.max(w.t, 4);
    ink[y][x] = w.a !== undefined ? ore.a[w.a] : ore.t[Math.max(0, Math.min(5, w.t))];
  }
  // A pixel held by one neighbour is a burr at a corner of the ingot.
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
    if (ink[y][x] && [[1, 0], [-1, 0], [0, 1], [0, -1]].filter(([a, b]) => ink[y + b] && ink[y + b][x + a]).length < 2) ink[y][x] = null;
  }
  const buf = new P.Buf(W * 2 + 4, H * 2 + 4), has = (x, y) => y >= 0 && y < H && x >= 0 && x < W && ink[y][x];
  for (let y = -1; y <= H; y++) for (let x = -1; x <= W; x++) {
    if (has(x, y)) dot(buf, x * 2 + 2, y * 2 + 2, ink[y][x]);
    else if (has(x - 1, y) || has(x + 1, y) || has(x, y - 1) || has(x, y + 1)) dot(buf, x * 2 + 2, y * 2 + 2, rgb(ore.line));
  }
  return centred(buf);
}

const save = (buf, folder, file) => {
  const dir = outDir || path.join(repo, "Content", ...folder.split("/"));
  fs.mkdirSync(dir, { recursive: true });
  P.save(buf, path.join(dir, file + ".png"));
};

for (const name of Object.keys(ORES)) {
  save(sheet(name), "Tiles/Ores", name + "OreTile");
  save(drop(name), "Items/Placeable", name + "Ore");
  save(bar(name), "Items/Materials", name + "Bar");
}
save(bar("SoulAlloy"), "Items/Materials", "SoulAlloy");
save(drop("EnergyCrystal"), "Items/Materials", "EnergyCrystal");
save(drop("EnergeticFragment"), "Items/Materials", "EnergeticFragment");
console.log("6 ores: block, drop and bar; and the alloy, the crystal and its fragment -> " + (outDir || "Content"));
