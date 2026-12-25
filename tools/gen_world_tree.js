"use strict";
// tools/gen_world_tree.js -- the World Tree the Heart of Gaia plants (D-077, 2026-12-24), drawn with codixel.
//
//   Content/Projectiles/Mage/WorldTree.png   768x768: a season a column (fire's summer, water's winter,
//                                            wind's spring, earth's autumn: ElementalAttunement's order),
//                                            an age a row; each 192x192, foot at the bottom middle.
//
//   node tools/gen_world_tree.js             writes it
//   node tools/gen_world_tree.js --out <dir> writes it there instead, with a preview on a plain sky
//
// ONE tree, four times older each: the trunk splits in the same places at every age, and its crown is
// the same boughs, more of them. A crown is a heap of clumps, the back ones first and in shade, each lit from
// the top left and edged with leaves (scallops), never a flat blob. The seasons change the leaves, how many
// are left, and what lies on them -- not the tree. In its trunk, once grown, the heart of the world shines.
const path = require("path");
const P = require("./codixel/pixel.js");

const N = 96, FOOT = 94, MID = 48;
const hex = (h) => [parseInt(h.slice(0, 2), 16), parseInt(h.slice(2, 4), 16), parseInt(h.slice(4, 6), 16)];
const BARK = ["2C1A22", "4A2C2A", "6E4632", "966642", "BE8E5A"].map(hex);
const FROST = ["26283E", "443E54", "675C6E", "908692", "C4C0CC"].map(hex);
const HEART = ["1E6A52", "3CC88A", "A4FFC4", "FFFFFF"].map(hex);
const SEASONS = [
  { leaf: ["12382E", "1E5E3A", "3C8E40", "72BE4C", "BCE676", "F0FAB0"], bark: BARK, full: 1, fruit: ["B84A1C", "FF9A2E", "FFE68C"] },        // summer
  { leaf: ["2C3A68", "4A64A0", "7CA4D4", "B4DAF2", "E4F6FF", "FFFFFF"], bark: FROST, full: 0.62, snow: true },                              // winter
  { leaf: ["5C2250", "963C74", "D0689C", "F29ABE", "FFCCDC", "FFF4F2"], bark: BARK, full: 0.92, bloom: ["FFF4F2", "FFD86A"] },              // spring
  { leaf: ["4A1828", "8A2C2C", "C8502A", "EE8A34", "FFC25A", "FFEBA0"], bark: BARK, full: 0.8, falls: true },                               // autumn
].map((s) => ({ ...s, leaf: s.leaf.map(hex), fruit: s.fruit && s.fruit.map(hex), bloom: s.bloom && s.bloom.map(hex) }));

// Each age: how tall its trunk is, how thick, how many times it forks, how big its clumps are.
const AGES = [
  { tall: 9, thick: 1.2, forks: 0, clump: 0 },
  { tall: 20, thick: 2.2, forks: 2, clump: 7.5 },
  { tall: 33, thick: 4, forks: 3, clump: 10 },
  { tall: 41, thick: 6.4, forks: 4, clump: 10.6, lean: 0.1 },
];

const px = (c) => ((255 << 24) | (c[2] << 16) | (c[1] << 8) | c[0]) >>> 0;

function tree(season, ageIndex) {
  const s = SEASONS[season], age = AGES[ageIndex], rnd = P.rng(4021);
  const col = Array.from({ length: N }, () => Array(N).fill(null));      // the cell's colour
  const put = (x, y, c) => { x = Math.floor(x); y = Math.floor(y); if (x >= 0 && y >= 0 && x < N && y < N) col[y][x] = c; };
  const limbs = [], tips = [];

  if (ageIndex === 0) {
    // the sprout: a bent stem, two seed leaves and a bud
    for (let i = 0; i <= 11; i++) { const x = MID + 1.6 * Math.sin(i * 0.24), y = FOOT - 1 - i; put(x, y, s.bark[2]); put(x + 1, y, s.bark[1]); }
    const tip = [MID + 1.2, FOOT - 12];
    for (const d of [-1, 1]) for (let i = 0; i <= 9; i++) {
      const t = i / 9, half = 2.4 * Math.sin(Math.PI * Math.pow(t, 0.7)), x = tip[0] + d * (1 + i), y = tip[1] + 1 - 4.4 * Math.sin(t * 2.2);
      for (let k = Math.round(-half); k <= Math.round(half); k++) put(x, y + k, s.leaf[k < -0.5 ? 4 : k < 0.7 ? 3 : 2]);
    }
    for (let y = -4; y <= 0; y++) for (let x = -1; x <= 1; x++) if (Math.abs(x) + Math.max(0, -y - 2) < 2.2) put(tip[0] + x, tip[1] + y, s.leaf[x < 0 ? 5 : x ? 3 : 4]);
  } else {
    // the wood: a trunk that leans, forks, and forks again; the same dice at every age
    const grow = (x, y, a, len, w, left) => {
      const pts = [[x, y, w]], n = Math.max(3, Math.round(len / 3)), bend = (rnd() - 0.5) * 0.5;
      for (let i = 1; i <= n; i++) { a += bend / n; x += (Math.sin(a) * len) / n; y -= (Math.cos(a) * len) / n; pts.push([x, y, w * (1 - 0.42 * (i / n))]); }
      limbs.push(pts);
      if (left <= 0) { tips.push([x, y]); return; }
      const spread = 0.62 + 0.22 * rnd(), thin = w * 0.6;
      grow(x, y, a - spread, len * (0.62 + 0.12 * rnd()), thin, left - 1);
      grow(x, y, a + spread * (0.9 + 0.3 * rnd()), len * (0.6 + 0.12 * rnd()), thin, left - 1);
      if (left > 1) grow(x, y, a + (rnd() - 0.5) * 0.3, len * 0.62, thin * 0.9, left - 2);
    };
    grow(MID, FOOT - 1, age.lean ?? -0.02, age.tall * 0.62, age.thick, age.forks);
  }

  // the back of the crown first, then the wood, then the front of it
  const clumps = [];
  for (const [x, y] of tips) for (let k = 0; k < 2; k++) clumps.push({ x: x + (rnd() - 0.5) * age.clump * 1.1, y: y - rnd() * age.clump * 0.5, r: age.clump * (0.72 + 0.4 * rnd()), back: k === 0, keep: rnd() });
  const crown = clumps.filter((c) => c.keep < s.full + 0.05 || c.r > age.clump * 0.98);
  const mean = crown.reduce((a, c) => a + c.y, 0) / Math.max(1, crown.length), midX = crown.reduce((a, c) => a + c.x, 0) / Math.max(1, crown.length);
  const span = Math.max(8, ...crown.map((c) => Math.abs(c.x - midX)));
  const drawClump = (c, dim) => {
    const rx = c.r * 1.12, ry = c.r * 0.86, seed = Math.floor(c.x * 7 + c.y * 13);
    for (let y = Math.floor(c.y - ry - 2); y <= c.y + ry + 2; y++) for (let x = Math.floor(c.x - rx - 2); x <= c.x + rx + 2; x++) {
      const dx = (x + 0.5 - c.x) / rx, dy = (y + 0.5 - c.y) / ry, ang = Math.atan2(dy, dx);
      const edge = 0.93 + 0.12 * Math.abs(Math.sin(ang * (3.4 + (seed % 3) * 0.5) + seed)) - 0.05;      // scallops
      const d = Math.hypot(dx, dy);
      if (d > edge) continue;
      // light from the top left, on the clump and on the crown as a whole; leaves break it in little rows
      let v = -0.52 * dx - 0.8 * dy;
      v += 0.35 * (-(x - midX) / span * 0.5 - (y - mean) / span * 0.9);
      const row = Math.floor((y + (((x + seed) >> 2) & 1) * 1.5) / 3), leaf = ((x + row * 2 + seed) % 4 + 4) % 4;
      v += leaf === 0 ? -0.2 : leaf === 1 ? 0.14 : 0;
      v -= dim + (d > edge - 0.14 && dy > 0.1 ? 0.25 : 0);
      let tone = v > 0.92 ? 5 : v > 0.5 ? 4 : v > 0.08 ? 3 : v > -0.36 ? 2 : v > -0.85 ? 1 : 0;
      if (s.snow && dy < -0.28 && !c.back) tone = Math.max(tone, dy < -0.5 ? 5 : 4);
      put(x, y, s.leaf[tone]);
    }
  };
  crown.sort((a, b) => a.y - b.y);
  for (const c of crown) if (c.back) drawClump(c, 0.55);

  // the wood
  const wood = (pts) => {
    for (let i = 1; i < pts.length; i++) {
      const [x0, y0, w0] = pts[i - 1], [x1, y1, w1] = pts[i], n = Math.ceil(Math.hypot(x1 - x0, y1 - y0) * 2);
      for (let k = 0; k <= n; k++) {
        const t = k / n, x = x0 + (x1 - x0) * t, y = y0 + (y1 - y0) * t, half = Math.max(0.5, (w0 + (w1 - w0) * t) / 1);
        for (let b = -half; b <= half; b += 0.5) {
          const u = b / half, grain = Math.sin(y * 0.55 + b * 1.9 + 1.4 * Math.sin(y * 0.21)) > 0.72;
          put(x + b, y, s.bark[Math.max(0, (u < -0.55 ? 4 : u < 0 ? 3 : u < 0.6 ? 2 : 1) - (grain && half > 1.6 ? 1 : 0))]);
        }
      }
    }
  };
  for (const pts of [...limbs].reverse()) wood(pts);

  if (ageIndex > 0) {
    // roots that hold the ground
    const w = age.thick;
    for (const [d, len, up] of [[-1, 2.6, 0.9], [1, 2.9, 1], [-1, 1.5, 0.45], [1, 1.6, 0.5]]) for (let i = 0; i <= len * w; i++) {
      const t = i / (len * w), y = FOOT - (1 - t) * (1 - t) * w * 1.7 * up, half = Math.max(0.6, w * 0.42 * (1 - t));
      for (let k = -half; k <= half; k++) if (y + k < FOOT + 1) put(MID + d * (w * 0.5 + i), y + k, s.bark[k < -half * 0.3 ? (d < 0 ? 4 : 3) : k < half * 0.4 ? 2 : 1]);
    }
  }

  for (const c of crown) if (!c.back) drawClump(c, 0.06);

  // what hangs, lies or falls
  if (ageIndex > 0) {
    const seat = (n, f) => { for (let i = 0, tries = 0; i < n && tries < 400; tries++) { const c = crown[Math.floor(rnd() * crown.length)], x = Math.round(c.x + (rnd() - 0.5) * c.r * 1.5), y = Math.round(c.y + (rnd() - 0.3) * c.r); if (col[y] && col[y][x]) { f(x, y); i++; } } };
    if (s.fruit) seat(ageIndex * 3, (x, y) => { for (const [a, b, k] of [[0, 0, 1], [1, 0, 1], [0, 1, 1], [1, 1, 0], [-1, 0, 1], [-1, 1, 0], [0, -1, 2], [0, 2, 0]]) put(x + a, y + b, s.fruit[k]); });
    if (s.bloom) seat(ageIndex * 6, (x, y) => { for (const [a, b] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) put(x + a, y + b, s.bloom[0]); put(x, y, s.bloom[1]); });
    if (s.falls) for (let i = 0; i < ageIndex * 7; i++) { const x = MID + (rnd() - 0.5) * span * 2.4; put(x, FOOT, s.leaf[2 + Math.floor(rnd() * 3)]); put(x + 1, FOOT, s.leaf[2]); }
    if (s.snow) for (let x = MID - age.thick * 3 - 4; x <= MID + age.thick * 3 + 4; x++) { const h = 1.6 + Math.sin(x * 0.7); for (let k = 0; k < h; k++) put(x, FOOT - k, s.leaf[k + 1 >= h ? 5 : 4]); }
  }

  // the heart of the world, once there is a trunk to hold it
  if (ageIndex >= 2) {
    const r = ageIndex === 3 ? 4.2 : 2.8, cx = MID - 0.5, cy = FOOT - age.tall * 0.3;
    for (let y = -6; y <= 6; y++) for (let x = -5; x <= 5; x++) {
      const d = Math.abs(x) / (r * 0.72) + Math.abs(y) / r;
      if (d < 1.5 && d >= 1) put(cx + x, cy + y, s.bark[0]);
      else if (d < 1) put(cx + x, cy + y, HEART[d < 0.3 ? 3 : x + y < 0 ? 2 : 1]);
    }
  }

  // one art pixel of outline, within the cell
  const out = new P.Buf(N, N), rim = [s.leaf[0], s.bark[0]].map((c) => c.map((v) => Math.round(v * 0.62)));
  for (let y = 0; y < N; y++) for (let x = 0; x < N; x++) {
    if (col[y][x]) { out.pset(x, y, col[y][x]); continue; }
    for (const [a, b] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) if (col[y + b] && col[y + b][x + a]) { out.pset(x, y, s.bark.includes(col[y + b][x + a]) ? rim[1] : rim[0]); break; }
  }
  return out;
}

const big = new P.Buf(N * 4, N * 4);
for (let e = 0; e < 4; e++) for (let a = 0; a < 4; a++) big.sprite(tree(e, a), e * N, a * N);
const i = process.argv.indexOf("--out"), dir = i > 0 ? path.resolve(process.argv[i + 1]) : path.join(path.dirname(__dirname), "Content", "Projectiles", "Mage");
P.save(big.scaled(2), path.join(dir, "WorldTree.png"));
if (i > 0) { const sky = new P.Buf(N * 4, N * 4); sky.rect(0, 0, N * 4, N * 4, [92, 142, 206]); sky.sprite(big, 0, 0); P.save(sky.scaled(3), path.join(dir, "WorldTree_preview.png")); }
