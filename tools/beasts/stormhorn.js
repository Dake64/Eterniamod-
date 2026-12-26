"use strict";
// THE STORMHORN TYRANT: the jungle. It lowers its head and the sky answers: a hook of bone with the storm inside, a torn sail that stores every bolt.
const { Canvas, ramp, hash, tiger } = require("./kit.js");
const HIDE = ramp(["#03060e", "#07151f", "#0c2a34", "#14463f", "#2a7258", "#74c08a"], 9), BELLY = ramp(["#2a2016", "#6a5630", "#b49c5c", "#f0e2a4"], 8), GOLD = ramp(["#3a1c08", "#8a4a0c", "#dc9014", "#ffd23c", "#fff6a8"], 8);
const BOLT = ramp(["#b87808", "#ffc81c", "#fff25c", "#ffffd8", "#ffffff"], 7), HORN = ramp(["#1c1420", "#54404a", "#9c8070", "#e4cc9c", "#fffbe0"], 8), SAIL = ramp(["#10041e", "#2c0c46", "#5a1a72", "#a0308c", "#f0609c"], 8), BONE = ramp(["#060c12", "#142832", "#2c4c54", "#5c8480"], 7), MAW = ramp(["#2a0410", "#8a1024", "#e84848"], 5);

function draw() {
  const c = new Canvas(206, 136), G = 128;
  const skin = (seed, reach = 0.35) => (t, v, lum, q) => { const d = tiger(q.u, -v * (reach > 1 ? 1 : -1), 11, 4.2, reach, seed); if (d > 1.1) return { ramp: GOLD, v: lum * 0.9 + 0.1 }; if (d > 0) return { ramp: HIDE, v: 0.04 }; return null; };
  const L = { ramp: HIDE, claw: HORN, toe: 13, paint: skin(5, 1.3) };
  c.dim = 0.5; c.leg([134, 72], [128, 92], [148, 106], [139, G], [13, 7.6, 4.8], L); c.tube([[78, 76, 4.4], [70, 86, 3.2], [62, 86, 2.4]], { ramp: HIDE }); c.dim = 1;
  // the sail, torn, with the lightning in its spines
  const T = [[150, 50], [140, 30], [126, 14], [110, 5], [94, 5], [80, 14], [70, 28]], top = [];
  T.forEach((q, i) => { top.push(q); if (i < T.length - 1) { const n = T[i + 1], m = [(q[0] + n[0]) / 2, (q[1] + n[1]) / 2]; top.push([m[0] + 3, m[1] + 9 + 5 * hash(i, 4)], [m[0] - 1, m[1] + 6], [m[0] - 3, m[1] + 11 * hash(i, 9) + 4]); } });
  c.shape([[156, 62], ...top, [62, 52], [100, 66]], { ramp: SAIL, shade: (x, y) => 0.98 - (y - 6) * 0.017 - (hash((x / 2) | 0, (y / 3) | 0, 3) > 0.8 ? 0.1 : 0) });
  T.forEach(([x, y], i) => { const b = [138 - i * 11, 56]; c.tube([[b[0], b[1], 2.6], [(b[0] + x) / 2 + 2, (b[1] + y) / 2, 1.9], [x, y - 3, 0.6]], { ramp: HORN, gain: 1.15, paint: (t, v) => (t > 0.55 ? { ramp: BOLT, v: 0.5 + t * 0.45, glow: true } : null) }); });
  const tail = c.tube([[134, 66, 15], [152, 68, 11.5], [170, 66, 8.4], [186, 58, 5.4], [200, 44, 2]], { ramp: HIDE, belly: BELLY, bellyAt: 0.5, scales: 3, plates: 5, paint: skin(2) });
  c.scutes(tail, { from: 0.16, to: 0.98, n: 10, len: (t) => 13 - t * 5, w: (t) => 4.4 - t * 1.6, lean: 0.8, ramp: BONE, tip: HORN, tipAt: 0.45, seed: 4 });
  c.tube([[138, 66, 14], [122, 62, 19], [102, 62, 21], [84, 62, 18], [68, 64, 14.5], [56, 68, 12]], { ramp: HIDE, belly: BELLY, bellyAt: 0.42, side: -1, scales: 3, plates: 5, paint: skin(8) });
  c.leg([124, 72], [106, 94], [128, 108], [115, G + 1], [16, 8.8, 5.4], { ...L, over: (s) => c.scutes(s, { from: 0.02, to: 0.75, n: 6, len: () => 9, w: () => 4.6, lean: 0.8, side: -1, sink: 0.35, ramp: BONE, tip: HORN, tipAt: 0.6, seed: 12 }) });
  c.tube([[82, 76, 5.4], [74, 88, 4], [64, 90, 3]], { ramp: HIDE, paint: skin(3) }); for (const [a, b] of [[56, 86], [55, 92], [58, 97]]) c.tube([[65, 90, 2], [(65 + a) / 2, (90 + b) / 2 - 1, 1.5], [a, b, 0.4]], { ramp: HORN, gain: 1.2 });
  // the collar of spines behind the skull
  const nape = c.tube([[72, 58, 9], [62, 60, 10], [54, 66, 9]], { ramp: HIDE }); c.scutes(nape, { from: 0, to: 0.9, n: 5, len: () => 21, w: () => 4.6, lean: -0.9, side: 1, ramp: BONE, tip: GOLD, tipAt: 0.55, seed: 6 });
  const x = 53, y = 74, H = (p, o) => c.tube(p.map(([a, b, r]) => [x + a, y + b, r]), { ramp: HORN, gain: 1.15, ...o });
  H([[2, -12, 4.2], [16, -18, 3.4], [30, -16, 2], [38, -8, 0.5]], { rings: 5 });
  c.jaws(x, y, 1, { ramp: HIDE, belly: BELLY, maw: MAW, brow: GOLD, eye: ["#ffffff", "#fff25c", "#ffb010"], tooth: 4.6, skin: (a, b) => (a > -8 && b > -12 && Math.sin(a * 0.9 + b * 0.35) > 0.62 ? GOLD : null) });
  // the horn
  H([[-20, -8, 7], [-34, -18, 6.4], [-42, -34, 5], [-38, -50, 3], [-26, -58, 0.6]], { rings: 6, paint: (t, v, lum, q) => { const w = Math.sin(q.u * 0.6) * 0.3; return t > 0.24 && Math.abs(v - w) < 0.2 + t * 0.18 ? { ramp: BOLT, v: 0.55 + t * 0.4, glow: true } : null; } });
  H([[-36, -8, 2.6], [-43, -14, 1.8], [-44, -20, 0.4]]);
  // the arcs that jump from it
  const Z = (p) => { for (let i = 0; i < p.length - 1; i++) c.line(...p[i], ...p[i + 1], i % 2 ? "#ffffd8" : "#fff25c", true); };
  c.ink();
  const arc = (p) => { for (let i = 0; i < p.length - 1; i++) { const n = Math.max(Math.abs(p[i + 1][0] - p[i][0]), Math.abs(p[i + 1][1] - p[i][1])); for (let k = 0; k <= n; k++) c.spark(p[i][0] + ((p[i + 1][0] - p[i][0]) * k) / n, p[i][1] + ((p[i + 1][1] - p[i][1]) * k) / n, k & 1 ? "#ffffd8" : "#ffe23c"); } };
  arc([[30, 14], [38, 10], [36, 5], [46, 2]]); arc([[8, 28], [3, 22], [7, 17], [2, 9]]); arc([[32, 20], [44, 26], [50, 20], [62, 24], [70, 18]]); arc([[108, 2], [102, 7], [98, 1]]); arc([[4, 46], [1, 54], [5, 58], [2, 66]]);
  return c;
}
module.exports = { name: "STORMHORN TYRANT", draw };
