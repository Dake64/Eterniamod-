// Dread Reaver -- a reaper's sickle on a sword's grip (D-069, reforged in D-078). The blade leaves the
// haft, swells and hooks right round, cutting on the INSIDE of the curve: that edge burns crimson and
// breathes. A barb behind the socket, a long haft bound in chain, a spike under the hand.
// Light from the top-left: the spine side (low v).
"use strict";
const F = require("../weapon-forge.js");
const N = 32;

const palette = {
  ...F.ramp("k", ["17131F", "2C2636", "4A4256", "746A80", "AAA0AE", "DAD2D6"]),   // black iron
  ...F.ramp("h", ["1E1016", "3A1C22", "5E2E2C", "8A4A3A", "B87856"]),              // the haft
  R: "D01830", S: "FF4040", T: "FFB090",                                          // the edge (glow)
};

function draw(f) {
  const s = F.forge(N, palette);
  const breath = [0, 1, 2, 1][f];
  // the haft, chain wound round it
  s.tube([[4, 0], [18, 0]], 1.3, ({ t, d, tone }) => (F.mod(t + d, 3.1) < 1 ? "k" + (d < 0 ? 5 : 3) : "h" + tone));
  s.plate([[1.4, 0], [4, -1.9], [5.6, 0], [4, 1.9]], "k", { bevel: 1.1, face: 4 });
  // the blade
  s.blade({
    path: [[16, -1], [20.5, -3.6], [26.5, -5.6], [32.6, -4.6], [36.6, -0.6], [37.6, 4.6]],
    wide: [[[0, 1.4], [5, 2], [12, 2.4], [19, 1.7], [25, 0.8], [28, 0.2]], [[0, 1.6], [4, 2], [9, 3.2], [15, 3.4], [21, 2], [28, 0.2]]],
    skin: ({ t, d, a, b, long }) => {
      if (t > 3.5 && d > b - 0.8) return breath === 2 ? (t > 9 && t < 20 ? "T" : "S") : breath === 1 ? (t > 12 && t < 17 ? "T" : "S") : t > 8 && t < 21 ? "S" : "R";
      if (t > 3.5 && d > b - 1.55) return breath ? "R" : "k1";
      if (d < -a + 0.75) return t < 3 ? "k4" : t > 8 && t < 16 ? "k6" : "k5";
      if (long - t < 5) return "k4";
      const p = t + d * 0.8;
      return p > 9 && p < 11.4 ? "k4" : d < 0.1 ? "k3" : "k2";
    },
  });
  // the socket and its barb
  s.tube([[17.4, 1], [18, 3.6], [15.6, 5.8], [12.4, 6]], [[0, 1.8], [3, 1.4], [6, 1], [9.4, 0.3]], "k");
  s.ball(17.2, -0.2, 2.5, "k");
  s.dot(17.3, -0.2, breath === 2 ? "T" : breath ? "S" : "R");
  return s.g;
}

module.exports = {
  name: "DreadReaver",
  sprites: [{ path: "Content/Items/Weapons/Warrior/DreadReaver", W: N, H: N, frames: 4, ticks: 9, palette, dark: "0C0810", rim: [0.6, 0.78], glow: "RST", draw }],
};
