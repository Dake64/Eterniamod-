"use strict";
// THE THORNMANE RAPTOR: the forest, before the Wall. Bark for skin and a frill of leaves that opens when it is about to jump. It never comes alone.
const { Canvas, ramp, hash, tiger } = require("./kit.js");
const BARK = ramp(["#070508", "#17100f", "#2f2018", "#543a24", "#8a6a3c", "#c8a868"], 9), BELLY = ramp(["#2c2418", "#6c5c34", "#b4a868", "#ece8b0"], 7), LEAF = ramp(["#06200c", "#0f4a14", "#2c8c1c", "#80d42c", "#e4ff80"], 9), ROSE = ramp(["#4c0818", "#a8143c", "#ff3c68", "#ffb0b0"], 7);
const THORN = ramp(["#2a1c18", "#7c5c40", "#e0c890", "#fffbe0"], 6), MAW = ramp(["#240410", "#8a1024", "#f05060"], 5);

function draw() {
  const c = new Canvas(140, 94), G = 88;
  const skin = (seed) => (t, v, lum, q) => (tiger(q.u, v, 8, 2.8, 0.5, seed) > 0 ? { ramp: BARK, v: 0.05 } : null);
  const L = { ramp: BARK, claw: THORN, toe: 8, paint: skin(5) };
  c.dim = 0.5; c.leg([92, 50], [90, 64], [104, 72], [98, G], [9, 5, 3], L); c.tube([[58, 54, 3], [52, 62, 2.2], [46, 61, 1.6]], { ramp: BARK }); c.dim = 1;
  const tail = c.tube([[90, 46, 10], [104, 48, 7], [118, 44, 4.8], [130, 34, 2.8], [136, 24, 1.4]], { ramp: BARK, belly: BELLY, bellyAt: 0.5, scales: 3, plates: 4, paint: skin(2) });
  c.scutes(tail, { from: 0.05, to: 0.98, n: 9, len: (t) => 9 + t * 5, w: () => 2.8, lean: 1.1, ramp: LEAF, tip: ROSE, tipAt: 0.72, seed: 4 });
  const body = c.tube([[96, 46, 9.6], [84, 44, 13], [70, 44, 13.5], [58, 42, 11], [48, 38, 8.4], [40, 36, 7.4]], { ramp: BARK, belly: BELLY, bellyAt: 0.44, side: -1, scales: 3, plates: 4, paint: skin(8) });
  c.scutes(body, { from: 0.0, to: 0.55, n: 7, len: () => 11, w: () => 3.4, lean: -1, side: 1, ramp: LEAF, tip: ROSE, tipAt: 0.72, seed: 7 });
  c.leg([84, 50], [72, 64], [87, 74], [78, G + 1], [11.4, 6, 3.4], { ...L, toe: 9, over: (s) => c.scutes(s, { from: 0.05, to: 0.75, n: 4, len: () => 8, w: () => 3.4, lean: 0.8, side: 1, sink: 0.4, ramp: LEAF, seed: 12 }) });
  // the killing claw, raised
  c.tube([[73, G - 6, 2.4], [67, G - 11, 2.4], [62, G - 9, 1.5], [60, G - 4, 0.5]], { ramp: THORN, gain: 1.2 });
  c.tube([[60, 52, 4], [53, 61, 3], [45, 62, 2.2]], { ramp: BARK, paint: skin(3) }); for (const [a, b] of [[37, 58], [35, 64], [39, 69]]) c.tube([[46, 62, 1.6], [(46 + a) / 2, (62 + b) / 2 - 1, 1.2], [a, b, 0.4]], { ramp: THORN, gain: 1.2 });
  // the frill, open: leaves in two rings, thorns between them
  const cx = 46, cy = 34, ring = (n, L0, w, tip, k, r) => { for (let i = 0; i < n; i++) { const a = ((118 - (196 * i) / (n - 1)) * Math.PI) / 180, l = L0 * (0.84 + 0.3 * hash(i, k)), dx = Math.cos(a), dy = -Math.sin(a), on = (h, s) => [cx + dx * l * h - dy * w * s, cy + dy * l * h + dx * w * s];
    c.shape([on(0.1, -0.5), on(0.42, -1), on(0.7, -0.9), on(1, 0), on(0.7, 0.9), on(0.42, 1), on(0.1, 0.5)], { ramp: r, shade: (x, y) => { const h = ((x - cx) * dx + (y - cy) * dy) / l, s = ((x - cx) * -dy + (y - cy) * dx) / w; if (h > 0.78 && tip) return { v: 0.4 + (h - 0.7) * 1.6, ramp: tip }; return Math.abs(s) < 0.18 ? 0.95 : 0.2 + h * 0.5 + (s < 0 ? 0.16 : -0.06) - (Math.abs(((h * 6 + Math.abs(s) * 1.5) % 1) - 0.5) < 0.12 ? 0.14 : 0); } }); } };
  ring(9, 30, 5.8, ROSE, 1, LEAF); ring(8, 23, 5, null, 2, LEAF);
  c.jaws(37, 37, 0.62, { ramp: BARK, belly: BELLY, maw: MAW, brow: LEAF, eye: ["#fffbd0", "#ffd830", "#e08010"], tooth: 4.4, snout: 1.06 });
  c.horn([38, 27], [48, 17], 4, { ramp: THORN, bend: -2, gain: 1.2 }); c.horn([18, 32], [15, 25], 2.6, { ramp: THORN, gain: 1.2 });
  c.ink(); return c;
}
module.exports = { name: "THORNMANE RAPTOR", draw };
