// THE MAGE'S OWN THREE redrawn (D-069, 2026-12-17): the Apprentice Wand (the first spell), and the two ore
// scepters of the Mage's ladder, the Revenite and the Nullsteel -- each its own object with the life
// WeaponAnimationSystem names. The wand lies on the diagonal (tools/weapon-magic.js); the scepters are
// held LEVEL like a gun, rod left, head right (their grip and head are in their C#).
"use strict";
const K = require("../weapon-kit.js");
const { P4, headOf, shaft, around, ball, ring } = require("../weapon-magic.js");

const sprites = [];

// ---- APPRENTICE WAND (White) -- an oak wand banded in brass, a small crystal at its tip: it fills with
// charge from the bottom up and flashes when full.
{ const N = 20, [CX, CY] = headOf(N);
  const pal = { ...P4("w", "3A2414", "6A4428", "9A6A40", "C49A68"), ...P4("r", "5A3A14", "9A6A28", "D0A050", "F4D890"), ...P4("q", "3A5A8A", "6A9ACC", "A8D4F4", "E8F8FF"), M: "6AB8FF", N: "FFFFFF" };
  sprites.push({ path: "Content/Items/Weapons/Magic/ApprenticeWand", W: N, H: N, frames: 4, ticks: 9, palette: pal, dark: "100A06", glow: ["M", "N"], draw: (f) => {
    const g = K.grid(N, N);
    shaft(g, N, 1, 2 * CX - 5, "w", { bands: [[1, 2, "r"], [12, 12, "r"], [2 * CX - 7, 2 * CX - 5, "r"]] });
    around(g, CX, CY, 4, (u, v) => {
      const cu = u - 0.4, inside = Math.abs(cu) / 2.8 + Math.abs(v) / 1.7;
      if (inside > 1) return u >= -3.2 && u < -2.2 && Math.abs(v) < 1.5 ? "r" + (v < 0 ? "4" : "2") : "";   // the brass cup
      if (f === 3) return inside < 0.6 ? "N" : "M";                                        // full: the flash
      if (cu < -2.4 + f * 1.6) return "M";                                                 // the charge, rising
      return "q" + (v < 0 ? (cu > 0 ? "4" : "3") : cu > 0 ? "2" : "1");
    });
    return g; } });
}

// ---- REVENITE SCEPTER (Green) -- a rod of revenite steel in bronze fittings, a green ore-heart set in
// its pommel, a bronze claw at its head holding a red crystal that pulses.
{ const W = 24, H = 11, y0 = 5;
  const pal = { ...P4("s", "26342F", "445A54", "6E8C84", "A6C4BA"), ...P4("b", "4E442E", "8A7A5A", "BCA87C", "E8D8A8"), ...P4("k", "1E181C", "3A3036", "5A4E54", "7A6E74"), ...P4("R", "5A0A14", "A01E30", "E0405A", "FFB0BC"), O: "40D890" };
  sprites.push({ path: "Content/Items/Weapons/Magic/ReveniteScepter", W, H, frames: 4, ticks: 8, palette: pal, dark: "0C100E", glow: ["R3", "R4", "O"], draw: (f) => {
    const g = K.grid(W, H), hot = f === 1 || f === 2;
    for (let x = 1; x <= 16; x++) { K.put(g, x, y0, x >= 4 && x <= 8 ? "k3" : "s3"); K.put(g, x, y0 + 1, x >= 4 && x <= 8 ? (x % 2 ? "k1" : "k2") : "s1"); }   // the rod, its wrapped grip
    for (const x of [3, 9, 13]) { K.put(g, x, y0 - 1, "b4"); K.put(g, x, y0, "b3"); K.put(g, x, y0 + 1, "b2"); K.put(g, x, y0 + 2, "b1"); }   // bronze fittings
    for (let y = y0 - 1; y <= y0 + 2; y++) K.put(g, 0, y, y < y0 + 1 ? "b3" : "b1");
    K.put(g, 1, y0, "O"); K.put(g, 1, y0 + 1, "O");                                         // the ore-heart in the pommel
    for (const [x, y, k] of [[16, y0 - 2, "b3"], [17, y0 - 3, "b4"], [16, y0 + 3, "b2"], [17, y0 + 4, "b1"], [17, y0 - 1, "b3"], [17, y0 + 2, "b2"]]) K.put(g, x, y, k);   // the claw
    for (let y = -3; y <= 4; y++) { const half = y < 0 ? 3 + y : 4 - y; for (let x = -half; x <= half; x++) K.put(g, 20 + x, y0 + y, "R" + (y < 0 && x <= 0 ? (hot ? "4" : "3") : x < 0 || y < 1 ? (hot ? "3" : "2") : "1")); }   // the crystal
    return g; } });
}

// ---- NULLSTEEL SCEPTER (Lime) -- a heavy bar of nullsteel with a dark hilt, a cradle of three prongs at
// its head round a sphere of void: it swells and draws the light in.
{ const W = 26, H = 13, y0 = 6;
  const pal = { ...P4("n", "16182A", "2E3250", "5A6288", "A0AAD8"), ...P4("k", "0E0C16", "1E1A2A", "34304A", "4A4466"), v: "04020A", V: "9B43EF", H: "D77BFF", W: "F2E0FF" };
  const SIZE = [2.2, 2.7, 3.2, 2.7];
  sprites.push({ path: "Content/Items/Weapons/Magic/NullsteelScepter", W, H, frames: 4, ticks: 8, palette: pal, dark: "06060C", glow: ["V", "H", "W"], draw: (f) => {
    const g = K.grid(W, H), r = SIZE[f];
    for (let x = 1; x <= 17; x++) for (let y = -1; y <= 1; y++) K.put(g, x, y0 + y, (x >= 3 && x <= 8 ? "k" : "n") + (y < 0 ? "4" : y === 0 ? "3" : "1"));   // the bar, its hilt
    for (const x of [9, 14]) for (let y = -2; y <= 2; y++) K.put(g, x, y0 + y, "n" + (y < 0 ? "4" : y === 0 ? "3" : "2"));   // its flanges
    for (const x of [0]) for (let y = -2; y <= 2; y++) K.put(g, x, y0 + y, "n" + (y < 1 ? "3" : "1"));
    for (const [x, y, k] of [[17, -3, "n4"], [18, -4, "n4"], [17, 3, "n2"], [18, 4, "n1"], [18, 0, "n3"]]) K.put(g, x, y0 + y, k);   // the cradle's prongs
    around(g, 21.5, y0 + 0.5, r + 1, (u, v, dx, dy, d) => (d <= r ? (d > r - 1 ? "V" : d < 0.8 && f === 2 ? "H" : "v") : ""));   // the void, rimmed in violet
    const pull = [[24, y0 - 4], [25, y0 + 3], [24, y0 + 4], [25, y0 - 3]][f];
    K.put(g, pull[0], pull[1], "W");                                                        // light drawn in
    return g; } });
}

module.exports = { name: "MageScepters", sprites };
