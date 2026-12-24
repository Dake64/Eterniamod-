// Glacial Shield -- the SLED (D-078): a long plate of blue ice, keeled, on two steel runners, and its upper
// end rolls over into a lip: laid on the ground that is a prow. FROST glints along it.
"use strict";
const F = require("../weapon-forge.js");
const { METAL, ramp, clamp } = F;
const N = 20;
const palette = { ...ramp("i", ["16305E", "2458A0", "3E8CD0", "78C0EC", "BCE8FA", "F6FEFF"]), ...ramp("s", METAL.steel), G: "D8FAFF", W: "FFFFFF" };

function draw(f) {
  const s = F.flat(N, N, palette);
  const cut = (u, v) => Math.floor((v + Math.abs(u - 10) * 1.2) / 3.6);                       // facets, swept back
  s.plate([[4.6, 5], [15.4, 5], [16.8, 8], [16, 13.6], [12.4, 17.6], [10, 19.2], [7.6, 17.6], [4, 13.6], [3.2, 8]], "i", {
    bevel: 1, tones: [6, 5, 2, 1],
    face: ({ u, v }) => {
      const right = u > 10, off = Math.abs(u - 10);
      if (off < 1) return right ? "i3" : "i6";                                                // the keel
      if (off > 3 && off < 4) return right ? "s3" : "s5";                                     // the runners
      return "i" + clamp((right ? 2 : 4) + (cut(u, v) % 2) + (v < 8 ? -1 : 0), 1, 5);
    },
  });
  s.tube([[3.6, 4.6], [10, 3.8], [16.4, 4.6]], [[0, 1.5], [3, 2.3], [10, 2.3], [13, 1.5]], ({ t: at, tone }) => "i" + clamp(tone + (Math.floor(at / 3.2) % 2), 2, 6));
  s.tube([[3.6, 4.6], [2, 1.4]], [[0, 1.4], [3.6, 0.5]], "i", { ink: 1 }); s.tube([[16.4, 4.6], [18, 1.4]], [[0, 1.4], [3.6, 0.5]], "i", { ink: 1 });
  const at = [[7.5, 12.5], [13.5, 9.5], [6.5, 4.5], [12.5, 14.5]], [u, v] = at[f];
  s.dot(u, v, "W"); for (const [x, y] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) s.dot(u + x, v + y, "G");
  s.dot(...at[(f + 2) % 4], "G");
  return s.g;
}
module.exports = { name: "GlacialShield", sprites: [{ path: "Content/Items/Weapons/Guardian/GlacialShield", W: N, H: N, frames: 4, ticks: 8, palette, dark: "0A1428", glow: "GW", draw }] };
