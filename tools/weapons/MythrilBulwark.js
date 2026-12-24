// Mythril Bulwark -- the first hardmode bulwark (D-069): a tall tower shield of mythril, a boss at its
// heart, and rings of resonance spreading out from it across the face (RESONANCE).
// Face on, light from the top-left.
"use strict";
const K = require("../weapon-kit.js");
const N = 18, CX = 9, CY = 8.5;
const palette = {
  m: "5AB88A", m1: "1E5A40", m2: "3A8A64", m3: "5AB88A", m4: "8AE2B4",   // mythril
  t: "3A6A62", t1: "16302C", t2: "284E48", t3: "3A6A62", t4: "5A928A",   // the rim
  B: "E0FFF4", Q: "C4FFEA",                                               // the boss, a resonance ring (glow)
};
const inside = (x, y) => { const dx = Math.max(0, Math.abs(x - CX) - 4.6), dy = Math.max(0, Math.abs(y - 9) - 5.8); return y <= 17.6 && Math.hypot(dx, dy) <= 2.6 && !(y > 11 && Math.abs(x - CX) > 7.6 - (y - 11) * 1.05); };

function draw(f) {
  const g = K.grid(N, N);
  K.fill(g, inside, (x, y, d, s) => {
    if (d === 1) return K.rim(1, s, "t", "m");
    if (d === 2) return "m" + (s < 0 ? "1" : s > 0 ? "4" : "2");
    const r = Math.hypot(x + 0.5 - CX, y + 0.5 - CY), ring = 3 + f * 1.4;
    if (Math.abs(r - ring) < 0.55) return "Q";                                             // the spreading ring
    return x + y < 12 ? "m4" : "m3";
  });
  for (const [x, y] of [[3, 2], [14, 2], [3, 10], [14, 10]]) K.put(g, x, y, "t4");                // rivets
  K.disc(g, CX, CY, 0, 2.2, (dx, dy, r) => (r > 1.5 ? (dx + dy < 0 ? "m4" : "t2") : "B"));   // the boss, a mythril gem
  return g;
}
module.exports = { name: "MythrilBulwark", sprites: [{ path: "Content/Items/Weapons/Guardian/MythrilBulwark", W: N, H: N, frames: 4, ticks: 7, palette, dark: "0A1E16", glow: "BQ", draw }] };