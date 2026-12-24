// Luminite Barrier -- the HIGH TIDE (D-078): a window on a night sea, a full moon in it. The water stands
// where the tide does: low, half, high, and at the crest it spills over the rim (LUNAR TIDE).
"use strict";
const F = require("../weapon-forge.js");
const { ramp, clamp } = F;
const N = 22;
const palette = {
  ...ramp("t", ["0A2C38", "165064", "2C8088", "58B8AC", "A4ECD4", "F0FFF4"]), n: "0C1230", n2: "1C2650",
  ...ramp("w", ["0E4A74", "1C78A0", "3CB0C4"]), ...ramp("k", ["6CA8AC", "A8DCD0", "DCFAEC"]), M: "F4FFF0", H: "C8FFF4", W: "FFFFFF",
};

function draw(f) {
  const s = F.flat(N, N, palette), sea = [15.6, 12.4, 9, 5.4][f];
  for (const k of [-1, 1]) s.tube([[11 + k * 7.6, 7], [11 + k * 9.2, 4], [11 + k * 7.4, 1]], [[0, 1.6], [7, 0.5]], "t");      // the horns of a new moon
  for (const k of [-1, 1]) s.tube([[11 + k * 3, 18], [11 + k * 1, 21]], [[0, 1.4], [4, 0.6]], "t");
  s.ball(11, 11, 8.9, ({ u, v, m, tone }) => {
    if (m > 0.82) return "t" + clamp(tone, 1, 5);
    const wave = sea + Math.sin(u * 1.1 + f * 1.6) * 0.8, d = Math.hypot(u - 11.4, v - 8.8), moon = d < 4.3;
    const crater = Math.hypot(u - 10, v - 7.6) < 1.1 || Math.hypot(u - 13, v - 9.6) < 1.3 || Math.hypot(u - 10.6, v - 11.4) < 0.8;
    if (v > wave) {
      if (v < wave + 1) return "H";
      return moon && d < 3.6 ? "k" + (crater ? 1 : 2) : "w" + (v < wave + 3.4 ? 3 : v < 15 ? 2 : 1);
    }
    return moon ? (crater ? "k2" : u + v < 19 ? "M" : "k3") : (Math.floor(u) * 7 + Math.floor(v) * 11) % 23 === 0 ? "k3" : d < 5.6 ? "n2" : "n";
  }, { bulge: 0.95 });
  if (f === 3) for (const [u, v, k] of [[6, 3.4, "H"], [7.4, 2.4, "W"], [9, 2, "H"], [10.6, 1.4, "W"], [12.4, 1.8, "H"], [14, 2.6, "W"], [15.6, 3.2, "H"], [4.4, 5.4, "H"], [3.4, 8, "W"], [18.4, 6, "H"], [19, 9, "H"]]) s.dot(u, v, k, { free: true });
  return s.g;
}
module.exports = { name: "LuminiteBarrier", sprites: [{ path: "Content/Items/Weapons/Guardian/LuminiteBarrier", W: N, H: N, frames: 4, ticks: 10, palette, dark: "06141A", glow: "MHW", draw }] };
