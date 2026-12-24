// Mythril Bulwark -- the CHORD (D-078): a tuning fork you can stand behind. Two tines rise out of a round
// body ribbed like a bell. The blows it holds ring in it: a rib lights for each and a wave hangs between
// the tines (none, one, two, three; RESONANCE).
"use strict";
const F = require("../weapon-forge.js");
const { METAL, ramp, clamp } = F;
const N = 20;
const palette = { ...ramp("m", ["0E3A34", "1C6450", "34946C", "64C490", "A8ECBC", "ECFFF0"]), ...ramp("g", METAL.gold), e: "184C44", B: "8CFFD0", Q: "F0FFF4" };

function draw(f) {
  const s = F.flat(N, N, palette);
  for (const k of [-1, 1]) {
    s.tube([[10 + k * 5.2, 11], [10 + k * 6.6, 6], [10 + k * 6.2, 1.8]], [[0, 2], [6, 1.6], [9.4, 1.7]], "m");
    s.tube([[10 + k * 6.3, 2.4], [10 + k * 6.2, 1.8]], 1.7, "g", { ink: 1 });                    // gold at their ends
  }
  s.oval(10, 12.6, 7.6, 6.4, ({ m, tone }) => {
    if (m > 0.84) return "m" + clamp(tone + 1, 2, 6);
    const rib = Math.floor((0.84 - m) / 0.16);
    if (m > 0.36 && 2 - rib < f) return tone > 2 ? "B" : "m5";                                  // a rib rings for each note, from the heart out
    return m > 0.36 ? "m" + clamp(tone - (rib % 2 ? 1 : 0), 1, 5) : "g3";
  }, { bulge: 0.9 });
  s.ball(10, 12.6, 2.2, "g");
  s.dot(9.5, 11.5, f ? "Q" : "g5");
  for (let i = 0; i < f; i++) {                                                                  // its notes, one wave over another
    const y = 5 - i * 2, half = i ? 3 : 2;
    for (let x = 10 - half; x < 10 + half; x++) s.at(x, y, Math.abs(x + 0.5 - 10) < half - 1 ? "Q" : "B");
  }
  if (f) for (const [u, v] of [[1.5, 6.5], [18.5, 6.5], [0.5, 4.5], [19.5, 4.5]].slice(0, f > 1 ? 4 : 2)) s.dot(u, v, "B", { free: true });
  return s.g;
}
module.exports = { name: "MythrilBulwark", sprites: [{ path: "Content/Items/Weapons/Guardian/MythrilBulwark", W: N, H: N, frames: 4, ticks: 7, palette, dark: "0A1E16", glow: "BQ", draw }] };
