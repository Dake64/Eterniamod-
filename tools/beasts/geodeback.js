"use strict";
// THE GEODEBACK: the caverns, before the Wall. A snapping tortoise old enough to have turned to stone: its shell split, and the inside is all crystal.
const { Canvas, ramp, hash } = require("./kit.js");
const ROCK = ramp(["#07070e", "#191a26", "#343648", "#5e6074", "#9698a4", "#dcdcd8"], 9), HIDE = ramp(["#0a060e", "#241a26", "#4c3c44", "#84705f", "#c8b088"], 9), GEM = ramp(["#1c0448", "#5410a8", "#a030f0", "#f070ff", "#ffd0ff", "#ffffff"], 10), BEAK = ramp(["#1c1414", "#5c4838", "#b89c70", "#f4e4b8"], 7);
const MAW = ramp(["#200410", "#7a0c28", "#e04060"], 5);

function draw() {
  const c = new Canvas(150, 100), G = 94;
  const leg = (x, y, r) => { c.tube([[x + 4, y, r], [x + 3, (y + G) / 2, r * 0.92], [x, G - 6, r * 0.86]], { ramp: HIDE, scales: 4, scaleDeep: 0.2 }); for (const h of [y + 7, y + 14]) c.shape([[x - r + 1, h], [x + 1, h - 4], [x + r, h], [x + 1, h + 4]], { ramp: ROCK, shade: (px, py) => 0.72 - (py - h) * 0.05 }); for (let i = 0; i < 4; i++) { const a = x - r + i * r * 0.5; c.tube([[a + 2, G - 4, 2.4], [a - 1, G - 3, 2], [a - 4, G + 1, 0.4]], { ramp: BEAK, gain: 1.15 }); } };
  c.dim = 0.5; leg(66, 72, 9); leg(116, 72, 9); c.dim = 1;
  c.tube([[122, 74, 6], [134, 80, 4], [142, 88, 1.4]], { ramp: HIDE, scales: 3 });
  c.tube([[118, 74, 9], [96, 78, 10], [70, 76, 10]], { ramp: HIDE });
  // the open geode
  c.shape([[56, 50], [66, 30], [84, 20], [104, 22], [120, 40], [126, 58], [58, 62]], { ramp: GEM, line: false, shade: (x, y) => 0.12 + (y - 20) * 0.006 });
  const gem = (x, y, a, l, w) => { const r = (a * Math.PI) / 180, dx = Math.cos(r), dy = -Math.sin(r), on = (h, s) => [x + dx * l * h - dy * w * s, y + dy * l * h + dx * w * s]; c.shape([on(0, -1), on(0.68, -1), on(1, -0.1), on(0.74, 1), on(0, 1)], { ramp: GEM, glow: true, shade: (px, py) => { const h = ((px - x) * dx + (py - y) * dy) / l, s = ((px - x) * -dy + (py - y) * dx) / w; return (s > 0.3 ? 0.24 : s < -0.35 ? 0.72 : 0.48) + h * 0.3 - (Math.abs(s - 0.3) < 0.14 ? -0.2 : 0); } }); };
  for (const q of [[72, 48, 128, 26, 4], [84, 44, 108, 32, 5], [98, 44, 88, 36, 6], [110, 48, 66, 30, 5], [118, 54, 44, 20, 4]]) gem(...q);
  for (const q of [[64, 54, 142, 17, 3.4], [77, 52, 120, 24, 4.4], [91, 51, 98, 27, 5], [103, 52, 78, 22, 4.4], [84, 54, 112, 14, 3], [97, 55, 90, 13, 3], [112, 56, 56, 15, 3.4]]) gem(...q);
  // the shell of rock, cracked open along the top
  const plate = (p, seed, k = 0) => { const y0 = Math.min(...p.map((q) => q[1])); c.shape(p, { ramp: ROCK, shade: (x, y) => { const f = Math.sin(x * 0.42 + seed) + Math.sin(y * 0.6 + x * 0.22 + seed * 2); return 0.86 - (y - y0) * 0.022 + k + (f > 1.1 ? 0.12 : f < -1.1 ? -0.2 : 0) - (hash(x | 0, y | 0, seed) > 0.86 ? 0.1 : 0); } }); };
  plate([[46, 64], [44, 54], [50, 44], [58, 40], [62, 47], [70, 50], [68, 58], [72, 70], [56, 74]], 1); plate([[128, 72], [134, 62], [130, 48], [122, 40], [117, 49], [110, 54], [112, 64], [106, 74], [118, 78]], 2, -0.12);
  plate([[70, 72], [67, 58], [72, 50], [82, 56], [90, 52], [92, 62], [88, 76]], 3); plate([[88, 76], [92, 61], [90, 53], [99, 57], [111, 53], [113, 64], [106, 77]], 4, -0.06);
  for (const [x, y, d, e] of [[48, 62, 34, 58], [56, 46, 46, 34], [128, 52, 140, 42], [132, 64, 145, 62], [62, 72, 54, 80], [82, 74, 78, 84], [100, 75, 100, 85], [118, 76, 124, 85]]) c.horn([x, y], [d, e], 7, { ramp: ROCK, gain: 1.2 });
  const seam = (p) => { for (let i = 0; i < p.length - 1; i++) c.line(...p[i], ...p[i + 1], i & 1 ? "#f070ff" : "#a030f0", true); }; seam([[54, 66], [59, 60], [57, 54], [62, 50]]); seam([[78, 74], [80, 67], [77, 62], [82, 58]]); seam([[98, 74], [101, 67], [99, 62]]); seam([[124, 68], [121, 62], [125, 56]]);
  leg(104, 76, 11); leg(54, 74, 12);
  // the head, on a neck that shoots out
  c.tube([[54, 70, 9], [44, 66, 8.6], [36, 62, 8.4]], { ramp: HIDE, scales: 3, rings: 5 });
  const x = 32, y = 60, Q = (p, o) => c.shape(p.map(([a, b]) => [x + a, y + b]), o);
  Q([[-20, 4], [-4, 2], [6, 2], [4, 12], [-10, 16], [-20, 14]], { ramp: MAW, line: false, shade: (px) => 0.3 + (x - px) * 0.02 });
  Q([[8, 0], [9, 10], [2, 18], [-10, 21], [-21, 19], [-24, 11], [-17, 14], [-6, 12], [2, 5]], { ramp: BEAK, shade: (px, py) => 0.66 - (py - y - 11) * 0.03 });
  Q([[-25, 13], [-28, 4], [-26, -4], [-18, -10], [-8, -14], [4, -14], [12, -6], [12, 4], [6, 7], [-2, 3], [-12, 4], [-20, 6]], { ramp: HIDE, shade: (px, py) => 0.92 - (py - y + 14) * 0.034 - (hash((px / 2) | 0, (py / 2) | 0, 3) > 0.7 ? 0.14 : 0) });
  Q([[-26, 14], [-29, 4], [-27, -4], [-20, -8], [-16, -2], [-18, 4], [-22, 7]], { ramp: BEAK });
  Q([[-15, -7], [-6, -16], [6, -17], [10, -10], [-2, -8], [-10, -5]], { ramp: ROCK, shade: (px, py) => 1 - (py - y + 17) * 0.05 });
  for (const [a, b, d, e] of [[2, -15, 6, -25], [8, -12, 17, -20], [-6, -14, -8, -21]]) c.horn([x + a, y + b], [x + d, y + e], 4.6, { ramp: GEM, glow: true });
  Q([[-16, -4], [-8, -8], [2, -8], [4, -3], [-6, 0], [-13, -1]], { ramp: HIDE, line: false, shade: () => 0 });
  Q([[-14, -3], [-8, -6], [1, -7], [-3, -3], [-9, -1]], { ramp: GEM, glow: true, line: false, shade: (px) => 1.05 - Math.abs(px - x + 9) * 0.06 }); c.dot(x - 9, y - 4, "#1c0448"); c.dot(x - 9, y - 3, "#1c0448"); c.dot(x - 9, y - 5, "#1c0448");
  // the broken edge of the beak, the crystal that grows through the cheek
  for (const [a, b, d] of [[-23, 7, 6], [-17, 6, 4], [-11, 4, 5], [-5, 3, 4]]) Q([[a - 2.4, b - 2], [a + 2.4, b - 2], [a - 0.4, b + d]], { ramp: BEAK, shade: (px) => (px - x < a ? 0.95 : 0.6) });
  for (const [a, b, d, e, w] of [[8, 4, 16, 12, 5], [6, 0, 18, 3, 4.4]]) c.horn([x + a, y + b], [x + d, y + e], w, { ramp: GEM, glow: true });
  c.ink(); for (const [a, b] of [[60, 14], [72, 8], [112, 10], [126, 22], [94, 2]]) c.spark(a, b, "#f070ff");
  return c;
}
module.exports = { name: "GEODEBACK", draw };
