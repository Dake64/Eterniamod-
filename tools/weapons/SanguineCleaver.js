// Sanguine Cleaver -- a giant chopper of blood-steel (D-069). A straight back, a belly to its edge,
// a clipped end; a vial of blood set in a gilded frame at the guard fills as you watch -- the
// charge -- feeding a channel that runs down the blade; a black grip ringed in gold.
// Light from the top-left: the spine side (low b).
"use strict";
const K = require("../weapon-kit.js");
const N = 40, TIP = 76;

const palette = {
  s: "6A4048", s1: "2E1418", s2: "4E2A30", s3: "7A4C54", s4: "A87880",   // blood-steel
  e: "D8B0B4",                                                            // the honed edge
  y: "C09838", y1: "6E5018", y2: "C09838", y3: "F0D070",                  // gold
  k: "241C20", k1: "120C10", k2: "241C20", k3: "3E3238",                  // the grip
  v: "9AB0C0", v1: "5A6878",                                              // the vial's glass
  B: "C01828", C: "FF3A48",                                               // the blood (glow)
};
const SP = -6;
function edge(a) {
  if (a > TIP - 4) return 4;                                              // a square end, a hard corner at the edge
  return 4 + (a > 40 && a < 66 ? Math.round(Math.sin((a - 40) / 26 * Math.PI) * 2) : 0);   // the belly
}

function draw(f) {
  const level = 1 + f;                                                    // the vial fills (1-4 of 4)
  return K.lat(N, (a, b) => {
    const d = (a0, b0) => K.pxd(a - a0, b - b0);
    if (d(4, 0) <= 2.1) return b < 0 ? "y3" : "y1";                                     // gold pommel
    if (a >= 6 && a <= 21 && Math.abs(b) <= 1) {                                        // the grip
      if (K.mod(a, 5) === 1) return b < 0 ? "y3" : "y2";
      return b > 0 ? "k1" : b < 0 ? "k3" : "k2";
    }
    if (a >= 22 && a <= 29 && b >= -5 && b <= 5) {                                      // the gilded frame...
      const inA = a >= 23 && a <= 28, inB = Math.abs(b) <= 3;
      if (inA && inB) {                                                                 // ...and its vial
        const fill = 23 + (6 - Math.round(level * 1.5));
        if (Math.abs(b) === 3) return "v1";
        return a >= fill ? (a === fill ? "C" : "B") : "v";
      }
      return b < 0 ? "y3" : a === 22 ? "y1" : "y2";
    }
    if (a >= 30 && a <= TIP) {
      const e = edge(a);
      if (b < SP || b > e) return "";
      if (a > TIP - 6 && b < SP + Math.round((a - (TIP - 6)) * 1.5)) return "";             // the back clipped at an angle
      if (a === TIP) return "s1";
      if (b === -1 && a <= 30 + level * 10 && a < TIP - 5) return a === 30 + level * 10 ? "C" : "B";   // the channel fills
      if (b === e) return "e";
      if (b === e - 1) return "s1";
      if (b === SP) return "s4";
      if (b === SP + 1) return "s3";
      return b < 0 ? "s2" : "s1";
    }
    return "";
  });
}

module.exports = {
  name: "SanguineCleaver",
  sprites: [{ path: "Content/Items/Weapons/Warrior/SanguineCleaver", W: N, H: N, frames: 4, ticks: 9, palette, dark: "12060A", glow: "BC", draw }],
};