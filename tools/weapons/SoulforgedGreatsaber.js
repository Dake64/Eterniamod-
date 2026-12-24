// Soulforged Greatsaber -- Prototype-02's gunblade (D-069, reforged in D-078), in 02's colours: ivory,
// crimson cloth, gold for every repair. A cylinder of Soul cells sits where a guard would, a trigger
// under it; a barrel runs along the spine to a muzzle; the saber's belly is mended with one long seam
// of gold. The cells fill one after another: frame 0 empty, 1, 2 and 3 of them lit, as many as
// it has shots left (TriggerCut draws that frame).
// Light from the top-left: the spine side (low v).
"use strict";
const F = require("../weapon-forge.js");
const N = 40;

const palette = {
  ...F.ramp("i", ["4A3A44", "857068", "BCA68C", "E6D8B4", "FBF4DA", "FFFFFF"]),    // ivory
  ...F.ramp("z", F.METAL.gold),
  ...F.ramp("c", F.METAL.crimson.slice(0, 5)),
  ...F.ramp("k", ["1A1620", "322A38", "544858", "80727C", "B4A6A4"]),              // the barrel, the frame
  G: "FFB42E", H: "FFE884", W: "FFFFF0",                                           // Soul light (glow)
};
const SEAM = [[28, 1.4], [31, -0.6], [34, 1.8], [38, 0.4], [41, 2.6], [45, 1], [48.6, 2.4]];

function draw(f) {
  const s = F.forge(N, palette);
  // the grip, bent a little as a pistol's is, bound in crimson
  s.tube([[5.4, 1], [8.8, 0.3], [16, 0]], [[0, 1.7], [6, 1.5], [13, 1.5]], F.wrap("c", 3.2, 5, 2));
  s.plate([[2.8, 0.8], [4.4, -1.2], [6.4, -0.8], [6.4, 2.8], [4.8, 2.6]], "z", { bevel: 1.1, face: 3 });
  // the trigger and its bow
  s.tube([[20, 3], [17, 6], [12.6, 5.2], [11.4, 1.8]], 0.72, "z", { ink: 0, top: 4 });
  s.tube([[17.4, 1.4], [15.4, 3.6]], 0.6, "k", { ink: 0 });
  // the blade
  s.blade({
    path: [[23, 1.2], [36, 0.6], [46, 0], [53.4, -1.2]],
    wide: [[[0, 3], [20, 3.2], [26, 2.6], [31.6, 0.3]], [[0, 3.6], [12, 4.4], [21, 4.6], [27, 3], [31.6, 0.3]]],
    skin: ({ t, d, a, b, long }) => {
      if (d > b - 0.8) return "i6";
      if (d > b - 1.6) return "i5";
      if (d < -a + 0.75) return t > 22 ? "i6" : "i4";
      const p = t - d * 0.9;
      if ((p > 12 && p < 15) || (p > 16.4 && p < 17.4) || long - t < 4) return d < 0.6 ? "i5" : "i4";
      return t < 3 ? "i2" : d < 0.6 ? "i4" : "i3";
    },
  });
  s.stroke(SEAM, "z3");
  const run = 28 + f * 6;                                                          // a glint runs the seam
  for (let i = 1; i < SEAM.length; i++) for (let j = 0; j <= 8; j++) { const u = SEAM[i - 1][0] + ((SEAM[i][0] - SEAM[i - 1][0]) * j) / 8, v = SEAM[i - 1][1] + ((SEAM[i][1] - SEAM[i - 1][1]) * j) / 8; if (u >= run && u < run + 5) s.dot(u, v, u > run + 2.6 ? "H" : "G"); }
  // the barrel along the spine, its muzzle
  s.tube([[22, -3], [42, -2.8]], 1.25, "k");
  s.tube([[40.4, -4.6], [40.4, -1]], 0.9, "z");
  s.dot(42.4, -2.8, f === 3 ? "H" : "k1");
  // the cylinder: a drum with three cells showing, one lit in turn
  s.plate([[18.6, -4], [25.4, -4], [25.4, 4.2], [18.6, 4.2]], "k", { bevel: 1, face: ({ v }) => "k" + (v < -1.4 ? 4 : v < 1.6 ? 3 : 2), tones: [5, 4, 2, 1] });
  [-2.12, 0.71, 3.54].forEach((v, i) => { const on = i < f; s.stroke([[20.5, v - 1.41], [23.4, v - 1.41]], "k1"); s.stroke([[20.5, v - 0.71], [23.4, v - 0.71]], on ? "W" : "z3"); s.stroke([[20.5, v], [23.4, v]], on ? "H" : "z2"); });
  for (const u of [18, 26]) s.tube([[u, -4.6], [u, 4.8]], 0.95, "z");
  return s.g;
}

module.exports = {
  name: "SoulforgedGreatsaber",
  sprites: [{ path: "Content/Items/Weapons/Boss/SoulforgedGreatsaber", W: N, H: N, frames: 4, ticks: 8, palette, dark: "160E14", rim: [0.6, 0.78], glow: "GHW", draw }],
};
