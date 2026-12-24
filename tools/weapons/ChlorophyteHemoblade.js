// Chlorophyte Hemoblade -- a living leaf for a blade (D-069). Widest past the middle, to a point;
// a midrib and side veins run forward to its serrated margin -- red, for it drinks blood -- and
// they pulse like a heartbeat. Curled leaves for a guard, a grip of vine.
// Light from the top-left: the spine side (low b).
"use strict";
const K = require("../weapon-kit.js");
const N = 34, TIP = 62;

const palette = {
  l: "46B03A", l1: "1E5A22", l2: "2C7C32", l3: "46B03A", l4: "92E25E",   // leaf
  v: "4E8A34", v1: "24421A", v2: "3E6A2A", v3: "6EA040",                  // vine and stem
  R: "C81E2C", S: "FF5060",                                               // the veins (glow): rest, beat
};
const half = (a) => {
  const t = (a - 24) / (TIP - 24);                                        // a leaf: swells, then narrows to a point
  return Math.max(0, Math.round(Math.sin(Math.min(1, t * 1.15) * Math.PI) * 5));
};

function draw(f) {
  const vein = f === 0 || f === 2 ? "S" : "R";                            // lub-dub
  return K.lat(N, (a, b) => {
    const d = (a0, b0) => K.pxd(a - a0, b - b0);
    if (d(4, 0) <= 1.5) return b < 0 ? "v3" : "v1";
    if (a >= 6 && a <= 18 && Math.abs(b) <= 1) return K.mod(a - b, 3) === 0 ? "v3" : b > 0 ? "v1" : "v2";
    // the curled leaves of the guard
    if (a >= 19 && a <= 23 && Math.abs(b) <= 5 && Math.abs(b) >= 1) return Math.abs(b) >= 4 ? (b < 0 ? "l4" : "l2") : b < 0 ? "l3" : "l1";
    if (a >= 19 && a <= 23 && b === 0) return "v2";
    if (a >= 24 && a <= TIP) {
      const h = Math.max(1, half(a));
      const serr = Math.abs(b) === h && K.mod(a, 3) === 0;                               // the serrated margin
      if (Math.abs(b) > h || serr) return "";
      if (b === 0 && a < TIP - 2) return vein;                                            // the midrib
      // side veins running forward from the midrib to the margin
      if (Math.abs(b) < h && K.mod(a - Math.abs(b), 6) === 0) return vein;
      if (Math.abs(b) === h) return b < 0 ? "l4" : "l1";
      return b < 0 ? "l3" : "l2";
    }
    return "";
  });
}

module.exports = {
  name: "ChlorophyteHemoblade",
  sprites: [{ path: "Content/Items/Weapons/Warrior/ChlorophyteHemoblade", W: N, H: N, frames: 4, ticks: 9, palette, dark: "0C180C", glow: "RS", draw }],
};