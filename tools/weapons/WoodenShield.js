// Wooden Shield -- the starter's buckler (D-069): planks in an iron band, a steel boss with a glint
// running round it, and a splinter that lifts off the edge and flies (SPLINTERS).
// Face on, light from the top-left.
"use strict";
const K = require("../weapon-kit.js");
const N = 16, CX = 8, CY = 8.2, R = 7.4;
const palette = {
  w: "A07040", w1: "5E3A1C", w2: "805428", w3: "A07040", w4: "C8945C",   // planks
  i: "8A8A92", i1: "4A4A54", i2: "6E6E78", i3: "8A8A92", i4: "B8B8C2",   // the iron band
  t: "C8CCD2", t1: "6E747E", t2: "9AA0AA", t3: "C8CCD2", t4: "F0F4F8",   // the steel boss
  W: "FFFFFF",                                                            // its glint (glow)
};
const GLINT = [[6, 6], [9, 6], [10, 9], [7, 10]];
const SPLINTER = [[], [[12, 2]], [[13, 1]], [[14, 0]]];

function draw(f) {
  const g = K.grid(N, N);
  K.fill(g, (x, y) => Math.hypot(x - CX, y - CY) <= R, (x, y, d, s) => {
    if (d <= 2) return d === 1 ? K.rim(1, s, "i", "i") : "i" + (s < 0 ? "3" : "2");   // the band
    if (d === 3) return "w" + (s < 0 ? "1" : s > 0 ? "4" : "2");
    if (K.mod(x, 3) === 0) return "w2";                                                  // plank seams
    return K.mod(x, 3) === 1 && y < CY ? "w4" : "w3";
  });
  for (let k = 0; k < 4; k++) { const a = Math.PI / 4 + k * Math.PI / 2; K.put(g, CX + Math.cos(a) * 6.3, CY + Math.sin(a) * 6.3, "i4"); }   // rivets
  K.disc(g, CX, CY, 0, 2.3, (dx, dy) => (dx + dy < -1 ? "t4" : dx + dy > 1 ? "t1" : "t3"));
  K.put(g, ...GLINT[f], "W");
  for (const [x, y] of SPLINTER[f]) { K.put(g, x, y, "w4"); K.put(g, x + 1, y, "w2"); }
  return g;
}
module.exports = { name: "WoodenShield", sprites: [{ path: "Content/Items/Weapons/Guardian/WoodenShield", W: N, H: N, frames: 4, ticks: 9, palette, dark: "1A1008", glow: "W", draw }] };