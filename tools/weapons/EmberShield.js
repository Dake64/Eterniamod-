// Ember Shield -- hellstone round a face of obsidian split by molten cracks (D-069); horned corners,
// a flame crest licking off the top and an ember rising from it (ERUPTION). The magma glows.
// Face on, light from the top-left.
"use strict";
const K = require("../weapon-kit.js");
const N = 18, CX = 9;
const palette = {
  h: "8A4038", h1: "3E1A18", h2: "642C26", h3: "8A4038", h4: "B8645A",   // hellstone
  o: "3A2A46", o1: "1A1222", o2: "2A1E34", o3: "3A2A46", o4: "54406A",   // obsidian
  L: "FF7A20", M: "FFD060",                                               // magma, its hot heart (glow)
};
const half = (y) => (y < 10 ? 7.2 + (y < 6 ? (6 - y) * 0.25 : 0) : 7.2 * Math.pow(Math.max(0, 1 - (y - 10) / 7.6), 0.8));
const CRACKS = [[[9, 6], [8, 8], [9, 10], [8, 12], [9, 14]], [[9, 9], [6, 10], [4, 9]], [[9, 9], [12, 11], [14, 10]]];
const FLAME = [[[9, 2], [8, 3], [10, 3], [9, 1]], [[9, 2], [8, 3], [10, 3], [10, 1], [9, 0]], [[9, 2], [8, 3], [10, 3], [8, 1]], [[9, 2], [8, 3], [10, 3], [9, 1], [9, 0]]];

function draw(f) {
  const g = K.grid(N, N);
  K.fill(g, (x, y) => y >= 3.5 && Math.abs(x - CX) <= half(y) && !(y < 6 && Math.abs(x - CX) < 2.2 && y < 4.5), (x, y, d, s) => {
    if (d <= 2) return d === 1 ? K.rim(1, s, "h", "h") : "h" + (s < 0 ? "3" : "2");
    if (d === 3) return "o" + (s < 0 ? "1" : s > 0 ? "4" : "2");
    return x + y < 13 ? "o4" : "o3";
  });
  for (const c of CRACKS) for (let i = 1; i < c.length; i++) K.line(g, c[i - 1][0], c[i - 1][1], c[i][0], c[i][1], (j, n) => (i === 1 && j === 0 ? "M" : "L"));
  K.disc(g, 9, 9.4, 0, 1.3, "M");
  for (const [x, y] of FLAME[f]) K.put(g, x, y, y <= 1 ? "M" : "L");                       // the crest's flame
  K.put(g, 12 - f, 3 - f, f === 3 ? "" : "M");                                             // an ember rises
  return g;
}
module.exports = { name: "EmberShield", sprites: [{ path: "Content/Items/Weapons/Guardian/EmberShield", W: N, H: N, frames: 4, ticks: 6, palette, dark: "140808", glow: "LM", draw }] };