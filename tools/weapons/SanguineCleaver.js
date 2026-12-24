// Sanguine Cleaver -- a headsman's chopper that drinks (D-069, reforged in D-078). A huge slab of
// blood-steel, straight at the back, bellied at the edge, its end cut square; three long wells are let
// into the flat and fill with blood one after another: frame 0 empty, 1, 2 and 3 of them full, the three
// steps of its charge. A gilded collar, a black grip ringed in gold, a ring to hang it by.
// Light from the top-left: the spine side (low v).
"use strict";
const F = require("../weapon-forge.js");
const N = 40;

const palette = {
  ...F.ramp("s", ["1E0A1A", "3C1228", "641E34", "8E3644", "BE746E", "F2D8CA"]),    // blood-steel
  ...F.ramp("z", F.METAL.gold.slice(0, 5)),
  ...F.ramp("k", ["140C18", "2E1E2C", "544050", "7E6674"]),                        // the grip
  B: "D8142C", C: "FF6A60",                                                       // blood (glow)
};
const WELLS = [[25, 29], [33.4, 37.4], [41.8, 45.8]];

function draw(f) {
  const s = F.forge(N, palette);
  s.tube([[5, 0], [19, 0]], 1.45, ({ t, d }) => { const m = F.mod(t - 6.4, 5); return m < 1.1 ? "z" + (d < -0.4 ? 5 : d < 0.4 ? 4 : 2) : "k" + (d < -0.4 ? 4 : d < 0.4 ? 3 : 1); });
  // the ring under the hand
  s.lay((u, v) => { const m = Math.hypot(u - 5.1, v); return m <= 2.6 && m >= 1.2 ? "z" + F.roundTone((u - 5.1) / 2.8, v / 2.8) : ""; });
  s.plate([[19, -3.4], [48.8, -6], [51.4, 3.2], [45, 6.4], [36, 6.6], [27, 4.8], [19, 3.4]], "s", {
    bevel: 0.95, tones: [5, 5, 6, 6],
    face: ({ u, v, deep }) => {
      if (deep < 1.8 && v > 0) return "s4";                                                 // the whetted edge
      const p = u - v * 0.9;
      if ((p > 31.6 && p < 33.6) || (p > 46 && p < 48.6)) return "s4";
      return u < 22.4 ? "s1" : v < 1.6 ? "s3" : "s2";
    },
  });
  // the wells, set in gold
  WELLS.forEach(([a, b], i) => {
    const v = -0.4 - i * 0.35, full = f > i;
    s.tube([[a, v], [b, v]], 1.75, "z", { ink: 1, top: 4 });
    s.tube([[a, v], [b, v]], 0.95, ({ d }) => (full ? (d < -0.3 ? "C" : "B") : d < -0.3 ? "s1" : "k1"), { ink: 0 });
  });
  // the collar
  s.plate([[17.4, -4.4], [21.4, -5], [21.4, 5], [17.4, 4.4]], "z", { bevel: 1.1, face: 3 });
  s.stroke([[19.4, -2.4], [19.4, 2.4]], "z1");
  return s.g;
}

module.exports = {
  name: "SanguineCleaver",
  sprites: [{ path: "Content/Items/Weapons/Warrior/SanguineCleaver", W: N, H: N, frames: 4, ticks: 9, palette, dark: "10060E", rim: [0.6, 0.78], glow: "BC", draw }],
};
