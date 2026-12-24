// Hallowed Bloodletter -- a holy blade of faceted crystal (D-069). Double-edged, a ridge down its
// middle, a pearl sheen with pastel light caught in each facet -- the colours climb the blade; a
// golden guard spreading white wings; a blood ruby at the heart; a white grip bound in gold.
// The facets' light and the ruby glow.
// Light from the top-left: the spine side (low b).
"use strict";
const K = require("../weapon-kit.js");
const N = 30, TIP = 54;

const palette = {
  c: "D8D4EC", c1: "8E88B0", c2: "B8B2D6", c3: "E4E0F4", c4: "FFFFFF",   // pearl crystal
  y: "D0A840", y1: "7A5A18", y2: "D0A840", y3: "FFE488",                  // gold
  w: "F4F4FF", w1: "B8B8D8", w2: "DCDCF0",                                // the wings
  P: "FFB4D8", Q: "A6E2F6", R: "C8B0F6", S: "F2E69C",                     // pastel light (glow)
  U: "E0203C", V: "FF8090",                                               // the ruby (glow)
};
const PASTEL = ["P", "Q", "R", "S"];
const half = (a) => (a > TIP - 7 ? Math.max(0, Math.round((TIP - a) * 0.6)) : 4);

function draw(f) {
  const g = K.lat(N, (a, b) => {
    const d = (a0, b0) => K.pxd(a - a0, b - b0);
    if (d(4, 0) <= 1.7) return b < 0 ? "y3" : "y1";
    if (a >= 6 && a <= 15 && Math.abs(b) <= 1) return K.mod(a, 4) === 0 ? (b < 0 ? "y3" : "y2") : b > 0 ? "w1" : "w";
    if (d(18, 0) <= 1.1) return f % 2 ? "V" : "U";                                     // the ruby
    if (a >= 16 && a <= 20 && Math.abs(b) <= 3) return b < 0 ? "y3" : a === 16 ? "y1" : "y2";
    if (a >= 21 && a <= TIP) {
      const h = half(a);
      if (Math.abs(b) > h) return "";
      if (b === 0) return "c4";                                                          // the ridge
      // a facet every few steps holds pastel light; the colours climb, frame by frame
      const facet = Math.floor((a - 21) / 5);
      if (K.mod(a - 21, 5) === 2 && Math.abs(b) === Math.min(2, h)) return PASTEL[K.mod(facet - f, 4)];
      if (Math.abs(b) === h) return b < 0 ? "c3" : "c1";
      return b < 0 ? "c3" : "c2";
    }
    return "";
  });
  // the wings: three feathers a side fanning from the guard toward the pommel
  for (const side of [-1, 1]) for (let i = 0; i < 3; i++) {
    const [x0, y0] = K.xyOf(N, 18, side * 3), [x1, y1] = K.xyOf(N, 16 - i * 3, side * (7 - i));
    K.line(g, Math.round(x0), Math.round(y0), Math.round(x1), Math.round(y1), i === 0 ? "w" : side < 0 ? "w2" : "w1");
  }
  return g;
}

module.exports = {
  name: "HallowedBloodletter",
  sprites: [{ path: "Content/Items/Weapons/Warrior/HallowedBloodletter", W: N, H: N, frames: 4, ticks: 8, palette, dark: "1A1428", glow: "PQRSUV", draw }],
};