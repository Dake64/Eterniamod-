"use strict";
// THE HYDRA: the jungle's swamp, after Plantera. Three cobras on one drowned hill, their hoods open: what grows on its back feeds on what it kills.
const { Canvas, ramp, hash, tiger } = require("./kit.js");
const HIDE = ramp(["#03060a", "#08181c", "#0e302e", "#1c5444", "#44865a", "#a0c878"], 9), BELLY = ramp(["#241c10", "#5c4c22", "#a08c3c", "#e4d880"], 8), HOOD = ramp(["#1c0420", "#4c0c44", "#981c64", "#ec3c78", "#ffa0a0"], 9), MOSS = ramp(["#08160a", "#1c3c10", "#447018", "#8cb828"], 7);
const VENOM = ramp(["#1c6008", "#58c010", "#b8ff30", "#f8ffc0", "#ffffff"], 7), FANG = ramp(["#4a4038", "#b8ac90", "#fffbe8"], 5), CAP = ramp(["#08104a", "#1c3cb0", "#38a0f8", "#b0f4ff"], 7), MAW = ramp(["#2a0418", "#8a1040", "#f04c70"], 5);

let shut = false, heads = 0;
function neck(c, pts, s, gape) {
  const e = pts[pts.length - 1], h = pts[pts.length - 2], bands = (t, v, lum, q) => { const d = tiger(q.u, v, 9, 3.2, 0.5, 3); return d > 1 ? { ramp: HOOD, v: lum * 0.85 } : d > 0 ? { ramp: HIDE, v: 0.03 } : null; };
  c.mark("mouth" + heads++, e[0] - 26 * s, e[1] + 10 * s);
  const hx = e[0] + 9 * s, hy = e[1] + 3 * s, on = (a, b) => [hx + a * s, hy + b * s];
  const col = c.tube(pts, { ramp: HIDE, belly: BELLY, bellyAt: 0.32, side: -1, scales: 3, plates: 4, paint: bands });
  c.scutes(col, { from: 0.06, to: 0.8, n: 8, len: () => 10 * s, w: () => 3.4 * s, lean: -0.9, side: 1, ramp: HIDE, tip: HOOD, tipAt: 0.45, seed: 7 });
  // the hood: a sail of ribs with an eye painted on it
  const rim = [[2, -18], [12, -27], [23, -24], [31, -13], [33, 1], [29, 15], [19, 25], [9, 24], [3, 14]], cut = []; rim.forEach((q, i) => { cut.push(on(...q)); if (i < rim.length - 1) { const n = rim[i + 1]; cut.push(on((q[0] + n[0]) / 2 * 0.9 + 1, (q[1] + n[1]) / 2 * 0.9)); } });
  c.shape(cut, { ramp: HOOD, shade: (x, y) => { const a = (x - hx) / s - 4, b = (y - hy) / s, d = Math.hypot(a, b), w = Math.atan2(b, a), rib = Math.abs(((w * 4.2 + 20) % 1) - 0.5); return d > 24 ? { v: 0.2 + (31 - d) * 0.02, ramp: HIDE } : 0.22 + d * 0.024 + (rib < 0.12 ? -0.22 : 0.06) - b * 0.006; } });
  for (const b of [-11, 10]) { c.shape([on(12, b), on(17, b - 5), on(23, b), on(17, b + 5)], { ramp: VENOM, smooth: true, glow: true, shade: (x, y) => 0.95 - Math.hypot(x - hx - 17 * s, y - hy - b * s) * 0.12 }); c.line(...on(17, b - 3), ...on(17, b + 3), "#08181c"); c.line(...on(17.6, b - 2), ...on(17.6, b + 2), "#08181c"); }
  c.jaws(e[0], e[1], s * 0.82, { ramp: HIDE, belly: BELLY, maw: MAW, brow: HOOD, gape, snout: 0.86, eye: shut ? ["#0e302e", "#08181c", "#08181c"] : ["#ffffff", "#b8ff30", "#58c010"], tooth: 4, fangs: [1, 3] });
  const H = (p, o) => c.tube(p.map(([a, b, r]) => [e[0] + a * s, e[1] + b * s, r * s]), { ramp: FANG, gain: 1.15, ...o }); H([[2, -12, 3], [12, -18, 2.2], [20, -16, 0.5]]); H([[-6, -14, 2.4], [0, -23, 1.7], [8, -25, 0.4]]);
}
const REST = { l0: 0, l1: 0, l2: 0, l3: 0, fold: 1, n0: 0, n1: 0, n2: 0, x0: 0, x1: 0, x2: 0, j0: 0.5, j1: 1, j2: 1, tail: 0, breath: 1, eye: 1, y: 0 };
function draw(q) {
  const p = { ...REST, ...q }; shut = !p.eye; heads = 0;
  const c = new Canvas(214, 148), G = 140;
  const leg = (x, y, r) => { const s = c.tube([[x + 6, y, r], [x + 6, (y + G) / 2, r * 0.8], [x, G - 8, r * 0.7]], { ramp: HIDE, scales: 4, gain: 0.86, paint: (t, v, lum, q) => (tiger(q.u, v, 9, 3.6, 0.9, 8) > 0 ? { ramp: HIDE, v: lum * 0.5 } : null) }); c.shape([[x - r - 4, G], [x - r - 2, G - 7], [x - r + 5, G - 12], [x + r - 3, G - 12], [x + r + 1, G - 5], [x + r + 1, G]], { ramp: HIDE }); for (let i = 0; i < 4; i++) { const a = x - r - 3 + i * r * 0.5; c.tube([[a + 3, G - 6, 2.8], [a - 1, G - 5, 2.3], [a - 5, G + 1, 0.5]], { ramp: FANG, gain: 1.1 }); } return s; };
  const step = (r, x, y, q) => c.move({ at: [x + 6, y], r, dy: p.fold < 1 ? (1 - p.fold) * 34 : 36 - (-6 * Math.sin((r * Math.PI) / 180) + 36 * Math.cos((r * Math.PI) / 180)), sy: p.fold }, () => leg(x, y, q));
  c.dim = 0.5; step(p.l1, 98, 104, 12); step(p.l3, 160, 104, 11); c.dim = 0.74;
  c.move({ at: [108, 88], r: p.n0, dx: p.x0, dy: p.y }, () => {
  neck(c, [[104, 84, 13], [112, 62, 10.5], [104, 44, 9], [92, 32, 8.4]], 0.92, p.j0); c.dim = 1;
  });
  c.move({ at: [158, 98], r: p.tail, dy: p.y }, () => {
  const tail = c.tube([[158, 98, 16], [176, 104, 11], [190, 116, 7], [198, 132, 2.4]], { ramp: HIDE, belly: BELLY, bellyAt: 0.5, scales: 4, plates: 5 });
  c.scutes(tail, { from: 0.05, to: 0.95, n: 9, len: (t) => 14 - t * 6, w: (t) => 4.6 - t * 1.6, lean: 0.8, ramp: HIDE, tip: HOOD, tipAt: 0.45, seed: 2 });
  });
  c.move({ at: [120, 90], sy: p.breath, dy: p.y }, () => {
  const back = c.tube([[166, 98, 17], [146, 90, 24], [120, 88, 27], [96, 92, 24], [80, 98, 18]], { ramp: HIDE, belly: BELLY, bellyAt: 0.5, side: -1, scales: 4, plates: 5, paint: (t, v, lum, q) => (v < 0.4 && Math.sin(q.u * 0.33 + v * 5) + Math.sin(q.u * 0.13 - v * 7) > 1.15 ? { ramp: MOSS, v: lum } : null) });
  // the drowned hill
  c.coat(back, { from: 0.04, to: 0.8, rows: [-0.42, -0.62, -0.82, -0.96], side: -1, step: 5, L: 15, w: 3.4, lean: -0.15, hang: 1, ramp: MOSS, lum: (t, v) => 0.5 - v * 0.28, soft: 0.6 });
  const mush = (x, y, r, l) => { c.tube([[x + 1, y + l, 2], [x, y, 1.7]], { ramp: FANG }); c.shape([[x - r, y + 1], [x - r * 0.8, y - r * 0.7], [x, y - r * 1.1], [x + r * 0.8, y - r * 0.7], [x + r, y + 1], [x, y + 2.4]], { ramp: CAP, glow: true, shade: (px, py) => 0.86 - (py - y + r) * 0.05 - (px - x) * 0.03 + (hash(px | 0, py | 0, 3) > 0.86 ? 0.3 : 0) }); };
  mush(150, 60, 7, 12); mush(162, 70, 5, 10); mush(141, 58, 5, 10); mush(170, 80, 4, 6);
  for (let i = 0; i < 7; i++) { const a = (i * 2 * Math.PI) / 7 + 0.3, k = 11; c.shape([[128, 58], [128 + Math.cos(a - 0.36) * k * 0.7, 56 + Math.sin(a - 0.36) * k * 0.6], [128 + Math.cos(a) * k, 56 + Math.sin(a) * k * 0.85], [128 + Math.cos(a + 0.36) * k * 0.7, 56 + Math.sin(a + 0.36) * k * 0.6]], { ramp: HOOD, shade: (x, y) => 0.45 + Math.hypot(x - 128, y - 56) * 0.045 }); } c.shape([[124, 56], [128, 53], [132, 56], [128, 59]], { ramp: VENOM, smooth: true, glow: true });
  });
  step(p.l2, 140, 102, 15); step(p.l0, 82, 106, 15);
  c.move({ at: [96, 90], r: p.n1, dx: p.x1, dy: p.y }, () => {
  neck(c, [[92, 86, 15], [76, 74, 12], [70, 58, 10], [56, 48, 9.4]], 1, p.j1);
  });
  c.move({ at: [96, 104], r: p.n2, dx: p.x2, dy: p.y }, () => {
  neck(c, [[92, 104, 15], [74, 106, 12], [62, 104, 10.4], [46, 100, 9.4]], 1.04, p.j2);
  });
  c.ink();
  if (p.eye) for (const [a, b] of [[14, 72], [14, 73], [15, 78], [22, 60], [4, 126], [4, 127], [5, 132], [12, 134], [130, 40], [144, 44], [156, 48]]) c.spark(a, b, "#b8ff30");
  return c;
}
// six steps, the three heads drawn back, the three heads thrown forward (two), and the fallen beast
const walk = (k) => { const a = (k / 6) * Math.PI * 2, s = Math.sin(a), u = Math.cos(a); return { l0: 9 * s, l1: -9 * s, l2: -8 * s, l3: 8 * s, n0: 4 * Math.sin(a + 2), n1: 4 * Math.sin(a), n2: 3 * Math.sin(a - 1.6), j0: 0.4, j1: 0.55 + 0.25 * u, j2: 0.55 - 0.25 * u, tail: 4 * Math.sin(a + 0.8), breath: 1 + 0.02 * u, y: 1.5 * Math.cos(a * 2) - 1 }; };
const frames = [0, 1, 2, 3, 4, 5].map(walk).concat([
  { l0: 5, l2: 4, n0: 14, n1: 17, n2: 9, x0: 4, x1: 6, x2: 9, j0: 0.35, j1: 0.35, j2: 0.35, tail: -8, y: 2 },
  { l0: -5, l2: -5, n0: -12, n1: -9, n2: -4, x0: -6, x1: -7, x2: -10, j0: 1.1, j1: 1.15, j2: 1.15, tail: 8, y: 0 }, { l0: -4, l2: -4, n0: -8, n1: -6, n2: -3, x0: -4, x1: -4, x2: -6, j0: 1, j1: 1, j2: 1, tail: 5, y: 0 },
  { fold: 0.42, l0: 14, l1: 10, l2: -10, l3: -8, n0: -22, n1: -26, n2: 9, x0: 6, x1: 0, x2: 8, j0: 0.35, j1: 0.35, j2: 0.35, tail: -6, breath: 0.96, y: 22, eye: 0 }]);
module.exports = { name: "HYDRA", draw, frames, flies: false, body: [36, 50, 176, 141], marks: ["mouth2", "mouth1", "mouth0"] };
