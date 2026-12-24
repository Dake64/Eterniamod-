// Nullsteel Reaver -- a blade broken into four pieces that the void still holds in line (D-069).
// Each piece floats on its own beat; the gaps between them burn with void light; the point is a
// shard on its own. An angular black guard, a grip with violet runes.
// Light from the top-left: the spine side (low b).
"use strict";
const K = require("../weapon-kit.js");
const N = 30, TIP = 54;

const palette = {
  n: "3A3E5A", n1: "16182A", n2: "2A2E44", n3: "4E5474", n4: "8088B0",   // nullsteel
  e: "B0B8E0",                                                            // the edge
  k: "1E1A2A", k1: "0E0C16", k2: "1E1A2A", k3: "34304A",                  // the hilt
  V: "9B43EF", H: "D77BFF", W: "F2E0FF",                                  // void light (glow)
};
const PIECES = [[21, 28], [31, 37], [40, 45], [48, TIP]];
const BEAT = [[0, 1, 0, -1], [1, 0, -1, 0], [0, -1, 0, 1], [-1, 0, 1, 0]];  // each piece's drift, frame by frame

function draw(f) {
  return K.lat(N, (a, b) => {
    const d = (a0, b0) => K.pxd(a - a0, b - b0);
    if (d(4, 0) <= 1.7) return b < 0 ? "n4" : "n1";
    if (a >= 6 && a <= 15 && Math.abs(b) <= 1) return K.mod(a, 4) === 1 && b === 0 ? "V" : b > 0 ? "k1" : "k3";   // runes in the grip
    if (a >= 16 && a <= 19 && Math.abs(b) <= 5 - (a - 16)) return b < 0 ? "n3" : "k2";  // the angular guard
    for (let i = 0; i < PIECES.length; i++) {
      const [lo, hi] = PIECES[i], o = BEAT[i][f];
      if (a < lo || a > hi) continue;
      const bb = b - o;
      const tipCut = i === 3 ? Math.round((a - lo) * 0.45) : 0;                         // the point shard tapers
      if (bb < -3 + tipCut || bb > 3 - tipCut) return "";
      if (a === lo || a === hi) return "H";                                              // the broken faces burn
      if (bb === 3 - tipCut) return "e";
      if (bb === -3 + tipCut) return "n4";
      return bb < 0 ? "n3" : "n2";
    }
    // the gaps between pieces: void light holding them in line
    if (a >= 21 && a < TIP && b === 0) return K.mod(a + f, 2) ? "V" : "W";
    return "";
  });
}

module.exports = {
  name: "NullsteelReaver",
  sprites: [{ path: "Content/Items/Weapons/Warrior/NullsteelReaver", W: N, H: N, frames: 4, ticks: 9, palette, dark: "0E0816", glow: "VHW", draw }],
};