// Thornrender -- a briar grown into a blade (D-069). Two strands of living wood braided together,
// long thorns off both sides raked toward the point, a wild rose blooming at the guard, a grip of
// green vine. A bead of amber sap gathers on a thorn and falls; the rose's heart glows.
// Light from the top-left: the spine side (low b).
"use strict";
const K = require("../weapon-kit.js");
const N = 34, TIP = 62;

const palette = {
  w: "7A5E3A", w1: "3A2C1E", w2: "5E4A2E", w3: "8C7246", w4: "B8985E",   // briar wood
  v: "4E8A34", v1: "2C4420", v2: "4E6E2E", v3: "6EA040",                  // vine
  t: "CCBC92", t1: "6E5E3C", t2: "A89870",                                // thorns
  r: "C0303C", r1: "6E1420", r2: "A02434", r3: "E05868",                  // the rose
  Y: "FFD060", A: "FFB030",                                               // the rose's heart, the sap (glow)
};
const strand = (a, k) => Math.round(Math.sin(a / 2.4 + k * Math.PI) * 1.4);
const SAP = [null, [0, 1], [0, 2], [1, 5]];

function draw(f) {
  const g = K.lat(N, (a, b) => {
    const d = (a0, b0) => K.pxd(a - a0, b - b0);
    if (d(4, 0) <= 1.6) return b < 0 ? "w4" : "w1";                                     // the knot
    if (a >= 6 && a <= 18 && Math.abs(b) <= 1) return K.mod(a - b, 3) === 0 ? "v3" : b > 0 ? "v1" : "v2";   // vine grip
    if (d(21, 0) <= 1.2) return "Y";                                                    // the rose's heart
    if (d(21, 0) <= 4.2) {                                                              // its petals
      const ring = d(21, 0);
      if (ring >= 3.4) return b < 0 ? "r3" : "r1";
      return K.mod(a + b, 4) === 0 ? "r1" : b < 0 ? "r3" : "r2";
    }
    if (a >= 25 && a <= TIP) {
      const taper = a > TIP - 6 ? Math.round((TIP - a) / 2) : 3;
      if (Math.abs(b) > taper) return "";
      const s1 = strand(a, 0), s2 = strand(a, 1);
      if (b === s1 || b === s1 - 1) return b < 0 ? "w4" : "w3";                          // one strand, lit
      if (b === s2 || b === s2 + 1) return b < 0 ? "w3" : "w2";                          // the other, in shade
      return Math.abs(b) === taper ? "w1" : "w2";
    }
    return "";
  });
  // thorns off both sides, raked toward the point
  for (let a = 28; a <= TIP - 5; a += 5) {
    for (const side of [-1, 1]) {
      const [x, y] = K.xyOf(N, a, side * 4);
      const dx = side < 0 ? 0 : 1, dy = side < 0 ? -1 : 0;
      K.put(g, x, y, "t2"); K.put(g, x + dx, y + dy, "t");
      if (K.mod(a, 10) === 8) K.put(g, x + 2 * dx, y + 2 * dy, "t");
    }
  }
  if (SAP[f]) { const [x, y] = K.xyOf(N, 43, 5); K.put(g, x + SAP[f][0], y + SAP[f][1], "A"); }
  return g;
}

module.exports = {
  name: "Thornrender",
  sprites: [{ path: "Content/Items/Weapons/Warrior/Thornrender", W: N, H: N, frames: 4, ticks: 8, palette, dark: "12100A", glow: "YA", draw }],
};