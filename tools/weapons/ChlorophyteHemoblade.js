// Chlorophyte Hemoblade -- a seed blade made to spin (D-069, reforged in D-078). One great living leaf,
// widest past its middle, with a second, smaller leaf at the other end to balance it, and two more
// curled at the guard. A red midrib and red side veins, for it drinks blood; they fill from the root
// outward with every beat. A twisted stem to hold it by.
// Light from the top-left: the spine side (low v).
"use strict";
const F = require("../weapon-forge.js");
const N = 34;

const palette = {
  ...F.ramp("g", ["0E3028", "1C5630", "34862E", "68B838", "A8E050", "E4FA98"]),    // the leaf
  ...F.ramp("h", ["1E2A1C", "3E5626", "6E8636", "A6B458"]),                        // the stem
  r: "8E1430",                                                                    // a vein at rest
  R: "E82C44", S: "FF8A78",                                                       // blood (glow)
};
const LONG = 29.6;
const half = (t) => (t < 2 ? 0.8 + t * 0.4 : 1.6 + 4 * Math.sin(Math.min(1, (t - 2) / 22) * 1.95) * (t > 15 ? Math.max(0, 1 - Math.pow((t - 15) / 14.6, 2.1)) : 1) - (t < 15 ? 0 : 0));

function draw(f) {
  const s = F.forge(N, palette);
  const beat = [5, 13, 22, 30][f];
  // the stem
  s.tube([[7, 0], [16, 0]], 1.2, F.wrap("h", 3.1, 4, 2));
  // the small leaf that balances it
  s.blade({ path: [[8, 0], [2.2, 0]], wide: [[[0, 0.6], [2.4, 2], [5.8, 0.1]], [[0, 0.6], [2.4, 2], [5.8, 0.1]]], skin: ({ d }) => (Math.abs(d) < 0.4 ? "r" : d > 0 ? "g4" : "g2") });
  // the leaf
  s.blade({
    path: [[15.6, 0], [28, -0.8], [38, -0.4], [44.6, 0]], wide: [(t) => half(t) + (F.mod(t, 3.6) < 1.2 && t > 6 && t < 25 ? 0.75 : 0), (t) => half(t) + (F.mod(t + 1.6, 3.6) < 1.2 && t > 6 && t < 25 ? 0.75 : 0)],
    skin: ({ t, d, a, b, long }) => {
      const w = d < 0 ? a : b, e = Math.abs(d);
      if (e < 0.42) return t < beat - 4 ? "R" : t < beat ? "S" : "r";                       // the midrib
      const vein = F.mod(t - e * 1.25 + 0.4, 5.6);                                          // the side veins, running forward
      if (vein < 0.75 && t > 4 && e < w - 1.1 && long - t > 3) return t - e * 1.25 < beat - 4 ? "R" : "r";
      if (e > w - 0.8) return d < 0 ? "g6" : "g3";                                          // the margin
      const mid = vein > 2 && vein < 4.4;                                                   // each panel rises between its veins
      return d < 0 ? (mid ? "g5" : "g4") : mid ? "g4" : "g3";
    },
  });
  // the curled leaves of the guard
  for (const k of [-1, 1]) s.tube([[15.4, 0.8 * k], [14.4, 4 * k], [16.8, 6.6 * k], [19.6, 5.6 * k]], [[0, 1.2], [4, 1.7], [8, 1], [11, 0.3]], "g");
  s.ball(15.2, 0, 1.9, "g"); s.dot(15.2, 0, f > 1 ? "S" : "R");
  return s.g;
}

module.exports = {
  name: "ChlorophyteHemoblade",
  sprites: [{ path: "Content/Items/Weapons/Warrior/ChlorophyteHemoblade", W: N, H: N, frames: 4, ticks: 9, palette, dark: "06140E", rim: [0.6, 0.78], glow: "RS", draw }],
};
