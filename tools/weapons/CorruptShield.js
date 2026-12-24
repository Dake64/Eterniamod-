// Corrupt Shield -- ebonstone round a face of corrupted flesh (D-069), three thorns rising off its top,
// and an EYE in the middle that looks about and blinks (ROT): its vile iris glows.
// Face on, light from the top-left.
"use strict";
const K = require("../weapon-kit.js");
const N = 16, CX = 8;
const palette = {
  e: "6A5A8A", e1: "2E2440", e2: "4A3E64", e3: "6A5A8A", e4: "BCAEE0",   // ebonstone
  m: "8A4A8A", m1: "34103A", m2: "6A346C", m3: "8A4A8A", m4: "D094C8",   // corrupt flesh
  y: "E0D8A0", y1: "A89868",                                              // the eye's white
  k: "1A1020",                                                            // the pupil
  I: "B4F040",                                                            // the vile iris (glow)
};
const half = (y) => (y < 9 ? 6.6 : 6.6 * Math.pow(Math.max(0, 1 - (y - 9) / 7), 0.9));
const LOOK = [0, -1, 1, 0];

function draw(f) {
  const g = K.grid(N, N);
  K.fill(g, (x, y) => y >= 2.4 && Math.abs(x - CX) <= half(y), (x, y, d, s) => {
    if (d === 1) return K.rim(1, s, "e", "m");
    if (d === 2) return "m" + (s < 0 ? "1" : s > 0 ? "4" : "2");
    if (K.mod(x * 3 + y * 5, 11) === 0) return "m1";                                       // pocks
    return x + y < 11 ? "m4" : "m3";
  });
  for (const x of [3, 8, 12]) { K.put(g, x, 1, "e4"); K.put(g, x, 0, x === 8 ? "e3" : ""); K.put(g, x, 2, "e2"); }   // thorns
  // the eye: open, looking left, right; shut on the last beat
  if (f === 3) { for (let x = 5; x <= 10; x++) K.put(g, x, 8, "m1"); }
  else {
    K.fill(g, (x, y) => Math.pow((x - 8) / 3.4, 2) + Math.pow((y - 8) / 2.2, 2) <= 1, (x, y, d) => (d === 1 ? "y1" : "y"));
    const ix = 7 + LOOK[f];
    for (const [x, y] of [[ix, 7], [ix + 1, 7], [ix, 8], [ix + 1, 8]]) K.put(g, x, y, "I");
    K.put(g, ix + (LOOK[f] < 0 ? 0 : 1), 8, "k");
  }
  return g;
}
module.exports = { name: "CorruptShield", sprites: [{ path: "Content/Items/Weapons/Guardian/CorruptShield", W: N, H: N, frames: 4, ticks: 10, palette, dark: "120A18", glow: "I", draw }] };