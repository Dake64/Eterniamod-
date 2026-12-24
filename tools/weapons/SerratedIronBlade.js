// Serrated Iron Blade -- a butcher's bonesaw made a sword (D-069, reforged in D-078). A broad iron
// plate with a straight back and big raked teeth, sharpened bright, that bite on the pull; a closed
// wooden saw handle bolted on with two rivets; rust round the hole it hangs by. The last teeth are
// still red, and a drop gathers on one and falls.
// Light from the top-left: the spine side (low v).
"use strict";
const F = require("../weapon-forge.js");
const N = 26;

const palette = {
  ...F.ramp("s", F.METAL.iron),
  ...F.ramp("w", F.METAL.wood.slice(0, 5)),
  u: "8A4A2A",                                                            // rust
  ...F.ramp("r", ["5A0C1C", "A01424", "E03038"]),                         // blood
  W: "FFFFFF",                                                            // a glint on a tooth (glow)
};
const PITCH = 4.1, FIRST = 1.6;

function draw(f) {
  const s = F.forge(N, palette);
  // the plate and its teeth: each rises straight on the hilt's side and runs out toward the point
  s.blade({
    path: [[11, -0.6], [34, -0.6]], wide: [[[0, 2.6], [19.6, 2.6], [22.8, 0.6]], 5.2],
    skin: ({ t, d, a }) => {
      const p = F.mod(t - FIRST, PITCH) / PITCH, i = Math.floor((t - FIRST) / PITCH), e = t < FIRST ? 1.8 : 1.6 + 3.1 * (1 - p);
      if (d > e || (t > 21.4 && d > 1.2)) return "";
      const red = i >= 4;
      if (d > 1.4) return red ? (p < 0.3 ? "r3" : "r2") : p < 0.26 ? "s6" : d > e - 0.8 ? "s5" : "s3";       // a tooth: its cutting face bright
      if (d < -a + 0.75) return "s5";
      if (Math.hypot(t - 18.6, d + 0.6) < 0.75) return "s1";                                                // the hole
      if (Math.hypot(t - 18.6, d + 0.6) < 1.8) return "u";
      if (d > 0.6) return "s2";
      const q = t - d;
      return q > 7 && q < 9.2 ? "s5" : q > 10.4 && q < 11.2 ? "s5" : t < 3 ? "s2" : d < -0.7 ? "s4" : "s3";
    },
  });
  // the handle: a loop of wood round the hand
  s.tube([[4.4, 0], [7.4, -0.3], [12, -0.6]], [[0, 1.5], [3, 1.15], [8, 1.8]], "w");
  s.tube([[4.8, 0.4], [6, 3.1], [9.4, 4.7], [12.6, 2.4]], [[0, 1.4], [4, 0.95], [8, 0.95], [11, 1.3]], "w");
  s.plate([[10.4, -3.4], [14, -3.4], [14, 2.8], [10.4, 2.8]], "w", { bevel: 0.9, face: 3 });
  s.dot(12.2, -1.8, "s6"); s.dot(12.2, 1.1, "s6");
  // the drop
  if (f < 3) { const [x, y] = s.xy(30, 4.4).map(Math.round); s.at(x, y + 1 + f * 2, "r3"); if (f) s.at(x, y + f * 2, "r2"); }
  if (f === 3) s.dot(13 + PITCH, 2.8, "W"); if (f === 1) s.dot(13 + PITCH * 2, 2.8, "W");   // the glint on the sharpened teeth
  return s.g;
}

module.exports = {
  name: "SerratedIronBlade",
  sprites: [{ path: "Content/Items/Weapons/Warrior/SerratedIronBlade", W: N, H: N, frames: 4, ticks: 8, palette, dark: "120E18", rim: [0.6, 0.78], glow: "W", draw }],
};
