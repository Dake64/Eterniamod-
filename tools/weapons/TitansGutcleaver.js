// Titan's Gutcleaver -- a titan's slab (D-069). Bronze plates riveted edge to edge with a steel edge
// welded on along its length; a stepped flat end; a massive guard and pommel. A rune on each plate
// wakes in turn, and on the last beat all of them -- the quake.
// Light from the top-left: the spine side (low b).
"use strict";
const K = require("../weapon-kit.js");
const N = 40, TIP = 76;

const palette = {
  z: "A8783C", z1: "4E3418", z2: "7A5428", z3: "A8783C", z4: "D8AA64",   // bronze
  s: "A0A8B4", s1: "5A6270", s2: "A0A8B4", s3: "D4DAE2",                  // the welded steel edge
  k: "3A2A1E", k1: "1E140C", k2: "3A2A1E", k3: "5A4430",                  // the grip
  r: "5A3C1C",                                                            // a sleeping rune
  O: "FF9A30", Q: "FFE08A",                                               // a woken rune (glow)
};
const PLATES = [[30, 40], [41, 51], [52, 62], [63, TIP]];
const SP = -6, ED = 5;

function draw(f) {
  return K.lat(N, (a, b) => {
    const d = (a0, b0) => K.pxd(a - a0, b - b0);
    if (d(4, 0) <= 2.6) return d(4, 0) <= 1 ? (f === 3 ? "O" : "r") : b < 0 ? "z4" : "z2";   // pommel with a rune
    if (a >= 7 && a <= 22 && Math.abs(b) <= 1) return K.mod(a, 3) === 0 ? (b < 0 ? "z4" : "z2") : b > 0 ? "k1" : "k3";
    if (a >= 23 && a <= 29 && Math.abs(b) <= 8) {                                       // the massive guard
      if (Math.abs(b) >= 7) return b < 0 ? "z4" : "z1";
      if (a === 26 && Math.abs(b) === 4) return "s3";                                    // rivets
      return a === 23 ? "z1" : b < 0 ? "z4" : b < 3 ? "z3" : "z2";
    }
    if (a >= 30 && a <= TIP) {
      const step = a > TIP - 6 ? (a > TIP - 3 ? 4 : 2) : 0;                              // the stepped end
      if (b < SP + step || b > ED) return "";
      if (b >= ED - 1) return b === ED ? "s3" : "s1";                                    // the steel edge
      for (let i = 0; i < PLATES.length; i++) {
        const [lo, hi] = PLATES[i];
        if (a < lo || a > hi) continue;
        if (a === hi && i < 3) return "z1";                                              // the seam
        if (a === lo + 1 && (b === SP + 1 + step || b === ED - 3)) return "s3";         // rivets
        const mid = Math.round((lo + hi) / 2);
        if (d(mid, -1) <= 1.6 && (a === mid || b === -1)) return f === 3 || f === i ? (a === mid && b === -1 ? "Q" : "O") : "r";
      }
      if (b === SP + step) return "z4";
      return b < 0 ? "z3" : "z2";
    }
    return "";
  });
}

module.exports = {
  name: "TitansGutcleaver",
  sprites: [{ path: "Content/Items/Weapons/Warrior/TitansGutcleaver", W: N, H: N, frames: 4, ticks: 10, palette, dark: "180E06", glow: "OQ", draw }],
};