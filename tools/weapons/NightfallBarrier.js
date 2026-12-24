// Nightfall Barrier -- the SINK (D-078): an eclipse held in the arms of a crescent. The hole in the middle
// has nothing in it: that is where the bearer goes. Its corona flares and turns (ECLIPSE).
"use strict";
const F = require("../weapon-forge.js");
const { ramp, clamp } = F;
const N = 22;
const palette = { ...ramp("v", ["1C1438", "3A2A68", "5E489C", "8E78CC", "C4B4F0", "F4ECFF"]), n: "06040C", n1: "06040C", n2: "140C24", O: "FF9838", P: "FFD488", R: "B8481C", W: "FFFFFF" };

function draw(f) {
  const s = F.flat(N, N, palette), hx = 12.4, hy = 9.6;
  for (let i = 0; i < 8; i++) {                                                             // the corona's rays
    const a = (i / 8) * 2 * Math.PI + f * 0.196, long = 6.2 + (i % 2 ? 1.2 : 2.6);
    s.stroke([[hx + Math.cos(a) * 5.2, hy + Math.sin(a) * 5.2], [hx + Math.cos(a) * long, hy + Math.sin(a) * long]], i % 2 ? "O" : "P", { free: true });
  }
  s.lay((u, v) => {                                                                          // the crescent, over the rays
    const m = Math.hypot(u - 11, v - 11), k = Math.hypot(u - 13.6, v - 8.4);
    if (m > 9.9 || k < 7.2) return "";
    const rim = 9.9 - m, back = k - 7.2, tone = F.roundTone(((u - 11) / 9.9) * 0.9, ((v - 11) / 9.9) * 0.9, 5, s.light);
    return "v" + (back < 0.9 ? 5 : rim < 1 ? clamp(tone + 1, 2, 5) : clamp(tone - (back > 1.8 && back < 3.4 ? 1 : 0), 1, 4));
  });
  s.ball(hx, hy, 5.5, ({ m, du, dv }) => {
    const a = Math.atan2(dv, du), hot = Math.cos(a + 2.4 - f * 0.5);
    return m > 0.82 ? (hot > 0.86 ? "W" : hot > 0.1 ? "P" : "O") : m > 0.7 ? "R" : m > 0.52 ? "n2" : "n1";
  }, { ink: 0 });
  for (const [u, v, k] of [[4.5, 13.5, 0], [8.5, 18.5, 1], [15.5, 18.5, 2], [3.5, 8.5, 3]]) s.dot(u, v, k === f ? "W" : "v5");      // stars set in it
  return s.g;
}
module.exports = { name: "NightfallBarrier", sprites: [{ path: "Content/Items/Weapons/Guardian/NightfallBarrier", W: N, H: N, frames: 4, ticks: 8, palette, dark: "0A0812", glow: "OPRW", draw }] };
