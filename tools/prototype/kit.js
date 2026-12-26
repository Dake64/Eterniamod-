"use strict";
// tools/prototype/kit.js -- how Prototype-01's body is cut into pieces (D-079), for the drawings in
// this folder (warrior.js, mage.js, ranger.js, summoner.js, chained.js) and tools/gen_prototype.js.
//
// The body is not one still picture any more: it is a skeleton. Each piece is drawn once, pointing
// DOWN or standing up, in a 64x64 cell of art pixels, and Content/NPCs/Bosses/PrototypeRig.cs turns
// it round its joint every tick. The joints below are the same in every form and in that file
// (tests/PrototypeRigSourceSmokeTest.ps1 compares them): change them in both.
//
// THE SHEET of a form (Prototype01_<Form>Parts.png, and its _Glow): 4 columns x 4 rows of cells, and
// the same sixteen again to their right for phase 3. Row 4 is cloth, drawn lying along +x (its root
// at the left): the mantle takes two cells, the tabard and the scarf one each.
const F = require("../weapon-forge.js");
const K = F.K;
const { P } = K;

const CELL = 64;
// name: [column, row, joint x, joint y, cells wide]. The joint is where the piece hangs from.
const PARTS = {
  head: [0, 0, 30, 56], torso: [1, 0, 34, 26], pelvis: [2, 0, 32, 14], shoulder: [3, 0, 32, 34],
  upper: [0, 1, 32, 10], fist: [1, 1, 32, 10], claw: [2, 1, 32, 10], thigh: [3, 1, 32, 12],
  shin: [0, 2, 32, 12], back: [1, 2, 32, 46], far: [2, 2, 32, 34], flame: [3, 2, 8, 30],
  mantle: [0, 3, 2, 32, 2], tabard: [2, 3, 2, 32], scarf: [3, 3, 2, 32],
};
// The skeleton, in art pixels from the soul (the star in the chest), facing right.
const BONES = {
  waist: [-3, 28], neck: [3, -13], front: [20, -5], rear: [-16, -6],   // on the torso
  hipFront: [5, 8], hipRear: [-6, 7],                                   // on the pelvis, from the waist
  upper: 21, fore: 21, thigh: 31, shin: 35,                             // lengths
};

// ---- materials ------------------------------------------------------------------------------
// The owner's palette (D-056: #171321 #302442 #665477 #A99AB8 #9B43EF #D77BFF #4D174F #E8D9F4) as
// ramps: the bone's shadows lean to blue, its lights to warm white.
const BASE = {
  ...F.ramp("b", ["3A2E50", "655578", "9484A6", "BFB0CA", "E8DAEA", "FFF8F0"]),   // bone
  ...F.ramp("a", ["15111F", "231B34", "34284A", "4A3A66", "6A5688", "9482B0"]),   // the black armour
  ...F.ramp("c", ["231B33", "42355A", "685B82", "9286AA", "C2B8D2", "F0EAF6"]),   // chain and worn metal
  v1: "4D174F", v2: "7527B8", v3: "9B43EF", v4: "D77BFF", v5: "F2D0FF", v6: "FFFFFF", v: "7527B8", // its fire
};
const GLOW = ["v2", "v3", "v4", "v5", "v6", "s3", "s4", "s5", "s6"];
const DARK = "120E1A";

// ---- helpers on a forge canvas -----------------------------------------------------------------
// (scale, at: the design's numbers drawn smaller or larger round that point; rims and lines stay 1 pixel)
function canvas(pal, w = CELL, h = CELL, scale = 1, at = [32, 32]) {
  const s = F.flat(w, h, pal);
  if (scale !== 1) {
    const q = ([u, v]) => [at[0] + (u - at[0]) * scale, at[1] + (v - at[1]) * scale], r = (n) => (Array.isArray(n) ? n.map(([t, m]) => [t * scale, m * scale]) : n * scale);
    const { plate, tube, oval, stroke, dot, lay } = s;
    s.plate = (pts, k, o) => plate(pts.map(q), k, o); s.tube = (pts, n, k, o) => tube(pts.map(q), r(n), k, o);
    s.oval = (u, v, a, b, k, o) => oval(...q([u, v]), a * scale, b * scale, k, o); s.ball = (u, v, n, k, o) => s.oval(u, v, n, n, k, o);
    s.stroke = (pts, k, o) => stroke(pts.map(q), k, o); s.dot = (u, v, k, o) => dot(...q([u, v]), k, o);
    s.layAt = (fn, o) => lay((u, v, x, y) => fn(at[0] + (u - at[0]) / scale, at[1] + (v - at[1]) / scale, x, y), o);
  } else s.layAt = s.lay;
  s.scale = scale;
  // a horn or a spine: thick at the root, a point at the tip
  s.horn = (pts, r, k, o) => { const long = F.curve(pts).long; return s.tube(pts, [[0, r], [long * 0.55, r * 0.7], [long, 0.35]], k, o); };
  // a wedge of bone from a base to its point
  s.spike = ([bu, bv], [tu, tv], w0, k, face = 4) => {
    const l = Math.hypot(tu - bu, tv - bv) || 1, nx = (-(tv - bv) / l) * w0, ny = ((tu - bu) / l) * w0;
    return s.plate([[bu + nx, bv + ny], [tu, tv], [bu - nx, bv - ny]], k, { face, bevel: 0.9 });
  };
  // a crack with its fire inside: the line lit, dark beside it
  s.crack = (pts, hot = "v3", cold = "a1") => { s.stroke(pts.map(([u, v]) => [u + 1 / scale, v]), cold); return s.stroke(pts, hot); };
  // a chain lying along points: links face-on and edge-on in turn
  s.chain = (pts, k = "c", step = 3.4 / scale) => {
    const c = F.curve(pts);
    for (let t = 0, i = 0; t <= c.long; t += step, i++) {
      let j = 1; while (j < c.at.length - 1 && c.at[j] < t) j++;
      const [u, v] = c.p[j];
      const z = 1 / scale;
      if (i % 2) s.oval(u, v, 1.1 * z, 1.1 * z, k, { top: 5 }); else { s.oval(u, v, 2.3 * z, 1.9 * z, k, { top: 5 }); s.dot(u, v, "a1"); }
    }
    return s;
  };
  // the four-pointed star of its soul
  s.star = (u, v, long, wide, o = {}) => {
    const z = 1 / scale;
    for (let i = -long; i <= long; i++) s.dot(u, v + i * z, Math.abs(i) < long * 0.4 ? "v6" : Math.abs(i) < long * 0.75 ? "v5" : "v4", { free: true, ...o });
    for (let i = -wide; i <= wide; i++) s.dot(u + i * z, v, Math.abs(i) < wide * 0.5 ? "v6" : Math.abs(i) < wide ? "v5" : "v4", { free: true, ...o });
    for (const [x, y] of [[1, 1], [-1, 1], [1, -1], [-1, -1]]) s.dot(u + x * z, v + y * z, "v4", { free: true });
    return s;
  };
  return s;
}
// Cloth lying along +x from its root: long, its half widths along it, torn at the end into tongues.
//   tears: [[where across (-1..1), how deep], ...]; folds: how many. mat: a ramp letter.
function cloth(s, { long, wide, mat, folds = 4, tears = [], v0 = 32, u0 = 2, trim = "", holes = [], seed = 1 }) {
  const r = P.rng ? P.rng(seed) : Math.random;
  const jag = Array.from({ length: 200 }, () => r());
  const tearAt = (w) => tears.reduce((m, [c, deep, half = 0.16]) => Math.max(m, deep * Math.max(0, 1 - Math.abs(w - c) / half)), 0);
  s.lay((u, v) => {
    const t = u - u0; if (t < 0) return "";
    const half = F.along(wide, t), w = (v - v0) / Math.max(1, half);
    if (Math.abs(w) > 1) return "";
    const row = Math.floor(v), end = long - tearAt(w) - 3.2 * jag[(row * 7) % 200] - 2.5 * Math.abs(w);
    if (t > end) return "";
    for (const [hu, hv, hr] of holes) if (Math.hypot((u - hu) / 1.8, v - hv) < hr) return "";
    // folds: a wave across the cloth that fans out along it, lit on the side toward the light
    const phase = w * folds * Math.PI + Math.sin(t * 0.045 + folds) * 0.7, f = Math.sin(phase), g = Math.cos(phase);
    let k = 3 + (f > 0.55 ? 1 : f < -0.45 ? -1 : 0) + (g > 0.8 && f > 0 ? 1 : 0);
    if (t < 7) k -= 1; if (t > end - 5) k -= 1;
    if (trim && (end - t < 1.6)) return trim;
    if (Math.abs(w) > 0.9) k = Math.max(1, k - 1);
    return mat + F.clamp(k, 1, 5);
  }, { ink: 0 });
  return s;
}

// Its violet fire, the same in every form: four beats across, tall flames in the upper half of the cell
// (their foot at y = 30) and small ones in the lower (y = 62). Each flame is a tongue that leans, thins
// and lets a spark go.
function flames(pal, p3) {
  const s = canvas(pal);
  for (const [foot, tall, fat] of [[30, p3 ? 25 : 20, 4.6], [62, 13, 3.2]]) for (let f = 0; f < 4; f++) {
    const x = 8 + f * 16, lean = [-1.6, 0.8, 1.8, -0.6][f], h = tall * [0.86, 1, 0.9, 0.78][f];
    const tongue = (w, high, k, dx = 0) => s.plate([[x - w, foot - 1.5], [x - w * 0.9, foot - high * 0.35], [x + dx + lean * 0.6 - w * 0.35, foot - high * 0.7], [x + dx + lean * 1.6, foot - high], [x + dx + lean + w * 0.4, foot - high * 0.62], [x + w, foot - high * 0.3], [x + w * 0.8, foot - 1.5], [x, foot]], "v", { face: k, bevel: 0 });
    tongue(fat, h, 2); s.g.k = s.g.k; tongue(fat * 0.68, h * 0.72, 3); tongue(fat * 0.4, h * 0.44, 4);
    s.dot(x, foot - 2, "v5"); s.dot(x + lean * -1.4, foot - h * (1.02 + 0.06 * f) - 1, "v3", { free: true });
    if (foot === 30) { s.dot(x + lean * 2.2, foot - h * 0.72, "v4", { free: true }); s.dot(x + lean * 2.2, foot - h * 0.72 - 1, "v3", { free: true }); }
  }
  return s.g;
}

module.exports = { flames, F, K, P, CELL, PARTS, BONES, BASE, GLOW, DARK, canvas, cloth };
