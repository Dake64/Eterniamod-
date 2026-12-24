// Training Blade -- the Warrior's first sword (D-069, reforged in D-078). An oak waster that has seen
// many duels: a crack across the blade bound with cord, a pegged wooden crossguard, a grip wound in
// cloth and a red ribbon tied to the guard that flutters as it is carried.
// Light from the top-left: the spine side (low v).
"use strict";
const F = require("../weapon-forge.js");
const N = 26;

const palette = {
  ...F.ramp("w", F.METAL.wood),
  ...F.ramp("c", ["4A3A40", "8A7468", "C2AC8C", "EADCB6"]),               // cloth and cord
  ...F.ramp("r", ["4A1020", "8C1E2C", "D03C3A", "FF7C5C"]),               // the ribbon
  W: "FFF6D8",                                                            // the glint (glow)
};
// the ribbon's two tails, frame by frame: how far each step swings
const SWAY = [[0, 0, 1, 1, 0], [0, 1, 1, 0, 0], [0, 0, -1, -1, 0], [0, -1, 0, 0, 1]];

function draw(f) {
  const s = F.forge(N, palette);
  s.tube([[2.6, 0], [12, 0]], 1.25, F.wrap("c", 2.9, 4, 2));
  s.ball(3.9, 0, 1.75, "w");
  s.blade({
    path: [[12, 0], [34.4, 0]], wide: [[[0, 2.2], [18, 2.2], [20.6, 1.6], [22.4, 0.6]], [[0, 2.2], [19, 2.2], [21.4, 1.4], [22.4, 0.6]]],
    skin: ({ t, d, a, b }) => {
      if (d < -a + 0.75) return t < 3 ? "w4" : "w5";
      if (d > b - 0.75) return "w2";
      if (t >= 9.6 && t < 13.8) return F.mod(Math.round((t + d) * 1.4142), 4) < 2 ? "c1" : d < 0.2 ? "c4" : "c3";     // the cord that holds the crack
      if (Math.abs(d - 0.7) < 0.4 && ((t > 4 && t < 8.6) || (t > 15 && t < 18))) return "w2";  // the grain
      return t < 2 ? "w2" : d < 0.2 ? "w4" : "w3";
    },
  });
  // the crossguard, a peg through it
  s.tube([[12.2, -5], [11.6, 0], [12.2, 5]], [[0, 1.5], [5, 1.3], [10, 1.5]], "w");
  s.dot(11.7, 0, "c4");
  // the ribbon, knotted on the guard's lower arm
  const [kx, ky] = [12, 19];
  for (let i = 0; i < 5; i++) { const x = kx + SWAY[f][i]; s.at(x, ky + i, i === 0 ? "r2" : "r3"); s.at(x + 1, ky + i, i === 4 ? "r2" : i === 1 ? "r4" : "r3"); }
  if (f === 1) s.dot(27, -1.4, "W"); if (f === 2) { s.dot(31, -1.4, "W"); }
  return s.g;
}

module.exports = {
  name: "TrainingBlade",
  sprites: [{ path: "Content/Items/Weapons/Warrior/TrainingBlade", W: N, H: N, frames: 4, ticks: 10, palette, dark: "1C1018", rim: [0.6, 0.78], glow: "W", draw }],
};
