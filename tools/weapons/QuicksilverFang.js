// Quicksilver Fang -- a canine of living mercury (D-069, reforged in D-078). It wells up out of a steel
// ring as a liquid does and hooks to a point; its skin is a mirror: sky above, a dark horizon that
// ripples along it, ground below. A bead stretches off the tip; another hangs from the ring.
// Light from the top-left: the spine side (low v).
"use strict";
const F = require("../weapon-forge.js");
const N = 28;

const palette = {
  ...F.ramp("q", ["1E2A44", "40557A", "7C93B0", "B4C6D6", "E0ECF2", "FFFFFF"]),    // mercury
  ...F.ramp("s", ["22242E", "444854", "747A86", "AAB0B6", "E2E4E0"]),              // the steel ring
  ...F.ramp("k", ["14141E", "2A2C3C", "4C5064", "7C8296"]),                        // black cord
  W: "FFFFFF",                                                                    // the ripple's glint (glow)
};
const RIPPLE = [0, 1.57, 3.14, 4.71];

function draw(f, hilt) {
  const s = F.forge(N, palette);
  s.tube([[4, 0], [11, 0]], 1.25, F.wrap("k", 2.83, 4, 2));
  s.ball(3.8, 0, 1.8, "q", { top: 6 });
  if (!hilt) s.blade({
    path: [[12, 0], [20, -1.2], [28.6, -1.4], [36, 1.9]],
    wide: [[[0, 2.6], [3, 3.1], [9, 3], [16, 2.2], [22, 1], [25, 0.2]], [[0, 2.6], [3, 3.2], [8, 3.1], [15, 2], [21, 1], [25, 0.2]]],
    skin: ({ t, d, a, b, long }) => {
      const w = a + b, y = (d + a) / Math.max(1, w);                                       // 0 the back, 1 the edge
      const h = 0.5 + Math.sin(t * 0.55 - RIPPLE[f]) * 0.11;                               // the horizon
      if (long - t < 4) return d < -0.2 ? "q6" : d < 0.6 ? "q4" : "q5";
      if (d < -a + 0.75) return "q5";
      if (d > b - 0.8) return "q6";
      if (y < h - 0.2) return "q6";
      if (y < h - 0.02) return "q4";
      if (y < h + 0.16) return "q1";
      if (y < h + 0.32) return "q3";
      return "q4";
    },
  });
  // the ring it wells out of
  s.tube([[12, -4.6], [11.2, 0], [12, 4.6]], [[0, 1.2], [4.6, 1.35], [9.2, 1.2]], "s");
  s.ball(12, -4.8, 1.3, "s", { ink: 1 }); s.ball(12, 4.8, 1.3, "s", { ink: 1 });
  if (hilt) return s.g;
  // a drip from the ring, the bead off the point
  const [x, y] = s.xy(12, 5.4).map(Math.round);
  s.at(x, y + 1, "q4"); if (f > 0) s.at(x, y + 2, "q5"); if (f === 2) s.at(x, y + 3, "q6"); if (f === 3) s.at(x, y + 4, "q5");
  const [px, py] = s.xy(36, 2).map(Math.round);
  if (f === 1) s.at(px, py + 1, "q5"); if (f === 2) { s.at(px, py + 1, "q4"); s.at(px, py + 2, "q6"); } if (f === 3) s.at(px, py + 4, "q6");
  s.dot(15 + f * 5, -1.5 - (f > 0 ? 0.8 : 0) + (f === 3 ? 0.8 : 0), "W");
  return s.g;
}

module.exports = {
  name: "QuicksilverFang",
  sprites: [
    { path: "Content/Items/Weapons/Warrior/QuicksilverFang", W: N, H: N, frames: 4, ticks: 7, palette, dark: "0C1020", rim: [0.6, 0.78], glow: "W", draw },
    { path: "Content/Items/Weapons/Warrior/QuicksilverFang_Hilt", W: N, H: N, palette, dark: "0C1020", rim: [0.6, 0.78], glow: "W", draw: () => draw(0, true) },   // for the moves where the blade is somewhere else
  ],
};
