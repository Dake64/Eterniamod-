// Exsanguinator -- a syringe the size of a sword (D-069, reforged in D-078). A thumb ring and a rod for
// a grip, finger flanges for a guard, a wide barrel of teal glass held in steel bands, its measure
// marked, and a long needle cut on the slant whose point burns with spectral light. Each frame is a
// fuller barrel: the moves draw the one that matches the blood it holds.
// Light from the top-left: the spine side (low v).
"use strict";
const F = require("../weapon-forge.js");
const N = 34;

const palette = {
  ...F.ramp("s", F.METAL.steel),
  ...F.ramp("g", ["16464E", "2A7A7C", "58B4AA", "98E4D4", "E4FFF6"]),              // the glass
  B: "B8142C", C: "F0404C", D: "FF9C90",                                           // the blood (glow)
  T: "6CF4E4", W: "F0FFFC",                                                       // the spectral point (glow)
};
const FROM = 18.2, TO = 32.6;

function draw(f) {
  const s = F.forge(N, palette);
  const level = FROM + 2.4 + f * 3.7;                                              // the blood rises toward the needle
  // the thumb ring and the rod
  s.tube([[7, 0], [18, 0]], 1, ({ t, d }) => "s" + (d < -0.4 ? 5 : d < 0.4 ? 3 : 2));
  s.lay((u, v) => { const m = Math.hypot(u - 5.2, v); return m <= 2.75 && m >= 1.35 ? "s" + F.roundTone((u - 5.2) / 3, v / 3) : ""; });
  // the needle
  s.blade({ path: [[33, 0], [46.6, 0]], wide: [[[0, 1.1], [10, 1], [13.6, 1]], [[0, 1.1], [9.6, 1], [13.6, -0.9]]], skin: ({ t, d, long }) => (long - t < 2.4 ? (f % 2 ? "T" : "W") : long - t < 4.4 ? "T" : d < -0.4 ? "s6" : d < 0.4 ? "s4" : "s2") });
  s.plate([[32.6, -2], [36.6, -1.3], [36.6, 1.3], [32.6, 2]], "s", { bevel: 0.75, face: 4 });
  // the barrel
  s.blade({
    path: [[FROM, 0], [TO, 0]], wide: [3.4, 3.4],
    skin: ({ d, u }) => {
      if (d < -2.6) return "g5";
      if (d > 2.6) return "g2";
      const wet = u < level;
      if (d < -1.6 && d > -2.5) return wet ? "D" : "g5";                                    // the light down the glass
      if (d > 0.9 && F.mod(Math.round((u - FROM) * 1.4142), 5) === 0) return "g5";           // its marks
      if (wet) return level - u < 0.9 ? "C" : d < 0 ? "C" : "B";
      return d < 0 ? "g4" : "g3";
    },
  });
  // the bands and the flanges
  s.tube([[TO, -3.7], [TO, 3.7]], 0.95, "s");
  s.tube([[FROM - 0.6, -6.6], [FROM, -3], [FROM, 3], [FROM - 0.6, 6.6]], [[0, 1.4], [3.6, 1], [9.6, 1], [13.2, 1.4]], "s");
  return s.g;
}

module.exports = {
  name: "Exsanguinator",
  sprites: [{ path: "Content/Items/Weapons/Warrior/Exsanguinator", W: N, H: N, frames: 4, ticks: 9, palette, dark: "08141C", rim: [0.6, 0.78], glow: "BCDTW", draw }],
};
