// Training Shield -- the Guardian's own (D-069): a steel-rimmed heater of dark blue enamel with three
// gold chevrons down its middle that light one by one, all three on the last beat (DISCIPLINE).
// Face on, light from the top-left.
"use strict";
const K = require("../weapon-kit.js");
const N = 18, CX = 9;
const palette = {
  r: "B0B6C0", r1: "545A66", r2: "868C98", r3: "B0B6C0", r4: "E4E8F0",   // the steel rim
  f: "34466A", f1: "1A2440", f2: "2A3858", f3: "34466A", f4: "4A5E88",   // blue enamel
  y: "B08A38", y1: "6A5018",                                              // an unlit chevron
  C: "FFD860",                                                            // a lit one (glow)
};
const half = (y) => (y < 9 ? 7.4 : 7.4 * Math.pow(Math.max(0, 1 - (y - 9) / 8.6), 0.8));

function draw(f) {
  const g = K.grid(N, N);
  K.fill(g, (x, y) => y >= 1 && Math.abs(x - CX) <= half(y), (x, y, d, s) => {
    if (d <= 2) return d === 1 ? K.rim(1, s, "r", "r") : "r" + (s < 0 ? "3" : "2");
    if (d === 3) return "f" + (s < 0 ? "1" : s > 0 ? "4" : "2");
    return x + y < 12 ? "f4" : "f3";
  });
  for (let c = 0; c < 3; c++) {                                                            // the chevrons
    const top = 3 + c * 4, lit = f === 3 || f === c, arm = 4 - c;
    for (let i = 0; i <= arm; i++) { const y = top + Math.round(i * 0.75); if (K.get(g, 8 - i, y)) K.put(g, 8 - i, y, lit ? "C" : "y"); if (K.get(g, 9 + i, y)) K.put(g, 9 + i, y, lit ? "C" : "y1"); }
  }
  return g;
}
module.exports = { name: "TrainingShield", sprites: [{ path: "Content/Items/Weapons/Guardian/TrainingShield", W: N, H: N, frames: 4, ticks: 9, palette, dark: "0E1220", glow: "C", draw }] };