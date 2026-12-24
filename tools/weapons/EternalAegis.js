// Eternal Aegis -- the FOUR PETALS (D-078): a flower of four shields, each of its own colour, closed round
// one heart. A blow it takes lights one of them; with all four lit it opens (AEGIS). Five frames: none lit,
// one, two, three, four.
"use strict";
const F = require("../weapon-forge.js");
const { METAL, ramp, clamp } = F;
const N = 24;
const palette = {
  ...ramp("g", METAL.gold), W: "FFFFFF", H: "FFF4C0",
  ...ramp("a", ["4A1E14", "7A3218", "A85424"]), A: "FF9838", Aa: "FFD490", ...ramp("b", ["0C3C34", "14604C", "248C68"]), B: "3CF0A8", Bb: "C0FFE0",
  ...ramp("c", ["431444", "702070", "A03898"]), C: "F868E0", Cc: "FFC8F8", ...ramp("d", ["142458", "20428C", "3468BC"]), D: "58A8FF", Dd: "C8E8FF",
};

function draw(f) {
  const s = F.flat(N, N, palette), c = 12;
  for (const [x, y] of [[0, -1], [1, 0], [0, 1], [-1, 0]]) s.tube([[c + x * 3, c + y * 3], [c + x * 9.4, c + y * 9.4]], [[0, 1.7], [6.4, 0.5]], "g");      // four gold thorns between them
  s.lay((u, v) => {
    const x = u - c, y = v - c, q = (x < 0 ? 0 : 1) + (y < 0 ? 0 : 2);                                   // upper left, upper right, lower left, lower right
    const a = (Math.abs(x) + Math.abs(y)) / Math.SQRT2, b = Math.abs(Math.abs(x) - Math.abs(y)) / Math.SQRT2;      // along the petal, across it
    const deep = 4.7 * Math.pow(Math.sin(Math.PI * Math.pow(Math.min(1, a / 14.6), 1.05)), 0.8) - b;
    if (deep < 0 || Math.min(Math.abs(x), Math.abs(y)) < 0.6) return "";
    const tone = F.roundTone((x / 11) * 0.85, (y / 11) * 0.85, 5, s.light), L = "abcd"[q], lit = [0, 1, 3, 2].indexOf(q) < f;       // lit round the clock
    if (deep < 1.1) return "g" + clamp(tone + 1, 2, 6);
    if (deep < 1.6) return L + 1;
    const vein = b < 0.5 || F.mod(a - b, 3.6) < 0.7;
    if (lit) return vein ? L.toUpperCase() + L : L.toUpperCase();
    return L + (vein ? 3 : 2);
  });
  s.ball(c, c, 3.1, "g");
  s.ball(c, c, 1.8, ({ tone }) => (f === 4 ? (tone > 3 ? "W" : "H") : tone > 4 ? "W" : tone > 2 ? "g5" : "g3"), { ink: 0 });
  return s.g;
}
module.exports = { name: "EternalAegis", sprites: [{ path: "Content/Items/Weapons/Guardian/EternalAegis", W: N, H: N, frames: 5, ticks: 8, palette, dark: "140E06", glow: ["A", "Aa", "B", "Bb", "C", "Cc", "D", "Dd", "W", "H"], draw }] };
