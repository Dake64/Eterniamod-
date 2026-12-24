// Crimson Requiem -- a funeral blade (D-069). Blackened steel with a channel down its heart where
// crimson light flows to the point; it rises through a ring of dark steel set with four runes that
// turn; past the point the light hangs as a shard. A spiked black guard, a crimson stone pommel.
// Light from the top-left: the spine side (low b).
"use strict";
const K = require("../weapon-kit.js");
const N = 36, TIP = 64;

const palette = {
  s: "3A3036", s1: "16101A", s2: "2A2228", s3: "4E4248", s4: "7C6C74",   // blackened steel
  e: "B8A8B0",                                                            // the edge
  n: "4E3E4A", n1: "2E222C", n2: "4E3E4A", n3: "7C6C78",                  // the ring
  C: "C01830", H: "FF4A5E", W: "FFD6DC",                                  // crimson light (glow)
};
const RING = 32;

function draw(f) {
  const g = K.lat(N, (a, b) => {
    const d = (a0, b0) => K.pxd(a - a0, b - b0);
    if (d(4, 0) <= 1.2) return f % 2 ? "H" : "C";                                      // the crimson stone
    if (d(4, 0) <= 2.4) return b < 0 ? "s4" : "s1";
    if (a >= 7 && a <= 19 && Math.abs(b) <= 1) return K.mod(a + b, 4) === 0 ? "s4" : b > 0 ? "s1" : "s2";
    if (a >= 20 && a <= 22 && Math.abs(b) <= 7) {                                       // the spiked guard
      if (Math.abs(b) >= 6) return b < 0 ? "s4" : "s1";
      return a === 20 ? "s1" : b < 0 ? "s3" : "s2";
    }
    if (a >= 23 && a <= 24 && Math.abs(b) === 7) return "s3";
    // the ring the blade rises through, its four runes turning
    const r = d(RING, 0);
    if (r >= 5.2 && r <= 6.6) {
      const ang = Math.atan2(b, a - RING), slot = Math.round((ang / (Math.PI / 2)) + f / 2);
      return K.mod(slot * 2 - f, 4) === 0 && r < 6.2 ? "H" : b < 0 ? "n3" : "n1";
    }
    if (a >= 23 && a <= TIP) {
      const half = a > TIP - 6 ? Math.round((TIP - a) * 0.6) : 3;
      if (Math.abs(b) > half) return "";
      if (b === 0 && a < TIP - 1) return K.mod(a - f * 4, 10) < 2 ? "W" : K.mod(a - f * 4, 10) < 4 ? "H" : "C";   // light flowing to the point
      if (b === half) return "e";
      if (b === -half) return "s4";
      return b < 0 ? "s3" : "s2";
    }
    return "";
  });
  // past the point the light hangs as a shard
  const [x, y] = K.xyOf(N, TIP + 4, 0);
  K.put(g, x, y, "W"); K.put(g, x + 1, y - 1, "H"); K.put(g, x - 1, y + 1, "C");
  if (f % 2) K.put(g, x + 2, y - 2, "C");
  return g;
}

module.exports = {
  name: "CrimsonRequiem",
  sprites: [{ path: "Content/Items/Weapons/Warrior/CrimsonRequiem", W: N, H: N, frames: 4, ticks: 7, palette, dark: "12080E", glow: "CHW", draw }],
};