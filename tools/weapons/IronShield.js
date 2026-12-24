// Iron Shield -- a heater shield of dark iron with bright iron bands (D-069); the stud where the bands
// cross runs through the temper colours, straw to bronze to purple to blue (TEMPER) -- the glow.
// Face on, light from the top-left.
"use strict";
const K = require("../weapon-kit.js");
const N = 16, CX = 8;
const palette = {
  r: "B8BCC4", r1: "5A606A", r2: "8C929C", r3: "B8BCC4", r4: "E8ECF2",   // bright iron
  f: "4E5462", f1: "2A2E38", f2: "3E4452", f3: "4E5462", f4: "66707E",   // the dark face
  T: "F0D080", U: "D08A40", V: "9A58B8", X: "5A7AD8",                     // the temper colours (glow)
};
const TEMPER = ["T", "U", "V", "X"];
const half = (y) => (y < 8 ? 6.6 : 6.6 * Math.pow(Math.max(0, 1 - (y - 8) / 7.9), 0.75));

function draw(f) {
  const g = K.grid(N, N);
  K.fill(g, (x, y) => y >= 0.8 && Math.abs(x - CX) <= half(y), (x, y, d, s) => {
    if (d === 1) return K.rim(1, s, "r", "f");
    if (x === 7 || x === 8 || y === 5 || y === 6) return x === 7 || y === 5 ? "r4" : "r2";  // the bands
    if (d === 2) return "f" + (s < 0 ? "1" : s > 0 ? "4" : "2");
    return x + y < 10 ? "f4" : "f3";
  });
  for (const [x, y] of [[3, 5], [12, 6], [7, 2], [8, 11]]) K.put(g, x, y, "r4");          // rivets on the bands
  for (const [x, y] of [[7, 5], [8, 5], [7, 6], [8, 6]]) K.put(g, x, y, TEMPER[f]);       // the stud
  return g;
}
module.exports = { name: "IronShield", sprites: [{ path: "Content/Items/Weapons/Guardian/IronShield", W: N, H: N, frames: 4, ticks: 10, palette, dark: "14161C", glow: "TUVX", draw }] };