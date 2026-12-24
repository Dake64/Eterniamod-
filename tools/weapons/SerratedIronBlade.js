// Serrated Iron Blade -- a butcher's saw made a sword (D-069). A broad iron slab with a straight
// spine and a clipped end; raked teeth all down the edge (it cuts on the pull), the ones near the
// end red with blood; a streak of rust, a hole to hang it by, an iron bolster riveted to a wooden
// grip. A drop of blood gathers on the last tooth and falls; a glint runs the sharpened teeth.
// Light from the top-left: the spine side (low b).
"use strict";
const K = require("../weapon-kit.js");
const N = 26, TIP = 46;

const palette = {
  i: "868C98", i1: "4A505C", i2: "6E7480", i3: "9EA4AE", i4: "C8CCD2",   // iron
  e: "D6DADE", e1: "A8AEB6", e2: "D6DADE",                                // the honed teeth
  t: "8A5A30", t1: "4E321C", t2: "8A5A30", t3: "B07C48",                  // rust
  w: "6A4630", w1: "3A2618", w2: "6A4630", w3: "8E6444",                  // the grip's wood
  B: "B01E24", B1: "6E1014", B2: "B01E24", B3: "E0444A",                  // blood
  W: "FFFFFF",                                                            // the glint (glow)
};
const SP = -4;
function edge(a) {
  if (a > TIP - 3) return 2 - (a - (TIP - 3)) * 2;                        // the clipped end
  const t = K.mod(a - 19, 5);                                             // raked teeth
  return 2 + (t < 4 ? Math.floor(t / 1.5) : 0);
}
const DROP = [null, [0, 1], [0, 3], [0, 6]];

function draw(f) {
  const g = K.lat(N, (a, b) => {
    const d = (a0, b0) => K.pxd(a - a0, b - b0);
    if (d(4, 0) <= 1.6) return b < 0 ? "i4" : "i2";                                     // pommel nut
    if (a >= 5 && a <= 13 && Math.abs(b) <= 2) {                                        // the grip
      if (Math.abs(b) === 2) return "";
      if (a === 8 || a === 11) return b === 0 ? "i4" : "";                              // rivets
      return b < 0 ? "w3" : b > 0 ? "w1" : "w2";
    }
    if (a >= 14 && a <= 16 && b >= -5 && b <= 3) return a === 14 ? "i1" : b < -3 ? "i4" : b < 1 ? "i3" : "i2";  // bolster
    if (a >= 17 && a <= TIP) {
      const ed = edge(a);
      if (b < SP || b > ed) return "";
      if (a > TIP - 3 && b < SP + (a - (TIP - 3))) return "";
      if (d(38, -2) <= 1.2) return "";                                                   // the hanging hole
      if (d(38, -2) <= 2.1) return "i1";
      if (b >= 2) {
        if (a >= 37 && b === ed) return "B2";                                            // blood on the end teeth
        if (a === 20 + f * 6 && b === ed) return "W";
        return b === ed ? "e2" : "e1";
      }
      if (b === SP) return "i4";
      if (b === SP + 1) return "i3";
      if (a >= 21 && a <= 29 && b === -1 + (K.mod(a, 3) === 0 ? 1 : 0)) return a < 25 ? "t3" : "t2";   // rust streak
      return b <= 0 ? "i2" : "i1";
    }
    return "";
  });
  // the drop of blood on the last tooth
  if (DROP[f]) {
    const [x, y] = K.xyOf(N, 44, 4);
    K.put(g, x, y + DROP[f][1], f === 3 ? "B3" : "B2");
    if (f === 2) K.put(g, x, y + 2, "B1");
  }
  return g;
}

module.exports = {
  name: "SerratedIronBlade",
  sprites: [{ path: "Content/Items/Weapons/Warrior/SerratedIronBlade", W: N, H: N, frames: 4, ticks: 8, palette, dark: "141218", glow: "W", draw }],
};