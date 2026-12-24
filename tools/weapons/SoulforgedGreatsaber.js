// Soulforged Greatsaber -- Prototype-02's (D-069), in 02's colours: 01's body restored, ivory, a
// crimson cloth grip, gold for every repair and gold light. A great ivory saber mended with gold
// seams where it cracked (a glint runs them), a crescent guard of gold horns round a Soul gem, and
// light past the point.
// Light from the top-left: the spine side (low b).
"use strict";
const K = require("../weapon-kit.js");
const N = 40, TIP = 72;

const palette = {
  o: "F0E6D0", o1: "A8987A", o2: "D0C2A2", o3: "F0E6D0", o4: "FFFAEE",   // ivory
  y: "E0B040", y1: "8A6418", y2: "E0B040", y3: "FFE080",                  // gold
  r: "A82030", r1: "6E1420", r2: "A82030", r3: "D04050",                  // crimson cloth
  G: "FFD060", H: "FFF2B0",                                               // gold light (glow)
};
const curve = (a) => (a < 28 ? 0 : -Math.round(Math.pow((a - 28) / (TIP - 28), 2) * 4));
const SEAM = [[34, 0], [35, 1], [36, 1], [37, 2], [48, -2], [49, -1], [50, -1], [51, 0], [52, 1], [60, 0], [61, -1], [62, -1]];

function draw(f) {
  const g = K.lat(N, (a, b) => {
    const d = (a0, b0) => K.pxd(a - a0, b - b0);
    if (d(4, 0) <= 2.2) return b < 0 ? "y3" : "y1";
    if (a >= 7 && a <= 22 && Math.abs(b) <= 1) return K.mod(a - b, 4) === 0 ? "r3" : b > 0 ? "r1" : "r2";   // crimson cloth wrap
    if (d(25, 0) <= 1.4) return f % 2 ? "H" : "G";                                     // the Soul gem
    if (a >= 23 && a <= 27 && Math.abs(b) <= 3) return b < 0 ? "y3" : "y2";
    if (a >= 28 && a <= TIP) {
      const c = curve(a), half = a > TIP - 7 ? Math.round((TIP - a) * 0.55) : 4;
      if (b < c - half || b > c + half) return "";
      for (let i = 0; i < SEAM.length; i++) {                                           // gold seams; a glint runs them
        if (a === SEAM[i][0] && b === c + SEAM[i][1]) return K.mod(i - f * 3, 12) < 2 ? "H" : "y2";
      }
      if (b === c + half) return "o4";
      if (b === c - half) return "o4";
      return b < c ? "o3" : "o2";
    }
    return "";
  });
  // the crescent guard: two gold horns curving up toward the blade
  for (const side of [-1, 1]) {
    const pts = [[25, 3], [24, 6], [26, 8], [29, 9]];
    for (let i = 1; i < pts.length; i++) {
      const [x0, y0] = K.xyOf(N, pts[i - 1][0], side * pts[i - 1][1]), [x1, y1] = K.xyOf(N, pts[i][0], side * pts[i][1]);
      K.line(g, Math.round(x0), Math.round(y0), Math.round(x1), Math.round(y1), side < 0 ? "y3" : "y1");
    }
  }
  // light past the point
  const [x, y] = K.xyOf(N, TIP + 3, curve(TIP));
  K.put(g, x, y, "H"); if (f % 2 === 0) { K.put(g, x + 1, y - 1, "G"); K.put(g, x - 1, y + 1, "G"); }
  return g;
}

module.exports = {
  name: "SoulforgedGreatsaber",
  sprites: [{ path: "Content/Items/Weapons/Boss/SoulforgedGreatsaber", W: N, H: N, frames: 4, ticks: 8, palette, dark: "1A140C", glow: "GH", draw }],
};