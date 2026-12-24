// Silverlight Rapier -- a duellist's rapier (D-069). A needle of silver with a short ricasso; a
// domed cup engraved with a rose; long quillons ending in silver pearls; a knuckle bow sweeping down
// to a pear pommel set with a moonstone; a twisted wire grip. A glint climbs the blade and bursts
// into a star at the point. The moonstone and the glint glow.
// Light from the top-left: the spine side (low b).
"use strict";
const K = require("../weapon-kit.js");
const N = 26, TIP = 47;

const palette = {
  s: "A8B0C0", s1: "5C6474", s2: "8A92A4", s3: "C2CAD8", s4: "EEF2F8",   // silver
  c: "8A92A4", c1: "4A5262", c2: "8A92A4", c3: "B4BCCC",                  // the cup's shade
  p: "D0607A", p1: "8A2A40", p2: "D0607A",                                // the rose engraving
  S: "D8E8FF", M: "9AB8F0",                                               // the moonstone (glow)
  W: "FFFFFF", G: "FFE8F0",                                               // the glint (glow)
};

function draw(f) {
  const glint = 23 + f * 7;
  const g = K.lat(N, (a, b) => {
    const d = (a0, b0) => K.pxd(a - a0, b - b0);
    if (d(4, 0) <= 1.0) return f === 3 ? "S" : "M";                                    // the moonstone
    if (d(4, 0) <= 2.4) return b < 0 ? "s4" : b < 2 ? "s3" : "s1";                      // pear pommel
    if (a >= 7 && a <= 13 && Math.abs(b) <= 1) return K.mod(a + b, 2) ? (b < 0 ? "s4" : "s2") : "s1";  // wire grip
    if (d(16, 0) <= 3.6 && a >= 14) {                                                    // the cup
      if (d(16, 0) >= 2.9) return b < 0 ? "s4" : "s2";
      if (d(17, 0) <= 1.2) return "p2";
      return b < 0 ? "c3" : "c1";
    }
    if (a >= 14 && a <= 15 && Math.abs(b) <= 9) {                                       // quillons
      if (Math.abs(b) >= 8) return b < 0 ? "s4" : "s3";                                 // the pearls
      return a === 14 ? "s1" : b < 0 ? "s3" : "s2";
    }
    if (a >= 19 && a <= 22 && Math.abs(b) <= 2) return b < 0 ? "s4" : b < 2 ? "s3" : "s1"; // ricasso
    if (a >= 19 && a <= TIP && Math.abs(b) <= 1) {                                       // the needle
      if (a >= glint && a < glint + 4) return a === glint + 1 ? "W" : "G";
      return b < 0 ? "s4" : b === 0 ? "s3" : "s2";
    }
    return "";
  });
  // the knuckle bow: from the quillon's edge end, sweeping down round the hand to the pommel
  const bow = [[15, 8], [13, 8], [11, 8], [9, 7], [7, 5], [6, 3]];
  for (let i = 1; i < bow.length; i++) {
    const [x0, y0] = K.xyOf(N, ...bow[i - 1]), [x1, y1] = K.xyOf(N, ...bow[i]);
    K.line(g, Math.round(x0), Math.round(y0), Math.round(x1), Math.round(y1), i < 3 ? "s3" : "s2");
  }
  if (f === 3) { const [x, y] = K.xyOf(N, TIP, 0); K.put(g, x + 1, y, "W"); K.put(g, x - 1, y, "G"); K.put(g, x, y + 1, "G"); }
  return g;
}

module.exports = {
  name: "SilverlightRapier",
  sprites: [{ path: "Content/Items/Weapons/Warrior/SilverlightRapier", W: N, H: N, frames: 4, ticks: 6, palette, dark: "141622", glow: "SMWG", draw }],
};