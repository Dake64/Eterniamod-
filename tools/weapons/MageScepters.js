// THE MAGE'S OWN THREE, drawn a second time (D-078, 2026-12-24): the Apprentice Wand (the first spell), and the
// two ore scepters of the Mage's ladder. The wand lies on the diagonal, head at HeldStaff's fractions; the
// scepters are held LEVEL like a gun, grip left, head right (where, is in their C#).
"use strict";
const F = require("../weapon-forge.js");
const { ramp, wrap, clamp, mod, METAL } = F;
const sprites = [];

// ---- APPRENTICE WAND -- it writes in the air, so it is a brush: an oak handle bound in blue thread, a brass
// collar, a fat head of bristle loaded with light. The light gathers at the point and drops.
{ const N = 22;
  const palette = { ...ramp("w", METAL.wood), ...ramp("r", METAL.bronze), ...ramp("t", ["1E2A5C", "34509A", "5E86D0", "A2C4F4"]), ...ramp("h", ["5C4A50", "9A8478", "D2BC9C", "F4E6C4", "FFFAE8"]), D: "2A5AD8", M: "54A4FF", N: "A8E0FF", W: "FFFFFF" };
  sprites.push({ path: "Content/Items/Weapons/Magic/ApprenticeWand", W: N, H: N, frames: 4, ticks: 9, palette, dark: "120C14", glow: ["D", "M", "N", "W"], draw: (f) => {
    const s = F.forge(N, palette);
    s.tube([[2, 0], [9, 0.2], [15.4, 0]], [[0, 0.8], [6, 1.25], [13, 0.95]], ({ t, d, tone }) => (t > 5 && t < 9.4 ? wrap("t", 2.4)({ t, d, tone }).replace(/5|6/, "4") : "w" + tone));
    s.ball(2, 0, 1.2, "r");
    s.blade({ path: [[17.4, 0], [28, 0]], wide: [0, 1].map(() => [[0, 1.6], [3, 2.7], [6, 1.9], [9.6, 0.3]]), skin: ({ t, d, a }) => {
      const wet = 2.6 + Math.sin(d * 2.4) * 0.9 - [0, 0.5, 1, 0.5][f];                                                  // where the bristle ends and the light begins
      if (t < wet) return "h" + (d < -a * 0.4 ? 5 : d < a * 0.3 ? (mod(Math.round(d * 1.4), 2) ? 3 : 4) : 2);
      return t < wet + 1 ? "D" : t > 8.2 ? "W" : d < -a * 0.25 ? "N" : d > a * 0.5 ? "D" : f === 2 && t > 5 ? "N" : "M";
    } });
    s.lay((u, v) => (u > 15 && u < 18.2 && Math.abs(v) < 1.9 ? "r" + (u < 16 ? 2 : v < -0.8 ? 6 : v < 0.2 ? 5 : v < 1 ? 4 : 2) : ""), { ink: 1 });      // the collar
    const [du, dv, r] = [[28.4, 0, 0], [28.2, 0, 0.8], [28, 0.6, 1.2], [26.6, 3.4, 0.9]][f];
    if (r) s.ball(du, dv, r, ({ m }) => (m < 0.6 ? "W" : "N"), { ink: 0 });
    return s.g; } });
}

// ---- REVENITE SCEPTER -- an executioner's hammer that throws its nails: a short haft, a bronze head, and four
// long nails of red crystal standing in it, points to the foe. FRAMES: how many are out (0 .. 4).
{ const W = 28, H = 15, C = 7.5;
  const palette = { ...ramp("s", ["22322E", "3E5650", "668880", "9CC0B4", "DCF2E8"]), ...ramp("b", METAL.bronze), ...ramp("l", METAL.leather), ...ramp("R", ["5A0A1C", "B01C34", "F0405A", "FF9AA6", "FFF0F0"]), O: "3EE098", Q: "C8FFE4" };
  sprites.push({ path: "Content/Items/Weapons/Magic/ReveniteScepter", W, H, frames: 5, ticks: 8, palette, dark: "0E1214", glow: ["R3", "R4", "R5", "O", "Q"], draw: (f) => {
    const s = F.flat(W, H, palette);
    [[-4.8, 24], [1.7, 26.6], [-1.6, 26.6], [4.8, 24]].forEach(([v, tip], i) => {                                          // the nails, the outer ones shorter
      if (i < f) { s.ball(16.8, C + v, 0.9, "s", { ink: 0 }); return; }
      s.blade({ path: [[14, C + v], [tip, C + v]], wide: [0, 1].map(() => [[0, 1.25], [tip - 18, 1.1], [tip - 14, 0]]), skin: ({ t, d }) => (d < 0 ? (t > tip - 18 ? "R5" : "R4") : t < 4 ? "R2" : "R3") });
    });
    s.tube([[1.6, C], [14, C]], 1.3, ({ t, d, tone }) => (t > 2.4 && t < 9 ? wrap("l")({ t, d, tone }) : "s" + tone));
    s.plate([[11.4, C - 3], [13.4, C - 6.4], [16.6, C - 6.4], [17.4, C - 5], [17.4, C + 5], [16.6, C + 6.4], [13.4, C + 6.4], [11.4, C + 3]], "s", { bevel: 1.1, face: 3 });        // the head
    for (const v of [-4.8, 0, 4.8]) s.lay((u, y) => (u > 12.4 && u < 18 && Math.abs(y - C - v) < 0.75 ? "b" + (y < C + v ? 5 : 3) : ""), { ink: 1 });               // three straps of bronze on it
    s.ball(1.6, C, 1.9, "b"); s.ball(1.6, C, 0.9, ({ m }) => (m < 0.5 ? "Q" : "O"), { ink: 0 });
    s.ball(14, C, 1.7, ({ m, tone }) => (m < 0.4 ? "Q" : tone > 2 ? "O" : "s2"), { ink: 2 });                            // the ore's heart
    return s.g; } });
}

// ---- NULLSTEEL SCEPTER -- a mace whose ball is not fastened to it: a bar of soul metal ending in three claws.
// FRAMES: the ball sits in them; the ball is out, and there is a hole in the light where it was.
{ const W = 30, H = 17, C = 8.5;
  const palette = { ...ramp("n", ["14172C", "2C3156", "525A88", "8890C0", "CCD4F2"]), ...ramp("k", ["0E0A18", "221A32", "3E3258", "66588A", "A090C0"]), v: "06030E", V: "8A32E8", H: "C87AFF", W: "F6E6FF" };
  sprites.push({ path: "Content/Items/Weapons/Magic/NullsteelScepter", W, H, frames: 2, ticks: 16, palette, dark: "08060F", glow: ["V", "H", "W"], draw: (f) => {
    const s = F.flat(W, H, palette), U = 23;
    s.tube([[1.8, C], [17, C]], 1.45, ({ t, d, tone }) => (t > 2 && t < 8.6 ? wrap("k")({ t, d, tone }).replace("6", "5") : "n" + tone));
    for (const [a, b, r] of [[0.6, 2.6, 2.4], [10, 11.4, 2.3], [15, 17.2, 2.9]]) s.lay((u, v) => (u > a && u < b && Math.abs(v - C) < r ? "n" + (v < C - r * 0.5 ? 5 : v < C ? 4 : v < C + r * 0.5 ? 3 : 2) : ""), { ink: 1 });
    if (!f) {
      s.ball(U, C, 5.2, ({ m, tone, u, v }) => {
        const seam = Math.abs((u - U) * 0.55 + (v - C) + Math.sin((u - U) * 0.7) * 1.1);                                  // a crack round it with light in it
        return m < 0.98 && seam < 0.5 ? (m < 0.5 ? "W" : "H") : m < 0.98 && seam < 1.4 && v < C ? "V" : "n" + tone;
      });
    } else {
      s.ball(U - 0.4, C, 2.6, ({ m }) => (m > 0.66 ? "V" : "v"), { ink: 0 });
      for (const [a, r] of [[20, 4.2], [140, 4], [260, 4.4], [320, 5.6]]) s.dot(U - 0.4 + Math.cos(a / 57.3) * r, C + Math.sin(a / 57.3) * r, "H", { free: true });
    }
    for (const e of [-1, 1]) s.tube([[16.4, C + e * 1.4], [18.4, C + e * 5.6], [22.6, C + e * 7.2], [27.2, C + e * 5]], [[0, 1.4], [6, 1.2], [13, 0.4]], "n", { ink: 2 });                  // the claws
    s.tube([[16.6, C], [19.4, C + 0.2]], [[0, 1.4], [3, 0.6]], "n", { ink: 2 });
    return s.g; } });
}

module.exports = { name: "MageScepters", sprites };
