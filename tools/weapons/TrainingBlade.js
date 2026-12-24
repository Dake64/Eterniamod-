// Training Blade -- the Warrior's first sword (D-069). An oak waster for sparring: a squared spine,
// a rounded point, three chalk nicks where it was parried; a round leather guard rimmed in brass, a
// leather grip wrapped in a diamond, a brass pommel cap with a red cord tied through it that swings
// as it is carried. A polished glint runs along the spine.
// Light from the top-left: on the lattice that is the spine side (low b).
"use strict";
const K = require("../weapon-kit.js");
const N = 26, TIP = 46;

const palette = {
  o: "A87642", o1: "5E3E22", o2: "8A5E34", o3: "B88550", o4: "DDB078",   // oak
  l: "5A3A26", l1: "33200F", l2: "5A3A26", l3: "82583A",                  // leather
  y: "B08A3A", y1: "6E5020", y2: "B08A3A", y3: "E0C068",                  // brass
  r: "B02A2A", r1: "6E1414", r2: "B02A2A", r3: "E05050",                  // the cord
  m: "EDE6D6",                                                            // chalk
  W: "FFF6D8",                                                            // the polish (glow)
};
const SWING = [[0, 1], [1, 1], [1, 0], [0, 0]];          // the cord's end, frame by frame

function draw(f) {
  const g = K.lat(N, (a, b) => {
    const d = (a0, b0) => K.pxd(a - a0, b - b0);
    if (d(4, 0) <= 1.9) return b < -1 ? "y3" : b < 1 ? "y2" : "y1";                      // pommel cap
    if (a >= 6 && a <= 12 && Math.abs(b) <= 1) {                                        // the grip
      if (a === 6 || a === 12) return b < 0 ? "y3" : "y2";
      return K.mod(a + b, 4) === 0 ? "l3" : b > 0 ? "l1" : "l2";
    }
    if (a >= 13 && a <= 15 && Math.abs(b) <= 4) {                                       // the guard
      if (Math.abs(b) === 4) return b < 0 ? "y3" : "y1";
      return a === 13 ? "l1" : b < 0 ? "l3" : "l2";
    }
    if (a >= 16 && a <= TIP) {                                                          // the blade
      const half = a > TIP - 6 ? Math.max(0, Math.round((TIP - a) / 2)) : 3;             // a tapered point
      if (b < -Math.min(3, half) || b > Math.min(2, half)) return "";
      if (a === 19 + f * 6 && b === -Math.min(3, half)) return "W";   // odd a: the spine row (b = -3) is odd too
      if (b === -Math.min(3, half)) return "o4";
      if ((a === 25 || a === 29 || a === 33) && b === 1) return "m";                     // chalk nicks
      if (b === Math.min(2, half)) return "o1";
      if (b === -2 || b === -1) return "o3";
      return K.mod(a, 7) === 0 && b === 0 ? "o1" : "o2";                                 // grain
    }
    return "";
  });
  // the red cord through the pommel, its end swinging
  const [px, py] = K.xyOf(N, 2, 0);
  const [sx, sy] = SWING[f];
  K.put(g, px - 1, py + 1, "r2"); K.put(g, px - 1, py + 2, "r3");
  K.put(g, px - 2 + sx, py + 3, "r2"); K.put(g, px - 2 + sx, py + 4 + sy, "r1");
  K.put(g, px - 3 + sx, py + 4, "r2");
  return g;
}

module.exports = {
  name: "TrainingBlade",
  sprites: [{ path: "Content/Items/Weapons/Warrior/TrainingBlade", W: N, H: N, frames: 4, ticks: 10, palette, dark: "1C1410", glow: "W", draw }],
};