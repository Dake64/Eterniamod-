// Dread Reaver -- a falx (D-069): a war scythe's blade on a sword's long grip. The blade hooks
// forward, its cutting edge on the inside of the curve, and that edge holds a crimson glow that
// breathes; the long grip is bound in chain, with a ring for a guard and a spiked iron pommel.
// Light from the top-left: the spine side (low b).
"use strict";
const K = require("../weapon-kit.js");
const N = 32, TIP = 58;

const palette = {
  i: "4A464E", i1: "242228", i2: "3A3640", i3: "5E5A66", i4: "8A8692",   // dark iron
  c: "5E5A66", c1: "2E2C34", c2: "5E5A66", c3: "94909C",                  // chain
  g: "2A2228", g1: "16121A", g2: "2A2228",                                // grip leather
  d: "6E1A26", d1: "46101C", d2: "6E1A26",                                // the bevel, dried red
  R: "A01828", S: "D83040", T: "FF6A70",                                  // the breathing edge (glow)
};
const BREATH = ["R", "S", "T", "S"];
const bend = (a) => (a < 23 ? 0 : Math.round(Math.pow((a - 23) / (TIP - 23), 2) * 7));   // it hooks forward
const sp = (a) => bend(a) - 3 - (a > 35 && a < 50 ? 1 : 0);
const ed = (a) => (a > TIP - 5 ? bend(a) + 2 - Math.round((a - (TIP - 5)) * 1.2) : bend(a) + 2);

function draw(f) {
  return K.lat(N, (a, b) => {
    const d = (a0, b0) => K.pxd(a - a0, b - b0);
    if (a <= 3 && Math.abs(b) <= 1) return a === 1 ? "i4" : "i2";                      // the spiked pommel
    if (d(5, 0) <= 1.8) return b < 0 ? "i4" : "i1";
    if (a >= 7 && a <= 19 && Math.abs(b) <= 1) {                                        // the long chained grip
      if (K.mod(a, 3) === 0) return b < 0 ? "c3" : "c1";
      return b === 0 ? "g2" : b < 0 ? "c2" : "g1";
    }
    if (d(21, 0) <= 2.6 && d(21, 0) >= 1.4) return b < 0 ? "i4" : "i2";               // the ring guard
    if (a >= 21 && a <= 22 && Math.abs(b) <= 1) return "i3";
    if (a >= 23 && a <= TIP) {
      const s = sp(a), e = ed(a);
      if (b < s || b > e) return "";
      if (b === e) return BREATH[f];                                                      // the inner edge breathes
      if (b === e - 1) return "d2";
      if (b === s) return "i4";
      if (b === s + 1) return "i3";
      return b < bend(a) ? "i2" : "i1";
    }
    return "";
  });
}

module.exports = {
  name: "DreadReaver",
  sprites: [{ path: "Content/Items/Weapons/Warrior/DreadReaver", W: N, H: N, frames: 4, ticks: 9, palette, dark: "100A0E", glow: "RST", draw }],
};