// Crimson Requiem -- the blade that comes apart into petals (D-069, reforged in D-078). It is made of
// them: crimson petals laid one over another up both sides of a black rib, a bud closing at the point,
// the light flowing up the rib between them. A thorned black guard with a rose stone at its heart. One
// petal has already come loose and drifts.
// Light from the top-left: the spine side (low v).
"use strict";
const F = require("../weapon-forge.js");
const N = 36;

const palette = {
  ...F.ramp("r", ["34081E", "6A0E2A", "A81A34", "DC3A44", "FF8272", "FFC4AC"]),    // petals
  ...F.ramp("k", ["150E1A", "2C2230", "4C3E4C", "786872", "B0A2A4"]),              // black steel
  C: "FF2C4C", H: "FF8C8C", W: "FFECE4",                                           // the light (glow)
};
// one petal: from its root on the rib, out and forward to a point; k the side it lies on
function petal(s, u, k, l, w) {
  const wide = [[0, 0.8], [l * 0.42, w * 0.62], [l * 0.8, w * 0.42], [l * 1.06, 0.1]];
  s.blade({
    path: [[u, 0.5 * k], [u + l * 0.45, w * 0.86 * k], [u + l, w * 0.98 * k]], wide: [wide, wide],
    skin: ({ t, d, a, long }) => {
      if (d * k > a - 0.75) return k < 0 ? "r6" : "r5";                                      // the lip, turned up to the light
      return t < long * 0.3 ? "r2" : t > long * 0.62 && d * k > -0.4 ? (k < 0 ? "r5" : "r4") : k < 0 ? "r4" : "r3";
    },
  });
}

function draw(f, hilt) {
  const s = F.forge(N, palette);
  s.tube([[4.4, 0], [15, 0]], 1.3, F.wrap("k", 3.1, 4, 2));
  s.plate([[1.8, 0], [4.2, -2.1], [6.4, 0], [4.2, 2.1]], "k", { bevel: 1.1, face: 3, tones: [5, 4, 2, 2] });
  if (!hilt) {
  // the bud at the point, then the petals from the point down, each over the one before
  s.blade({ path: [[37, 0], [48.6, 0]], wide: [[[0, 1.8], [4, 2.4], [11.6, 0]], [[0, 1.8], [4, 2.4], [11.6, 0]]], skin: ({ d, a }) => (d < -a + 0.75 ? "r6" : d > a - 0.75 ? "r5" : d < 0 ? "r4" : "r3") });
  for (let i = 2; i >= 0; i--) {
    const u = 16.2 + i * 7.6, w = [4.6, 4.4, 3.4][i], l = [14, 13.4, 11.6][i];
    petal(s, u + 3.4, 1, l, w); petal(s, u, -1, l, w);
  }
  // the rib and the light in it
  s.stroke([[16, 0], [45, 0]], "k1"); s.stroke([[16, 0.71], [42, 0.71]], "k2");
  for (let u = 16; u < 45; u += 0.7) { const p = F.mod(u - f * 3.6, 14.4); if (p < 6.4) s.dot(u, 0, p < 1.6 ? "C" : p < 4.4 ? "H" : "W"); }
  }
  // the guard: two thorns a side, the rose stone
  for (const k of [-1, 1]) {
    s.tube([[15.4, 0.6 * k], [14.8, 4 * k], [17.6, 7.6 * k]], [[0, 1.6], [4, 1.3], [8.6, 0.3]], "k");
    s.tube([[14.6, 0.6 * k], [12.6, 3 * k], [10, 4.6 * k]], [[0, 1.3], [3, 1], [6.4, 0.3]], "k", { ink: 1 });
  }
  s.ball(15.2, 0, 2.5, "k"); s.ball(15.2, 0, 1.45, ({ du, dv }) => (dv < -0.2 && Math.abs(du) < 0.8 ? "W" : dv < 0.4 ? "H" : "C"), { ink: 0 });
  if (hilt) return s.g;
  // the loose petal
  const [x, y] = [[27, 21], [28, 22], [28, 23], [27, 22]][f];
  s.at(x, y, "r5"); s.at(x + 1, y, "r4"); s.at(x + 1, y + 1, "r3"); if (f % 2) s.at(x, y + 1, "r4");
  return s.g;
}

module.exports = {
  name: "CrimsonRequiem",
  sprites: [
    { path: "Content/Items/Weapons/Warrior/CrimsonRequiem", W: N, H: N, frames: 4, ticks: 7, palette, dark: "0E0610", rim: [0.6, 0.78], glow: "CHW", draw },
    { path: "Content/Items/Weapons/Warrior/CrimsonRequiem_Hilt", W: N, H: N, palette, dark: "0E0610", rim: [0.6, 0.78], glow: "CHW", draw: () => draw(0, true) },   // for the moves where the blade is somewhere else
  ],
};
