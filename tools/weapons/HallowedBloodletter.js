// Hallowed Bloodletter -- a blade cut like a jewel (D-069, reforged in D-078). One long crystal, double
// edged, its faces split into facets that each catch another pastel; the light climbs from facet to
// facet. Two white wings open under it round a blood ruby in gold: the guard of a seraph.
// Light from the top-left: the spine side (low v).
"use strict";
const F = require("../weapon-forge.js");
const N = 30;

const palette = {
  ...F.ramp("c", ["4C4486", "8078BE", "B0B0E4", "D6DCF8", "F4F8FF", "FFFFFF"]),    // crystal
  p: "F4B4DC", y: "A4E4F4", l: "FFF0B4",                                          // rose, sky and gold in it
  ...F.ramp("w", ["5C5A84", "9C9CC4", "D2D6EA", "F6F6FC", "FFFFFF"]),              // feathers
  ...F.ramp("z", F.METAL.gold.slice(0, 5)),
  R: "E01838", Q: "FF7A7A", W: "FFFFFF",                                           // the ruby, the light (glow)
};
// the facets: where each starts along the blade, and its colour on the lit and the shaded face
const CUTS = [[15, "c4", "c2"], [19.4, "p", "c3"], [24, "c5", "y"], [28.6, "y", "c2"], [33, "c5", "p"], [37, "l", "c3"]];

function draw(f) {
  const s = F.forge(N, palette);
  s.tube([[4, 0], [12, 0]], 1.15, ({ t, d }) => (F.mod(t + d, 2.83) < 0.9 ? "z" + (d < 0 ? 5 : 3) : "w" + (d < 0 ? 5 : d < 0.4 ? 4 : 2)));
  s.plate([[2, 0], [4, -1.9], [6, 0], [4, 1.9]], "z", { bevel: 1, face: 4 });
  s.blade({
    path: [[13, 0], [40.6, 0]], wide: [[[0, 2], [16, 3.1], [20, 3.1], [27.6, 0]], [[0, 2], [16, 3.1], [20, 3.1], [27.6, 0]]],
    skin: ({ d, a, u }) => {
      if (Math.abs(d) < 0.4) return "c6";                                                  // the ridge
      if (d < -a + 0.75) return "c6";
      const p = u + Math.abs(d) * 1.5; let i = 0;                                           // the cuts run back from the ridge
      while (i < CUTS.length - 1 && p >= CUTS[i + 1][0]) i++;
      const lit = i === F.mod(f * 2, 7);
      if (d > a - 0.75) return "c3";
      if (i && p - CUTS[i][0] < 0.7) return d < 0 ? "c6" : "c4";
      return lit && d < 0 ? "W" : d < 0 ? CUTS[i][1] : CUTS[i][2];
    },
  });
  // the wings: three feathers a side, the longest highest
  for (const k of [-1, 1]) {
    s.tube([[11.4, 1.4 * k], [11, 5 * k], [13.4, 8 * k]], [[0, 1.2], [4, 1.1], [7.6, 0.4]], "w", { ink: 2 });
    s.tube([[12.2, 1.4 * k], [13, 4.8 * k], [16.6, 7.6 * k]], [[0, 1.3], [4, 1.1], [8, 0.4]], "w", { ink: 2 });
    s.tube([[13, 1.4 * k], [15.4, 4 * k], [20, 5.8 * k]], [[0, 1.4], [4, 1.1], [8.4, 0.4]], "w", { ink: 2 });
  }
  s.ball(13, 0, 2.6, "z");
  s.ball(13, 0, 1.5, ({ du, dv }) => (dv < -0.2 && du > -0.6 ? "Q" : "R"), { ink: 0 });
  if (f % 2) s.dot(13.4, -0.7, "W");
  return s.g;
}

module.exports = {
  name: "HallowedBloodletter",
  sprites: [{ path: "Content/Items/Weapons/Warrior/HallowedBloodletter", W: N, H: N, frames: 4, ticks: 8, palette, dark: "1C1440", rim: [0.6, 0.78], glow: "RQW", draw }],
};
