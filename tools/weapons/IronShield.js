// Iron Shield -- the THROW (D-078): a discus. Turned on a lathe, so light lies on it in two fans, and its
// rim is ground to an edge all round. The stud shows how far it is TEMPERED -- straw, bronze, purple, blue
// -- and the heat's colour spreads over the plate round it.
"use strict";
const F = require("../weapon-forge.js");
const { METAL, ramp, clamp } = F;
const N = 18;
const palette = {
  ...ramp("s", ["2C3146", "4E566E", "77819A", "A6B0C4", "D6DEE8", "FFFFFF"]),
  a: "8A7A4A", a1: "8A7A4A", a2: "B8A462", b: "83543A", b1: "83543A", b2: "B4784E", c: "64427C", c1: "64427C", c2: "9068A8", d: "34588E", d1: "34588E", d2: "5C8CC8",
  T: "FFE088", U: "FF9C58", V: "D088F0", X: "78C0FF", W: "FFFFFF",
};

function draw(f) {
  const s = F.flat(N, N, palette), heat = "abcd"[f], wide = [0.42, 0.5, 0.58, 0.64][f];
  s.ball(9, 9, 8, ({ du, dv, m, tone }) => {
    if (m > 0.9) return "s" + (dv + du < 0.25 ? 6 : 4);                                   // the edge
    if (m > 0.78) return "s" + clamp(tone - 1, 1, 3);
    const fan = Math.cos(2 * (Math.atan2(dv, du) - Math.PI * 1.25));                       // two fans of light
    if (m < wide && m > 0.3) return heat + (fan > 0 ? 2 : 1);
    if (Math.abs(m - 0.68) < 0.05 && fan < 0.4) return "s2";                                            // a groove
    return "s" + (fan > 0.72 ? 5 : fan > 0.1 ? 4 : fan > -0.6 ? 3 : 2);
  });
  s.ball(9, 9, 2.4, ({ tone }) => (tone >= 5 ? "W" : tone >= 3 ? "TUVX"[f] : heat + 2));
  return s.g;
}
module.exports = { name: "IronShield", sprites: [{ path: "Content/Items/Weapons/Guardian/IronShield", W: N, H: N, frames: 4, ticks: 10, palette, dark: "14161C", glow: "TUVXW", draw }] };
