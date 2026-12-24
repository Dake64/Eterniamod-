// Hallowed Bulwark -- a holy bulwark of pearl and gold (D-069) with a crowned top of three points, and
// at its heart a four-pointed star that twinkles, now long, now short (RADIANCE).
// Face on, light from the top-left.
"use strict";
const K = require("../weapon-kit.js");
const N = 18, CX = 9;
const palette = {
  y: "E0B040", y1: "86601A", y2: "B88A2A", y3: "E0B040", y4: "FFE48A",   // gold
  p: "E4DCF0", p1: "9C90B8", p2: "C4B8DA", p3: "E4DCF0", p4: "FFFFFF",   // pearl
  S: "FFE8A0", W: "FFFFFF", P: "FFB0DC",                                  // the star, its heart, a pink sheen (glow)
};
const half = (y) => (y < 10 ? 7.3 : 7.3 * Math.pow(Math.max(0, 1 - (y - 10) / 7.6), 0.85));
const crown = (x) => 2.4 - Math.max(0, 1.4 - Math.min(Math.abs(x - 3), Math.abs(x - 9), Math.abs(x - 15)) * 0.9);
const ARM = [3, 4, 2, 3];

function draw(f) {
  const g = K.grid(N, N);
  K.fill(g, (x, y) => y >= crown(x) && Math.abs(x - CX) <= half(y), (x, y, d, s) => {
    if (d <= 2) return d === 1 ? K.rim(1, s, "y", "y") : "y" + (s < 0 ? "3" : "2");
    if (d === 3) return "p" + (s < 0 ? "1" : s > 0 ? "4" : "2");
    return x + y < 13 ? "p4" : "p3";
  });
  const a = ARM[f];
  for (let i = 1; i <= a; i++) { K.put(g, 8 - i, 8, "S"); K.put(g, 9 + i, 8, "S"); K.put(g, 8, 8 - i, "S"); K.put(g, 8, 9 + i, "S"); K.put(g, 9, 8 - i, "S"); K.put(g, 9, 9 + i, "S"); K.put(g, 8 - i, 9, "S"); K.put(g, 9 + i, 9, "S"); }
  for (const [x, y] of [[8, 8], [9, 8], [8, 9], [9, 9]]) K.put(g, x, y, "W");
  K.put(g, 5, 13 - f % 2, "P");
  return g;
}
module.exports = { name: "HallowedBulwark", sprites: [{ path: "Content/Items/Weapons/Guardian/HallowedBulwark", W: N, H: N, frames: 4, ticks: 8, palette, dark: "1E1628", glow: "SWP", draw }] };