// The weapons held by their own look (D-069): the light they share, drawn by Content/Projectiles/
// Held/HeldWeapon.cs over any IHeldWeapon. Both are all light: no outline, drawn additively in game.
//   * HeldWeapon -- a MUZZLE FLASH, three frames pointing right from its root (the muzzle): the
//     bloom with three prongs, then smaller, then the last wisps. White at the root, yellow, orange,
//     red at the ends.
//   * RuneCircle -- the circle a staff opens at its head while it casts: two rings, a band of runes
//     between them, a star of two triangles inside, a spark at the centre. Drawn in greys (the game
//     tints it with the spell's element) and squeezed edge-on toward where the spell goes.
"use strict";
const K = require("../weapon-kit.js");

const flashPalette = { W: "FFFFF0", y: "FFE070", o: "FF9030", r: "C84A20" };
const FLASH = [
  [
    "......r.......",
    ".....oy....r..",
    "..oyyWyo..oo..",
    ".yWWWWWyyyoor.",
    "yWWWWWWWWyyoor",
    ".yWWWWWyyyoor.",
    "..oyyWyo..oo..",
    ".....oy....r..",
    "......r.......",
  ],
  [
    "..............",
    "..............",
    "....oyo.......",
    "..oyWWyyoo....",
    ".yWWWWWyyoor..",
    "..oyWWyyoo....",
    "....oyo.......",
    "..............",
    "..............",
  ],
  [
    "..............",
    "..............",
    "......r.......",
    "..o.ro........",
    ".oyyoo.r......",
    "..o.ro........",
    "......r.......",
    "..............",
    "..............",
  ],
];

const RW = 40, RC = RW / 2;
const runePalette = { R1: "FFFFFF", R2: "C8C8D8", R3: "8A8AA0" };
function runeCircle() {
  const g = K.grid(RW, RW);
  const slot = (Math.PI * 2) / 12;
  K.disc(g, RC, RC, 17.6, 19.0, "R1");                       // the outer ring
  K.disc(g, RC, RC, 12.4, 13.3, "R2");                       // the inner ring
  K.disc(g, RC, RC, 13.9, 16.9, (dx, dy, r) => {             // the runes between them
    const t = Math.atan2(dy, dx) + Math.PI, k = Math.floor(t / slot), u = t / slot - k;
    if (u < 0.2 || u > 0.8) return "";
    if (k % 2 === 0) return Math.abs(u - 0.5) < 0.1 ? "R2" : "";                    // a bar across the band
    return Math.abs(r - 15.4) < 0.7 && Math.abs(u - 0.5) < 0.28 ? "R3" : "";        // a dash along it
  });
  for (const start of [-Math.PI / 2, Math.PI / 2]) {         // the star: two triangles
    const v = [0, 1, 2].map((i) => start + (i * Math.PI * 2) / 3).map((a) => [RC - 0.5 + Math.cos(a) * 11.6, RC - 0.5 + Math.sin(a) * 11.6]);
    for (let i = 0; i < 3; i++) K.line(g, Math.round(v[i][0]), Math.round(v[i][1]), Math.round(v[(i + 1) % 3][0]), Math.round(v[(i + 1) % 3][1]), "R3");
  }
  K.disc(g, RC, RC, 0, 1.6, "R1");                           // the spark at the centre
  K.disc(g, RC, RC, 3.0, 3.7, "R2");
  return g;
}

module.exports = {
  name: "HeldFx",
  sprites: [
    { path: "Content/Projectiles/Held/HeldWeapon", W: 14, H: 9, frames: 3, palette: flashPalette, outline: false, merge: false, draw: (f) => K.pic(FLASH[f]) },
    { path: "Content/Projectiles/Held/RuneCircle", W: RW, H: RW, frames: 1, palette: runePalette, outline: false, merge: false, draw: runeCircle },
  ],
};
