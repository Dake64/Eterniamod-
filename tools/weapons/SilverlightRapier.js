// Silverlight Rapier -- a duellist's needle (D-069, reforged in D-078). A long silver thrust of a
// blade out of a domed cup; quillons curled like a script S, one of them sweeping down round the hand
// to the pommel, a moonstone. A glint climbs the blade and bursts into a star at the point.
// Light from the top-left: the spine side (low v).
"use strict";
const F = require("../weapon-forge.js");
const N = 26;

const palette = {
  ...F.ramp("s", ["2C3358", "56668E", "8FA2C0", "C6D4E2", "F0F7F8", "FFFFFF"]),    // silver
  ...F.ramp("l", ["1C1A38", "34356A", "565E9E", "8E9AD0"]),                        // blue leather
  M: "8EC8FF", S: "DDF2FF", W: "FFFFFF", G: "BCE4FF",                              // moonstone, glint (glow)
};

function draw(f) {
  const s = F.forge(N, palette);
  s.tube([[2.8, 0], [10, 0]], 1.1, ({ t, d, tone }) => (F.mod(t + d, 2.1) < 0.72 ? "s" + (d < 0 ? 5 : 3) : "l" + Math.min(4, tone)));
  // the needle
  s.blade({
    path: [[10, 0], [35.4, 0]], wide: [[[0, 1.2], [15, 1.05], [21, 0.4], [25.4, 0.4]], [[0, 1.2], [15, 1.05], [21, 0.4], [25.4, 0.4]]],
    skin: ({ t, d }) => (d < -0.4 ? "s6" : d > 0.4 ? (t < 12 ? "s2" : "s3") : t < 5 ? "s3" : t > 13 ? "s5" : "s4"),
  });
  // the quillons and the knuckle bow
  s.tube([[11, -1], [10.4, -4.4], [12.6, -6.8], [14.6, -5.6]], [[0, 1.1], [6, 0.8], [10, 0.7]], "s");
  s.tube([[11, 1], [10, 4.6], [8, 4.9], [6, 3.3], [4.8, 1]], [[0, 1.1], [8, 0.75], [14, 0.75]], "s");
  // the cup: a shallow bowl, its mouth toward the hand
  s.plate([[9.8, -4], [11.6, -3.9], [13.4, -2.6], [14.4, 0], [13.4, 2.6], [11.6, 3.9], [9.8, 4]], "s", { bevel: 0.7, tones: [6, 5, 2, 2], face: ({ u, v }) => (u < 10.7 ? "s2" : v < -1.6 ? "s5" : v < 0.8 ? "s4" : v < 2.4 ? "s3" : "s2") });
  s.dot(12, -2, "s6");
  // the moonstone
  s.ball(4, 0, 2.2, "s");
  s.ball(4, 0, 1.3, ({ dv }) => (dv < -0.3 ? "W" : dv < 0.3 ? "S" : "M"), { ink: 0 });
  // the glint
  if (f < 3) { const u = 17 + f * 7; s.dot(u, -0.7, "W"); s.dot(u + 1.41, -0.7, "W"); s.dot(u, 0, "G"); s.dot(u + 1.41, 0, "G"); }
  else { const [x, y] = s.xy(34.4, 0).map(Math.round); s.at(x, y, "W"); for (const [i, j] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) { s.at(x + i, y + j, "W"); s.at(x + i * 2, y + j * 2, "G"); } }
  return s.g;
}

module.exports = {
  name: "SilverlightRapier",
  sprites: [{ path: "Content/Items/Weapons/Warrior/SilverlightRapier", W: N, H: N, frames: 4, ticks: 6, palette, dark: "10122C", rim: [0.6, 0.78], glow: "SMWG", draw }],
};
