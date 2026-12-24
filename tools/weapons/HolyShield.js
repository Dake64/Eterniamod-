// Holy Shield -- the PLANT (D-078): a tower shield, taller than the rest and flat-sided, with a spike under
// it to drive into the ground. A sun on its white face, whose rays turn (SANCTUARY).
"use strict";
const F = require("../weapon-forge.js");
const { METAL, ramp, clamp } = F;
const N = 22;
const palette = { ...ramp("g", METAL.gold), ...ramp("w", ["8E8478", "BEB09A", "E2D8C0", "F8F2E0", "FFFFFA"]), S: "FFD452", R: "F6B238", W: "FFFFF0" };

function draw(f) {
  const s = F.flat(N, N, palette), tone = F.bulge(11, 9, 8, 11, 0.8);
  s.plate([[9.2, 15], [12.8, 15], [11.6, 21.4], [10.4, 21.4]], "g", { bevel: 1, tones: [5, 4, 2, 1], face: 4 });      // the spike
  s.plate([[3.2, 4], [7.4, 3.2], [11, 1], [14.6, 3.2], [18.8, 4], [18.8, 14.4], [15, 17.6], [11, 18.6], [7, 17.6], [3.2, 14.4]], "g", {
    bevel: 1.5, tones: [5, 4, 3, 2],
    face: ({ u, v, deep }) => (deep < 2.2 && u + v > 15 && v < 15 ? "w1" : deep < 2.2 ? "w2" : "w" + clamp(tone(u, v), 2, 5)),
  });
  for (let k = 0; k < 8; k++) {
    const a = (k * Math.PI) / 4 + (f * Math.PI) / 16, r = k % 2 ? 3.8 : 4.8;
    s.stroke([[11 + Math.cos(a) * 3, 8.6 + Math.sin(a) * 3], [11 + Math.cos(a) * r, 8.6 + Math.sin(a) * r]], "R", { });
  }
  s.ball(11, 8.6, 2.5, ({ m, tone: t }) => (m < 0.5 ? "W" : t > 2 ? "S" : "R"), { ink: 0 });
  s.dot(10.5, 19.5, "g6");
  for (const [u, v] of [[3.7, 4.7], [18, 4.7], [3.7, 14], [18, 14]]) s.dot(u, v, "g6");
  return s.g;
}
module.exports = { name: "HolyShield", sprites: [{ path: "Content/Items/Weapons/Guardian/HolyShield", W: N, H: N, frames: 4, ticks: 8, palette, dark: "1A1408", glow: "SRW", draw }] };
