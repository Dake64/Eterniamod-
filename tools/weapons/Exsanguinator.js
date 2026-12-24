// Exsanguinator -- a syringe made a blade (D-069). A plunger for a pommel, finger flanges for a
// guard, a barrel of teal glass with its marks -- filling with blood as you watch -- and a long
// hooked needle whose point burns with spectral light.
// Light from the top-left: the spine side (low b).
"use strict";
const K = require("../weapon-kit.js");
const N = 34, TIP = 62;

const palette = {
  s: "A8B4BC", s1: "4E5A64", s2: "7E8A94", s3: "C2CED6", s4: "EEF4F8",   // steel
  g: "7ED8CC", g1: "3A8A86", g2: "5EB8AE", g3: "B8FFF4",                  // the glass
  m: "EAFFFC",                                                            // the marks
  B: "B01828", C: "E83848",                                               // the blood (glow)
  T: "7EFFF0", W: "E8FFFC",                                               // the spectral point (glow)
};
const BARREL = [19, 37];

function draw(f) {
  const level = BARREL[0] + 2 + f * 4;                                    // the blood rises toward the needle
  const g = K.lat(N, (a, b) => {
    const d = (a0, b0) => K.pxd(a - a0, b - b0);
    if (a >= 1 && a <= 2 && Math.abs(b) <= 4) return b < 0 ? "s4" : "s1";               // the plunger's thumb plate
    if (a >= 3 && a <= 15 && Math.abs(b) <= 1) return b < 0 ? "s3" : b === 0 ? "s2" : "s1";   // the rod
    if (a >= 16 && a <= 18 && Math.abs(b) <= 7) return b < 0 ? "s4" : a === 16 ? "s1" : "s2";  // finger flanges
    if (a >= BARREL[0] && a <= BARREL[1] && Math.abs(b) <= 3) {                         // the barrel
      if (Math.abs(b) === 3) return b < 0 ? "g3" : "g1";
      if (b === -2 && K.mod(a - BARREL[0], 3) === 0) return "m";                        // the marks
      if (a <= level) return a === level ? "C" : "B";
      return b < 0 ? "g2" : "g";
    }
    if (a >= 38 && a <= 40 && Math.abs(b) <= 1) return "s3";                            // the hub
    if (a >= 41 && a <= TIP) {                                                          // the needle, hooking at the end
      const hook = a > TIP - 5 ? Math.round((a - (TIP - 5)) * 0.6) : 0;
      if (b !== hook && b !== hook - 1) return "";
      if (a >= TIP - 1) return f % 2 ? "W" : "T";
      if (a >= TIP - 3) return "T";
      return b === hook - 1 ? "s4" : "s2";
    }
    return "";
  });
  return g;
}

module.exports = {
  name: "Exsanguinator",
  sprites: [{ path: "Content/Items/Weapons/Warrior/Exsanguinator", W: N, H: N, frames: 4, ticks: 9, palette, dark: "0C181A", glow: "BCTW", draw }],
};