// Plaguebringer Wall -- a wall made of a beetle's shell (D-069): two husk wings meeting down a spine of
// glass, chlorophyte at the rim, and venom bubbling up the spine (PLAGUE). The venom glows.
// Face on, light from the top-left.
"use strict";
const K = require("../weapon-kit.js");
const N = 19, CX = 9.5;
const palette = {
  b: "7A3A64", b1: "34142C", b2: "5A2848", b3: "7A3A64", b4: "A85E8C",   // beetle husk
  c: "5ABA3A", c1: "1E5A16", c2: "3A8A28", c3: "5ABA3A", c4: "8AE260",   // chlorophyte
  g: "2A4A2A",                                                            // the spine's glass
  V: "8CFF4A", B: "E0FFB0",                                               // venom, a bubble (glow)
};
const inside = (x, y) => Math.pow((x - CX) / 8.4, 2) + Math.pow((y - 9.8) / 9.2, 2) <= 1 && y >= 0.8;

function draw(f) {
  const g = K.grid(N, N);
  K.fill(g, inside, (x, y, d, s) => {
    if (d === 1) return K.rim(1, s, "c", "b");
    if (d === 2) return "b" + (s < 0 ? "1" : s > 0 ? "4" : "2");
    if (x === 9) return y < 3 || y > 16 ? "c2" : y === 16 - K.mod(f * 4, 13) || y === 15 - K.mod(f * 4 + 6, 13) ? "B" : "V";   // the spine
    if (x === 8 || x === 10) return "g";
    const curve = Math.abs(x + 0.5 - CX) - 0.25 * Math.abs(y - 9);
    if (curve > 4.5 && curve < 5.5) return "b2";                                             // the wing's ridge
    for (const [sx, sy] of [[5, 6], [6, 11], [4, 13]]) if (Math.hypot(Math.abs(x + 0.5 - CX) - (CX - sx), y - sy) < 1.1) return "b1";   // the husk's spots
    return x < CX && y < 9 ? "b4" : "b3";
  });
  return g;
}
module.exports = { name: "PlaguebringerWall", sprites: [{ path: "Content/Items/Weapons/Guardian/PlaguebringerWall", W: N, H: N, frames: 4, ticks: 8, palette, dark: "120610", glow: "VB", draw }] };