// Holy Shield -- a round shield of white and gold (D-069) bearing a sun: its rays turn about it as
// you watch (SANCTUARY). The sun and its rays glow.
// Face on, light from the top-left.
"use strict";
const K = require("../weapon-kit.js");
const N = 18, CX = 9, CY = 9, R = 8.4;
const palette = {
  y: "D8A840", y1: "7A5418", y2: "A87C28", y3: "D8A840", y4: "FFE080",   // gold
  w: "E8E2D0", w1: "A89E86", w2: "CCC4AC", w3: "E8E2D0", w4: "FFFCF0",   // the white face
  S: "FFD050", R: "F0A830", W: "FFFFF0",                                               // the sun, its rays (glow)
};

function draw(f) {
  const g = K.grid(N, N);
  K.fill(g, (x, y) => Math.hypot(x - CX, y - CY) <= R, (x, y, d, s) => {
    if (d <= 2) return d === 1 ? K.rim(1, s, "y", "y") : "y" + (s < 0 ? "3" : "2");
    if (d === 3) return "w" + (s < 0 ? "1" : s > 0 ? "4" : "2");
    return x + y < 14 ? "w4" : "w3";
  });
  for (let k = 0; k < 8; k++) {                                                            // eight rays, turning
    const a = k * Math.PI / 4 + f * Math.PI / 16;
    K.line(g, Math.round(CX - 0.5 + Math.cos(a) * 3), Math.round(CY - 0.5 + Math.sin(a) * 3), Math.round(CX - 0.5 + Math.cos(a) * (k % 2 ? 4.6 : 5.6)), Math.round(CY - 0.5 + Math.sin(a) * (k % 2 ? 4.6 : 5.6)), "R");
  }
  K.disc(g, CX, CY, 0, 2.5, (dx, dy) => (Math.hypot(dx, dy) < 1.2 ? "W" : "S"));
  return g;
}
module.exports = { name: "HolyShield", sprites: [{ path: "Content/Items/Weapons/Guardian/HolyShield", W: N, H: N, frames: 4, ticks: 8, palette, dark: "1A1408", glow: "SRW", draw }] };