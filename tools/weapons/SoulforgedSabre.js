// Soulforged Sabre -- Prototype-01's (D-069), in 01's colours: lavender bone and dark armour, violet
// light. A Soul caged in the guard pulses; a circuit trace steps across the blade with light running
// along it; a chip out of the spine (01 was never finished); a broken chain hangs from the guard and
// swings.
// Light from the top-left: the spine side (low b).
"use strict";
const K = require("../weapon-kit.js");
const N = 34, TIP = 62;

const palette = {
  o: "C8B8E0", o1: "6E5E8A", o2: "9A88B8", o3: "C8B8E0", o4: "EAE2F6",   // lavender bone
  a: "3A3450", a1: "1E1A2C", a2: "3A3450", a3: "5A5276",                  // dark armour
  c: "6A5E82", c1: "463C5A", c2: "6A5E82",                                // chain
  t: "5E2A96",                                                            // the trace, unlit
  V: "9B43EF", H: "D77BFF", W: "E8D9F4",                                  // violet light (glow)
};
const sp = (a) => -3 + (a >= 40 && a <= 42 ? 2 : 0);                    // the chip
const trace = (a) => (K.mod(Math.floor((a - 26) / 4), 2) ? 0 : 1);        // a stepped line
const CHAIN = [[0, 0], [1, 0], [1, 1], [0, 1]];

function draw(f) {
  const run = 26 + f * 8;
  const g = K.lat(N, (a, b) => {
    const d = (a0, b0) => K.pxd(a - a0, b - b0);
    if (d(4, 0) <= 1.8) return b < 0 ? "a3" : "a1";
    if (a >= 6 && a <= 17 && Math.abs(b) <= 1) return K.mod(a, 3) === 0 ? (b < 0 ? "o4" : "o2") : b > 0 ? "a1" : "a2";
    if (d(20, 0) <= 1.2) return f % 2 ? "W" : "H";                                     // the caged Soul
    if (d(20, 0) <= 3.6) return K.mod(a + b, 2) === 0 && d(20, 0) > 2 ? "a3" : "a1";   // its cage
    if (a >= 18 && a <= 22 && Math.abs(b) <= 6) return b < 0 ? "a3" : "a2";
    if (a >= 24 && a <= TIP) {
      const half = a > TIP - 6 ? Math.round((TIP - a) * 0.5) : 3;
      if (b < Math.max(sp(a), -half) || b > half) return "";
      if (b === trace(a) - 1 && a < TIP - 4) return a >= run && a < run + 4 ? "H" : "t";  // the circuit trace
      if (b === half) return "o4";
      if (b === Math.max(sp(a), -half)) return "o4";
      return b < 0 ? "o3" : "o2";
    }
    return "";
  });
  // the broken chain from the guard, swinging
  const [x, y] = K.xyOf(N, 19, 6);
  const [cx, cy] = CHAIN[f];
  K.put(g, x, y + 1, "c2"); K.put(g, x + cx, y + 2, "c1"); K.put(g, x + cx, y + 3 + cy, "c2"); K.put(g, x + cx + 1, y + 4 + cy, "c1");
  return g;
}

module.exports = {
  name: "SoulforgedSabre",
  sprites: [{ path: "Content/Items/Weapons/Boss/SoulforgedSabre", W: N, H: N, frames: 4, ticks: 8, palette, dark: "100C18", glow: "VHW", draw }],
};