// Glacial Shield -- a tall kite of pale ice round a deep blue face (D-069); an ice diamond for a crest
// with a cold heart, and frost glinting round it in turn (FROST).
// Face on, light from the top-left.
"use strict";
const K = require("../weapon-kit.js");
const N = 16, CX = 8;
const palette = {
  c: "C8ECFF", c1: "6AA8D8", c2: "9ACCF0", c3: "C8ECFF", c4: "F4FCFF",   // pale ice
  b: "3A7AC8", b1: "1E4A8A", b2: "2C62AA", b3: "3A7AC8", b4: "5A9AE0",   // the deep face
  G: "9CE8FF", W: "FFFFFF",                                               // the crest's heart, frost (glow)
};
const half = (y) => (y < 5 ? 5.8 * Math.sqrt(Math.max(0, 1 - Math.pow((5 - y) / 4.6, 2))) : 5.8 * Math.pow(Math.max(0, 1 - (y - 5) / 11), 0.85));
const FROST = [[8, 3], [11, 6], [8, 9], [5, 6]];

function draw(f) {
  const g = K.grid(N, N);
  K.fill(g, (x, y) => Math.abs(x - CX) <= half(y), (x, y, d, s) => {
    if (d === 1) return K.rim(1, s, "c", "b");
    if (d === 2) return "b" + (s < 0 ? "1" : s > 0 ? "4" : "2");
    if (Math.abs(x - 7.5) <= 0.5 && y > 9) return "c2";                                     // an ice rib down the point
    return x + y < 11 ? "b4" : y > 11 ? "b2" : "b3";
  });
  K.fill(g, (x, y) => Math.abs(x - 8) + Math.abs(y - 6.5) <= 2.9, (x, y, d, s) => (d === 1 ? (s < 0 ? "c4" : "c1") : f % 2 ? "W" : "G"));
  K.put(g, ...FROST[f], "W");
  return g;
}
module.exports = { name: "GlacialShield", sprites: [{ path: "Content/Items/Weapons/Guardian/GlacialShield", W: N, H: N, frames: 4, ticks: 8, palette, dark: "0A1428", glow: "GW", draw }] };