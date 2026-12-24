// Training Shield -- the PARRY (D-078): a fencer's shield, waisted, its two upper corners drawn out into
// hooks that catch a blade and turn it. Its three chevrons light one by one (the last frame, all three, is
// the parry that worked; DISCIPLINE).
"use strict";
const F = require("../weapon-forge.js");
const { METAL, ramp, clamp } = F;
const N = 20;
const palette = { ...ramp("s", METAL.steel), ...ramp("n", ["141B38", "22305C", "35508C", "5478B8", "88A8DC"]), ...ramp("g", METAL.gold), C: "FFE27A", H: "FFFBE0" };

function draw(f) {
  const s = F.flat(N, N, palette), tone = F.bulge(10, 9, 7.5, 9, 0.85);
  s.plate([[1.2, 1.2], [4.8, 3.6], [10, 2.4], [15.2, 3.6], [18.8, 1.2], [17.8, 6], [15.6, 9], [16, 12.4], [10, 19], [4, 12.4], [4.4, 9], [2.2, 6]], "s", {
    bevel: 1.1, tones: [6, 5, 3, 2],
    face: ({ u, v, deep }) => (deep < 1.9 ? "n1" : "n" + clamp(tone(u, v), 1, 5)),
  });
  s.stroke([[1.8, 1.8], [3.2, 5.2]], "s6"); s.stroke([[18.2, 1.8], [16.8, 5.2]], "s3");       // the hooks' inner edge
  for (let i = 0; i < 3; i++) {                                                            // from the foot up
    const y = 11.4 - i * 3.2, on = i < f, half = 3 + i * 0.3;
    s.stroke([[10 - half, y + 3], [9.6, y]], on ? "C" : "g2"); s.stroke([[10 + half, y + 3], [10.4, y]], on ? "C" : "g2");
    if (on) { s.dot(9.5, y, "H"); s.dot(10.5, y, "H"); }
  }
  return s.g;
}
module.exports = { name: "TrainingShield", sprites: [{ path: "Content/Items/Weapons/Guardian/TrainingShield", W: N, H: N, frames: 4, ticks: 9, palette, dark: "0E1220", glow: "CH", draw }] };
