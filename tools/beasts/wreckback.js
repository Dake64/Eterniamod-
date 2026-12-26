"use strict";
// THE WRECKBACK CRAB: the ocean, before the Wall. It outgrew every shell on the beach, so it took a ship.
const { Canvas, ramp, hash } = require("./kit.js");
const SHELL = ramp(["#14040c", "#400c18", "#8c1c1c", "#e0482c", "#ff9a58", "#ffe0b0"], 9), UNDER = ramp(["#3a2028", "#8c5c50", "#d8b088", "#fff0d0"], 7), WOOD = ramp(["#080608", "#1c1414", "#3c2a22", "#644a34", "#94744c"], 9), SAIL = ramp(["#1c1c2c", "#4c4c5c", "#94948c", "#dcd4b8"], 8);
const LAMP = ramp(["#0c5c3c", "#20c078", "#90ffc0", "#ffffff"], 6), GOLD = ramp(["#4a2408", "#b06c14", "#ffcc40", "#fffbc0"], 6), WEED = ramp(["#04180c", "#0c3c20", "#20743c", "#60b858"], 6);

function draw() {
  const c = new Canvas(166, 124), G = 116;
  const leg = (p, k = 1) => { const s = c.tube(p.map(([x, y], i) => [x, y, [5.6, 5, 3.4, 0.6][i] * k]), { ramp: SHELL, rings: 9 }); c.scutes(s, { from: 0.1, to: 0.7, n: 4, len: () => 5 * k, w: () => 2, lean: 0.4, side: -1, ramp: SHELL, tip: UNDER, tipAt: 0.5, seed: 3 }); };
  c.dim = 0.5; leg([[104, 90], [122, 76], [132, 92], [138, G - 2]], 0.9); leg([[74, 92], [62, 82], [54, 98], [50, G - 2]], 0.9); leg([[96, 92], [108, 84], [114, 100], [116, G - 2]], 0.9); c.dim = 1;
  // the mast, the torn sail
  c.tube([[112, 50, 3.4], [118, 26, 2.8], [122, 6, 2.2]], { ramp: WOOD, rings: 7 }); c.tube([[104, 14, 1.8], [122, 17, 2], [144, 14, 1.6]], { ramp: WOOD });
  c.shape([[106, 16], [124, 19], [143, 16], [150, 30], [146, 38], [152, 50], [143, 45], [138, 54], [131, 42], [125, 50], [120, 38], [112, 42], [110, 30]], { ramp: SAIL, shade: (x, y) => 0.92 - (y - 16) * 0.012 - Math.abs(Math.sin(x * 0.28 + y * 0.05)) * 0.2 - (Math.hypot(x - 133, y - 30) < 3.4 ? 0.7 : 0) });
  // the hull, bow up: planks, ribs, a hole with something in it
  const hull = [[54, 74], [50, 58], [40, 44], [26, 34], [22, 28], [40, 32], [64, 42], [92, 48], [122, 48], [148, 44], [152, 58], [146, 76], [132, 90], [104, 96], [74, 92]];
  c.shape(hull, { ramp: WOOD, shade: (x, y) => { const w = y - 34 - Math.sin((x - 20) * 0.022) * 14, row = Math.floor(w / 6.4), f = ((w % 6.4) + 6.4) % 6.4, seam = f < 1, but = Math.abs(((x + row * 17) % 34) - 17) < 0.7; return 0.84 - (y - 34) * 0.0092 + (f < 2.2 ? 0.16 : f > 5.2 ? -0.1 : 0) - (seam || but ? 0.5 : 0) + (hash((x / 5) | 0, row, 3) - 0.5) * 0.2 - (hash((x / 3) | 0, y | 0, 6) > 0.86 ? 0.12 : 0); } });
  c.tube([[24, 29, 2.4], [44, 36, 2.8], [68, 45, 3], [94, 51, 3], [122, 51, 3], [150, 46, 2.6]], { ramp: GOLD, gain: 0.9, paint: (t, v, lum, q) => (Math.floor(q.u / 4) % 2 ? { ramp: WOOD, v: lum } : null) });
  c.tube([[24, 30, 3], [40, 46, 3.4], [50, 60, 3.6], [55, 76, 3.6]], { ramp: WOOD, gain: 1.15 });
  c.tube([[25, 29, 2.6], [12, 20, 1.8], [2, 10, 0.8]], { ramp: WOOD, rings: 5 });
  c.shape([[104, 62], [112, 57], [122, 60], [128, 58], [130, 68], [124, 76], [114, 74], [106, 78], [102, 70]], { ramp: WOOD, shade: () => 0 }); for (const [a, b] of [[112, 67], [119, 66]]) { c.dot(a, b, "#90ffc0", true); c.dot(a + 1, b, "#90ffc0", true); c.dot(a, b + 1, "#20c078", true); }
  for (const [x, y, l] of [[70, 47, 16], [78, 49, 24], [86, 50, 12], [136, 49, 18], [143, 48, 26], [94, 51, 9]]) c.tube([[x, y, 2], [x + 2, y + l * 0.5, 1.8], [x - 1, y + l, 0.6]], { ramp: WEED });
  for (const [x, y, r] of [[62, 66, 4], [68, 72, 3], [90, 84, 3.6], [140, 72, 3.4]]) c.shape([[x - r, y + r * 0.6], [x - r * 0.4, y - r], [x + r * 0.5, y - r], [x + r, y + r * 0.6]], { ramp: UNDER, shade: (px, py) => (Math.hypot(px - x, py - y + r * 0.7) < r * 0.4 ? 0 : 0.8 - (py - y) * 0.08) });
  // the lantern at the bow
  c.line(14, 21, 14, 26, "#94744c"); c.shape([[9, 27], [14, 24], [19, 27], [19, 37], [14, 40], [9, 37]], { ramp: LAMP, glow: true, shade: (x, y) => 1.05 - Math.hypot(x - 14, y - 32) * 0.12 }); for (const y of [27, 37]) c.line(9, y, 19, y, "#4a2408"); c.line(9, 27, 9, 37, "#4a2408"); c.line(19, 27, 19, 37, "#4a2408"); c.line(14, 27, 14, 37, "#20c078", true);
  // the crab
  c.tube([[96, 94, 9], [80, 90, 14], [64, 88, 14], [52, 90, 10]], { ramp: SHELL, belly: UNDER, bellyAt: 0.5, side: -1, plates: 5, scales: 5 });
  for (const [x, y, d, e] of [[60, 76, 54, 68], [70, 75, 67, 66], [80, 77, 80, 68]]) c.horn([x, y], [d, e], 5, { ramp: SHELL, gain: 1.25 });
  leg([[96, 94], [112, 82], [124, 98], [128, G + 1]]); leg([[86, 96], [98, 88], [104, 104], [104, G + 1]]); leg([[70, 98], [78, 94], [82, 108], [80, G + 1]], 0.92);
  // the mouth, all plates; the eyes on their stalks
  for (const [a, b, d, e] of [[52, 94, 44, 104], [56, 97, 51, 108], [61, 98, 59, 109]]) c.tube([[a, b, 3], [(a + d) / 2 - 1, (b + e) / 2, 2.2], [d, e, 0.6]], { ramp: UNDER });
  for (const [a, b, d, e] of [[60, 80, 56, 64], [50, 82, 42, 68]]) { c.tube([[a, b, 2.6], [d, e, 2]], { ramp: SHELL }); c.shape([[d - 5, e - 2], [d, e - 7], [d + 5, e - 2], [d, e + 3]], { ramp: LAMP, smooth: true, glow: true, shade: (x, y) => 1.1 - Math.hypot(x - d + 1, y - e + 3) * 0.17 }); c.line(d - 1, e - 4, d - 1, e - 1, "#04180c"); c.horn([d + 2, e - 5], [d + 5, e - 11], 3, { ramp: SHELL, gain: 1.2 }); }
  // the claws: one to hold, one to crush
  const claw = (x, y, s, arm) => { c.tube(arm, { ramp: SHELL, rings: 8 }); const on = (a, b) => [x + a * s, y + b * s];
    c.shape([on(8, 4), on(4, 12), on(-10, 16), on(-26, 14), on(-32, 8), on(-22, 9), on(-12, 6), on(-2, 2)], { ramp: SHELL, shade: (px, py) => 0.62 - (py - y - 6 * s) * 0.03 / s });
    c.teeth(on(-24, 10), on(-6, 6), 5, 3 * s, -1, { ramp: UNDER, w: 1.6 * s });
    c.shape([on(12, 0), on(10, -12), on(0, -19), on(-14, -18), on(-26, -10), on(-34, 2), on(-24, -1), on(-14, 1), on(-4, 3), on(6, 8)], { ramp: SHELL, shade: (px, py) => { const a = (px - x) / s, b = (py - y) / s; return 0.96 - (b + 19) * 0.028 - Math.max(0, -a - 16) * 0.012 - (hash((px / 2) | 0, (py / 2) | 0, 4) > 0.84 ? 0.16 : 0); } });
    c.teeth(on(-28, 0), on(-6, 2), 5, 3.4 * s, 1, { ramp: UNDER, big: [1], w: 1.8 * s });
    for (const [a, b, d, e] of [[4, -17, 8, -27], [-6, -19, -7, -28], [-17, -16, -22, -24]]) c.horn(on(a, b), on(d, e), 5.4 * s, { ramp: SHELL, gain: 1.25 }); };
  c.dim = 0.66; claw(40, 82, 0.66, [[58, 88, 5], [48, 78, 4.4], [42, 82, 4]]); c.dim = 1;
  claw(38, 98, 1.06, [[62, 94, 7], [54, 102, 6.6], [44, 98, 6]]);
  c.ink(); for (const [a, b] of [[4, 40], [24, 44], [8, 50], [22, 18]]) c.spark(a, b, "#90ffc0");
  return c;
}
module.exports = { name: "WRECKBACK CRAB", draw };
