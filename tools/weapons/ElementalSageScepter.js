// Elemental Sage Scepter -- the strongest pre-Hardmode magic weapon, Skeletron's drop (D-069
// sample). A sage's orrery on a staff of bone: a gold ring held by four spokes round a white core,
// one gem of each element set in it -- fire at the point (fire rises), water on the low side, earth
// at the base where the ring meets the staff, wind on the high side -- and the light passes from
// gem to gem as it casts each element in turn. The staff is pale bone (it comes from the Dungeon's
// guardian) bound with gold, a gold spike crowns it and a gold ferrule shoes it.
// Element colours are ElementalAttunement.ColorOf's. Light from the top-left (the spine side, low b).
"use strict";
const K = require("../weapon-kit.js");
const N = 28;

const palette = {
  i: "BDB094", i1: "8A7E66", i2: "BDB094", i3: "E6DCC0", i4: "FFF8E6",                 // bone
  g: "B0862E", g1: "6A4A14", g2: "B0862E", g3: "E2BC52", g4: "FFF0A0",                 // gold
  F: "D85A28", F1: "8A2A10", F2: "D85A28", F3: "FF6E32", F4: "FFC890",                 // fire
  A: "3A78D0", A1: "1E3C8A", A2: "3A78D0", A3: "4696FF", A4: "B4DCFF",                 // water
  V: "5AB890", V1: "2A7A5A", V2: "5AB890", V3: "96F0AA", V4: "E0FFE8",                 // wind
  T: "9C6428", T1: "52300F", T2: "9C6428", T3: "D2A064", T4: "F4DCA8",                 // earth
  C: "FFF8E0", c: "FFE08A",                                                            // the core (glow)
};
// The head is drawn in screen space round a point on the staff's axis: the ring, the core, and the
// four gems in a cross on the ring, lit one per frame clockwise from the top (the order the staff
// casts them: fire, water, earth, wind).
const CX = 20, CY = 8, R = 4.5;
const GEMS = [
  { key: "F", at: [CX, CY - R], frame: 0 },
  { key: "A", at: [CX + R, CY], frame: 1 },
  { key: "T", at: [CX, CY + R], frame: 2 },
  { key: "V", at: [CX - R, CY], frame: 3 },
];

function head(g, f) {
  for (let y = 0; y < N; y++) for (let x = 0; x < N; x++) {
    const px = x + 0.5, py = y + 0.5, dx = px - CX, dy = py - CY, r = Math.hypot(dx, dy);
    let k = "";
    // the crowning spike, out along the staff's axis between the fire and water gems
    const along = (dx - dy) / Math.SQRT2, across = (dx + dy) / Math.SQRT2;
    if (along > 4.4 && along < 6.9 && Math.abs(across) < (along < 5.5 ? 1.1 : 0.6)) k = across < 0 ? "g4" : "g3";
    if (r >= 3.9 && r <= 4.9) k = dx + dy < -2.5 ? "g4" : dx + dy < 1 ? "g3" : dx + dy < 3.5 ? "g2" : "g1";
    else if (r < 3.9 && (Math.abs(dx) < 0.6 || Math.abs(dy) < 0.6)) k = dx + dy < 0 ? "g3" : "g2";
    if (r <= 0.8) k = "C"; else if (r <= 1.6) k = "c";
    for (const gem of GEMS) {
      const ex = px - gem.at[0], ey = py - gem.at[1], m = Math.abs(ex) + Math.abs(ey);
      if (m > 2.1) continue;
      const on = gem.frame === f, lit = ex + ey < 0;
      k = gem.key + (on ? (m < 1.1 || lit ? "4" : "3") : lit || m < 1.1 ? "2" : "1");
    }
    if (k) K.put(g, x, y, k);
  }
  return g;
}

function draw(f) {
  const staff = K.lat(N, (a, b) => {
    // ---- the collar where staff and ring meet
    if (a >= 28 && a <= 31 && Math.abs(b) <= (a === 28 ? 1 : 2)) return b < 0 ? "g3" : b < 2 ? "g2" : "g1";
    // ---- the bone staff, bound with gold, shod in a gold ferrule
    if (a >= 2 && a <= 27 && Math.abs(b) <= (a <= 3 ? 0 : 1)) {
      if (a <= 5) return b < 0 ? "g3" : "g2";
      if (a === 12 || a === 13 || a === 20 || a === 21) return b < 0 ? "g3" : b === 0 ? "g2" : "g1";
      return b < 0 ? "i3" : b === 0 ? "i2" : "i1";
    }
    return "";
  });
  return head(staff, f);
}
module.exports = {
  name: "ElementalSageScepter",
  sprites: [{ path: "Content/Items/Weapons/Magic/ElementalSageScepter", W: N, H: N, frames: 4, ticks: 9, palette, dark: "120E14", glow: ["F3", "F4", "A3", "A4", "V3", "V4", "T3", "T4", "C", "c"], draw }],
};
