// Nightfall Barrier -- a round barrier of night violet in dark steel (D-069) bearing an ECLIPSE: a black
// moon ringed in fire, the diamond-ring spark running round its edge (ECLIPSE).
// Face on, light from the top-left.
"use strict";
const K = require("../weapon-kit.js");
const N = 19, CX = 9.5, CY = 9.5, R = 8.9;
const palette = {
  k: "50506A", k1: "1E1E2C", k2: "363648", k3: "50506A", k4: "7A7A98",   // dark steel
  v: "4A3A7A", v1: "221840", v2: "362A5E", v3: "4A3A7A", v4: "6A58A6",   // night violet
  n: "100C18",                                                            // the black moon
  O: "FFA040", W: "FFF4D0",                                               // the corona, the diamond ring (glow)
};

function draw(f) {
  const g = K.grid(N, N);
  K.fill(g, (x, y) => Math.hypot(x - CX, y - CY) <= R, (x, y, d, s) => {
    if (d <= 2) return d === 1 ? K.rim(1, s, "k", "k") : "k" + (s < 0 ? "3" : "2");
    if (d === 3) return "v" + (s < 0 ? "1" : s > 0 ? "4" : "2");
    return K.mod(x * 7 + y * 3, 17) === 0 ? "v4" : x + y < 14 ? "v3" : "v2";              // a few stars
  });
  K.disc(g, CX, CY, 3.2, 4.3, "O");
  K.disc(g, CX, CY, 0, 3.2, "n");
  const a = -Math.PI / 4 + f * Math.PI / 2;
  K.put(g, CX - 0.5 + Math.cos(a) * 3.8, CY - 0.5 + Math.sin(a) * 3.8, "W");
  K.put(g, CX - 0.5 + Math.cos(a) * 5, CY - 0.5 + Math.sin(a) * 5, "O");
  return g;
}
module.exports = { name: "NightfallBarrier", sprites: [{ path: "Content/Items/Weapons/Guardian/NightfallBarrier", W: N, H: N, frames: 4, ticks: 8, palette, dark: "0A0812", glow: "OW", draw }] };