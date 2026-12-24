// Revenite Cleaver -- an executioner's blade with a heart in it (D-069, reforged in D-078). A broad
// slab of revenite steel that flares to a square end; near the guard a window is cut through it and a
// green heart beats inside, its veins running up the flat with every beat. The guard's horns hook up
// toward the blade; the grip is long enough for two hands.
// Light from the top-left: the spine side (low v).
"use strict";
const F = require("../weapon-forge.js");
const N = 34;

const palette = {
  ...F.ramp("s", ["16282E", "28484A", "42716A", "6EA08E", "ACD2B6", "EAFAE0"]),   // revenite steel
  ...F.ramp("b", ["2E2430", "57463E", "8E7452", "C8AC74", "F2E0AC"]),              // old brass
  ...F.ramp("l", ["1C141E", "332632", "524250", "786474"]),                        // black leather
  O: "2EC07A", P: "7CFFB0", W: "E8FFE8",                                           // the heart (glow)
};
// the beat: how big the heart is and how far its veins are lit
const BEAT = [0, 1, 2, 1], VEIN = [4, 9, 15, 11];
const VEINS = [[[26, 0], [41, 0]], [[29.4, 0], [32.2, -2.8]], [[31.4, 0], [33.6, 2.2]], [[34.6, 0], [38.2, -3.6]], [[36.4, 0], [39.2, 2.8]]];

function draw(f) {
  const s = F.forge(N, palette);
  s.tube([[2.6, 0], [17, 0]], 1.3, F.wrap("l", 3, 4, 2));
  s.tube([[9.3, -1.4], [9.3, 1.4]], 0.8, "b");
  s.plate([[1.8, 0], [4, -2.1], [6, 0], [4, 2.1]], "b", { bevel: 1.1, face: 4 });
  s.plate([[17, -2.9], [29, -3.2], [41.4, -5.3], [43.4, -3.4], [43.2, 3.6], [41, 5.1], [29, 3.2], [17, 2.9]], "s", {
    bevel: 1.05, tones: [5, 5, 6, 6],
    face: ({ u, v, deep }) => {
      const p = u - v * 0.9;
      if (deep < 1.8 && v > 0) return "s4";                                                   // the ground edge
      if ((p > 35.4 && p < 38) || (p > 39 && p < 40)) return "s5";              // light breaking on the flat
      return u < 20.6 ? "s2" : "s4";
    },
  });
  for (const v of VEINS) s.stroke(v, "s3");
  // the veins fill from the heart outward
  for (const v of VEINS) for (let i = 1; i < v.length; i++) {
    const n = 8;
    for (let j = 0; j <= n; j++) { const u = v[i - 1][0] + ((v[i][0] - v[i - 1][0]) * j) / n, w = v[i - 1][1] + ((v[i][1] - v[i - 1][1]) * j) / n; if (u < 26 + VEIN[f]) s.dot(u, w, u > 26 + VEIN[f] - 3 ? "P" : "O"); }
  }
  // the window and the heart in it
  s.ball(23.8, 0, 3, () => "s1", { ink: 2 });
  const r = 1.75 + BEAT[f] * 0.3;
  s.ball(23.8, 0, r, ({ dv, du }) => (dv < -0.25 && Math.abs(du) < 0.6 ? "W" : dv < 0.35 ? "P" : "O"), { ink: 0 });
  // the guard: a brass block, its horns hooked up the blade
  for (const k of [-1, 1]) s.tube([[17, 0], [16.6, 3.4 * k], [18, 6 * k], [21.6, 6.6 * k]], [[0, 1.7], [4, 1.5], [7.5, 1.1], [10.5, 0.4]], "b");
  s.plate([[15, -2.4], [18.8, -2.4], [18.8, 2.4], [15, 2.4]], "b", { bevel: 1, face: 3, ink: 2 });
  return s.g;
}

module.exports = {
  name: "ReveniteCleaver",
  sprites: [{ path: "Content/Items/Weapons/Warrior/ReveniteCleaver", W: N, H: N, frames: 4, ticks: 10, palette, dark: "080E14", rim: [0.6, 0.78], glow: "OPW", draw }],
};
