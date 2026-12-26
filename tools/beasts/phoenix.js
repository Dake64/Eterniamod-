"use strict";
// THE PHOENIX: the Underworld. Not a pretty bird: a carcass of cinder with the fire still inside, falling on you talons first.
const { Canvas, ramp, hash } = require("./kit.js");
const CHAR = ramp(["#050308", "#140a12", "#2a141c", "#4a2226", "#7c3a30"], 9), FIRE = ramp(["#5a0a10", "#b81c0c", "#ff5a10", "#ffb028", "#fff0a0", "#ffffff"], 10), GOLD = ramp(["#7a1c08", "#d8500c", "#ffa01c", "#ffe050", "#fffbd8"], 8);
const BLOOD = ramp(["#1c040c", "#4c0a14", "#96141a", "#dc3018", "#ff8030"], 9), BEAK = ramp(["#0c080c", "#2c2024", "#6a5048", "#c8a078", "#fff0d0"], 8), WHITE = ramp(["#ffb030", "#fff080", "#ffffff"], 5);

const REST = { wing: 1, wingR: 0, claw: 0, fold: 1, t0: 0, t1: 0, t2: 0, head: 0, headX: 0, headY: 0, jaw: 1, eye: 1, body: 0, y: 0, n: 0 };
function draw(q) {
  const p = { ...REST, ...q };
  const c = new Canvas(216, 150);
  // the train: chains of coal that burn at the end in an eye
  const eye = (x, y, r, a) => { const k = Math.cos(a), s = Math.sin(a), on = (u, v) => [x + u * k - v * s, y + u * s + v * k]; c.shape([on(-r * 1.7, 0), on(-r * 0.3, -r), on(r * 1.2, -r * 0.7), on(r * 2.8, 0), on(r * 1.2, r * 0.7), on(-r * 0.3, r)], { ramp: FIRE, glow: true, shade: (px, py) => 0.95 - Math.hypot(px - x, py - y) * 0.09 }); c.shape([on(-r * 0.7, 0), on(0, -r * 0.55), on(r * 0.8, 0), on(0, r * 0.55)], { ramp: CHAR, smooth: true, shade: () => 0.1 }); c.dot(x, y, "#ffffff", true); c.dot(x + 1, y, "#fff0a0", true); };
  const plume = (pts, r, n) => { const s = c.tube(pts, { ramp: CHAR, paint: (t, v) => (Math.abs(v) < 0.34 ? { ramp: FIRE, v: 0.35 + t * 0.5, glow: true } : null) }); for (const side of [-1, 1]) c.scutes(s, { from: 0.16, to: 0.93, n, len: (t) => 9 + t * 5, w: () => 3, lean: 1.3, side, ramp: CHAR, tip: FIRE, tipAt: 0.5, tipGlow: true, seed: n + side }); const e = pts[pts.length - 1], q = pts[pts.length - 2]; eye(e[0], e[1], r, Math.atan2(e[1] - q[1], e[0] - q[0])); };
  c.move({ at: [96, 74], r: p.body, dy: p.y }, () => {
  c.move({ at: [118, 82], r: p.t0 }, () => {
  plume([[120, 88, 4], [140, 104, 3.4], [158, 122, 2.8], [174, 130, 2]], 5.4, 8);
  });
  c.move({ at: [118, 80], r: p.t1 }, () => {
  plume([[122, 80, 4], [148, 84, 3.4], [168, 96, 2.8], [184, 106, 2]], 5.8, 9);
  });
  c.move({ at: [118, 78], r: p.t2 }, () => {
  plume([[122, 74, 4], [150, 68, 3.4], [172, 72, 2.8], [188, 82, 2]], 5.6, 9);
  });
  c.dim = 0.62;
  c.move({ at: [84, 62], r: p.wingR * 0.8, sy: p.wing }, () => {
  c.plumes({ shoulder: [84, 62], elbow: [70, 42], wrist: [48, 30], n: 13, a0: 68, a1: 12, len: [24, 34, 44, 46, 40, 30], w: 4.2, ramp: CHAR, tip: FIRE, tipGlow: true, tipAt: 0.62, cover: BLOOD, arm: 4 }); c.dim = 1;
  });
  // the body, split by the heat
  const crack = (seed) => (t, v, lum, q) => { const w = Math.sin(q.u * 0.5 + seed) * 0.34 + Math.sin(q.u * 1.3 + seed) * 0.14, a = Math.abs(v - 0.2 - w); return a < 0.12 ? { ramp: FIRE, v: 0.95 - a * 3, glow: true } : a < 0.24 ? { ramp: FIRE, v: 0.1 } : null; };
  const body = c.tube([[128, 80, 9], [112, 78, 16], [94, 74, 19], [78, 70, 17], [64, 68, 12.5], [54, 68, 10]], { ramp: CHAR, side: -1 });
  c.coat(body, { from: 0.02, to: 1, rows: [0.94, 0.62, 0.3, -0.02, -0.34, -0.66, -0.92], side: -1, step: 7, L: 13, w: 3.4, lean: -1, hard: true, ramp: (t, v, j) => (v > 0.45 ? BLOOD : CHAR), tip: FIRE, tipAt: 0.76, tipGlow: true, lum: (t, v) => 0.62 - v * 0.14 });
  // talons first
  const claw = (pts, x, y, s, far) => { const l = c.tube(pts, { ramp: CHAR }); c.coat(l, { from: 0, to: 0.5, rows: [0.8, 0, -0.8], step: 6, L: 12, w: 3, lean: 1, hard: true, ramp: CHAR, tip: FIRE, tipAt: 0.7, tipGlow: true, lum: () => 0.62 });
    for (const [a, b] of [[9, 9], [-15, 3], [-13, 10], [-6, 15]]) { const ex = x + a * s, ey = y + b * s; c.tube([[x, y, 3.8 * s], [(x + ex) / 2 - 1, (y + ey) / 2 - 2 * s, 3.4 * s], [ex, ey, 2.6 * s]], { ramp: BEAK, rings: 3, gain: 0.9 }); c.tube([[ex, ey, 2.8 * s], [ex + (a < 0 ? -4 : 3) * s, ey + 3 * s, 2 * s], [ex + (a < 0 ? -4 : 1) * s, ey + 10 * s, 0.4]], { ramp: GOLD, glow: !far, gain: 1.1 }); } };
  c.move({ at: [96, 86], r: p.claw, sy: p.fold }, () => {
  c.dim = 0.6; claw([[104, 86, 9], [90, 98, 6], [80, 108, 4]], 79, 109, 0.9, true); c.dim = 1; claw([[94, 86, 11], [72, 98, 7], [58, 106, 4.6]], 57, 107, 1.15);
  });
  // the near wing, thrown up
  c.move({ at: [94, 64], r: p.wingR, sy: p.wing }, () => {
  c.plumes({ shoulder: [94, 64], elbow: [116, 48], wrist: [100, 28], n: 16, a0: 46, a1: -24, len: [32, 52, 68, 72, 66, 54, 40], w: 4.7, ramp: CHAR, tip: FIRE, tipGlow: true, tipAt: 0.6, cover: BLOOD, arm: 5 });
  c.tube([[100, 28, 3.6], [116, 48, 5], [94, 64, 5.6]], { ramp: CHAR, paint: crack(3) }); c.horn([99, 27], [90, 18], 5, { ramp: GOLD, glow: true, bend: -2 });
  });
  // the mane of flame down its neck
  c.move({ at: [74, 66], r: p.head, dx: p.headX, dy: p.headY }, () => {
  const nape = c.tube([[82, 60, 9], [68, 60, 10], [57, 64, 9]], { ramp: CHAR });
  c.scutes(nape, { from: 0, to: 1, n: 8, len: (t) => 28 - t * 8, w: () => 3.8, lean: -1.2, side: 1, ramp: BLOOD, tip: FIRE, tipAt: 0.42, tipGlow: true, seed: 9, sink: 0.2 });
  c.coat(nape, { from: 0, to: 1, rows: [0.8, 0.3, -0.2, -0.7], side: -1, step: 6, L: 12, w: 3, lean: -1, hard: true, ramp: CHAR, tip: FIRE, tipAt: 0.76, tipGlow: true, lum: (t, v) => 0.66 - v * 0.14 });
  head(c, 48, 70, p);
  });
  });
  c.ink();
  for (const [a, b, k] of [[10, 94, 1], [16, 110, 0], [6, 60, 0], [30, 124, 1], [36, 14, 0], [150, 8, 1], [176, 24, 0], [166, 48, 1], [190, 60, 0], [130, 130, 0], [96, 132, 1], [22, 40, 0]]) { const Y = b - ((p.n * 7 + a) % 18); c.spark(a, Y, k ? "#ffe050" : "#ff5a10"); if (k) c.spark(a + 1, Y, "#ff5a10"); }
  return c;
}
function head(c, x, y, p) {
  const Q = (p, o) => c.shape(p.map(([a, b]) => [x + a, y + b]), o);
  c.mark("mouth", x - 26, y + 14);
  // the crest: three long tongues
  for (const [a, b, d, e] of [[14, -14, 34, -34], [8, -16, 22, -46], [2, -15, 6, -42]]) Q([[a - 5, b + 3], [(a + d) / 2 - 5, (b + e) / 2], [d, e], [(a + d) / 2 + 3, (b + e) / 2 + 3], [a + 4, b + 5]], { ramp: FIRE, glow: true, shade: (px, py) => 1 - ((b + y - py) / (b - e)) * 0.62 - (px - x > a + ((b + y - py) / (b - e)) * (d - a) ? 0.12 : 0) });
  // the furnace in its throat, and the scream
  c.move({ at: [x + 8, y + 3], r: (1 - p.jaw) * 26 }, () => {
  Q([[-24, 4], [-8, 1], [8, 0], [8, 10], [-6, 22], [-24, 28], [-22, 14]], { ramp: FIRE, glow: true, line: false, shade: (px, py) => 1.02 - Math.hypot(px - x - 2, (py - y - 7) * 1.4) * 0.024 });
  Q([[12, 0], [14, 12], [6, 22], [-8, 30], [-26, 33], [-32, 29], [-20, 25], [-6, 18], [4, 8]], { ramp: BEAK, shade: (px, py) => 0.78 - (py - y - 12) * 0.022 });
  });
  Q([[-4, 3], [-16, 4], [-25, 6], [-30, 12], [-32, 21], [-38, 13], [-39, 3], [-34, -6], [-24, -11], [-12, -12], [0, -9], [4, -2]], { ramp: BEAK, shade: (px, py) => { const a = px - x, b = py - y; return 0.92 - (b + 12) * 0.032 - (Math.abs(b + 1 - Math.sin(a * 0.8) * 1.2) < 0.6 && a < -10 ? 0.3 : 0); } });
  for (const [a, b, d] of [[-34, -2, 5], [-28, -5, 6], [-20, -7, 5]]) for (let i = 0; i < d; i++) c.dot(x + a + i, y + b + ((i * 7) % 3) - 1, i & 1 ? "#ffb028" : "#ff5a10", true);
  Q([[-12, -8], [-6, -15], [4, -19], [14, -16], [20, -7], [18, 5], [10, 12], [4, 6], [-6, 3], [-12, -1]], { ramp: CHAR, shade: (px, py) => 0.88 - (py - y + 19) * 0.024 - (hash((px / 2) | 0, (py / 2) | 0, 5) > 0.72 ? 0.14 : 0) });
  for (const [a, b, d, e] of [[10, 10, 14, 22], [14, 6, 25, 15], [17, 0, 32, 6]]) Q([[a - 3, b - 4], [(a + d) / 2 - 2, (b + e) / 2 + 2], [d, e], [(a + d) / 2 + 3, (b + e) / 2 - 1], [a + 3, b - 4]], { ramp: FIRE, glow: true, shade: (px) => 0.4 + Math.min(0.5, (d + x - px) * 0.04) });
  if (p.eye) Q([[-14, -6], [-4, -9], [8, -8], [14, -4], [6, -1], [-4, 0]], { ramp: WHITE, glow: true, shade: (px) => 1 - (px - x + 6) * 0.03 });
  Q([[-15, -9], [-6, -16], [6, -17], [18, -9], [6, -9], [-4, -8]], { ramp: CHAR, shade: (px, py) => 1 - (py - y + 17) * 0.06 });
  c.dot(x - 6, y - 5, "#5a0a10"); c.dot(x - 6, y - 4, "#5a0a10"); c.dot(x - 6, y - 6, "#5a0a10");
}
// six beats, the breath drawn in, the fire let go (two), and the fallen beast: its coals go dark
const beat = (n) => { const a = (n / 6) * Math.PI * 2, u = Math.cos(a), s = Math.sin(a); return { n, wing: 0.3 + 0.8 * u, wingR: -8 - 20 * u - 6 * s, claw: -16 + 6 * s, t0: 5 * Math.sin(a - 0.6), t1: 6 * Math.sin(a - 1), t2: 7 * Math.sin(a - 1.4), head: 3 * Math.sin(a + 2), y: 5 * u - 3, body: 4, jaw: 0.3 }; };
const frames = [0, 1, 2, 3, 4, 5].map(beat).concat([
  { n: 1, wing: 1.12, wingR: -34, claw: 14, t0: 12, t1: 10, t2: 8, head: 16, headX: 6, body: 14, y: -4, jaw: 0.2 },
  { n: 3, wing: 0.8, wingR: 6, claw: 4, t0: -8, t1: -7, t2: -6, head: -4, headX: -5, body: -4, y: 0, jaw: 1.15 }, { n: 5, wing: 0.62, wingR: 14, claw: 0, t0: -5, t1: -4, t2: -3, head: -2, headX: -3, body: -3, y: 1, jaw: 1 },
  { n: 0, wing: 0.36, wingR: 26, claw: 6, fold: 0.36, t0: -26, t1: -12, t2: 4, head: -8, headY: 0, body: 0, y: 26, jaw: 0.3, eye: 0 }]);
module.exports = { name: "PHOENIX", draw, frames, flies: true, body: [24, 44, 134, 106], marks: ["mouth"] };
