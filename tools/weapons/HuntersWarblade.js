// Hunter's Warblade -- a hunter's machete (D-069). It widens toward the point; a gut hook bitten
// into the spine near the end; a blood groove down the flat; a brass bolster; an antler grip bound
// with cord, its tines left on; a bear's claw charm on a thong that swings from the pommel. The
// groove's blood glints.
// Light from the top-left: the spine side (low b).
"use strict";
const K = require("../weapon-kit.js");
const N = 26, TIP = 46;

const palette = {
  s: "9098A0", s1: "4E5660", s2: "747C88", s3: "A8B0BA", s4: "D2D8DE",   // steel
  h: "D8C8A6", h1: "8A7656", h2: "B4A27E", h3: "D8C8A6", h4: "F2E8CE",   // antler
  y: "B08A3A", y1: "6E5020", y2: "B08A3A", y3: "E0C068",                  // brass
  q: "6A4A2E", q1: "3E2A18", q2: "6A4A2E",                                // cord
  B: "C02A30", W: "FF8A8A",                                               // the groove's blood (glow W)
};
const sp = () => -3;                                                      // a straight back...
const ed = (a) => {                                                       // ...an edge that widens, then sweeps up to the point
  const w = 2 + Math.min(3, Math.round(Math.max(0, a - 20) / 6));
  return a > TIP - 8 ? Math.round(w - Math.pow((a - (TIP - 8)) / 8, 1.3) * (w + 3)) : w;
};const CHARM = [[0, 0], [1, 0], [1, 1], [0, 1]];

function draw(f) {
  const g = K.lat(N, (a, b) => {
    const d = (a0, b0) => K.pxd(a - a0, b - b0);
    if (d(4, 0) <= 1.6) return b < 0 ? "h4" : "h2";                                     // antler butt
    if (a >= 5 && a <= 15 && Math.abs(b) <= 2) {                                        // antler grip
      if ((a === 7 || a === 12) && b === -2) return "h3";                               // tines
      if (Math.abs(b) === 2) return "";
      if (a === 10 || a === 11) return b < 0 ? "q2" : "q1";                             // the cord
      return b < 0 ? "h4" : b === 0 ? "h3" : "h1";
    }
    if (a >= 16 && a <= 18 && b >= -4 && b <= 3) return b < -1 ? "y3" : b < 2 ? "y2" : "y1";   // bolster
    if (a >= 19 && a <= TIP) {
      const s = sp(a), e = ed(a);
      if (b < s || b > e) return "";
      if (a >= 33 && a <= 37 && b <= s + 2 && !(a === 33 && b >= s + 1)) return "";       // the gut hook, bitten in
      if (a === 33 && b === s) return "s4";                                               // the hook's barb
      if (a >= 21 && a <= 37 && b === -1) return K.mod(a - f * 5, 18) < 3 ? "W" : "B";     // blood groove
      if (b === s) return "s4";
      if (b === e) return "s4";
      if (b === e - 1) return "s1";
      return b < 0 ? "s3" : "s2";
    }
    return "";
  });
  // the claw charm on its thong
  const [px, py] = K.xyOf(N, 2, 0);
  const [cx, cy] = CHARM[f];
  K.put(g, px - 1, py + 1, "q2"); K.put(g, px - 1 + cx, py + 2, "q2");
  K.put(g, px - 1 + cx, py + 3 + cy, "h4"); K.put(g, px - 2 + cx, py + 3 + cy, "h3"); K.put(g, px - 2 + cx, py + 4 + cy, "h1");
  return g;
}

module.exports = {
  name: "HuntersWarblade",
  sprites: [{ path: "Content/Items/Weapons/Warrior/HuntersWarblade", W: N, H: N, frames: 4, ticks: 10, palette, dark: "121612", glow: "W", draw }],
};