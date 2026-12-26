"use strict";
// THE MANTICORE: the desert. A lion gone wrong: black hide, a mane of quills the colour of a wound, a mask of bone, and over it all the sting that drips.
const { Canvas, ramp, hash } = require("./kit.js");
const PELT = ramp(["#07040c", "#160c1a", "#2c1828", "#4c2a34", "#805048"], 9), QUILL = ramp(["#2a0412", "#6a0c1c", "#b81c20", "#f0502c", "#ffb060"], 9), BONE = ramp(["#3a2a34", "#80685c", "#c8b08c", "#f4e6c0", "#ffffff"], 8);
const SHELL = ramp(["#08040e", "#1c0e24", "#3a1c3c", "#6a3450", "#b06a68"], 9), VENOM = ramp(["#0c5a14", "#30c020", "#9cff30", "#f0ffb0", "#ffffff"], 7), MAW = ramp(["#240410", "#7a0c1c", "#e04048"], 5);

const REST = { head: 0, headX: 0, headY: 0, jaw: 1, eye: 1, an: 0, af: 0, anY: 0, afY: 0, fold: 1, hn: [0, 0], hf: [0, 0], tail: 0, tailX: 1, body: 0, y: 0 };
function draw(q) {
  const p = { ...REST, ...q };
  const c = new Canvas(196, 136), G = 128;
  const paw = (x, y, s = 1) => { c.tube([[x + 6 * s, y - 6 * s, 6 * s], [x - 3 * s, y - 5 * s, 6 * s], [x - 9 * s, y - 3 * s, 4 * s]], { ramp: PELT }); for (const d of [4, -2, -8]) c.tube([[x + (d - 1) * s, y - 4 * s, 2.6 * s], [x + (d - 6) * s, y - 3.4 * s, 2 * s], [x + (d - 10) * s, y + 1.4 * s, 0.4]], { ramp: BONE, gain: 1.15 }); };
  c.move({ at: [118, 80], r: p.body, dy: p.y }, () => {
  c.dim = 0.5;
  c.leg([152, 82], [146, 98], [163, 108], [155, G], [12, 7, 4.4], { ramp: PELT, claw: BONE, toe: 9, step: p.hf });
  c.move({ at: [92, 86], r: p.af, sy: p.fold, dy: p.afY }, () => {
  c.tube([[92, 86, 11], [84, 102, 7.4], [88, 120, 5.6]], { ramp: PELT }); paw(84, G, 0.95); c.dim = 1;
  });
  // the tail: shell over shell, a barb on each, then the bulb and the sting
  c.move({ at: [156, 78], r: p.tail, sx: p.tailX }, () => {
  const T = [[156, 78, 8], [168, 74, 8.2], [178, 64, 8.4], [182, 51, 8.4], [180, 38, 8.2], [172, 26, 8], [160, 18, 7.8], [146, 14, 7.6], [132, 14, 7.6]];
  for (let i = 0; i < T.length - 1; i++) { const [ax, ay, r] = T[i], [bx, by, q] = T[i + 1], l = Math.hypot(bx - ax, by - ay), nx = (by - ay) / l, ny = -(bx - ax) / l, mx = ax * 0.35 + bx * 0.65, my = ay * 0.35 + by * 0.65;
    c.tube([[mx + nx * r * 0.6, my + ny * r * 0.6, 3], [mx + nx * (r + 5) + (bx - ax) * 0.3, my + ny * (r + 5) + (by - ay) * 0.3, 1.6], [mx + nx * (r + 9) + (bx - ax) * 0.8, my + ny * (r + 9) + (by - ay) * 0.8, 0.4]], { ramp: QUILL });
    c.tube([[ax, ay, r * 0.82], [(ax + bx) / 2, (ay + by) / 2, r * 1.06], [bx, by, q * 0.86]], { ramp: SHELL, belly: QUILL, bellyAt: 0.5, side: -1, plates: 4 }); }
  c.tube([[136, 13, 7], [124, 14, 11.5], [112, 20, 10.5], [106, 27, 6]], { ramp: SHELL, paint: (t, v, lum, q) => { const w = Math.sin(q.u * 0.7) * 0.25; return t > 0.15 && t < 0.85 && Math.abs(v + 0.1 - w) < 0.22 ? { ramp: VENOM, v: 0.62 + 0.3 * Math.sin(q.u), glow: true } : null; } });
  c.horn([122, 5], [128, -2], 5, { ramp: QUILL }); c.horn([112, 11], [110, 2], 5, { ramp: QUILL });
  c.mark("sting", 89, 50); c.tube([[107, 25, 4.6], [97, 30, 3.6], [90, 40, 2.2], [89, 50, 0.5]], { ramp: BONE, gain: 1.1, paint: (t) => (t > 0.6 ? { ramp: VENOM, v: 0.4 + t * 0.4, glow: true } : null) });
  });
  // the body, slung low between the shoulders
  const body = c.tube([[156, 80, 13], [140, 74, 17], [118, 76, 17.5], [96, 72, 21], [78, 74, 20]], { ramp: PELT, side: -1 });
  c.coat(body, { from: 0.02, to: 1, rows: [0.9, 0.55, 0.2, -0.15, -0.5, -0.85], side: -1, step: 6, L: 10, w: 2.5, lean: -1, ramp: (t, v, j) => (Math.sin(t * 34 + v * 2.4) > 0.72 && v < 0.5 ? QUILL : PELT), lum: (t, v) => 0.6 - v * 0.26, soft: 0.86 });
  c.scutes(body, { from: 0.02, to: 0.62, n: 9, len: (t) => 10 + t * 8, w: () => 3.4, lean: -1.1, side: 1, ramp: SHELL, tip: QUILL, tipAt: 0.4, seed: 5 });
  c.leg([146, 82], [128, 98], [148, 109], [139, G + 1], [16, 8.6, 5.2], { ramp: PELT, claw: BONE, toe: 11, step: p.hn, scales: 0, over: (s) => c.coat(s, { from: 0.0, to: 0.98, rows: [0.9, 0.5, 0.1, -0.3, -0.7], side: 1, step: 6, L: 9, w: 2.4, lean: 1, ramp: (t, v, j) => (Math.sin(t * 15 + v * 1.6) > 0.66 ? QUILL : PELT), lum: (t, v) => 0.6 - v * 0.2 - t * 0.08, soft: 0.8 }) });
  c.move({ at: [84, 86], r: p.an, sy: p.fold, dy: p.anY }, () => {
  const arm = c.tube([[84, 86, 15], [76, 100, 10.6], [66, 112, 8], [60, 122, 6.4]], { ramp: PELT }); c.coat(arm, { from: 0, to: 0.86, rows: [0.8, 0.3, -0.2, -0.7], step: 6, L: 9, w: 2.4, lean: 1, ramp: PELT, lum: (t, v) => 0.62 - v * 0.2, soft: 0.86 }); paw(56, G + 1, 1.3);
  });
  // the mane
  c.move({ at: [80, 74], r: p.head, dx: p.headX, dy: p.headY }, () => {
  const cx = 62, cy = 72, ring = (n, r0, L, w, r, tip, a0, a1, k) => { const order = [...Array(n).keys()].sort((p, q) => Math.abs(q - n / 2) - Math.abs(p - n / 2)).reverse(); for (const i of order) { const a = ((a0 + ((a1 - a0) * i) / (n - 1)) * Math.PI) / 180, l = L * (0.72 + 0.5 * hash(i, k)), dx = Math.cos(a), dy = -Math.sin(a) * 0.95, ex = cx + dx * (r0 + l) + 3, ey = cy + dy * (r0 + l) + l * 0.1;
    c.shape([[cx + dx * r0 - dy * w, cy + dy * r0 + dx * w], [cx + dx * (r0 + l * 0.5) - dy * w * 0.75, cy + dy * (r0 + l * 0.5) + dx * w * 0.75], [ex, ey], [cx + dx * (r0 + l * 0.5) + dy * w * 0.75, cy + dy * (r0 + l * 0.5) - dx * w * 0.75], [cx + dx * r0 + dy * w, cy + dy * r0 - dx * w]], { ramp: r, shade: (x, y) => { const h = (Math.hypot(x - cx, (y - cy) / 0.95) - r0) / l, s = (x - cx) * -dy + (y - cy) * dx; return h > 0.72 && tip ? { v: 0.4 + (h - 0.6) * 1.2, ramp: tip } : 0.18 + h * 0.62 + (s * (dx - dy > 0 ? -1 : 1) > 0 ? 0.1 : -0.1); } }); } };
  ring(23, 13, 34, 3.8, QUILL, BONE, 128, -112, 1); ring(19, 11, 24, 4, PELT, QUILL, 134, -122, 2); ring(17, 8, 16, 4, QUILL, null, 140, -132, 3);
  head(c, 50, 76, p);
  });
  });
  c.ink();
  if (p.eye) c.move({ at: [156, 78], r: p.tail, sx: p.tailX, dy: p.y }, () => { for (const [a, b] of [[89, 54], [89, 55], [88, 61], [89, 62], [88, 63], [89, 71]]) c.spark(a, b, b & 1 ? "#f0ffb0" : "#9cff30"); });
  return c;
}
function head(c, x, y, p) {
  const Q = (p, o) => c.shape(p.map(([a, b]) => [x + a, y + b]), o), H = (p, o) => c.tube(p.map(([a, b, r]) => [x + a, y + b, r]), { ramp: BONE, gain: 1.12, ...o });
  H([[8, -14, 4.6], [22, -26, 4], [28, -40, 2.6], [22, -50, 0.5]], { rings: 5 });
  // the jaw
  c.move({ at: [x + 12, y + 4], r: (1 - p.jaw) * 22 }, () => {
  Q([[-22, 8], [-6, 6], [10, 4], [10, 16], [-6, 24], [-22, 24]], { ramp: MAW, line: false, shade: (px) => 0.3 + (x - px) * 0.012 }); Q([[-6, 17], [-16, 18], [-24, 20], [-18, 24], [-8, 23]], { ramp: MAW, line: false, shade: () => 0.92 });
  Q([[14, 0], [16, 14], [6, 26], [-8, 31], [-22, 31], [-28, 26], [-24, 22], [-10, 23], [2, 17], [6, 6]], { ramp: PELT, shade: (px, py) => 0.75 - (py - y - 8) * 0.02 });
  c.teeth([x - 24, y + 24], [x - 1, y + 17], 6, 5, -1, { big: [0, 3], w: 1.7 });
  for (const [a, b, d, e] of [[-4, 29, -6, 40], [2, 27, 4, 41], [-11, 30, -15, 38], [8, 22, 13, 36]]) Q([[a - 3, b - 3], [d, e], [a + 3, b - 3]], { ramp: QUILL, shade: (px, py) => 0.3 + (py - y - 25) * 0.035 });
  });
  c.mark("mouth", x - 26, y + 14);
  // the mask of bone
  Q([[-34, 8], [-36, 0], [-33, -6], [-25, -8], [-18, -14], [-8, -20], [6, -20], [16, -10], [16, 4], [8, 10], [0, 7], [-10, 5], [-20, 7], [-28, 6]], { ramp: BONE, shade: (px, py) => { const a = px - x, b = py - y, k = Math.abs(a - 5 - Math.sin(b * 0.5) * 2) < 0.6 && b < -4, m = Math.abs(b + 1 + (a + 16) * 0.24 - Math.sin(a) * 0.8) < 0.6 && a > -26 && a < -14; return 0.98 - (b + 20) * 0.028 - Math.max(0, a - 2) * 0.016 - (k || m ? 0.4 : 0); } });
  Q([[-37, -1], [-35, -7], [-28, -8], [-28, -3], [-33, 1]], { ramp: PELT, shade: () => 0.3 });
  Q([[-20, -5], [-10, -11], [2, -10], [4, -4], [-6, 0], [-14, 0]], { ramp: PELT, shade: () => 0.02 });
  Q([[-21, -7], [-12, -14], [0, -16], [6, -11], [-4, -10], [-12, -8]], { ramp: BONE, shade: (px, py) => 1.05 - (py - y + 16) * 0.06 });
  if (p.eye) for (const [a, b, k] of [[-10, -5, "#ffffff"], [-9, -5, "#f0ffb0"], [-11, -5, "#f0ffb0"], [-10, -4, "#9cff30"], [-11, -4, "#9cff30"], [-9, -6, "#9cff30"], [-8, -6, "#9cff30"], [-7, -6, "#30c020"], [-6, -7, "#30c020"], [-5, -7, "#0c5a14"], [-9, -4, "#0c5a14"], [-12, -4, "#0c5a14"]]) c.dot(x + a, y + b, k, true);
  c.teeth([x - 32, y + 7], [x - 4, y + 5], 8, 5, 1, { big: [0, 1, 4], w: 1.8 });
  H([[-2, -18, 5], [6, -32, 4.2], [2, -44, 2.6], [-8, -50, 0.5]], { rings: 5 });
}
// six steps, the crouch with the sting held high, the sting (two), and the fallen beast
const walk = (k) => { const a = (k / 6) * Math.PI * 2, s = Math.sin(a), u = Math.cos(a), f = (t, L) => [L * Math.sin(t), -6 * Math.max(0, Math.cos(t))]; const on = (r, up) => { const q = (r * Math.PI) / 180; return 42 - (-28 * Math.sin(q) + 42 * Math.cos(q)) - 5 * Math.max(0, up); }; return { an: 15 * s, af: -15 * s, anY: on(15 * s, u), afY: on(-15 * s, -u), hn: f(a + 0.4 + Math.PI, -11), hf: f(a + 0.4, -11), tail: 3 * Math.sin(a + 1), head: 2 * u, headY: 1.5 * Math.cos(a * 2), y: -1 + Math.cos(a * 2), jaw: 0.45 }; };
const frames = [0, 1, 2, 3, 4, 5].map(walk).concat([
  { an: 16, af: 8, hn: [-6, 0], hf: [4, 0], tail: 16, tailX: 0.92, head: 8, headY: 4, body: -3, y: 3, jaw: 0.7 },
  { an: -10, af: 14, hn: [8, 0], hf: [-4, 0], tail: -24, tailX: 1.05, head: -4, headX: -4, body: 3, y: -2, jaw: 1.15 }, { an: -6, af: 10, hn: [6, 0], hf: [-2, 0], tail: -17, tailX: 1.03, head: -2, headX: -2, body: 2, y: -1, jaw: 1 },
  { an: 62, af: 56, fold: 0.86, hn: [16, -28], hf: [14, -28], tail: 26, tailX: 0.94, head: -4, headX: -6, headY: -12, body: 0, y: 28, jaw: 0.25, eye: 0 }]);
module.exports = { name: "MANTICORE", draw, frames, flies: false, body: [22, 58, 146, 129], marks: ["sting", "mouth"] };
