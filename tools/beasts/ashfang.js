"use strict";
// THE ASHFANG WYVERN: the Underworld. It stalks low, its jaws already burning: obsidian plates split by lava, bone spikes, wings that are a furnace.
const { Canvas, ramp, hash } = require("./kit.js");
const HIDE = ramp(["#07050f", "#15101f", "#272036", "#413a58", "#6c6888", "#a8a8c4"], 9), BELLY = ramp(["#3a0a10", "#7c1c14", "#c24418", "#f08a30", "#ffd080"], 8);
const LAVA = ramp(["#8a1408", "#e03a0c", "#ff8418", "#ffd048", "#fffbd0"], 7), SKIN = ramp(["#1c0416", "#4a0a1c", "#8c161a", "#d23c14", "#ff7e1c", "#ffc24a", "#fff0a0"], 9);
const SPIKE = ramp(["#3a2026", "#6e463e", "#b08a66", "#ecd8a6", "#fffbe6"], 7), BONE = ramp(["#0a0712", "#1c1628", "#3a3148", "#6a607c"], 7), MAW = ramp(["#2a0410", "#7a0c14", "#d83a1c"], 5);

function draw() {
  const c = new Canvas(196, 128);
  const cracks = (seed) => (t, v, lum, q) => {
    const w = Math.sin(q.u * 0.42 + seed) * 0.3 + Math.sin(q.u * 1.05 + seed * 2) * 0.2, a = Math.abs(v + 0.05 - w);
    if (v < 0.4 && a < 0.1 && Math.sin(q.u * 0.21 + seed * 3) > -0.35) return { ramp: LAVA, v: 0.86 - a * 4, glow: true };
    if (v < 0.4 && a < 0.2 && Math.sin(q.u * 0.21 + seed * 3) > -0.35) return { ramp: LAVA, v: 0.05 };
    return null;
  };
  const heat = (x, y, d, near, v) => ({ v: 0.12 + d * 0.62 + Math.min(near, 5) * 0.05 - (near < 1.3 ? 0.14 : 0) + (hash((x / 3) | 0, (y / 2) | 0, 4) - 0.5) * 0.08, ramp: SKIN });
  const L = { ramp: HIDE, belly: undefined, claw: SPIKE, toe: 11 };
  c.dim = 0.5;
  c.wing({ shoulder: [84, 58], elbow: [80, 36], wrist: [56, 18], tips: [[70, 2], [96, 5], [112, 18], [114, 36]], root: [104, 60], sag: 0.22, ramp: SKIN, bone: BONE, arm: 4, finger: 1.6, paint: heat, claw: SPIKE });
  c.leg([134, 70], [127, 88], [146, 101], [137, 117], [11, 6.4, 3.8], L);
  c.dim = 1;
  const tail = c.tube([[128, 66, 13], [146, 74, 9.5], [162, 76, 7], [176, 68, 5.4], [182, 54, 4.4]], { ramp: HIDE, belly: BELLY, bellyAt: 0.5, scales: 3, plates: 5, paint: cracks(1) });
  c.scutes(tail, { from: 0.02, to: 0.9, n: 9, len: (t) => 15 - t * 6, w: (t) => 5 - t * 1.6, lean: 0.8, ramp: HIDE, tip: SPIKE, tipAt: 0.5, seed: 3 });
  // the mace: a knot of slag and spikes
  for (const [a, b, w] of [[192, 40, 6], [170, 38, 6], [181, 32, 6.4], [193, 54, 5], [168, 50, 5]]) c.tube([[181, 49, w / 2], [(181 + a) / 2, (49 + b) / 2, w / 2.4], [a, b, 0.5]], { ramp: SPIKE, gain: 1.15 });
  c.tube([[181, 56, 5], [181, 48, 7.4], [181, 42, 5]], { ramp: HIDE, paint: cracks(0.6) });
  const body = c.tube([[132, 66, 13], [118, 62, 16], [100, 62, 17.5], [82, 62, 19], [68, 64, 14.5], [56, 70, 10.5], [47, 76, 9]], { ramp: HIDE, belly: BELLY, bellyAt: 0.46, side: -1, scales: 3, plates: 5, paint: cracks(4.4) });
  c.scutes(body, { from: 0.0, to: 0.97, n: 13, len: (t) => 15 + 8 * Math.sin(t * 3), w: (t) => 6.4 - t * 2, lean: -0.8, side: 1, ramp: HIDE, tip: SPIKE, tipAt: 0.52, seed: 9 });
  c.leg([120, 70], [104, 88], [124, 100], [112, 119], [13.5, 7.4, 4.4], { ...L, paint: cracks(2.6), over: (s) => c.scutes(s, { from: 0.02, to: 0.8, n: 6, len: () => 11, w: () => 5, lean: 0.8, side: 1, sink: 0.3, ramp: HIDE, tip: SPIKE, tipAt: 0.62, seed: 21 }) });
  c.wing({ shoulder: [88, 58], elbow: [110, 36], wrist: [94, 10], tips: [[134, 3], [160, 12], [174, 30], [166, 48], [142, 58]], root: [122, 56], sag: 0.2, ramp: SKIN, bone: BONE, arm: 5.4, finger: 1.9, boneScales: 3, paint: heat });
  c.horn([95, 11], [82, 3], 5, { ramp: SPIKE, bend: -2 }); c.horn([96, 13], [84, 15], 4, { ramp: SPIKE, bend: -1 }); c.horn([110, 37], [120, 28], 5, { ramp: SPIKE, bend: 2 });
  head(c, 47, 76);
  c.ink();
  for (const [a, b, k] of [[6, 88, 1], [9, 96, 0], [3, 80, 0], [14, 104, 1], [2, 94, 1], [140, 66, 0], [150, 4, 0], [178, 20, 1], [184, 28, 0]]) c.spark(a, b, k ? "#ffd048" : "#ff7a18");
  return c;
}

// The head, its jaw's hinge at (x, y): low and long, the furnace showing between the teeth.
function head(c, x, y) {
  const H = (p, o) => c.tube(p.map(([a, b, r]) => [x + a * 0.92, y + b * 0.92, r]), { ramp: SPIKE, gain: 1.15, ...o });
  // the crown of horns, swept back
  H([[0, -8, 3], [12, -10, 2.4], [22, -5, 0.5]]); H([[2, -13, 3.8], [16, -20, 3.2], [30, -20, 2], [38, -13, 0.5]], { rings: 4 }); H([[-6, -15, 3], [4, -25, 2.3], [16, -31, 0.5]], { rings: 4 });
  c.jaws(x, y, 0.92, { ramp: HIDE, belly: BELLY, maw: MAW, brow: BONE, fire: LAVA, eye: ["#fffbd0", "#ffd048", "#e03a0c"], nostril: "#ff8418" });
  H([[-26, 26, 1.6], [-30, 33, 0.4]]); H([[-15, 23, 1.6], [-17, 31, 0.4]]);
  // the cracks across its cheek, the nostril, the ridge of the brow
  const crack = (p) => { for (let i = 0; i < p.length - 1; i++) c.line(x + p[i][0], y + p[i][1], x + p[i + 1][0], y + p[i + 1][1], i & 1 ? "#ffd048" : "#ff8418", true); };
  crack([[3, -12], [0, -7], [3, -3], [0, 1]]); crack([[-30, -6], [-26, -3], [-22, -4], [-18, 0]]);
  H([[-29, -8, 2.6], [-34, -16, 2], [-33, -23, 0.5]]); H([[-37, -7, 1.8], [-42, -12, 0.4]]); H([[-10, -16, 2], [-10, -23, 0.4]]);
}
module.exports = { name: "ASHFANG WYVERN", draw };
