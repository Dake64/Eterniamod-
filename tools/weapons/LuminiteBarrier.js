// Luminite Barrier -- a pointed barrier of luminite (D-069) washed with tide lines, a crescent of moon
// crystal at its heart with a halo that breathes in and out (LUNAR TIDE).
// Face on, light from the top-left.
"use strict";
const K = require("../weapon-kit.js");
const N = 20, CX = 10, CY = 9.5;
const palette = {
  l: "4AB8AC", l1: "1A5A56", l2: "2E8A82", l3: "4AB8AC", l4: "84E6DA",   // luminite
  d: "2A4A5A", d1: "0E1E28", d2: "1C3442", d3: "2A4A5A", d4: "46708A",   // the dark rim
  M: "E8FFF8", H: "7AF0E0",                                               // the moon crystal, its halo (glow)
};
const inside = (x, y) => { const dy = y < CY ? (CY - y) / 9.2 : (y - CY) / 10; return Math.abs(x - CX) <= 8.6 * Math.min(1, (1 - dy) * 1.9); };
const BREATH = [2.6, 3.2, 3.7, 3.2];

function draw(f) {
  const g = K.grid(N, N);
  K.fill(g, inside, (x, y, d, s) => {
    if (d <= 2) return d === 1 ? K.rim(1, s, "d", "d") : "d" + (s < 0 ? "3" : "2");
    if (d === 3) return "l" + (s < 0 ? "1" : s > 0 ? "4" : "2");
    if (K.mod(y + Math.round(Math.sin(x * 0.9) * 1.2), 4) === 0 && Math.abs(y + 0.5 - CY) > 3) return "l4";   // tide lines
    return x + y < 15 ? "l3" : "l2";
  });
  K.disc(g, CX, CY, BREATH[f] + 0.6, BREATH[f] + 1.3, "H");
  K.disc(g, CX, CY, 0, 2.6, (dx, dy) => (Math.hypot(dx - 1, dy - 0.6) < 2 ? "" : "M"));   // the crescent
  return g;
}
module.exports = { name: "LuminiteBarrier", sprites: [{ path: "Content/Items/Weapons/Guardian/LuminiteBarrier", W: N, H: N, frames: 4, ticks: 10, palette, dark: "06141A", glow: "MH", draw }] };