// Quicksilver Fang -- a fang of living mercury (D-069). Short, thick at the root, hooking back like
// a canine; a mirror's dark band down its middle; a ripple running along its edge; a ring guard of
// steel; a grip of black cord. A bead of mercury gathers at the point and drips.
// Light from the top-left: the spine side (low b).
"use strict";
const K = require("../weapon-kit.js");
const N = 28, TIP = 50;

const palette = {
  m: "B8C2D0", m1: "5A6474", m2: "8A94A4", m3: "C8D2E0", m4: "F2F6FC",   // mercury
  n: "3A4250",                                                            // the mirror's dark band
  r: "7A8494", r1: "3A4250", r2: "7A8494", r3: "B0BAC8",                  // the ring
  q: "2A2A30", q1: "16161A", q2: "2A2A30", q3: "4A4A54",                  // the cord grip
  W: "FFFFFF",                                                            // the ripple (glow)
};
const hook = (a) => (a < 24 ? 0 : -Math.round(Math.pow((a - 24) / (TIP - 24), 2) * 5));
const half = (a) => (a < 30 ? 4 : Math.max(0, Math.round(4 - (a - 30) / 5)));     // thick at the root, to a point
const DRIP = [null, [0, 1], [0, 2], [0, 4]];

function draw(f) {
  const ripple = 24 + f * 6;
  const g = K.lat(N, (a, b) => {
    const d = (a0, b0) => K.pxd(a - a0, b - b0);
    if (d(4, 0) <= 1.5) return b < 0 ? "m4" : "m2";                                     // a mercury bead pommel
    if (a >= 6 && a <= 16 && Math.abs(b) <= 1) return K.mod(a + b, 2) ? "q3" : b > 0 ? "q1" : "q2";
    if (d(19, 0) <= 3.6 && d(19, 0) >= 2.2) return b < 0 ? "r3" : "r1";                 // the ring guard
    if (a >= 17 && a <= 21 && Math.abs(b) <= 1) return "r2";
    if (a >= 22 && a <= TIP) {
      const c = hook(a), h = half(a);
      if (b < c - h || b > c + h) return "";
      if (b === c + h && a >= ripple && a < ripple + 3) return "W";                       // the ripple on the edge
      if (b === c && h >= 2) return "n";                                                   // the mirror band
      if (b === c - h) return "m4";
      if (b === c + h) return "m3";
      return b < c ? "m3" : "m2";
    }
    return "";
  });
  if (DRIP[f]) { const [x, y] = K.xyOf(N, TIP, hook(TIP)); K.put(g, x, y + DRIP[f][1], "m4"); if (f === 3) K.put(g, x, y + 3, "m2"); }
  return g;
}

module.exports = {
  name: "QuicksilverFang",
  sprites: [{ path: "Content/Items/Weapons/Warrior/QuicksilverFang", W: N, H: N, frames: 4, ticks: 7, palette, dark: "141822", glow: "W", draw }],
};