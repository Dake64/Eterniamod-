// Corrupt Shield -- the JAWS (D-078): a mouth with a shield round it. Two horned plates of chitin, teeth on
// both, two small eyes over them. Open while it is hungry (frames 0 and 1), shut on what it bit and chewing
// (2 and 3). Its slaver is the green that ROTs armour.
"use strict";
const F = require("../weapon-forge.js");
const { METAL, ramp, clamp } = F;
const N = 20;
const palette = {
  ...ramp("p", ["28163E", "46266A", "6E3E98", "9C66C4", "CCA0E8"]), ...ramp("b", METAL.bone), ...ramp("m", ["14060F", "3A0E26", "6E1C3C", "A83C5C"]),
  ...ramp("t", ["8C2C58", "C85080", "F088A8"]), I: "B4F040", J: "F0FFB0",
};

function draw(f) {
  const s = F.flat(N, N, palette), gape = [4.7, 3.4, 0, 0.9][f], cy = [11.6, 11.4, 11.4, 11.2][f];
  for (const k of [-1, 1]) {                                                               // horns, and spurs low down
    s.tube([[10 + k * 5.4, 5], [10 + k * 7.6, 3], [10 + k * 7.4, 0.9]], [[0, 1.7], [5, 0.6]], "p");
    s.tube([[10 + k * 6, 14], [10 + k * 8.6, 16]], [[0, 1.5], [3.4, 0.6]], "p");
  }
  s.oval(10, 10.4, 8.1, 8.4, ({ u, v, m, tone }) => {
    const plate = Math.abs(v - cy) + Math.abs(u - 10) * 0.25;                              // plates laid one on another
    const step = F.mod(plate, 2.8) < 0.8 && m < 0.9 ? -1 : 0;
    return "p" + clamp(tone + step, 1, 5);
  }, { bulge: 0.95 });
  const lip = (x) => Math.sqrt(Math.max(0, 1 - ((x - 10) / 6.6) ** 2));
  if (gape > 1.5) {
    s.lay((u, v) => {                                                                      // the maw, and its tongue
      const h = gape * lip(u);
      if (Math.abs(v - cy) > h || h < 0.6) return "";
      if (v > cy + 0.6 && Math.hypot((u - 10) / 3.6, (v - cy - gape * 0.75) / 2) < 1) return "t" + (v < cy + 1.6 && u < 11 ? 3 : u > 12 ? 1 : 2);
      return "m" + (Math.abs(v - cy) < h * 0.45 && Math.abs(u - 10) < 3.4 ? 1 : 2);
    });
  }
  const g = Math.max(gape, 0.4);
  for (let x = 4; x <= 15; x++) {                                                          // teeth: long, short, gap
    const h = g * lip(x + 0.5) + (gape < 1.5 ? 0.6 : 0), n = F.mod(x - 4, 3), top = Math.round(cy - h - 0.5), low = Math.round(cy + h - 0.5);
    if (gape > 1.5) {
      const long = Math.min([1, 2, 0][n] + (f === 0 && n === 1 ? 1 : 0), Math.floor(h));
      for (let i = 0; i < long; i++) { s.at(x, top + i, i === 0 ? "b4" : "b5"); s.at(19 - x, low - i, i === 0 ? "b3" : "b4"); }
    } else {
      const y = Math.round(cy), low2 = F.mod(x - 4 + (f === 3 ? 2 : 0), 3);                  // (chewing: the lower jaw slides)
      if (x === 4 || x === 15) { s.at(x, y, "p1"); continue; }
      s.at(x, y - 2, "p1"); s.at(x, y - 1, n === 2 ? "b2" : "b5"); s.at(x, y, n === 1 ? "b4" : "m1"); s.at(x, y + 1, low2 === 0 ? "b2" : "b4"); s.at(x, y + 2, "p1");
      if (low2 === 2 && n !== 1) s.at(x, y, "b3");
    }
  }
  for (const k of [-1, 1]) {                                                               // the eyes
    const x = k < 0 ? 6 : 13, y = f === 3 ? 7 : 6 - (f < 2 ? 1 : 0);
    s.at(x - 1, y, "p1"); s.at(x + 1, y, "p1"); s.at(x, y + 1, "p1"); s.at(x, y - 1, "p1");
    s.at(x, y, f === 0 ? "J" : "I"); if (f < 2) s.at(x + (k < 0 ? 1 : -1), y + 1, "I");
  }
  const drop = [[7, 16], [7, 17], [12, 14], [12, 16]][f]; s.at(drop[0], drop[1], "I"); if (f % 2) s.at(drop[0], drop[1] - 1, "I");
  return s.g;
}
module.exports = { name: "CorruptShield", sprites: [{ path: "Content/Items/Weapons/Guardian/CorruptShield", W: N, H: N, frames: 4, ticks: 10, palette, dark: "120A18", glow: "IJ", draw }] };
