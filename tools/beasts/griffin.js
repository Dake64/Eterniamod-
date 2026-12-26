"use strict";
// THE GRIFFIN: the Hallow's sky. A storm with a beak: night-black wings edged in gold, a white skull of an eagle, talons that hold a horse.
const { Canvas, ramp, hash } = require("./kit.js");
const NIGHT = ramp(["#04050f", "#0a1024", "#16224a", "#2a4280", "#5c80c4"], 9), GOLD = ramp(["#4a1c08", "#9c5410", "#e8a01c", "#ffdc50", "#fffbc8"], 8), WHITE = ramp(["#3a4068", "#8088a8", "#c8ccdc", "#f4f2f0", "#ffffff"], 9);
const PELT = ramp(["#0c0810", "#241420", "#4a2a2c", "#7c4c38", "#b88450"], 9), BEAK = ramp(["#2a1008", "#7c3c0c", "#d88c18", "#ffcc3c", "#fff6b0"], 8), CLAW = ramp(["#08060c", "#1c1824", "#48424e", "#a8a0a4"], 7), MAW = ramp(["#2a0410", "#8a1024", "#f05050"], 5), SKY = ramp(["#1c60c0", "#3cc4ff", "#c8f8ff", "#ffffff"], 6);

const REST = { wing: 1, wingR: 0, hind: 0, arm: 0, fold: 1, tail: 0, head: 0, headX: 0, headY: 0, jaw: 1, eye: 1, body: 0, y: 0 };
function draw(q) {
  const p = { ...REST, ...q };
  const c = new Canvas(196, 136), G = 128;
  const talon = (x, y, s = 1) => { for (const [a, b, k] of [[8, 4, 0.8], [-13, 5, 1], [-8, 7, 1.1], [-1, 8, 1.1]]) { const ex = x + a * s, ey = y + b * s; c.tube([[x, y, 3.4 * s], [(x + ex) / 2, (y + ey) / 2 - 2 * s, 3 * s], [ex, ey, 2.4 * s]], { ramp: BEAK, rings: 3 }); const d = a > 0 ? 1 : -1; c.tube([[ex, ey - 0.5, 2.5 * s], [ex + d * 4 * s, ey - 0.5, 1.9 * s], [ex + d * 7 * s, ey + 4 * s * k, 0.4]], { ramp: CLAW, gain: 1.35 }); } };
  c.move({ at: [118, 66], r: p.body, dy: p.y }, () => {
  c.dim = 0.5;
  c.move({ at: [88, 58], r: p.wingR, sy: p.wing }, () => {
  c.plumes({ shoulder: [88, 58], elbow: [80, 38], wrist: [62, 24], n: 12, a0: 34, a1: -6, len: [34, 46, 52, 50, 42, 30], w: 4.2, ramp: NIGHT, tip: GOLD, tipAt: 0.84, cover: NIGHT, arm: 4 });
  });
  c.move({ at: [152, 76], r: p.hind - 6 }, () => {
  c.leg([152, 76], [146, 94], [164, 106], [155, G], [12, 6.8, 4], { ramp: PELT, claw: CLAW, toe: 8 });
  });
  c.move({ at: [84, 78], r: p.arm - 8, sy: p.fold }, () => {
  c.tube([[84, 78, 8], [74, 92, 5.6]], { ramp: NIGHT }); c.tube([[74, 92, 4], [70, 104, 3.2], [70, 116, 3.4]], { ramp: BEAK, rings: 3 }); talon(70, 118, 0.95);
  });
  c.dim = 1;
  // the tail: a whip that ends in blades
  c.move({ at: [156, 72], r: p.tail }, () => {
  const tail = c.tube([[156, 72, 6.5], [170, 78, 4.4], [182, 72, 3.4], [186, 58, 2.8]], { ramp: PELT });
  for (const [a, b, w] of [[194, 30, 3.4], [186, 24, 3.6], [176, 28, 3.4], [170, 38, 3]]) c.shape([[186, 60], [(186 + a) / 2 - w, (58 + b) / 2 - 2], [a, b], [(186 + a) / 2 + w, (58 + b) / 2 + 3]], { ramp: NIGHT, shade: (x, y) => { const h = (60 - y) / 34; return h > 0.62 ? { ramp: GOLD, v: 0.35 + (h - 0.55) * 1.3 } : 0.35 + h * 0.4; } });
  });
  // a lion behind, an eagle in front
  const body = c.tube([[156, 72, 13], [140, 68, 17], [118, 66, 19], [98, 66, 21], [80, 66, 18], [66, 64, 14]], { ramp: PELT, side: -1 });
  c.coat(body, { from: 0.02, to: 0.5, rows: [0.8, 0.4, 0, -0.4, -0.8], side: -1, step: 6, L: 9, w: 2.4, lean: -1, ramp: PELT, lum: (t, v) => 0.62 - v * 0.24, soft: 0.9 });
  c.coat(body, { from: 0.36, to: 1, rows: [0.96, 0.68, 0.36, 0.04, -0.28, -0.6, -0.9], side: -1, step: 7, L: 14, w: 3.7, lean: -1, hard: true, ramp: NIGHT, tip: GOLD, tipAt: 0.8, lum: (t, v) => 0.62 - v * 0.2 });
  // the legs
  c.move({ at: [146, 74], r: p.hind }, () => {
  c.leg([146, 74], [128, 94], [150, 106], [139, G + 1], [16.5, 8.4, 5], { ramp: PELT, claw: CLAW, toe: 11, scales: 0, over: (s) => c.coat(s, { from: 0.0, to: 0.98, rows: [0.9, 0.5, 0.1, -0.3, -0.7], side: 1, step: 6, L: 9, w: 2.4, lean: 1, ramp: PELT, tip: GOLD, tipAt: 0.9, lum: (t, v) => 0.6 - v * 0.2 - t * 0.1, soft: 0.7 }) });
  });
  c.move({ at: [88, 76], r: p.arm, sy: p.fold }, () => {
  const arm = c.tube([[88, 76, 13], [76, 90, 9.4], [64, 100, 6]], { ramp: NIGHT }); c.coat(arm, { from: 0, to: 0.86, rows: [0.85, 0.35, -0.2, -0.7], step: 6, L: 13, w: 3.2, lean: 1, hard: true, ramp: NIGHT, tip: GOLD, tipAt: 0.8, lum: (t, v) => 0.62 - v * 0.16 });
  c.tube([[64, 100, 5.4], [54, 108, 4.4], [46, 116, 4.8]], { ramp: BEAK, rings: 3 }); talon(46, 117, 1.25);
  });
  // the wing, half open
  c.move({ at: [104, 60], r: p.wingR, sy: p.wing }, () => {
  c.plumes({ shoulder: [104, 60], elbow: [126, 40], wrist: [100, 18], n: 15, a0: 15, a1: -30, len: [48, 70, 78, 74, 64, 52, 40], w: 4.8, ramp: NIGHT, tip: GOLD, cover: NIGHT, arm: 5.4, tipAt: 0.84 });
  c.coat(c.tube([[101, 18, 4], [126, 40, 6], [104, 60, 6.4]], { ramp: NIGHT }), { from: 0, to: 1, rows: [-0.8, 0, 0.8], side: -1, step: 6, L: 9, w: 3, lean: 0.5, hard: true, ramp: NIGHT, tip: GOLD, tipAt: 0.72, lum: () => 0.66 });
  c.horn([100, 17], [90, 10], 5, { ramp: CLAW, bend: -2, gain: 1.35 });
  });
  // the hackles, up like knives
  c.move({ at: [78, 64], r: p.head, dx: p.headX, dy: p.headY }, () => {
  const nape = c.tube([[80, 56, 14], [68, 58, 13], [58, 64, 12]], { ramp: WHITE });
  for (const [r, n, L] of [[NIGHT, 7, 30], [WHITE, 7, 20]]) c.scutes(nape, { from: 0, to: 0.95, n, len: () => L, w: () => 3.6, lean: -1.1, side: 1, ramp: r, tip: r === NIGHT ? GOLD : null, tipAt: 0.66, seed: n + L, sink: 0.4 });
  c.coat(nape, { from: 0, to: 1, rows: [0.9, 0.5, 0.1, -0.3, -0.7], side: -1, step: 6, L: 14, w: 3, lean: -1, ramp: WHITE, lum: (t, v) => 0.72 - v * 0.2, soft: 0.6 });
  head(c, 50, 68, p);
  });
  });
  c.ink();
  return c;
}
function head(c, x, y, p) {
  const Q = (p, o) => c.shape(p.map(([a, b]) => [x + a, y + b]), o);
  c.move({ at: [x + 6, y + 5], r: (1 - p.jaw) * 24 }, () => {
  Q([[-24, 4], [-8, 2], [6, 2], [6, 12], [-8, 16], [-20, 18]], { ramp: MAW, line: false, shade: (px) => 0.4 + (x - px) * 0.012 });
  Q([[-2, 9], [-12, 10], [-22, 13], [-18, 16], [-6, 14]], { ramp: MAW, line: false, shade: () => 0.95 });
  // the beak: below, then the great hook
  Q([[8, 4], [8, 14], [-4, 20], [-16, 23], [-26, 20], [-18, 17], [-6, 14], [2, 8]], { ramp: BEAK, shade: (px, py) => 0.68 - (py - y - 12) * 0.04 });
  });
  Q([[-6, 4], [-18, 5], [-26, 6], [-30, 11], [-31, 20], [-37, 13], [-38, 4], [-34, -5], [-24, -11], [-12, -13], [-2, -10], [4, -2]], { ramp: BEAK, shade: (px, py) => { const a = px - x, b = py - y; return 0.98 - (b + 13) * 0.03 - Math.max(0, -a - 30) * 0.03 - (Math.abs(b + 2 - (a + 38) * 0.05) < 0.7 && a > -30 && a < -12 ? 0.34 : 0); } });
  c.mark("beak", x - 30, y + 14);
  // the skull
  Q([[-14, -10], [-10, -18], [0, -24], [14, -24], [24, -14], [24, 4], [16, 14], [6, 12], [0, 4], [-8, 2], [-12, -3]], { ramp: WHITE, shade: (px, py) => 0.96 - (py - y + 24) * 0.018 - (hash((px / 3) | 0, (py / 2) | 0, 5) > 0.7 ? 0.14 : 0) });
  for (const [a, b, d, e] of [[8, 10, 14, 24], [14, 8, 24, 20], [18, 2, 32, 12], [20, -6, 36, 0]]) Q([[a - 3, b - 3], [(a + d) / 2 - 2, (b + e) / 2 + 2], [d, e], [(a + d) / 2 + 3, (b + e) / 2 - 1], [a + 4, b - 3]], { ramp: WHITE, shade: (px, py) => 0.72 - (py - y) * 0.012 });
  // black round the eye, and a brow like an axe
  Q([[-13, -7], [-4, -11], [8, -10], [18, -5], [10, 0], [0, 0], [-8, -2]], { ramp: NIGHT, shade: () => 0.12, line: false });
  Q([[-15, -10], [-8, -15], [4, -18], [18, -18], [12, -13], [2, -10], [-6, -8]], { ramp: GOLD, shade: (px, py) => 0.98 - (py - y + 18) * 0.06 });
  if (p.eye) for (const [a, b, k] of [[-3, -6, "#ffffff"], [-2, -6, "#ffffff"], [-1, -7, "#c8f8ff"], [-4, -6, "#c8f8ff"], [-2, -5, "#c8f8ff"], [-3, -5, "#3cc4ff"], [0, -7, "#3cc4ff"], [1, -7, "#3cc4ff"], [2, -8, "#1c60c0"], [3, -8, "#1c60c0"], [-1, -5, "#1c60c0"]]) c.dot(x + a, y + b, k, true);
  else for (let a = -5; a < 6; a++) c.dot(x + a, y - 6 - (a >> 1) * 0.5, "#0a1024");
  c.dot(x - 26, y - 6, "#2a1008"); c.dot(x - 25, y - 6, "#2a1008"); c.dot(x - 24, y - 7, "#2a1008");
}
// how it moves: six beats of the wings, the coil before the dive, the dive (two), and the fallen beast
const beat = (k) => { const a = (k / 6) * Math.PI * 2, u = Math.cos(a); return { wing: 0.3 + 0.8 * u, wingR: -16 - 26 * u - 6 * Math.sin(a), hind: -34 + 4 * Math.sin(a), arm: -14 + 5 * Math.sin(a + 1), tail: 8 * Math.sin(a), head: 3 * Math.sin(a + 2), body: 5, y: 4 * u - 4, jaw: 0.25 }; };
const frames = [0, 1, 2, 3, 4, 5].map(beat).concat([
  { wing: 1.1, wingR: -44, hind: -12, arm: 34, tail: -16, head: -8, body: 20, y: -6, jaw: 1.1 },
  { wing: 0.62, wingR: 18, hind: -44, arm: 46, tail: 14, head: 6, body: -8, y: 0, jaw: 1.1 }, { wing: 0.5, wingR: 24, hind: -48, arm: 52, tail: 18, head: 8, body: -10, y: 2, jaw: 0.9 },
  { wing: 0.5, wingR: 14, hind: -78, arm: 16, fold: 0.42, tail: 34, head: -8, headX: -4, headY: 4, body: 0, y: 38, jaw: 0.35, eye: 0 }]);
module.exports = { name: "GRIFFIN", draw, frames, flies: true, body: [26, 36, 142, 104], marks: ["beak"] };
