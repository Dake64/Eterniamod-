// Bloodletter Blade -- the Swordsman's own katana (D-069). A long, gently curved blade; its temper
// line is a vein of blood that runs toward the point; a gold collar; a guard shaped like a red
// spider lily; a black-and-crimson diamond wrap; a gold pommel cap.
// Light from the top-left: the spine side (low b).
"use strict";
const K = require("../weapon-kit.js");
const N = 34, TIP = 63;

const palette = {
  s: "B8BCC8", s1: "5A5E6C", s2: "8E92A0", s3: "CCD0DA", s4: "F0F2F8",   // the steel
  k: "201820", k1: "100C10", k2: "201820",                                // black wrap
  c: "8A1A2A", c1: "5A0E1A", c2: "8A1A2A", c3: "C02A40",                  // crimson
  y: "C8A040", y1: "7A5A18", y2: "C8A040", y3: "F4D880",                  // gold
  V: "D02038", H: "FF6070",                                               // the blood vein (glow)
};
const curve = (a) => (a < 24 ? 0 : -Math.round(Math.pow((a - 24) / (TIP - 24), 2) * 3));

function draw(f) {
  const pulse = 26 + f * 9;
  const g = K.lat(N, (a, b) => {
    const d = (a0, b0) => K.pxd(a - a0, b - b0);
    if (d(3, 0) <= 1.5) return b < 0 ? "y3" : "y1";                                     // the cap
    if (a >= 5 && a <= 18 && Math.abs(b) <= 1) return K.mod(a + b, 4) === 0 ? "c3" : K.mod(a - b, 4) === 0 ? "c1" : "k2";   // the wrap
    if (a >= 21 && a <= 22 && Math.abs(b) <= 2) return b < 0 ? "y3" : "y2";             // the collar
    if (a >= 23 && a <= TIP) {
      const c = curve(a), taper = a > TIP - 5 ? Math.round((a - (TIP - 5)) * 0.7) : 0;
      if (b < c - 2 + taper || b > c + 2) return "";
      if (b === c + 1 && a < TIP - 3) return a >= pulse && a < pulse + 4 ? "H" : K.mod(a, 2) ? "V" : "c2";   // the temper line, a vein
      if (b === c + 2) return "s4";
      if (b === c - 2 + taper) return "s3";
      return b < c ? "s3" : "s2";
    }
    return "";
  });
  // the spider-lily guard: thin red petals curling out from the collar
  for (const side of [-1, 1]) for (let i = 0; i < 3; i++) {
    const [x0, y0] = K.xyOf(N, 20, side * 2), [x1, y1] = K.xyOf(N, 22 - i * 2, side * (5 + i));
    K.line(g, Math.round(x0), Math.round(y0), Math.round(x1), Math.round(y1), i === 1 ? "c3" : "c2");
    K.put(g, Math.round(x1), Math.round(y1) - 1, "c3");
  }
  return g;
}

module.exports = {
  name: "BloodletterBlade",
  sprites: [{ path: "Content/Items/Weapons/Promotion/BloodletterBlade", W: N, H: N, frames: 4, ticks: 6, palette, dark: "120A10", glow: "VH", draw }],
};