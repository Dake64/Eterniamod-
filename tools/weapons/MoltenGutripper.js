// Molten Gutripper -- the Warrior's hell-tier greatsword, the heavy hitter that closes pre-Hardmode
// (D-069 sample). An obsidian cleaver forged in the Underworld: a saw-toothed spine that hooks back
// toward the hilt (it RIPS), a cutting edge still glowing from the forge, a crack of magma down the
// fuller whose heat runs from the guard to the point, a hellstone guard shaped like a jaw with an
// ember for an eye, a charred leather grip and an ember pommel in a claw.
// Light from the top-left: on the lattice that is the spine side (low b).
"use strict";
const K = require("../weapon-kit.js");
const N = 40;

const palette = {
  k: "2A1F36", k1: "1A1322", k2: "2A1F36", k3: "3D3050", k4: "5B4A73", k5: "8C7CAA",   // obsidian
  h: "8A2A16", h1: "4E1410", h2: "8A2A16", h3: "C24A22", h4: "EC7A34",                 // hellstone
  w: "43281C", w1: "24160F", w2: "43281C", w3: "6A4330",                               // leather
  E: "FF8A2A", M: "FF6418", L: "FFC845", W: "FFF4C8",                                   // the heat (glow)
};

// the blade's spine and edge (b limits) at a point along it, and the crack's line
const TIP = 76;
function spine(a) {
  if (a >= 64) return Math.round(-6 + (a - 64) * 0.5);                  // the clip point
  // saw teeth hooking back toward the hilt: rise slowly toward the point, drop sharply
  if (a >= 29 && a <= 61) { const t = (a - 29) % 8; return -6 - (t < 6 ? Math.floor(t / 2) : 0); }
  return -6;
}
function edge(a) {
  if (a >= 66) return Math.round(4 - Math.pow((a - 66) / (TIP - 66), 1.6) * 4);
  return a < 30 ? 3 : 4;                                                // a little belly past the ricasso
}
const CRACK = [0, 0, 1, 1, 1, 0, -1, -1, -2, -1, 0, 0, 1, 0, -1, -1];   // irregular, as a crack is
const crackB = (a) => -1 + CRACK[K.mod(a, 16)];

function draw(f) {
  const hot = 27 + f * 9;                                               // where the heat is this frame
  return K.lat(N, (a, b) => {
    const d = (a0, b0) => K.pxd(a - a0, b - b0);
    // ---- the pommel: an ember in a hellstone claw
    if (d(4, 0) <= 0.8) return f % 2 ? "L" : "M";
    if (d(4, 0) <= 2.2) return b < -1 ? "h3" : b < 2 ? "h2" : "h1";
    if (a >= 6 && a <= 8 && Math.abs(b) <= 1) return b < 0 ? "h2" : "h1";
    // ---- the grip: charred leather, wrapped
    if (a >= 9 && a <= 19 && Math.abs(b) <= 1) {
      if (a === 9 || a === 19) return b < 0 ? "h3" : "h2";              // hellstone collars
      const wrap = K.mod(a - 10, 3) === 0;
      return wrap ? (b < 0 ? "w3" : "w2") : b > 0 ? "w1" : "w2";
    }
    // ---- the guard: a hellstone jaw whose ends hook up the blade like fangs, an ember for an eye
    if (a >= 20 && a <= 23 && Math.abs(b) <= 7) {
      if (a >= 21 && a <= 22 && Math.abs(b) <= 1) return b === 0 || a === 22 ? "L" : "M";
      const t = b < -3 ? 4 : b < 1 ? 3 : b < 4 ? 2 : 1;
      return "h" + Math.max(1, a === 20 ? t - 1 : t);
    }
    if (a >= 24 && a <= 27 && Math.abs(b) >= 5 && Math.abs(b) <= 7 - (a - 24) * 0.6) return b < 0 ? (a === 27 ? "h4" : "h3") : "h1";
    // ---- the blade
    if (a >= 25 && a <= TIP) {
      const sp = spine(a), ed = edge(a);
      if (b < sp || b > ed) return "";
      if (b === ed) return a > 27 ? "E" : "h3";                         // the edge still glows from the forge
      if (b === ed - 1) return "h2";                                    // the heated bevel
      if (b < -6) return b === sp ? "k5" : "k4";                        // the teeth, lit on top
      if (b === sp) return "k4";
      if (b === sp + 1) return "k3";
      // the magma crack down the fuller, its heat running guard to point frame by frame
      if (a >= 28 && a <= 62) {
        const cb = crackB(a);
        if (b === cb || b === cb + 1) return a >= hot && a < hot + 7 ? (a === hot + 3 ? "W" : "L") : "M";
        if ((b === cb - 2 || b === cb + 3) && (K.mod(a, 16) === 4 || K.mod(a, 16) === 11)) return "h3";     // the crack's branches
      }
      return b <= 0 ? "k2" : "k1";
    }
    return "";
  });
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
    { path: "Content/Items/Weapons/Warrior/MoltenGutripper", W: N, H: N, frames: 4, ticks: 7, palette, dark: "0E0812", glow: "EMLW", draw },
    { path: "Content/Projectiles/Warrior/MoltenFissure", W: FW, H: FH, frames: 4, palette: fissurePalette, outline: false, draw: fissure },
  ],
};
