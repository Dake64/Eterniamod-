// Hunter's Warblade -- a trick weapon (D-069, reforged in D-078): a hunting blade that folds on a big
// brass hinge at its root, so you can see how it opens into the pole form. A broad skinning blade that
// swells toward the point, a gut hook bitten into its back; a staghorn handle bound
// in leather; a groove down the flat where the blood still runs.
// Light from the top-left: the spine side (low v).
"use strict";
const F = require("../weapon-forge.js");
const N = 26;

const palette = {
  ...F.ramp("s", ["26323A", "48605E", "7C9890", "B2C8B8", "E2EEDC", "FFFFFA"]),    // green-grey steel
  ...F.ramp("z", F.METAL.gold.slice(0, 5)),
  ...F.ramp("o", F.METAL.bone.slice(0, 5)),
  ...F.ramp("l", ["241418", "4C2822", "7E4630", "B0764C"]),                        // cord
  r: "A01C28",                                                                    // blood in the groove
  W: "FF6A5A",                                                                    // its glint (glow)
};

function draw(f) {
  const s = F.forge(N, palette);
  // the staghorn handle, a tine left on it
  s.tube([[4.6, 0.6], [7, 0], [12, 0]], [[0, 1.8], [2, 1.5], [9, 1.5]], ({ t, d, tone }) => { const m = Math.round((t + d) * 1.4142); return m >= 3 && m < 8 ? "l" + (F.mod(m, 2) ? (d < 0 ? 3 : 2) : d < 0 ? 4 : 3) : "o" + tone; });
  // the blade: a clip point, a belly, the gut hook in its back
  s.blade({
    path: [[12, 0], [24, -0.4], [34.8, 0.4]],
    wide: [[[0, 1.8], [12, 2.4], [14.4, 3.4], [15.2, 3.6], [15.3, 1.5], [17.4, 1.7], [18.2, 2.8], [20, 1.8], [22.8, 0.1]], [[0, 1.8], [9, 2.4], [15, 3.4], [19.6, 2.8], [22.8, 0.1]]],
    skin: ({ t, d, a, b, long }) => {
      if (d > b - 0.78) return t < 3 ? "s4" : "s6";
      if (d > b - 1.5) return "s4";
      if (d < -a + 0.75) return t > 15.2 && t < 17 ? "s2" : "s5";
      if (Math.abs(d + 0.5) < 0.4 && t > 4 && t < 13) return "r";
      const p = t - d * 0.9;
      return t < 3 ? "s2" : (p > 14 && p < 16.4) || long - t < 3 ? "s5" : d < -0.5 ? "s4" : "s3";
    },
  });
  if (f < 3) s.dot(17.4 + f * 3, -0.7, "W");
  // the hinge: a brass disc with its pin, the fold's slot across it
  s.ball(12.8, 0, 2.6, "z");
  s.ball(12.8, 0, 1.45, () => "z1", { ink: 0 }); s.dot(12.8, 0, "z5"); s.dot(13.5, 0.7, "z4");
  // the claw on its thong
  return s.g;
}

module.exports = {
  name: "HuntersWarblade",
  sprites: [{ path: "Content/Items/Weapons/Warrior/HuntersWarblade", W: N, H: N, frames: 4, ticks: 10, palette, dark: "101418", rim: [0.6, 0.78], glow: "W", draw }],
};
