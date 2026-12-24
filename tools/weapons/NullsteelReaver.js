// Nullsteel Reaver -- a blade broken in four that the void still holds in line (D-069, reforged in
// D-078). Four clean shards of black steel, cut on the slant, each drifting on its own beat; where they
// part you see what is between them, violet light white at its heart. A crumb of steel that never fell.
// A guard like a broken crown round a hole in the world.
// Light from the top-left: the spine side (low v).
"use strict";
const F = require("../weapon-forge.js");
const N = 30;

const palette = {
  ...F.ramp("k", ["15101F", "2A2440", "464064", "706C94", "AEB0CE", "E8EAF8"]),    // nullsteel
  ...F.ramp("l", ["181020", "30203C", "543A62", "80608C"]),                        // the grip
  V: "7A20D8", H: "C060FF", W: "FCE8FF",                                           // the void (glow)
};
const CUT = [15, 21.4, 28.2, 34.6, 40], SLANT = 0.75, GAP = 1.15;
const DRIFT = [[0, 0, 0, 0], [0, 0.71, -0.71, 0], [0, 0.71, -0.71, 0.71], [0, 0, 0, 0.71]], PART = [0, 0, 0.71, 0.71];

function draw(f, hilt) {
  const s = F.forge(N, palette);
  s.tube([[4, 0], [12, 0]], 1.2, F.wrap("l", 2.83, 4, 2));
  s.plate([[1.8, 0], [4, -2.1], [6, 0], [4, 2.1]], "k", { bevel: 1.1, face: 4 });
  if (!hilt) {
  // the void: a blade of light, narrower than the steel round it
  s.blade({ path: [[14, 0], [39.8, 0]], wide: [[[0, 2.2], [20, 2], [26.6, 0]], [[0, 2.2], [20, 2], [26.6, 0]]], skin: ({ d }) => (Math.abs(d) < 0.4 ? "W" : Math.abs(d) < 1.2 ? "H" : "V") });
  // the shards
  for (let i = 0; i < 4; i++) {
    const a = CUT[i] + (i ? GAP : 0), b = CUT[i + 1] - GAP, o = PART[f] * i * 0.5, e = DRIFT[f][i], w = i === 3 ? 2.7 : 3.1;
    const p = i < 3 ? [[a - SLANT * w, -w], [b - SLANT * w, -w], [b + SLANT * w, w], [a + SLANT * w, w]] : [[a - SLANT * w, -w], [b - 2, -1.6], [40.2, 0], [b - 1.6, 1.8], [a + SLANT * w, w]];
    if (!i) { p[0] = [14, -w]; p[3] = [14, w]; }
    s.plate(p.map(([u, v]) => [u + o, v + e]), "k", { bevel: 0.95, tones: [6, 5, 5, 4], face: ({ v }) => "k" + (v - e < 0 ? 3 : 2), ink: 0 });
  }
  // the crumb
  const [x, y] = s.xy(27.4, 6 - (f % 3 ? 0.7 : 0)).map(Math.round); s.at(x, y, "k5"); s.at(x + 1, y, "k3"); s.at(x, y + 1, "k3");
  }
  // the guard and the hole in it
  for (const k of [-1, 1]) s.tube([[12, 1 * k], [12, 4.4 * k], [16.4, 6.8 * k]], [[0, 1.6], [3.4, 1.4], [8.6, 0.3]], "k");
  s.ball(12.8, 0, 2.5, "k"); s.ball(12.8, 0, 1.2, ({ m }) => (f === 2 && m < 0.7 ? "W" : "H"), { ink: 9 });
  return s.g;
}

module.exports = {
  name: "NullsteelReaver",
  sprites: [
    { path: "Content/Items/Weapons/Warrior/NullsteelReaver", W: N, H: N, frames: 4, ticks: 9, palette, dark: "0A0614", rim: [0.6, 0.78], glow: "VHW", draw },
    { path: "Content/Items/Weapons/Warrior/NullsteelReaver_Hilt", W: N, H: N, palette, dark: "0A0614", rim: [0.6, 0.78], glow: "VHW", draw: () => draw(0, true) },   // for the moves where the blade is somewhere else
  ],
};
