"use strict";
// THE RIMEBACK BEHEMOTH: the snow. A landslide with teeth: black fur under a mantle of frost, a range of ice growing out of its shoulders, a skull it wears for a face.
const { Canvas, ramp, hash } = require("./kit.js");
const FUR = ramp(["#04050d", "#0a0f20", "#141f3c", "#263c66", "#4c6c9c"], 9), FROST = ramp(["#223458", "#56789e", "#9cbcd4", "#dcecf4", "#ffffff"], 9), RUST = ramp(["#12060f", "#3a1222", "#742634", "#b84a44"], 8);
const ICE = ramp(["#06204e", "#0c4e9a", "#1c96d8", "#60dcf8", "#d0fcff", "#ffffff"], 9), MASK = ramp(["#2a2838", "#6a6474", "#b4a89c", "#ece4d0", "#ffffff"], 8), CLAW = ramp(["#1c1a28", "#4a4654", "#a8a098", "#f4ecd8"], 7), MAW = ramp(["#2a0412", "#7c0e20", "#d8343c"], 5);

function draw() {
  const c = new Canvas(204, 136), G = 128;
  const pelt = (t, v, j) => (v < -0.42 + (j - 0.5) * 0.3 ? FROST : v < 0.05 && Math.sin(t * 30 + v * 3) > 0.62 ? RUST : FUR);
  const pillar = (x, y, r, o = {}) => {
    const s = c.tube([[x + 7, y - 4, r * 0.55], [x + 6, y + 6, r * 0.95], [x + 4, y + (G - y) * 0.5, r * 0.92], [x, G - 8, r * 0.8]], { ramp: FUR });
    c.coat(s, { from: 0.02, to: 0.9, rows: [0.9, 0.45, 0, -0.45, -0.85], step: 5, L: 13, w: 2.8, lean: 0.9, hang: 0.25, ramp: (t, v, j) => (t > 0.66 && j > 0.5 ? FROST : j > 0.93 ? RUST : FUR), lum: (t, v) => 0.6 - v * 0.2 - t * 0.12 });
    c.shape([[x - r - 5, G], [x - r - 5, G - 6], [x - r + 3, G - 11], [x + r - 5, G - 11], [x + r, G - 5], [x + r, G]], { ramp: FUR, smooth: false });
    for (let i = 0; i < 4; i++) { const a = x - r - 4 + i * (r * 0.46); c.tube([[a + 3, G - 6, 2.8], [a - 1, G - 5, 2.4], [a - 4, G - 1, 1.3], [a - 5, G + 2, 0.4]], { ramp: CLAW, gain: 1.2 }); }
  };
  c.dim = 0.5; pillar(94, 88, 13); pillar(170, 88, 12); c.dim = 1;
  c.tube([[178, 78, 8], [190, 84, 5], [196, 96, 2]], { ramp: FUR });
  // the ice behind the ridge
  const ice = (x, y, a, l, w) => { const r = (a * Math.PI) / 180, dx = Math.cos(r), dy = -Math.sin(r), nx = -dy, ny = dx, on = (s, h) => [x + dx * l * h + nx * w * s, y + dy * l * h + ny * w * s];
    c.shape([on(-1, 0), on(-0.9, 0.62), on(-0.25, 0.88), on(0.05, 1), on(0.5, 0.78), on(1, 0.5), on(1, 0)], { ramp: ICE, shade: (px, py) => { const h = ((px - x) * dx + (py - y) * dy) / l, s = ((px - x) * nx + (py - y) * ny) / w, crack = Math.abs(s - 0.15 + h * 0.5) < 0.12 || Math.abs(h - 0.42 - s * 0.3) < 0.03; return { v: (s > 0.4 ? 0.3 : s < -0.4 ? 0.74 : 0.52) + h * 0.3 - 0.12 + (crack ? 0.25 : 0), glow: h > 0.55 }; } }); };
  for (const q of [[74, 56, 128, 36, 6], [88, 46, 112, 40, 7], [106, 42, 98, 38, 8], [126, 46, 80, 38, 7], [146, 54, 64, 32, 6], [164, 64, 48, 26, 5]]) ice(...q);
  const body = c.tube([[176, 82, 17], [158, 74, 23], [130, 66, 28], [102, 62, 31], [80, 70, 27], [66, 80, 19]], { ramp: FUR, side: -1 });
  c.coat(body, { from: 0.02, to: 0.99, rows: [0.92, 0.66, 0.38, 0.1, -0.18, -0.46, -0.72, -0.92], side: -1, step: 6, L: (t, v) => (v > 0.5 ? 15 : 12), w: 3.1, lean: -1, ramp: pelt, lum: (t, v) => 0.62 - Math.max(0, v) * 0.34 + (v < -0.4 ? 0.1 : 0) });
  // the long skirt of its belly
  c.coat(body, { from: 0.12, to: 0.9, rows: [0.9], side: -1, step: 4.5, L: 16, w: 2.6, lean: -0.3, hang: 1, ramp: (t, v, j) => (j > 0.72 ? RUST : FUR), lum: () => 0.4 });
  for (const q of [[80, 54, 140, 25, 4.4], [84, 52, 118, 34, 6], [97, 45, 124, 19, 4], [102, 44, 104, 40, 7.6], [115, 43, 112, 18, 4], [119, 44, 86, 35, 6.6], [131, 47, 98, 17, 3.8], [136, 50, 70, 32, 6], [148, 56, 82, 15, 3.6], [153, 59, 54, 26, 5.2], [167, 70, 38, 18, 4.2]]) ice(...q);
  // the fur closes round the foot of every shard
  c.coat(body, { from: 0.1, to: 0.86, rows: [-0.84, -0.7], side: -1, step: 5, L: 9, w: 2.6, lean: -1, ramp: FROST, lum: () => 0.78 });
  pillar(154, 92, 15); pillar(76, 90, 18);
  // the frost on its shoulder hangs over the leg
  const mane = c.tube([[100, 50, 5], [84, 62, 14], [72, 80, 15.5], [68, 98, 8]], { ramp: FROST });
  c.coat(mane, { from: 0.0, to: 1, rows: [0.9, 0.55, 0.2, -0.15, -0.5, -0.85], side: -1, step: 5.5, L: 13, w: 2.9, lean: 0.9, hang: 0.5, ramp: (t, v, j) => (t > 0.7 && j > 0.5 ? FUR : FROST), lum: (t, v) => 0.66 - t * 0.2 + (v < 0 ? 0.08 : -0.1) });
  head(c, 50, 84);
  c.ink();
  for (const [a, b] of [[2, 76], [8, 70], [4, 92], [14, 62], [0, 84], [120, 2], [150, 14], [60, 24], [186, 50]]) c.spark(a, b, "#a8f4ff");
  return c;
}
function head(c, x, y) {
  const Q = (p, o) => c.shape(p.map(([a, b]) => [x + a, y + b]), o), H = (p, o) => c.tube(p.map(([a, b, r]) => [x + a, y + b, r]), { ramp: CLAW, gain: 1.15, ...o });
  c.dim = 0.6; H([[-6, 22, 4], [-22, 32, 4.4], [-40, 26, 3.4], [-48, 10, 2], [-46, -4, 0.5]], { ramp: MASK, rings: 6 }); c.dim = 1;
  // the jaw, the maw, the teeth
  Q([[-32, 8], [-14, 6], [6, 6], [8, 18], [-8, 28], [-28, 28]], { ramp: MAW, line: false, shade: (px) => 0.75 - (px - x + 32) * 0.015 });
  Q([[12, 4], [14, 18], [4, 30], [-12, 35], [-28, 34], [-33, 28], [-28, 25], [-12, 25], [0, 18], [4, 8]], { ramp: FUR, shade: (px, py) => 0.7 - (py - y - 10) * 0.018 });
  c.teeth([x - 30, y + 27], [x - 2, y + 20], 7, 5, -1, { big: [0, 4], w: 1.7 });
  // the skull it wears
  Q([[-40, 10], [-42, 0], [-38, -8], [-28, -12], [-20, -20], [-6, -26], [10, -24], [18, -12], [18, 4], [10, 12], [2, 8], [-8, 6], [-18, 9], [-28, 6], [-35, 12]], { ramp: MASK, shade: (px, py) => { const a = px - x, b = py - y, v = 0.96 - (b + 24) * 0.024 - Math.max(0, a - 4) * 0.02, k = Math.abs(Math.sin(a * 0.35 + b * 0.2) * 3 - (b + 8) * 0.4) < 0.28; return v - (k ? 0.26 : 0) - (hash(px | 0, py | 0, 6) > 0.88 ? 0.12 : 0); } });
  Q([[-24, -8], [-14, -13], [-2, -12], [2, -5], [-6, 0], [-18, -1]], { ramp: ramp(["#020208", "#0a0814", "#1a1428"], 4), smooth: true });
  Q([[-41, -2], [-36, -6], [-31, -3], [-33, 2], [-39, 3]], { ramp: ramp(["#020208", "#0a0814", "#1a1428"], 4), smooth: true });
  for (const [a, b, q] of [[-12, -6, "#ffffff"], [-11, -6, "#ffe0d0"], [-13, -6, "#ff5a3c"], [-10, -7, "#ff5a3c"], [-9, -7, "#ff2a24"], [-8, -8, "#c01020"], [-7, -8, "#7a0818"], [-12, -5, "#ff2a24"], [-11, -5, "#ff2a24"], [-13, -5, "#c01020"]]) c.dot(x + a, y + b, q, true);
  c.teeth([x - 38, y + 9], [x - 4, y + 6], 8, 5, 1, { big: [0, 3], w: 1.8 });
  // a crown of ice through the bone
  for (const [a, b, d, e, w] of [[14, -20, 24, -40, 7], [-16, -18, -26, -34, 6], [-1, -21, -3, -47, 9], [6, -21, 10, -34, 5], [-9, -18, -14, -32, 5]]) { const k = Math.hypot(d - a, e - b), nx = -(e - b) / k, ny = (d - a) / k; Q([[a - nx * w / 2, b - ny * w / 2 + 3], [a + (d - a) * 0.6 - nx * w / 2, b + (e - b) * 0.6 - ny * w / 2], [d, e], [a + (d - a) * 0.7 + nx * w / 2, b + (e - b) * 0.7 + ny * w / 2], [a + nx * w / 2, b + ny * w / 2 + 3]], { ramp: ICE, shade: (px, py) => { const s = (px - x - a) * nx + (py - y - b) * ny; return (s < 0 ? 0.42 : 0.78) + (b + y - py) * 0.008; } }); }
  // the great tusk, breaking ice as it comes
  H([[2, 22, 5], [-14, 34, 5.6], [-34, 32, 4.6], [-46, 18, 3], [-48, 2, 0.6]], { ramp: MASK, rings: 7, gain: 1.1, paint: (t, v) => (t > 0.72 ? { ramp: ICE, v: 0.62 + (v < 0 ? 0.25 : -0.1), glow: true } : null) });
}
module.exports = { name: "RIMEBACK BEHEMOTH", draw };
