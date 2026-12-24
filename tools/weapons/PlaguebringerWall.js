// Plaguebringer Wall -- the ROOTS (D-078): a slab torn off a living trunk. Its roots still hang from it,
// feeling for the ground; a bramble holds it together; in the split of its bark the PLAGUE bubbles.
"use strict";
const F = require("../weapon-forge.js");
const { ramp, clamp, mod } = F;
const N = 22;
const palette = {
  ...ramp("b", ["2A1420", "4C2630", "743E3C", "A06450", "CC946C", "F0C898"]), ...ramp("g", ["143418", "2A6424", "4E9A30", "8CCC48", "D4F48C"]),
  D: "3C7A10", V: "7CE028", B: "E8FF90",
};

function draw(f) {
  const s = F.flat(N, N, palette), sway = [0, 0.5, 0, -0.5][f];
  for (const [a, b, c] of [[[7, 15], [5.4, 18], [2.4 + sway, 20.4]], [[9.6, 16], [9.4, 19], [8 - sway, 21.4]], [[12.6, 16], [13.4, 19], [13 + sway, 21.2]], [[15, 15], [17, 17.6], [19.6 - sway, 19.4]]])
    s.tube([a, b, c], [[0, 1.8], [7, 0.55]], "b", { ink: 2 });
  s.plate([[5.6, 5], [6.2, 2], [8.2, 3.4], [10, 1], [12, 3], [14.4, 1.2], [15.8, 3.6], [17, 6.4], [16, 10], [17.2, 13.4], [15, 16.6], [11, 17.8], [7, 16.8], [4.6, 13.8], [5.8, 10], [4.4, 7.4]], "b", {
    bevel: 1, tones: [5, 4, 2, 1],
    face: ({ u, v }) => {
      const w = mod(u + Math.sin(v * 0.55) * 0.9 + (v > 9 ? 0.5 : 0), 2.9), side = u < 8 ? 1 : u > 14 ? -1 : 0;      // its bark
      return "b" + clamp((w < 0.9 ? 2 : w < 2 ? 4 : 3) + side, 1, 5);
    },
  });
  const wide = (v) => 2.5 * Math.sqrt(Math.max(0, 1 - ((v - 7.8) / 5) ** 2)), mid = (v) => 10.9 + Math.sin(v * 0.9) * 0.7;
  s.lay((u, v) => { const d = Math.abs(u - mid(v)), w = wide(v); return w > 0.4 && d < w ? (d > w - 0.7 ? "D" : "V") : ""; }, { ink: 2 });
  for (let i = 0; i < 2; i++) { const y = 11.4 - ((f + i * 2) % 4) * 2; s.dot(mid(y) + (i ? -0.6 : 0.5), y, "B"); }                        // the bubbles
  const vine = [[2.6, 11], [6, 13.6], [11, 14.4], [15.6, 12.8], [18.8, 9]];
  s.tube(vine, 0.85, "g", { ink: 2 });
  for (const [u, v] of [[2.5, 9.5], [5.5, 11.5], [8.5, 15.8], [13.5, 11.9], [16.5, 14.2], [19.2, 7.5]]) s.dot(u, v, "g5", { free: true });
  return s.g;
}
module.exports = { name: "PlaguebringerWall", sprites: [{ path: "Content/Items/Weapons/Guardian/PlaguebringerWall", W: N, H: N, frames: 4, ticks: 8, palette, dark: "120610", glow: "DVB", draw }] };
