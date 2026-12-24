// Wooden Shield -- the SHOVE (D-078): a round of three rough planks bound in iron, and out of its middle
// an iron boss as big as a fist, which is what strikes. A splinter flies off its edge (SPLINTERS).
"use strict";
const F = require("../weapon-forge.js");
const { METAL, ramp, clamp } = F;
const N = 18;
const palette = { ...ramp("w", METAL.wood), ...ramp("i", METAL.iron), W: "FFFBE6" };

function draw(f) {
  const s = F.flat(N, N, palette);
  const lift = [0, -1, 1];                                   // each plank its own tone
  s.ball(9, 9, 8, ({ u, v, m, tone }) => {
    if (m > 0.86) return "i" + clamp(tone, 1, 5);
    const plank = u < 6.6 ? 0 : u < 11.4 ? 1 : 2, seam = Math.abs(u - 6.5) < 0.6 || Math.abs(u - 11.5) < 0.6;
    if (seam) return "w1";
    const grain = (Math.floor(u) * 5 + Math.floor(v / 3) * 3) % 7 === 0 ? -1 : 0;
    return "w" + clamp((m > 0.74 ? tone - 1 : tone) + lift[plank] + grain, 2, 5);
  }, { bulge: 0.75 });
  for (const [u, v] of [[9, 1.5], [9, 16.5], [1.5, 9], [16.5, 9]]) s.dot(u, v, "i6");       // the rivets
  s.ball(9, 9, 3.1, ({ m, tone }) => "i" + (m > 0.74 ? clamp(tone - 1, 2, 4) : clamp(tone, 2, 5)));
  s.ball(8.7, 8.6, 1.9, "i", { ink: 1 });                                                  // the boss juts out
  s.dot(...[[7.5, 7.5], [8.5, 7.5], [8.5, 8.5], [7.5, 8.5]][f], "W");
  if (f) s.dot(...[[15.5, 3.5], [16.5, 2.5], [17.4, 1.5]][f - 1], "w5", { free: true });
  if (f === 1) s.dot(14.5, 3.5, "w2");
  return s.g;
}
module.exports = { name: "WoodenShield", sprites: [{ path: "Content/Items/Weapons/Guardian/WoodenShield", W: N, H: N, frames: 4, ticks: 9, palette, dark: "1A1008", glow: "W", draw }] };
