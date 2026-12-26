"use strict";
// THE STAR DRAGON: space, after the Moon Lord. The night with a skeleton of white gold: a galaxy in its wings, a constellation for antlers, a comet for a tail.
const { Canvas, ramp, hash, hex, mix } = require("./kit.js");
const HIDE = ramp(["#02030e", "#080c24", "#101a48", "#20347c", "#4466bc", "#90b8f4"], 9), BELLY = ramp(["#1c1838", "#4a4484", "#9890d0", "#ece8ff"], 8), GALAXY = ramp(["#06041c", "#160a40", "#3a1478", "#8424a8", "#e84cb0", "#ffb0d0"], 10), STAR = ramp(["#2060e0", "#50c8ff", "#c8ffff", "#ffffff"], 6);
const GOLD = ramp(["#3a2410", "#94601c", "#e8b848", "#fff0a8", "#ffffff"], 8), MANE = ramp(["#1c2cb0", "#3078f8", "#70e0ff", "#e0ffff", "#ffffff"], 8), MAW = ramp(["#10083c", "#3020a0", "#50a0ff"], 5);

const REST = { wing: 1, wingR: 0, arm: 0, hind: 0, fold: 1, tail: 0, head: 0, jaw: 1, eye: 1, body: 0, y: 0 };
function draw(q) {
  const p = { ...REST, ...q };
  const c = new Canvas(222, 144), G = 134;
  const sky = (k) => (x, y, d, near) => { const h = hash(x | 0, y | 0, k); if (h > 0.985) return { v: 1, ramp: STAR, glow: true }; if (h > 0.965) return { v: 0.4, ramp: STAR }; const n = Math.sin(x * 0.11 + y * 0.07 + k) + Math.sin(x * 0.05 - y * 0.13 + k * 2) * 0.8 + (hash((x / 3) | 0, (y / 3) | 0, k) - 0.5) * 0.5; return Math.max(0.02, 0.26 + n * 0.2 + d * 0.26 - (near < 1.4 ? 0.2 : 0)); };
  const stars = (seed) => (t, v, lum, q) => (v < 0.1 && hash(Math.floor(q.u), Math.floor(v * 9), seed) > 0.97 ? { ramp: STAR, v: 0.9, glow: true } : null);
  const L = { ramp: HIDE, claw: GOLD, toe: 11, paint: stars(4) };
  c.move({ at: [118, 76], r: p.body, dy: p.y }, () => {
  c.dim = 0.55;
  c.move({ at: [88, 66], r: p.wingR * 0.85, sy: p.wing }, () => {
  c.wing({ shoulder: [88, 66], elbow: [84, 42], wrist: [62, 22], tips: [[78, 3], [104, 8], [120, 24], [122, 44]], root: [110, 68], sag: 0.22, ramp: GALAXY, bone: HIDE, arm: 4, finger: 1.6, paint: sky(3), claw: GOLD });
  });
  c.move({ at: [150, 82], r: p.hind - 5, sy: p.fold }, () => { c.leg([150, 82], [144, 100], [162, 112], [152, G], [12, 6.8, 4.2], L); }); c.move({ at: [84, 84], r: p.arm - 6, sy: p.fold }, () => { c.leg([84, 84], [92, 100], [80, 112], [76, G], [10, 6.4, 4], L); }); c.dim = 1;
  // the comet
  c.move({ at: [152, 82], r: p.tail }, () => {
  const T = [184, 50];
  for (const [a, b, w, k] of [[219, 24, 8, 0], [212, 6, 9, 1], [198, 0, 8, 0], [184, 8, 6, 1]]) { const l = Math.hypot(a - T[0], b - T[1]), dx = (a - T[0]) / l, dy = (b - T[1]) / l, on = (h, s) => [T[0] + dx * l * h - dy * w * s, T[1] + dy * l * h + dx * w * s - Math.sin(h * 3) * 3];
    c.shape([on(0, -0.6), on(0.3, -1), on(0.62, -0.72), on(1, 0), on(0.7, 0.5), on(0.34, 0.9), on(0, 0.7)], { ramp: MANE, glow: true, shade: (x, y) => { const h = ((x - T[0]) * dx + (y - T[1]) * dy) / l, s = ((x - T[0]) * -dy + (y - T[1]) * dx) / w; return hash(x | 0, y | 0, 5) > 0.97 ? 1 : 1.02 - h * 0.86 - Math.abs(s) * 0.12 + 0.12 * Math.sin(h * 14 + s * 3 + k * 2); } }); }
  const tail = c.tube([[152, 82, 13], [170, 88, 9.6], [186, 82, 7], [190, 66, 5], [184, 52, 4]], { ramp: HIDE, belly: BELLY, bellyAt: 0.5, scales: 3, plates: 4, paint: stars(6) });
  c.scutes(tail, { from: 0.02, to: 0.95, n: 10, len: (t) => 14 - t * 4, w: (t) => 4.6 - t * 1.4, lean: 0.9, ramp: HIDE, tip: GOLD, tipAt: 0.5, seed: 4 });
  c.shape([[176, 52], [184, 42], [194, 50], [186, 60]], { ramp: STAR, smooth: true, glow: true, shade: (x, y) => 1.05 - Math.hypot(x - 184, y - 50) * 0.06 });
  });
  // body and neck, coiled to strike
  const nk = (x, y, r, k) => { const a = (p.head * k * Math.PI) / 180, X = x - 96, Y = y - 76; return [96 + X * Math.cos(a) - Y * Math.sin(a), 76 + X * Math.sin(a) + Y * Math.cos(a), r]; };
  const body = c.tube([[156, 80, 14], [138, 76, 18], [116, 76, 19], [96, 76, 19], nk(82, 66, 15, 0.4), nk(74, 52, 11.6, 0.8), nk(62, 44, 10, 1), nk(50, 48, 9, 1)], { ramp: HIDE, belly: BELLY, bellyAt: 0.44, side: -1, scales: 3, plates: 4, paint: stars(5) });
  c.scutes(body, { from: 0.0, to: 0.46, n: 8, len: (t) => 14 + t * 8, w: () => 5.6, lean: -0.8, side: 1, ramp: GOLD, seed: 9, grain: true });
  for (const [r, n, l] of [[MANE, 11, 25], [STAR, 10, 14]]) c.scutes(body, { from: 0.5, to: 0.97, n, len: () => l, w: () => 4, lean: -1, side: 1, ramp: r, seed: n, sink: 0.4 });
  c.move({ at: [144, 84], r: p.hind, sy: p.fold }, () => {
  c.leg([144, 84], [126, 101], [146, 113], [134, G + 1], [16, 8.4, 5], { ...L, over: (s) => c.scutes(s, { from: 0.02, to: 0.8, n: 6, len: () => 10, w: () => 4.8, lean: 0.8, side: 1, sink: 0.3, ramp: HIDE, tip: GOLD, tipAt: 0.55, seed: 21 }) });
  });
  c.move({ at: [90, 84], r: p.arm, sy: p.fold }, () => {
  c.leg([90, 84], [98, 102], [80, 113], [70, G + 1], [14, 8, 4.8], { ...L, over: (s) => c.scutes(s, { from: 0.0, to: 0.75, n: 5, len: () => 9, w: () => 4.6, lean: 0.8, side: 1, sink: 0.3, ramp: HIDE, tip: GOLD, tipAt: 0.55, seed: 31 }) });
  });
  // the wing, and in it a constellation
  c.move({ at: [100, 62], r: p.wingR, sy: p.wing }, () => {
  c.wing({ shoulder: [100, 62], elbow: [122, 40], wrist: [104, 12], tips: [[146, 4], [174, 16], [180, 40], [166, 60], [148, 70]], root: [128, 72], sag: 0.18, ramp: GALAXY, bone: HIDE, arm: 5.4, finger: 1.9, boneScales: 3, paint: sky(7) });
  c.horn([105, 13], [92, 5], 5, { ramp: GOLD, bend: -2 }); c.horn([123, 41], [134, 32], 5, { ramp: GOLD, bend: 2 });
  const K = [[124, 20], [138, 14], [150, 26], [144, 42], [156, 50]]; for (let i = 0; i < K.length - 1; i++) { const [a, b] = K[i], [d, e] = K[i + 1], n = Math.max(Math.abs(d - a), Math.abs(e - b)); for (let k = 0; k <= n; k += 2) c.dot(a + ((d - a) * k) / n, b + ((e - b) * k) / n, "#90b8f4", true); } for (const [a, b] of K) { for (const [d, e, q] of [[0, 0, "#ffffff"], [1, 0, "#c8ffff"], [-1, 0, "#c8ffff"], [0, 1, "#c8ffff"], [0, -1, "#c8ffff"], [2, 0, "#50c8ff"], [-2, 0, "#50c8ff"], [0, 2, "#50c8ff"], [0, -2, "#50c8ff"]]) c.dot(a + d, b + e, q, true); }
  });
  c.move({ at: [96, 76], r: p.head }, () => {
  head(c, 50, 50, p);
  });
  });
  c.ink();
  for (const [a, b, k] of [[4, 22, 1], [10, 88, 0], [24, 100, 1], [200, 100, 0], [196, 36, 1], [30, 8, 0], [150, 0, 0], [6, 60, 0]]) { c.spark(a, b, "#ffffff"); if (k) for (const [d, e] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) c.spark(a + d, b + e, "#50c8ff"); }
  return c;
}
function head(c, x, y, p) {
  const s = 0.96, H = (p, o) => c.tube(p.map(([a, b, r]) => [x + a * s, y + b * s, r]), { ramp: GOLD, gain: 1.12, ...o }), Q = (p, o) => c.shape(p.map(([a, b]) => [x + a * s, y + b * s]), o);
  const antler = (p, twigs) => { H(p, { rings: 6 }); for (const [a, b, d, e] of twigs) { H([[a, b, 2], [(a + d) / 2 + 1, (b + e) / 2, 1.5], [d, e, 0.5]]); for (const [i, j, q] of [[0, 0, "#ffffff"], [1, 0, "#70e0ff"], [-1, 0, "#70e0ff"], [0, 1, "#70e0ff"], [0, -1, "#70e0ff"]]) c.dot(x + d * s + i, y + e * s + j, q, true); } };
  antler([[4, -11, 3.6], [18, -20, 3], [26, -32, 2.2], [38, -40, 0.6]], [[14, -18, 30, -20], [22, -26, 18, -42], [30, -35, 42, -31]]);
  const J = c.jaws(x, y, s, { ramp: HIDE, belly: BELLY, maw: MAW, brow: GOLD, fire: MANE, gape: p.jaw, eye: p.eye ? ["#ffffff", "#c8ffff", "#50c8ff"] : ["#101a48", "#080c24", "#080c24"], tooth: 4, nostril: "#70e0ff" });
  c.mark("mouth", x - 28 * s, y + 12 * s);
  // the mask of white gold over the snout, the beard and the whiskers of light
  Q([[-43, 0], [-41, -7], [-35, -11], [-26, -11], [-16, -14], [-20, -8], [-28, -5], [-36, -4]], { ramp: GOLD, shade: (px, py) => 0.95 - (py - y + 13) * 0.05 });
  antler([[-4, -15, 3.4], [2, -28, 2.8], [-2, -40, 0.6]], [[0, -24, -11, -33], [1, -30, 13, -38]]);
  for (const [a, b, d, e] of [[-26, 25, -5, 9], [-16, 23, -3, 9]]) { const [X, Y] = J.D(a, b); c.tube([[X, Y - 1, 1.6 * s], [X + d * s, Y + e * s, 0.4]], { ramp: GOLD, gain: 1.12 }); }
  for (const p of [[[-38, 2, 1.2], [-46, 12, 1.1], [-42, 26, 1], [-48, 38, 0.5]], [[-6, 14, 1.2], [-4, 28, 1.1], [-12, 40, 1], [-8, 52, 0.5]]]) H(p, { ramp: MANE, glow: true });
}
// six beats, the breath drawn in, the breath (two), and the fallen beast
const beat = (n) => { const a = (n / 6) * Math.PI * 2, u = Math.cos(a), s = Math.sin(a); return { wing: 0.3 + 0.82 * u, wingR: -6 - 18 * u - 6 * s, arm: -30 + 5 * s, hind: -40 + 5 * Math.sin(a + 0.7), tail: 9 * Math.sin(a - 0.8), head: 4 * Math.sin(a + 1.6), y: 5 * u - 3, body: 3, jaw: 0.35 }; };
const frames = [0, 1, 2, 3, 4, 5].map(beat).concat([
  { wing: 1.12, wingR: -26, arm: -10, hind: -30, tail: 12, head: 26, body: 8, y: -4, jaw: 0.4 },
  { wing: 0.86, wingR: 2, arm: -34, hind: -44, tail: -10, head: -10, body: -4, y: 0, jaw: 1.15 }, { wing: 0.72, wingR: 8, arm: -32, hind: -42, tail: -6, head: -7, body: -3, y: 1, jaw: 1.05 },
  { wing: 0.4, wingR: 20, arm: 58, hind: -62, fold: 0.8, tail: 30, head: -34, body: 0, y: 32, jaw: 0.3, eye: 0 }]);
module.exports = { name: "STAR DRAGON", draw, frames, flies: true, body: [24, 40, 172, 106], marks: ["mouth"] };
