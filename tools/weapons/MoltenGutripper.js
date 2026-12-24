// Molten Gutripper -- the Warrior's hell-tier greatsword (D-069, reforged in D-078). A slab of
// obsidian struck into facets, three great hooks torn out of its back that rake toward the hand (it
// RIPS), a cutting edge that never cooled since the forge, and a crack of magma down its middle whose
// heat runs from the guard to the point. The guard is a hellstone jaw that bites the blade; an ember
// sits in the pommel's claw.
// Light from the top-left: the spine side (low v).
"use strict";
const F = require("../weapon-forge.js");
const K = F.K, N = 40;

const palette = {
  ...F.ramp("k", ["18101F", "2C2038", "453556", "68547E", "9C88B0", "D8CCE0"]),    // obsidian
  ...F.ramp("h", ["3A0C14", "7A2016", "BE4420", "F07A34", "FFB468"]),              // hellstone
  ...F.ramp("w", ["1E1212", "3C221C", "68402E", "966244"]),                        // charred leather
  R: "D83A14", M: "FF6A18", E: "FF9A2C", L: "FFD04C", W: "FFF6D0",                  // the heat (glow)
};
const CRACK = [[23, 0.4], [27, -0.8], [30, 0.9], [34, -0.5], [37.4, 1.1], [41, -0.6], [44.6, 0.7], [49, 0]];
const SIDE = [[[27, -0.8], [29, -2.8]], [[34, -0.5], [36.2, -2.8]], [[37.4, 1.1], [39.4, 3]]];

function draw(f) {
  const s = F.forge(N, palette);
  const hot = 24 + f * 8.4;                                                                // where the heat is this frame
  s.tube([[6, 0], [18, 0]], 1.45, F.wrap("w", 3.1, 4, 2));
  // the blade
  s.blade({
    path: [[19, 0], [53.6, 0]], wide: [[[0, 3.6], [6, 4.4], [25, 4.6], [30, 2.6], [34.6, 0]], [[0, 3.8], [8, 4.6], [22, 5], [29, 3], [34.6, 0]]],
    skin: ({ t, d, a, b, u }) => {
      if (d > b - 0.78 && t > 1) return u > hot && u < hot + 8 ? "L" : "E";                 // the edge that never cooled
      if (d > b - 1.5 && t > 1) return "R";
      if (d < -a + 0.75) return "k6";
      const p = F.mod(t - d * 1.4, 11);                                                    // the facets it was struck into
      if (t < 2.4) return "k1";
      return d < 0 ? (p < 2.6 ? "k4" : "k3") : p < 2.6 ? "k3" : p < 7 ? "k2" : "k1";
    },
  });
  // the hooks, torn back toward the hand: they grow out of the back, so nothing parts them from it
  for (const [u, l] of [[27.6, 4.6], [35.6, 5], [43.2, 4]]) s.blade({ path: [[u + 3.4, -2.9], [u + 0.6, -4 - l * 0.32], [u - 2.8, -4 - l * 0.6]], wide: [[[0, 1.9], [3, 1.5], [7.6, 0.1]], [[0, 1.9], [3, 1.5], [7.6, 0.1]]], skin: ({ t, d, a, b }) => (t < 1.6 ? "k4" : d > b - 0.75 ? "k6" : t > 5.4 ? "k5" : "k3"), ink: 0 });
  // the crack and its branches
  for (const q of SIDE) s.stroke(q, "R");
  for (let i = 1; i < CRACK.length; i++) for (let j = 0; j <= 10; j++) {
    const u = CRACK[i - 1][0] + ((CRACK[i][0] - CRACK[i - 1][0]) * j) / 10, v = CRACK[i - 1][1] + ((CRACK[i][1] - CRACK[i - 1][1]) * j) / 10;
    s.dot(u, v, u > hot && u < hot + 7 ? (u > hot + 2.4 && u < hot + 5 ? "W" : "L") : "M");
    if (u > hot + 1 && u < hot + 6) s.dot(u, v + 0.75, "L");
  }
  // the jaw: upper and lower mandible, fangs closing on the blade
  for (const k of [-1, 1]) {
    s.tube([[18.4, 0.8 * k], [18, 5 * k], [21.4, 7.4 * k], [26, 6 * k]], [[0, 2.4], [5, 2.1], [9, 1.5], [14, 0.3]], "h");
    s.tube([[21.4, 5.4 * k], [22.6, 3 * k]], [[0, 1], [2.7, 0.4]], () => "h5", { ink: 9 });
  }
  s.ball(18.4, 0, 2.7, "h"); s.ball(18.4, 0, 1.3, ({ dv }) => (dv < 0.1 ? "W" : "L"), { ink: 9 });
  // the ember in its claw
  s.ball(4.2, 0, 2.4, "h"); s.ball(4.2, 0, 1.2, ({ dv }) => (f % 2 ? (dv < 0 ? "W" : "L") : dv < 0 ? "L" : "M"), { ink: 1 });
  return s.g;
}

// ---- the finisher's FISSURE (MoltenFissure): the ground split open where the blow lands ---------
// 56 x 20 art (the projectile's 112 x 40 hitbox), lying along the bottom. Frame 0 is the eruption:
// lava thrown up in columns along the crack. Frames 1-3: the crack smouldering, tongues of heat
// licking up and moving along it. All of it is drawn at full strength; the black crust along its
// lips is its edge (no outline).
const FW = 56, FH = 20;
const fissurePalette = {
  c1: "1A1018", c2: "3A2024", c3: "5E2A1E",                    // the crust, cooled black-red
  r: "C2361A", M: "FF6418", E: "FF8A2A", L: "FFC845", W: "FFF4C8",
};
const LIP = [0, 0, 1, 1, 0, -1, -1, 0, 0, 1, 0, -1, 0, 0, 1, 1, 0, 0, -1, -1, -1, 0, 1, 0];   // the crack wanders
const crackY = (x) => 16 + LIP[K.mod(x, LIP.length)];
// how far the crack has opened above and below its line: 1 along its middle, a hairline at the ends
function opening(x) { const d = Math.abs(x + 0.5 - FW / 2) / (FW / 2 - 3); return d > 1 ? -1 : d < 0.62 ? 1 : 0; }
const SPOUTS = [[8, 6], [15, 10], [22, 7], [28, 14], [34, 9], [41, 11], [47, 5]];   // [x, height] of the eruption

function fissure(f) {
  const g = K.grid(FW, FH);
  for (let x = 0; x < FW; x++) {
    const w = opening(x);
    if (w < 0) continue;
    const cy = crackY(x), mid = Math.abs(x + 0.5 - FW / 2) < 12;
    for (let dy = -w; dy <= w; dy++) K.put(g, x, cy + dy, w === 0 ? (K.mod(x, 2) ? "M" : "r") : dy === 0 ? (mid ? "W" : "L") : "M");
    // the lips: plates of ground broken and pushed up along it, the upper ones lit by the heat
    const plate = K.mod(x, 7) >= 1 && K.mod(x, 7) <= 4;
    K.put(g, x, cy - w - 1, w ? "c3" : "c2");
    if (plate && w) K.put(g, x, cy - w - 2, K.mod(x, 7) === 4 ? "c1" : "c2");
    K.put(g, x, cy + w + 1, "c2");
    if (!plate) K.put(g, x, cy + w + 2, "c1");
  }
  if (f === 0) {
    // the eruption: columns of lava two wide, white-hot at the foot, breaking into drops at the top
    for (const [x, h] of SPOUTS) {
      const top = crackY(x) - opening(x) - 1;
      for (let i = 1; i <= h; i++) {
        const y = top - i, high = i > h - 3;
        if (high && i % 2 === 0) continue;
        K.put(g, x, y, i <= 2 ? "W" : high ? "E" : "L");
        if (!high) K.put(g, x + 1, y, i <= 2 ? "L" : "M");
      }
      K.put(g, x - 1, top - h + 1, "r");                           // a drop flung aside
      K.put(g, x + 2, top - h + 3, "E");
    }
  } else {
    // the crack smouldering: short tongues of heat moving along it
    for (let i = 0; i < 6; i++) {
      const x = 6 + K.mod(i * 9 + f * 4, 44), h = 2 + K.mod(i * 5 + f, 3);
      const top = crackY(x) - opening(x) - 1;
      for (let j = 1; j <= h; j++) K.put(g, x, top - j, j === 1 ? "L" : j === h ? "r" : "M");
      if (h > 2) K.put(g, x + 1, top - 1, "M");
    }
  }
  return g;
}

module.exports = {
  name: "MoltenGutripper",
  sprites: [
    { path: "Content/Items/Weapons/Warrior/MoltenGutripper", W: N, H: N, frames: 4, ticks: 7, palette, dark: "0C0612", rim: [0.6, 0.78], glow: "RMELW", draw },
    { path: "Content/Projectiles/Warrior/MoltenFissure", W: FW, H: FH, frames: 4, palette: fissurePalette, outline: false, draw: fissure },
  ],
};
