"use strict";
// THE LANTERNBEAK: the glowing mushrooms, before the Wall. A wader taller than a man, still as a statue; the light it hangs over the water is not a lamp.
const { Canvas, ramp, hash } = require("./kit.js");
const PLUME = ramp(["#04040e", "#0c0c28", "#1a1a4c", "#30307c", "#5c5cb8"], 9), GLOW = ramp(["#0c2c9c", "#1c7cf0", "#50e0ff", "#d8ffff", "#ffffff"], 8), BEAK = ramp(["#1c1018", "#54342c", "#a87044", "#e8b468", "#fff0b8"], 9), CAP = ramp(["#0a1470", "#1c44d8", "#40b0ff", "#c0ffff"], 8);
const LEG = ramp(["#100c18", "#302838", "#64545c", "#a89080"], 7), CLAW = ramp(["#1c1418", "#6a5850", "#e8d8b8"], 5), LAMP = ramp(["#c05808", "#ffb020", "#fff080", "#ffffff"], 6), MAW = ramp(["#24041c", "#80104c", "#f05090"], 5);

function draw() {
  const c = new Canvas(130, 122), G = 116;
  const leg = (hx, hy, kx, ky, fx, w) => { c.tube([[hx, hy, w * 2.2], [(hx + kx) / 2, (hy + ky) / 2, w * 1.4], [kx, ky, w * 1.1]], { ramp: PLUME }); c.tube([[kx, ky, w * 1.15], [(kx + fx) / 2, (ky + G) / 2, w * 0.7], [fx, G - 4, w * 0.8]], { ramp: LEG, rings: 4 }); for (const [a, b] of [[10, 0], [-13, 0], [-8, 2], [-2, 3]]) { c.tube([[fx, G - 4, w * 0.8], [fx + a * 0.55, G - 5, w * 0.7], [fx + a, G - 2 + b * 0.4, w * 0.5]], { ramp: LEG }); c.horn([fx + a, G - 2 + b * 0.4], [fx + a * 1.35, G + 1 + b * 0.3], 2.6, { ramp: CLAW }); } };
  c.dim = 0.5; leg(82, 74, 94, 90, 86, 3.2); c.dim = 1;
  // the tail and the body, all cloak
  for (const [a, b] of [[122, 84], [120, 76], [114, 90]]) c.shape([[92, 66], [(92 + a) / 2 - 2, (68 + b) / 2 - 5], [a, b], [(92 + a) / 2 - 2, (70 + b) / 2 + 5]], { ramp: PLUME, shade: (x) => 0.3 + (x - 90) * 0.01 });
  const body = c.tube([[100, 70, 8], [90, 66, 14], [76, 60, 17], [64, 50, 14], [58, 38, 10.5]], { ramp: PLUME, side: -1 });
  c.coat(body, { from: 0.0, to: 1, rows: [0.92, 0.6, 0.28, -0.04, -0.36, -0.68, -0.94], side: -1, step: 6.4, L: 13, w: 3.4, lean: -1, hard: true, ramp: PLUME, tip: GLOW, tipAt: 0.84, tipGlow: true, lum: (t, v) => 0.62 - v * 0.2 });
  // mushrooms along the back
  const mush = (x, y, r, lx, l) => { c.tube([[x + lx, y + l, 1.9], [x, y, 1.5]], { ramp: BEAK }); c.shape([[x - r, y + 2], [x - r * 0.85, y - r * 0.6], [x, y - r], [x + r * 0.85, y - r * 0.6], [x + r, y + 2], [x, y + 3.4]], { ramp: CAP, glow: true, shade: (px, py) => (py > y + 1 ? 0.98 : 0.8 - (py - y + r) * 0.05 - (px - x) * 0.035 + (hash((px / 2) | 0, (py / 2) | 0, 3) > 0.8 ? 0.3 : 0)) }); };
  mush(98, 44, 8, -6, 14); mush(110, 56, 6, -7, 9); mush(86, 34, 6, -2, 14); mush(106, 40, 4, -8, 16);
  // the folded wing, long primaries over the hip
  for (const [i, [a, b]] of [[112, 92], [108, 97], [102, 100], [95, 100]].entries()) c.shape([[70 + i, 54], [84, 58 + i * 5], [a, b], [78, 66 + i * 5]], { ramp: PLUME, shade: (x, y) => { const h = Math.hypot(x - 72, y - 56) / 56; return h > 0.8 ? { v: 0.3 + (h - 0.7) * 1.6, ramp: GLOW, glow: true } : 0.7 - h * 0.35; } });
  leg(74, 74, 82, 92, 70, 3.8);
  // the neck, bent like a spring
  const neck = c.tube([[62, 46, 10], [66, 32, 8], [58, 22, 7.4], [48, 24, 7]], { ramp: PLUME }); c.coat(neck, { from: 0, to: 1, rows: [0.8, 0.2, -0.4, -0.9], side: -1, step: 5, L: 9, w: 2.6, lean: -0.8, hard: true, ramp: PLUME, lum: (t, v) => 0.66 - v * 0.18 });
  c.scutes(neck, { from: 0.3, to: 1, n: 6, len: (t) => 15 - t * 6, w: () => 2.8, lean: -1.2, side: 1, ramp: PLUME, tip: GLOW, tipAt: 0.55, tipGlow: true, seed: 4 });
  head(c, 44, 26);
  c.ink();
  for (const [a, b] of [[10, 74], [16, 82], [24, 70], [118, 30], [124, 48], [92, 16], [104, 22], [8, 92]]) c.spark(a, b, b & 2 ? "#50e0ff" : "#d8ffff");
  return c;
}
function head(c, x, y) {
  const Q = (p, o) => c.shape(p.map(([a, b]) => [x + a, y + b]), o);
  // the boat of its bill, open, and the teeth it should not have
  Q([[-28, 12], [-8, 4], [4, 4], [4, 14], [-10, 24], [-26, 28]], { ramp: MAW, line: false, shade: (px) => 0.2 + (x - px) * 0.014 });
  Q([[8, 4], [8, 16], [-4, 26], [-20, 33], [-32, 34], [-34, 30], [-22, 27], [-8, 19], [2, 9]], { ramp: BEAK, shade: (px, py) => 0.62 - (py - y - 16) * 0.02 });
  c.teeth([x - 30, y + 29], [x - 6, y + 17], 7, 4, -1, { w: 1.2 });
  Q([[-4, 4], [-16, 8], [-28, 13], [-33, 18], [-34, 24], [-40, 18], [-40, 9], [-32, 1], [-20, -5], [-8, -8], [2, -6], [6, 0]], { ramp: BEAK, shade: (px, py) => { const a = px - x, b = py - y; return 0.98 - (b + 8 + (a > -20 ? 0 : (a + 20) * 0.6)) * 0.04 - (Math.abs(b - 2 + a * 0.36) < 0.7 && a < -6 ? 0.3 : 0) - (hash((px / 3) | 0, (py / 2) | 0, 8) > 0.82 ? 0.14 : 0); } });
  c.teeth([x - 32, y + 15], [x - 6, y + 5], 7, 4, 1, { big: [0], w: 1.2 });
  Q([[-10, -7], [-4, -14], [8, -15], [15, -8], [14, 4], [8, 9], [0, 6], [-6, 1]], { ramp: PLUME, shade: (px, py) => 0.9 - (py - y + 15) * 0.032 });
  Q([[-8, -4], [0, -8], [8, -6], [8, 0], [0, 3], [-6, 1]], { ramp: PLUME, smooth: true, shade: () => 0.02 });
  c.shape([[x - 4, y - 2], [x, y - 6], [x + 5, y - 2], [x, y + 2]], { ramp: GLOW, smooth: true, glow: true, shade: (px, py) => 1.05 - Math.hypot(px - x, py - y + 2) * 0.16 }); c.dot(x, y - 2, "#04040e"); c.dot(x, y - 3, "#04040e"); c.dot(x, y - 1, "#04040e");
  Q([[-9, -7], [-2, -13], [10, -12], [13, -7], [2, -7]], { ramp: PLUME, shade: () => 0.7 });
  // the lure
  c.tube([[x + 4, y - 13, 2], [x - 4, y - 22, 1.5], [x - 18, y - 22, 1.2], [x - 26, y - 14, 1]], { ramp: LEG });
  c.shape([[x - 32, y - 9], [x - 27, y - 15], [x - 21, y - 9], [x - 27, y - 2]], { ramp: LAMP, smooth: true, glow: true, shade: (px, py) => 1.05 - Math.hypot(px - x + 28, py - y + 10) * 0.12 });
}
module.exports = { name: "LANTERNBEAK", draw };
