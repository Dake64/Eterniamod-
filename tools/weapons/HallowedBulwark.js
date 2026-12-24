// Hallowed Bulwark -- the MIRROR (D-078): a polished glass in a gilded frame with two folded wings. Clear
// (frames 0 and 1, a glint passing), or full of the last light it turned, split into its colours (2 and 3;
// RADIANCE).
"use strict";
const F = require("../weapon-forge.js");
const { METAL, ramp, clamp, mod } = F;
const N = 20;
const palette = {
  ...ramp("g", METAL.gold), ...ramp("w", ["A08CB8", "CFC0E0", "F0E8F8", "FFFFFF"]), ...ramp("c", ["5C74B4", "84A4DC", "B0D0F4", "DCF0FF", "FFFFFF"]),
  S: "FF8CC8", W: "FFFFFF", P: "FFE680", Y: "80F0C0", Z: "80C4FF", G: "FF78B8",
};

function draw(f) {
  const s = F.flat(N, N, palette);
  for (const k of [-1, 1]) for (let i = 0; i < 3; i++)                                            // the wings, folded round it
    s.tube([[10 + k * 3, 14.6 - i * 3], [10 + k * 7, 11.6 - i * 3], [10 + k * (8.6 - i * 0.3), 6.4 - i * 2.2]], [[0, 1.7], [5, 1.5], [10, 0.5]], ({ tone, d, r }) => "w" + clamp(tone - (k > 0 ? 1 : 0) - (d * k > r - 0.9 ? 1 : 0), 1, 4), { ink: 2 });
  s.oval(10, 10.6, 5.9, 7.6, ({ tone }) => "g" + clamp(tone, 1, 5));
  s.oval(10, 10.6, 4.5, 6.2, ({ u, v, m }) => {
    const p = u + v * 0.75;                                                                    // light lies slantwise on a glass
    if (f > 1) { const n = Math.floor(mod(p + (f === 3 ? 2.2 : 0), 9) / 2.2); return m > 0.9 ? "W" : ["S", "P", "Y", "Z", "W"][clamp(n, 0, 4)]; }
    const bar = f ? 20.4 : 14.6;
    if (Math.abs(p - bar) < 1.3 || Math.abs(p - bar - 3.2) < 0.4) return "W";
    return "c" + clamp(Math.floor((p - 9) / 3.6) + 1, 1, 4);
  }, { ink: 0 });
  s.tube([[10, 17.6], [10, 19]], [[0, 1.4], [1.4, 0.6]], "g");
  s.ball(10, 2.8, 1.5, ({ tone }) => (tone > 4 ? "W" : "G"));
  return s.g;
}
module.exports = { name: "HallowedBulwark", sprites: [{ path: "Content/Items/Weapons/Guardian/HallowedBulwark", W: N, H: N, frames: 4, ticks: 8, palette, dark: "1E1628", glow: "SWPYZG", draw }] };
