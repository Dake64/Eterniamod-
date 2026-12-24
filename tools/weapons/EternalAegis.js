// Eternal Aegis -- the Guardian's capstone (D-069): a great gold-rimmed aegis quartered in the four
// celestial fragments -- solar, vortex, nebula, stardust -- by a gold cross, and at its heart a gem
// that turns through all four, the quarter it takes lighting with it (AEGIS).
// Face on, light from the top-left.
"use strict";
const K = require("../weapon-kit.js");
const N = 22, CX = 11, CY = 10;
const palette = {
  y: "E0B040", y1: "7E5816", y2: "B48A2A", y3: "E0B040", y4: "FFE68A",   // gold
  a: "C8602A", a1: "6A2A10",                                              // solar
  b: "2A9A8A", b1: "10483E",                                              // vortex
  c: "B04490", c1: "561840",                                              // nebula
  e: "3A70C8", e1: "16306A",                                              // stardust
  A: "FFA050", B: "60FFE0", C: "FF70D8", D: "8AC0FF",                     // each fragment lit (glow)
};
const half = (y) => (y < 11 ? 9.6 : 9.6 * Math.pow(Math.max(0, 1 - (y - 11) / 10.6), 0.8));
const QUARTER = ["a", "b", "c", "e"], LIT = ["A", "B", "C", "D"];

function draw(f) {
  const g = K.grid(N, N);
  K.fill(g, (x, y) => y >= 1 + Math.pow((x - CX) / 9.6, 2) * 1.6 && Math.abs(x - CX) <= half(y), (x, y, d, s) => {
    if (d <= 2) return d === 1 ? K.rim(1, s, "y", "y") : "y" + (s < 0 ? "3" : "2");
    if (x === 10 || x === 11 || y === 9 || y === 10) return x === 10 || y === 9 ? "y4" : "y2";   // the gold cross
    const q = (x < CX ? 0 : 1) + (y < CY ? 0 : 2);
    if (q === f && d > 3 && K.mod(x + y, 3) === 0) return LIT[q];                         // the quarter lit by the heart
    return QUARTER[q] + (d === 3 && s < 0 ? "1" : (x + y) % 5 === 0 ? "1" : "");
  });
  K.fill(g, (x, y) => Math.abs(x - CX) + Math.abs(y - CY) <= 2.6, (x, y, d) => (d === 1 ? "y4" : LIT[f]));   // the heart
  return g;
}
module.exports = { name: "EternalAegis", sprites: [{ path: "Content/Items/Weapons/Guardian/EternalAegis", W: N, H: N, frames: 4, ticks: 8, palette, dark: "140E06", glow: "ABCD", draw }] };